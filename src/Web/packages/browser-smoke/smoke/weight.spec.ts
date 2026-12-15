import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, test } from '@playwright/test';
import { discoverApps, findProjectRoot } from '../src/apps.ts';
import { desktop, weigh } from '../src/weigh.ts';
import { overruns, type PageBudget } from '../src/weight.ts';

const budget = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'page-budget.json'), 'utf8')) as PageBudget;

for (const app of discoverApps(findProjectRoot(import.meta.dirname), process.env)) {
  test(`${app.name} stays within its budget on a first load`, async ({ browser }) => {
    const weight = await weigh(browser, `${app.origin}/`, desktop);

    expect(weight.bytes, 'nothing was weighed').toBeGreaterThan(0);
    expect(overruns(app.name, weight, budget)).toEqual([]);
  });
}
