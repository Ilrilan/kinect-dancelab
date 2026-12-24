// Поиск плоскостей RANSAC: воспроизводимый ГПСЧ с зерном, допуск до плоскости растёт с расстоянием, уточнение МНК.
import { cross, fitPlane, type Plane } from './geometry.ts';

// Генератор псевдослучайных чисел с зерном: результат воспроизводим.
export function rng(seed: number): () => number {
  let s = seed >>> 0;
  return () => {
    s = (s + 0x6d2b79f5) >>> 0;
    let t = s;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

export interface FoundPlane {
  plane: Plane;
  inlierIdx: number[];
  inliers: number;
  share: number; // доля от всех точек
  rmsMm: number;
}

/** Допуск до плоскости растёт с расстоянием: ошибка глубины Kinect растёт примерно квадратично, берём линейный запас. */
export const distanceTolerance = (baseM: number, zM: number, perMeter = 0.004): number => baseM + perMeter * zM;

export function findPlanes(pts: Float32Array, thresholdM = 0.02, maxPlanes = 10, minShare = 0.02, seed = 7, perMeter = 0.004): FoundPlane[] {
  const total = pts.length / 3;
  const rand = rng(seed);
  let alive: number[] = Array.from({ length: total }, (_, i) => i);
  const out: FoundPlane[] = [];
  for (let k = 0; k < maxPlanes && alive.length > total * minShare; k++) {
    let best: Plane | null = null;
    let bestCount = 0;
    for (let it = 0; it < 1500; it++) {
      const a = alive[Math.floor(rand() * alive.length)];
      const b = alive[Math.floor(rand() * alive.length)];
      const c = alive[Math.floor(rand() * alive.length)];
      if (a === b || b === c || a === c) continue;
      const ab = [pts[3 * b] - pts[3 * a], pts[3 * b + 1] - pts[3 * a + 1], pts[3 * b + 2] - pts[3 * a + 2]];
      const ac = [pts[3 * c] - pts[3 * a], pts[3 * c + 1] - pts[3 * a + 1], pts[3 * c + 2] - pts[3 * a + 2]];
      const nn = cross(ab, ac);
      const len = Math.hypot(nn[0], nn[1], nn[2]);
      if (len < 1e-9) continue;
      const n: [number, number, number] = [nn[0] / len, nn[1] / len, nn[2] / len];
      const d = -(n[0] * pts[3 * a] + n[1] * pts[3 * a + 1] + n[2] * pts[3 * a + 2]);
      let count = 0;
      for (const i of alive)
        if (Math.abs(n[0] * pts[3 * i] + n[1] * pts[3 * i + 1] + n[2] * pts[3 * i + 2] + d) < distanceTolerance(thresholdM, pts[3 * i + 2], perMeter)) count++;
      if (count > bestCount) {
        bestCount = count;
        best = { n, d };
      }
    }
    if (!best || bestCount < total * minShare) break;
    // уточнение по найденным точкам, затем пересчёт точек плоскости
    let inl = alive.filter(
      (i) =>
        Math.abs(best!.n[0] * pts[3 * i] + best!.n[1] * pts[3 * i + 1] + best!.n[2] * pts[3 * i + 2] + best!.d) <
        distanceTolerance(thresholdM, pts[3 * i + 2], perMeter),
    );
    const refined = fitPlane(pts, inl);
    inl = alive.filter(
      (i) =>
        Math.abs(refined.n[0] * pts[3 * i] + refined.n[1] * pts[3 * i + 1] + refined.n[2] * pts[3 * i + 2] + refined.d) <
        distanceTolerance(thresholdM, pts[3 * i + 2], perMeter),
    );
    const fin = fitPlane(pts, inl);
    let ss = 0;
    for (const i of inl) ss += (fin.n[0] * pts[3 * i] + fin.n[1] * pts[3 * i + 1] + fin.n[2] * pts[3 * i + 2] + fin.d) ** 2;
    out.push({ plane: fin, inlierIdx: inl, inliers: inl.length, share: inl.length / total, rmsMm: Math.sqrt(ss / inl.length) * 1000 });
    const dead = new Set(inl);
    alive = alive.filter((i) => !dead.has(i));
  }
  return out;
}
