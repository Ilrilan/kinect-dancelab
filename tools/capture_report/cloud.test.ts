import assert from 'node:assert/strict';
import { test } from 'node:test';
import { meanCloud, planeExtent } from './cloud.ts';
import { backproject } from './geometry.ts';
import { pixelStats } from './noise.ts';
import type { FoundPlane } from './planes.ts';
import type { DepthCube } from './run_io.ts';
import type { Plane } from './geometry.ts';

const K = { fx: 10, fy: 10, cx: 1.5, cy: 0.5 };

function found(plane: Plane, inlierIdx: number[]): FoundPlane {
  return { plane, inlierIdx, inliers: inlierIdx.length, share: 1, rmsMm: 0 };
}

test('meanCloud пропускает пустые и близкие пиксели, индексы сохраняются', () => {
  const c: DepthCube = {
    width: 4,
    height: 4,
    count: 1,
    data: new Uint16Array([1000, 500, 0, 2000, 3000, 0, 1200, 900, 800, 1000, 0, 1500, 0, 1100, 1300, 0]),
  };
  const { pts, px } = meanCloud(c, pixelStats(c), K, 1, 0.5, 800);
  assert.deepEqual(px, [0, 3, 4, 6, 7, 8, 9, 11, 13, 14]);
  assert.equal(pts.length, 30);
  const p = backproject(0, 0, 1000, K);
  assert.ok(Math.abs(pts[0] - p[0]) < 1e-6 && Math.abs(pts[1] - p[1]) < 1e-6 && Math.abs(pts[2] - p[2]) < 1e-6);
});

test('meanCloud с шагом 2 прореживает сетку', () => {
  const c: DepthCube = {
    width: 4,
    height: 4,
    count: 1,
    data: new Uint16Array([1000, 500, 0, 2000, 3000, 0, 1200, 900, 800, 1000, 0, 1500, 0, 1100, 1300, 0]),
  };
  const { px } = meanCloud(c, pixelStats(c), K, 2, 0.5, 800);
  assert.deepEqual(px, [0, 8]);
});

test('planeExtent: квадрат 2 на 2 м в горизонтальной плоскости', () => {
  const pts = new Float32Array([-1, 0, -1, 1, 0, -1, -1, 0, 1, 1, 0, 1, 0, 0, 0]);
  const ext = planeExtent(pts, found({ n: [0, 1, 0], d: 0 }, [0, 1, 2, 3, 4]), [0, 1, 0]);
  assert.ok(Math.abs(ext[0] - 2) < 1e-6);
  assert.ok(Math.abs(ext[1] - 2) < 1e-6);
});

test('planeExtent: у вертикальной стены оси это высота и глубина вдоль стены', () => {
  const pts = new Float32Array([2, 0, 0, 2, 2, 0, 2, 0, 3, 2, 2, 3]);
  const ext = planeExtent(pts, found({ n: [-1, 0, 0], d: -2 }, [0, 1, 2, 3]), [0, 1, 0]);
  assert.ok(Math.abs(ext[0] - 3) < 1e-6);
  assert.ok(Math.abs(ext[1] - 2) < 1e-6);
});
