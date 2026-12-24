// Геометрия: обратная проекция пикселя в метры, векторные операции, подгонка плоскости по точкам (МНК через метод Якоби).
import type { Intrinsics } from './run_io.ts';

export interface Plane {
  n: [number, number, number]; // единичная нормаль
  d: number; // n·p + d = 0, метры
}

export function backproject(u: number, v: number, zMm: number, k: Intrinsics): [number, number, number] {
  const z = zMm / 1000;
  return [((u - k.cx) / k.fx) * z, (-(v - k.cy) / k.fy) * z, z];
}

export function cross(a: number[], b: number[]): [number, number, number] {
  return [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
}

// Собственный вектор наименьшего собственного значения симметричной матрицы 3x3 (метод Якоби).
function smallestEigenvector(m: number[][]): [number, number, number] {
  const a = m.map((r) => r.slice());
  const v = [
    [1, 0, 0],
    [0, 1, 0],
    [0, 0, 1],
  ];
  for (let sweep = 0; sweep < 30; sweep++) {
    let off = 0;
    for (let i = 0; i < 3; i++) for (let j = i + 1; j < 3; j++) off += a[i][j] ** 2;
    if (off < 1e-24) break;
    for (let p = 0; p < 2; p++)
      for (let q = p + 1; q < 3; q++) {
        if (Math.abs(a[p][q]) < 1e-30) continue;
        const theta = (a[q][q] - a[p][p]) / (2 * a[p][q]);
        const t = Math.sign(theta || 1) / (Math.abs(theta) + Math.sqrt(theta * theta + 1));
        const c = 1 / Math.sqrt(t * t + 1);
        const s = t * c;
        for (let k = 0; k < 3; k++) {
          const akp = a[k][p];
          const akq = a[k][q];
          a[k][p] = c * akp - s * akq;
          a[k][q] = s * akp + c * akq;
        }
        for (let k = 0; k < 3; k++) {
          const apk = a[p][k];
          const aqk = a[q][k];
          a[p][k] = c * apk - s * aqk;
          a[q][k] = s * apk + c * aqk;
        }
        for (let k = 0; k < 3; k++) {
          const vkp = v[k][p];
          const vkq = v[k][q];
          v[k][p] = c * vkp - s * vkq;
          v[k][q] = s * vkp + c * vkq;
        }
      }
  }
  let best = 0;
  for (let i = 1; i < 3; i++) if (a[i][i] < a[best][best]) best = i;
  return [v[0][best], v[1][best], v[2][best]];
}

export function fitPlane(pts: Float32Array, idx: number[]): Plane {
  let cx = 0;
  let cy = 0;
  let cz = 0;
  for (const i of idx) {
    cx += pts[3 * i];
    cy += pts[3 * i + 1];
    cz += pts[3 * i + 2];
  }
  cx /= idx.length;
  cy /= idx.length;
  cz /= idx.length;
  const m = [
    [0, 0, 0],
    [0, 0, 0],
    [0, 0, 0],
  ];
  for (const i of idx) {
    const d = [pts[3 * i] - cx, pts[3 * i + 1] - cy, pts[3 * i + 2] - cz];
    for (let r = 0; r < 3; r++) for (let q = 0; q < 3; q++) m[r][q] += d[r] * d[q];
  }
  const n = smallestEigenvector(m);
  return { n, d: -(n[0] * cx + n[1] * cy + n[2] * cz) };
}
