export interface Weight {
  readonly requests: number;
  readonly bytes: number;
  readonly elements: number;
}

export interface Pass extends Weight {
  readonly loadMilliseconds: number;
}

export interface Spread {
  readonly median: number;
  readonly lowest: number;
  readonly highest: number;
}

export type Summary = Readonly<Record<keyof Pass, Spread>>;

export interface KnownOverrun {
  readonly app: string;
  readonly kilobytes: number;
  readonly reason: string;
}

export interface PageBudget {
  readonly firstLoad: { readonly requests: number; readonly kilobytes: number };
  readonly knownOverruns: readonly KnownOverrun[];
}

const bytesPerKilobyte = 1000;

function spread(values: readonly number[]): Spread {
  const sorted = values.toSorted((left, right) => left - right);
  const lowest = sorted[0];
  const highest = sorted.at(-1);
  const upper = sorted[Math.floor(sorted.length / 2)];
  const lower = sorted[Math.floor((sorted.length - 1) / 2)];
  if (lowest === undefined || highest === undefined || upper === undefined || lower === undefined) {
    throw new Error('A summary needs one pass at least.');
  }
  return { median: (lower + upper) / 2, lowest, highest };
}

export function summarise(passes: readonly Pass[]): Summary {
  return {
    requests: spread(passes.map((pass) => pass.requests)),
    bytes: spread(passes.map((pass) => pass.bytes)),
    elements: spread(passes.map((pass) => pass.elements)),
    loadMilliseconds: spread(passes.map((pass) => pass.loadMilliseconds)),
  };
}

export function kilobytes(bytes: number): string {
  return (bytes / bytesPerKilobyte).toFixed(1);
}

export function overruns(app: string, weight: Weight, { firstLoad, knownOverruns }: PageBudget): string[] {
  const problems: string[] = [];
  const known = knownOverruns.find((overrun) => overrun.app === app);
  const allowed = known?.kilobytes ?? firstLoad.kilobytes;
  if (weight.requests > firstLoad.requests) {
    problems.push(`${app} sends ${String(weight.requests)} requests on a first load, over the ${String(firstLoad.requests)} allowed.`);
  }
  if (weight.bytes > allowed * bytesPerKilobyte) {
    problems.push(`${app} transfers ${kilobytes(weight.bytes)} kB on a first load, over the ${String(allowed)} kB allowed.`);
  }
  if (known !== undefined && weight.bytes <= firstLoad.kilobytes * bytesPerKilobyte) {
    problems.push(`${app} is back within the ${String(firstLoad.kilobytes)} kB of every app: remove its known overrun from page-budget.json.`);
  }
  return problems;
}
