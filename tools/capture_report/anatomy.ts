// Анатомические блоки анализа отчёта: пропущенные суставы, длины костей, смены плеч (переворот), повторы движения рук.
import { dist, mean, std } from './metrics.ts';
import type { Frame, Joint, Report } from './report.ts';

/** Трекер не нашёл сустав: Nuitrack отдаёт нули с уверенностью 0, такие точки в статистику не входят. */
export const isMissing = (j: Joint): boolean => j.conf === 0 || (Math.abs(j.x) < 0.01 && Math.abs(j.y) < 0.01 && Math.abs(j.z) < 0.01);

// Кости для проверки стабильности длины: пары имён суставов у каждого трекера.
export const BONES: Record<string, [string, string, string][]> = {
  'kinect-sdk-2': [
    ['upper-arm-L', 'ShoulderLeft', 'ElbowLeft'],
    ['forearm-L', 'ElbowLeft', 'WristLeft'],
    ['upper-arm-R', 'ShoulderRight', 'ElbowRight'],
    ['forearm-R', 'ElbowRight', 'WristRight'],
    ['thigh-L', 'HipLeft', 'KneeLeft'],
    ['shin-L', 'KneeLeft', 'AnkleLeft'],
    ['thigh-R', 'HipRight', 'KneeRight'],
    ['shin-R', 'KneeRight', 'AnkleRight'],
  ],
  nuitrack: [
    ['upper-arm-L', 'LeftShoulder', 'LeftElbow'],
    ['forearm-L', 'LeftElbow', 'LeftWrist'],
    ['upper-arm-R', 'RightShoulder', 'RightElbow'],
    ['forearm-R', 'RightElbow', 'RightWrist'],
    ['thigh-L', 'LeftHip', 'LeftKnee'],
    ['shin-L', 'LeftKnee', 'LeftAnkle'],
    ['thigh-R', 'RightHip', 'RightKnee'],
    ['shin-R', 'RightKnee', 'RightAnkle'],
  ],
};
export const SHOULDERS: Record<string, [string, string]> = {
  'kinect-sdk-2': ['ShoulderLeft', 'ShoulderRight'],
  nuitrack: ['LeftShoulder', 'RightShoulder'],
};
export const WRISTS: Record<string, [string, string]> = {
  'kinect-sdk-2': ['WristLeft', 'WristRight'],
  nuitrack: ['LeftWrist', 'RightWrist'],
};

export function boneLengths(tracker: string, people: Frame['users']): Report['boneLengthCm'] {
  const boneLengthCm: Report['boneLengthCm'] = {};
  for (const [label, a, b] of BONES[tracker] ?? []) {
    const lens: number[] = [];
    for (const u of people) {
      const ja = u.joints.find((j) => j.name === a);
      const jb = u.joints.find((j) => j.name === b);
      if (ja && jb && !isMissing(ja) && !isMissing(jb)) lens.push(dist(ja, jb) * 100);
    }
    if (lens.length) boneLengthCm[label] = { mean: mean(lens), std: std(lens) };
  }
  return boneLengthCm;
}

export function shoulderSignChanges(tracker: string, people: Frame['users']): number {
  // смена знака разности x плеч: признак переворота левой и правой сторон
  let signChanges = 0;
  const sh = SHOULDERS[tracker];
  if (sh) {
    let prev = 0;
    for (const u of people) {
      const l = u.joints.find((j) => j.name === sh[0]);
      const r = u.joints.find((j) => j.name === sh[1]);
      if (!l || !r) continue;
      const s = Math.sign(l.x - r.x);
      if (s !== 0 && prev !== 0 && s !== prev) signChanges++;
      if (s !== 0) prev = s;
    }
  }
  return signChanges;
}

export function armRepeatability(tracker: string, frames: Frame[]): Report['repeatability'] {
  // повторяемость движения рук: пики средней высоты запястий
  let repeatability: Report['repeatability'] = null;
  const wr = WRISTS[tracker];
  if (wr) {
    const series: { t: number; y: number }[] = [];
    for (let i = 0; i < frames.length; i++) {
      const u = frames[i].users[0];
      if (!u) continue;
      const l = u.joints.find((j) => j.name === wr[0]);
      const r = u.joints.find((j) => j.name === wr[1]);
      if (l && r) series.push({ t: frames[i].deviceTimeUs / 1e6, y: (l.y + r.y) / 2 });
    }
    if (series.length > 10) {
      const ys = series.map((s) => s.y);
      const lo = Math.min(...ys);
      const hi = Math.max(...ys);
      if (hi - lo > 0.15) {
        const mid = (lo + hi) / 2;
        const peaks: { t: number; y: number }[] = [];
        let above = false;
        let best: { t: number; y: number } | null = null;
        for (const s of series) {
          if (s.y > mid) {
            above = true;
            if (!best || s.y > best.y) best = s;
          } else if (above) {
            if (best) peaks.push(best);
            best = null;
            above = false;
          }
        }
        if (peaks.length >= 2) {
          const periods = peaks.slice(1).map((p, i) => p.t - peaks[i].t);
          repeatability = {
            peaks: peaks.length,
            periodS: { mean: mean(periods), std: std(periods) },
            peakHeightCm: { mean: mean(peaks.map((p) => p.y * 100)), std: std(peaks.map((p) => p.y * 100)) },
          };
        }
      }
    }
  }
  return repeatability;
}
