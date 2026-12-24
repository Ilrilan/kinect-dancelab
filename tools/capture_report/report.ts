// Сводка по записи замеров слоя захвата (skeleton.jsonl).
// Запуск: node tools/capture_report/report.ts <skeleton.jsonl> [--json]
// Считает: частоту кадров, долю кадров с человеком, шум суставов, стабильность длин костей,
// доли состояний и уверенности, плоскость пола, смены левого и правого плеча (переворот), повторяемость движения рук.
// Разбор записи и типы: ./parse.ts; метрики: ./metrics.ts; анатомические блоки: ./anatomy.ts; оформление: ./format.ts.
import { readFileSync } from 'node:fs';
import { mean, std } from './metrics.ts';
import { armRepeatability, boneLengths, isMissing, shoulderSignChanges } from './anatomy.ts';
import { format } from './format.ts';
import { parse, type Frame, type Header, type Joint } from './parse.ts';

export { parse } from './parse.ts';
export type { Frame, Header, Joint } from './parse.ts';
export { isMissing } from './anatomy.ts';
export { format };

export interface Report {
  tracker: string;
  version: string;
  engine: string | null;
  scenario: string;
  frames: number;
  durationS: number;
  fpsDevice: number;
  dtDeviceMs: { mean: number; std: number; max: number };
  fpsHost: number;
  framesWithUser: number;
  jointNoiseCm: Record<string, { x: number; y: number; z: number }>;
  boneLengthCm: Record<string, { mean: number; std: number }>;
  states: Record<string, number>;
  confMean: number | null;
  floorPlane: { mean: number[]; std: number[] } | null;
  shoulderSignChanges: number;
  repeatability: { peaks: number; periodS: { mean: number; std: number }; peakHeightCm: { mean: number; std: number } } | null;
}

export function analyze(header: Header, frames: Frame[]): Report {
  const tracker = header.tracker.id;
  const dt: number[] = [];
  for (let i = 1; i < frames.length; i++) dt.push((frames[i].deviceTimeUs - frames[i - 1].deviceTimeUs) / 1000);
  const durationS = frames.length > 1 ? (frames[frames.length - 1].deviceTimeUs - frames[0].deviceTimeUs) / 1e6 : 0;
  const hostS = frames.length > 1 ? (frames[frames.length - 1].hostTimeUtcTicks - frames[0].hostTimeUtcTicks) / 1e7 : 0;

  // первый человек в кадре
  const people = frames.map((f) => f.users[0]).filter((u) => u !== undefined);
  const byJoint = new Map<string, Joint[]>();
  for (const u of people)
    for (const j of u.joints) {
      if (isMissing(j)) continue;
      const arr = byJoint.get(j.name) ?? [];
      arr.push(j);
      byJoint.set(j.name, arr);
    }
  const jointNoiseCm: Report['jointNoiseCm'] = {};
  for (const [name, arr] of byJoint) {
    jointNoiseCm[name] = { x: std(arr.map((j) => j.x)) * 100, y: std(arr.map((j) => j.y)) * 100, z: std(arr.map((j) => j.z)) * 100 };
  }
  const boneLengthCm = boneLengths(tracker, people);

  const states: Record<string, number> = {};
  const confs: number[] = [];
  let total = 0;
  for (const u of people)
    for (const j of u.joints) {
      total++;
      const s = j.state ?? 'none';
      states[s] = (states[s] ?? 0) + 1;
      if (typeof j.conf === 'number') confs.push(j.conf);
    }
  for (const k of Object.keys(states)) states[k] = states[k] / total;

  const planes = frames.map((f) => f.scene?.floorPlane).filter((p): p is number[] => Array.isArray(p) && p.length === 4);
  const floorPlane = planes.length
    ? { mean: [0, 1, 2, 3].map((i) => mean(planes.map((p) => p[i]))), std: [0, 1, 2, 3].map((i) => std(planes.map((p) => p[i]))) }
    : null;

  const signChanges = shoulderSignChanges(tracker, people);
  const repeatability = armRepeatability(tracker, frames);

  return {
    tracker,
    version: header.tracker.version,
    engine: header.tracker.engine ?? null,
    scenario: header.scenario,
    frames: frames.length,
    durationS,
    fpsDevice: durationS > 0 ? (frames.length - 1) / durationS : NaN,
    dtDeviceMs: { mean: mean(dt), std: std(dt), max: dt.length ? Math.max(...dt) : NaN },
    fpsHost: hostS > 0 ? (frames.length - 1) / hostS : NaN,
    framesWithUser: frames.filter((f) => f.users.length > 0).length,
    jointNoiseCm,
    boneLengthCm,
    states,
    confMean: confs.length ? mean(confs) : null,
    floorPlane,
    shoulderSignChanges: signChanges,
    repeatability,
  };
}

if (process.argv[1] && process.argv[1].endsWith('report.ts')) {
  const path = process.argv[2];
  if (!path) {
    console.error('Использование: node tools/capture_report/report.ts <skeleton.jsonl> [--json]');
    process.exit(1);
  }
  const { header, frames } = parse(readFileSync(path, 'utf8'));
  const r = analyze(header, frames);
  console.log(process.argv.includes('--json') ? JSON.stringify(r, null, 2) : format(r));
}
