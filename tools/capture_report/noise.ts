// Шум глубины по времени: среднее, стандартное отклонение и доля валидных кадров у пикселя; разбивка шума по дальности.
import type { DepthCube } from './run_io.ts';

export interface PixelStats {
  mean: Float32Array;
  std: Float32Array;
  validFrac: Float32Array;
}

export function pixelStats(c: DepthCube): PixelStats {
  const n = c.width * c.height;
  const mean = new Float32Array(n);
  const m2 = new Float64Array(n);
  const cnt = new Uint32Array(n);
  const mu = new Float64Array(n);
  for (let f = 0; f < c.count; f++) {
    const base = f * n;
    for (let i = 0; i < n; i++) {
      const v = c.data[base + i];
      if (v === 0) continue;
      cnt[i]++;
      const delta = v - mu[i];
      mu[i] += delta / cnt[i];
      m2[i] += delta * (v - mu[i]);
    }
  }
  const std = new Float32Array(n);
  const validFrac = new Float32Array(n);
  for (let i = 0; i < n; i++) {
    mean[i] = mu[i];
    std[i] = cnt[i] > 1 ? Math.sqrt(m2[i] / (cnt[i] - 1)) : 0;
    validFrac[i] = cnt[i] / c.count;
  }
  return { mean, std, validFrac };
}

export interface NoiseBin {
  fromM: number;
  toM: number;
  pixels: number;
  stdMmMedian: number;
  stdMmP90: number;
}

export function noiseByDistance(c: DepthCube, s: PixelStats, binM = 0.5, minValid = 0.9): NoiseBin[] {
  const bins = new Map<number, number[]>();
  for (let i = 0; i < s.mean.length; i++) {
    if (s.validFrac[i] < minValid) continue;
    const b = Math.floor(s.mean[i] / 1000 / binM);
    const arr = bins.get(b) ?? [];
    arr.push(s.std[i]);
    bins.set(b, arr);
  }
  const q = (a: number[], p: number): number => a.sort((x, y) => x - y)[Math.min(a.length - 1, Math.floor(p * a.length))];
  return [...bins.entries()]
    .sort((a, b) => a[0] - b[0])
    .map(([b, arr]) => ({
      fromM: b * binM,
      toM: (b + 1) * binM,
      pixels: arr.length,
      stdMmMedian: q(arr, 0.5),
      stdMmP90: q(arr, 0.9),
    }));
}
