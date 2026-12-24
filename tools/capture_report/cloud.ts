// Облако точек из куба глубины (прореженная обратная проекция средних) и протяжённость плоскости по её точкам.
import { backproject, cross } from './geometry.ts';
import type { PixelStats } from './noise.ts';
import type { FoundPlane } from './planes.ts';
import type { DepthCube, Intrinsics } from './run_io.ts';

export function meanCloud(c: DepthCube, s: PixelStats, k: Intrinsics, step = 3, minValid = 0.9, minRangeMm = 400): { pts: Float32Array; px: number[] } {
  const pts: number[] = [];
  const px: number[] = [];
  for (let v = 0; v < c.height; v += step) {
    for (let u = 0; u < c.width; u += step) {
      const i = v * c.width + u;
      if (s.validFrac[i] < minValid || s.mean[i] < minRangeMm) continue;
      const p = backproject(u, v, s.mean[i], k);
      pts.push(p[0], p[1], p[2]);
      px.push(i);
    }
  }
  return { pts: Float32Array.from(pts), px };
}

/** Протяжённость плоскости (5-95 процентиль по двум осям в плоскости): вертикаль относительно up и горизонталь. */
export function planeExtent(pts: Float32Array, f: FoundPlane, up: number[]): [number, number] {
  const n = f.plane.n;
  const upn = Math.abs(up[0] * n[0] + up[1] * n[1] + up[2] * n[2]);
  const ref = upn > 0.95 ? [0, 0, 1] : up;
  const k = ref[0] * n[0] + ref[1] * n[1] + ref[2] * n[2];
  let u = [ref[0] - k * n[0], ref[1] - k * n[1], ref[2] - k * n[2]];
  const ul = Math.hypot(u[0], u[1], u[2]);
  u = u.map((x) => x / ul);
  const h = cross(n, u);
  const us: number[] = [];
  const hs: number[] = [];
  for (const i of f.inlierIdx) {
    us.push(pts[3 * i] * u[0] + pts[3 * i + 1] * u[1] + pts[3 * i + 2] * u[2]);
    hs.push(pts[3 * i] * h[0] + pts[3 * i + 1] * h[1] + pts[3 * i + 2] * h[2]);
  }
  const span = (a: number[]): number => {
    a.sort((x, y) => x - y);
    return a[Math.floor(a.length * 0.95)] - a[Math.floor(a.length * 0.05)];
  };
  return [span(hs), span(us)];
}
