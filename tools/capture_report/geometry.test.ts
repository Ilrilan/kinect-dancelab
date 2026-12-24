import assert from 'node:assert/strict';
import { test } from 'node:test';
import { backproject, cross, fitPlane } from './geometry.ts';

const K = { fx: 100, fy: 50, cx: 8, cy: 4 };

test('backproject переводит пиксели и миллиметры в метры', () => {
  const c = backproject(K.cx, K.cy, 1500, K);
  assert.ok(Math.abs(c[0]) < 1e-12 && Math.abs(c[1]) < 1e-12);
  assert.equal(c[2], 1.5);
  const p = backproject(0, 0, 1000, K);
  assert.ok(Math.abs(p[0] + 0.08) < 1e-12);
  assert.ok(Math.abs(p[1] - 0.08) < 1e-12);
});

test('cross считает векторное произведение по правилу правой руки', () => {
  assert.deepEqual(cross([1, 0, 0], [0, 1, 0]), [0, 0, 1]);
  assert.deepEqual(cross([0, 1, 0], [0, 0, 1]), [1, 0, 0]);
});

test('fitPlane восстанавливает вертикальную стену x = 0.5', () => {
  const pts = new Float32Array([0.5, 0, 1, 0.5, 0, 2, 0.5, 1, 1, 0.5, 1, 2, 0.5, 0.5, 1.5]);
  const pl = fitPlane(pts, [0, 1, 2, 3, 4]);
  assert.ok(Math.abs(Math.abs(pl.n[0]) - 1) < 1e-6);
  assert.ok(Math.abs(Math.abs(pl.d) - 0.5) < 1e-6);
});
