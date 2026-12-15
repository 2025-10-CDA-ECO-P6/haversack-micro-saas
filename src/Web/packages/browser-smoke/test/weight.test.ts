import { describe, expect, it } from 'vitest';
import { overruns, summarise, type PageBudget } from '../src/weight.ts';

const budget: PageBudget = {
  firstLoad: { requests: 15, kilobytes: 250 },
  knownOverruns: [{ app: 'Landing', kilobytes: 300, reason: 'uncompressed' }],
};

describe('the budget of a first load', () => {
  it('accepts a page at its exact limits', () => {
    expect(overruns('App', { requests: 15, bytes: 250_000, elements: 1 }, budget)).toEqual([]);
  });

  it('refuses one byte and one request too many, each with its reason', () => {
    const problems = overruns('App', { requests: 16, bytes: 250_001, elements: 1 }, budget);

    expect(problems).toHaveLength(2);
    expect(problems[0]).toContain('16 requests');
    expect(problems[1]).toContain('250 kB allowed');
  });

  it('lets a known overrun through up to its own limit, and no further', () => {
    expect(overruns('Landing', { requests: 4, bytes: 300_000, elements: 1 }, budget)).toEqual([]);
    expect(overruns('Landing', { requests: 4, bytes: 300_001, elements: 1 }, budget)).toHaveLength(1);
  });

  it('refuses a known overrun the page no longer needs', () => {
    expect(overruns('Landing', { requests: 4, bytes: 120_000, elements: 1 }, budget)).toEqual([expect.stringContaining('remove its known overrun')]);
  });
});

describe('the summary of several passes', () => {
  const pass = (bytes: number) => ({ requests: 4, bytes, elements: 47, loadMilliseconds: 10 });

  it('keeps the median and the extremes, whatever the order', () => {
    expect(summarise([pass(90), pass(1000), pass(10)]).bytes).toEqual({ median: 90, lowest: 10, highest: 1000 });
  });

  it('takes the middle of an even number of passes', () => {
    expect(summarise([pass(10), pass(20)]).bytes.median).toBe(15);
  });

  it('refuses to summarise nothing', () => {
    expect(() => summarise([])).toThrow('one pass at least');
  });
});
