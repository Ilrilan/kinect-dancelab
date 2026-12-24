// Сводный анализ сцены: классификация плоскостей (пол, потолок, стены), сравнение с полом трекера, стабильность неподвижных поверхностей.
import { backproject } from './geometry.ts';
import { noiseByDistance, pixelStats, type NoiseBin } from './noise.ts';
import { findPlanes } from './planes.ts';
import { meanCloud, planeExtent } from './cloud.ts';
import { DEFAULT_INTRINSICS, type DepthCube, type Intrinsics } from './run_io.ts';

const MIN_EXTENT_M = 0.8;
const dot = (a: number[], b: number[]): number => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const angleDeg = (a: number[], b: number[]): number => (Math.acos(Math.min(1, Math.abs(dot(a, b)))) * 180) / Math.PI;

export interface SceneReport {
  frames: number;
  size: [number, number];
  intrinsics: Intrinsics;
  intrinsicsFromTracker: boolean;
  invalidPixelShare: number;
  noise: NoiseBin[];
  floorFromTracker: { normal: number[]; heightM: number } | null;
  planes: {
    kind: 'floor' | 'ceiling' | 'wall' | 'surface';
    extentM: [number, number];
    normal: number[];
    distanceM: number;
    share: number;
    rmsMm: number;
    angleToTrackerFloorDeg: number | null;
    driftMmPerS: number | null;
    perFrameOffsetStdMm: number | null;
  }[];
  floorVsTracker: { normalAngleDeg: number; heightDiffMm: number } | null;
  roomHeightM: number | null;
  wallAnglesDeg: { a: number; b: number; deg: number }[];
}

export function analyzeScene(c: DepthCube, hints: { intrinsics: Intrinsics | null; floor: number[] | null }, fps = 30, minRangeM = 1.0): SceneReport {
  const k = hints.intrinsics ?? DEFAULT_INTRINSICS;
  const s = pixelStats(c);
  const n = c.width * c.height;
  let invalid = 0;
  for (let i = 0; i < n; i++) if (s.validFrac[i] < 0.5) invalid++;
  const { pts } = meanCloud(c, s, k, 3, 0.9, minRangeM * 1000);
  const found = findPlanes(pts);

  let floorN: number[] | null = null;
  let floorH: number | null = null;
  if (hints.floor) {
    const l = Math.hypot(hints.floor[0], hints.floor[1], hints.floor[2]);
    floorN = [hints.floor[0] / l, hints.floor[1] / l, hints.floor[2] / l];
    floorH = Math.abs(hints.floor[3]) / l;
  }

  const classified = found.map((f) => {
    // нормаль направляем от плоскости к сенсору (d > 0), чтобы сравнивать направления одинаково
    const flip = f.plane.d < 0 ? -1 : 1;
    const normal = f.plane.n.map((x) => x * flip);
    const dist = Math.abs(f.plane.d);
    let kind: 'floor' | 'ceiling' | 'wall' | 'surface' = 'surface';
    const ref = floorN ?? [0, 1, 0];
    const cosToUp = dot(normal, ref);
    const extent = planeExtent(pts, f, ref);
    const big = extent[0] >= MIN_EXTENT_M && extent[1] >= MIN_EXTENT_M;
    if (big && cosToUp > 0.94) kind = 'floor';
    else if (big && cosToUp < -0.94) kind = 'ceiling';
    else if (big && Math.abs(cosToUp) < 0.26) kind = 'wall';
    return { f, normal, dist, kind, extent, angleToTrackerFloor: floorN ? angleDeg(normal, floorN) : null };
  });

  // стабильность неподвижных поверхностей: смещение плоскости по каждому кадру относительно среднего положения
  const planes = classified.map((cl) => {
    const idx: number[] = [];
    const g = meanCloud(c, s, k, 3, 0.9, minRangeM * 1000);
    for (let i = 0; i < g.px.length; i++) {
      const x = g.pts[3 * i];
      const y = g.pts[3 * i + 1];
      const z = g.pts[3 * i + 2];
      if (Math.abs(cl.f.plane.n[0] * x + cl.f.plane.n[1] * y + cl.f.plane.n[2] * z + cl.f.plane.d) < 0.02) idx.push(i);
    }
    const offsets: number[] = [];
    const times: number[] = [];
    for (let f = 0; f < c.count; f += Math.max(1, Math.floor(c.count / 60))) {
      let sum = 0;
      let cnt = 0;
      for (const i of idx) {
        const v = c.data[f * n + g.px[i]];
        if (v === 0) continue;
        const p = backproject(g.px[i] % c.width, Math.floor(g.px[i] / c.width), v, k);
        sum += cl.f.plane.n[0] * p[0] + cl.f.plane.n[1] * p[1] + cl.f.plane.n[2] * p[2] + cl.f.plane.d;
        cnt++;
      }
      if (cnt > 20) {
        offsets.push((sum / cnt) * 1000);
        times.push(f / fps);
      }
    }
    let drift: number | null = null;
    let offStd: number | null = null;
    if (offsets.length > 3) {
      const mt = times.reduce((a, b) => a + b, 0) / times.length;
      const mo = offsets.reduce((a, b) => a + b, 0) / offsets.length;
      let num = 0;
      let den = 0;
      for (let i = 0; i < times.length; i++) {
        num += (times[i] - mt) * (offsets[i] - mo);
        den += (times[i] - mt) ** 2;
      }
      drift = den > 0 ? num / den : 0;
      offStd = Math.sqrt(offsets.reduce((a, b) => a + (b - mo) ** 2, 0) / (offsets.length - 1));
    }
    return {
      kind: cl.kind,
      extentM: [Number(cl.extent[0].toFixed(2)), Number(cl.extent[1].toFixed(2))] as [number, number],
      normal: cl.normal.map((x) => Number(x.toFixed(4))),
      distanceM: Number(cl.dist.toFixed(3)),
      share: Number(cl.f.share.toFixed(3)),
      rmsMm: Number(cl.f.rmsMm.toFixed(1)),
      angleToTrackerFloorDeg: cl.angleToTrackerFloor === null ? null : Number(cl.angleToTrackerFloor.toFixed(2)),
      driftMmPerS: drift === null ? null : Number(drift.toFixed(3)),
      perFrameOffsetStdMm: offStd === null ? null : Number(offStd.toFixed(3)),
    };
  });

  const floorPlane = classified.find((cl) => cl.kind === 'floor');
  const ceilingPlane = classified.find((cl) => cl.kind === 'ceiling');
  const walls = classified.filter((cl) => cl.kind === 'wall');
  const wallAngles: SceneReport['wallAnglesDeg'] = [];
  for (let i = 0; i < walls.length; i++)
    for (let j = i + 1; j < walls.length; j++) wallAngles.push({ a: i, b: j, deg: Number(angleDeg(walls[i].normal, walls[j].normal).toFixed(2)) });

  return {
    frames: c.count,
    size: [c.width, c.height],
    intrinsics: k,
    intrinsicsFromTracker: hints.intrinsics !== null,
    invalidPixelShare: Number((invalid / n).toFixed(3)),
    noise: noiseByDistance(c, s),
    floorFromTracker: floorN && floorH !== null ? { normal: floorN.map((x) => Number(x.toFixed(4))), heightM: Number(floorH.toFixed(3)) } : null,
    planes,
    roomHeightM: floorPlane && ceilingPlane ? Number((floorPlane.dist + ceilingPlane.dist).toFixed(3)) : null,
    floorVsTracker:
      floorPlane && floorN && floorH !== null
        ? { normalAngleDeg: Number(angleDeg(floorPlane.normal, floorN).toFixed(2)), heightDiffMm: Number(((floorPlane.dist - floorH) * 1000).toFixed(1)) }
        : null,
    wallAnglesDeg: wallAngles,
  };
}
