import type { Browser, Page } from '@playwright/test';
import type { Pass } from './weight.ts';

export interface Profile {
  readonly name: string;
  readonly processorSlowdown: number;
  readonly kilobitsPerSecond: number | undefined;
}

export const desktop: Profile = { name: 'desktop', processorSlowdown: 1, kilobitsPerSecond: undefined };
export const slow: Profile = { name: 'slow', processorSlowdown: 4, kilobitsPerSecond: 512 };

const viewport = { width: 1920, height: 1080 };
const settleMilliseconds = 1000;
const loadTimeoutMilliseconds = 120_000;
const bytesPerKilobit = 125;

// The headless shell never asks for the icon a visitor's browser downloads, which would be missing from the weight.
async function requestTheIcon(page: Page): Promise<void> {
  await page.evaluate(async () => {
    const icon = document.querySelector<HTMLLinkElement>('link[rel~="icon"]');
    if (icon !== null) {
      await (await fetch(icon.href)).arrayBuffer();
    }
  });
}

export async function weigh(browser: Browser, url: string, profile: Profile): Promise<Pass> {
  const context = await browser.newContext({ viewport });
  try {
    const page = await context.newPage();
    const devtools = await context.newCDPSession(page);
    const embedded = new Set<string>();
    let requests = 0;
    let bytes = 0;

    devtools.on('Network.requestWillBeSent', ({ requestId, request, redirectResponse }) => {
      if (request.url.startsWith('data:')) {
        embedded.add(requestId);
        return;
      }
      requests += 1;
      bytes += redirectResponse?.encodedDataLength ?? 0;
    });
    devtools.on('Network.loadingFinished', ({ requestId, encodedDataLength }) => {
      bytes += embedded.has(requestId) ? 0 : encodedDataLength;
    });

    await devtools.send('Network.enable');
    await devtools.send('Emulation.setCPUThrottlingRate', { rate: profile.processorSlowdown });
    if (profile.kilobitsPerSecond !== undefined) {
      const throughput = profile.kilobitsPerSecond * bytesPerKilobit;
      await devtools.send('Network.emulateNetworkConditions', { offline: false, latency: 0, downloadThroughput: throughput, uploadThroughput: throughput });
    }

    const response = await page.goto(url, { waitUntil: 'networkidle', timeout: loadTimeoutMilliseconds });
    if (response?.ok() !== true) {
      throw new Error(`${url} answered ${String(response?.status())}: nothing to weigh.`);
    }
    await page.evaluate(() => {
      window.scrollTo(0, document.body.scrollHeight);
    });
    await requestTheIcon(page);
    await page.waitForTimeout(settleMilliseconds);

    const { elements, loadMilliseconds } = await page.evaluate(() => ({
      elements: document.querySelectorAll('*').length - document.querySelectorAll('svg *').length,
      loadMilliseconds: Math.round(performance.getEntriesByType('navigation')[0]?.duration ?? 0),
    }));
    return { requests, bytes, elements, loadMilliseconds };
  } finally {
    await context.close();
  }
}
