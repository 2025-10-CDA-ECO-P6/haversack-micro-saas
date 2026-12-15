import { execFileSync } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { arch, platform, release } from 'node:os';
import { join, relative } from 'node:path';
import { chromium } from '@playwright/test';
import { chromiumArguments, discoverApps, findProjectRoot } from './apps.ts';
import { desktop, slow, weigh } from './weigh.ts';
import { kilobytes, summarise, type Pass } from './weight.ts';

const passesPerProfile = 5;
const root = findProjectRoot(import.meta.dirname);
const folder = join(import.meta.dirname, '..', 'measurements');

function git(...args: string[]): string {
  return execFileSync('git', args, { cwd: root, encoding: 'utf8' }).trim();
}

const apps = discoverApps(root, process.env);
const browser = await chromium.launch({ args: chromiumArguments(apps, process.env) });
try {
  const pages = [];
  for (const app of apps) {
    for (const profile of [desktop, slow]) {
      const passes: Pass[] = [];
      while (passes.length < passesPerProfile) {
        passes.push(await weigh(browser, `${app.origin}/`, profile));
      }
      const summary = summarise(passes);
      pages.push({ app: app.name, path: '/', profile: profile.name, summary, passes });
      console.log(`${app.name}, ${profile.name}: ${String(summary.requests.median)} requests, ${kilobytes(summary.bytes.median)} kB, ${String(summary.elements.median)} elements, ${String(summary.loadMilliseconds.median)} ms`);
    }
  }

  const measuredAt = new Date().toISOString();
  const commit = git('rev-parse', 'HEAD');
  const record = {
    measuredAt,
    commit,
    uncommittedChanges: git('status', '--porcelain', '--', 'src/Web/apps', 'src/Web/packages/api-client') !== '',
    browser: `Chromium ${browser.version()}`,
    system: `${platform()} ${release()} ${arch()}`,
    cache: 'empty',
    profiles: { desktop, slow },
    pages,
  };
  mkdirSync(folder, { recursive: true });
  const file = join(folder, `${measuredAt.replaceAll(':', '').slice(0, 15)}-${commit.slice(0, 7)}.json`);
  writeFileSync(file, `${JSON.stringify(record, undefined, 2)}\n`, { flag: 'wx' });
  console.log(`Written to ${relative(root, file)}`);
} finally {
  await browser.close();
}
