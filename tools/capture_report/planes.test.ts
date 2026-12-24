import assert from 'node:assert/strict';
import { test } from 'node:test';
import { distanceTolerance, findPlanes, rng } from './planes.ts';

test('rng с одним зерном воспроизводит последовательность', () => {
  const a = rng(42);
  const b = rng(42);
  for (let i = 0; i < 5; i++) assert.equal(a(), b());
});

test('rng выдаёт значения в [0, 1), разные зерна дают разные последовательности', () => {
  const a = rng(1);
  const b = rng(2);
  let same = true;
  for (let i = 0; i < 10; i++) {
    const x = a();
    assert.ok(x >= 0 && x < 1);
    if (x !== b()) same = false;
  }
  assert.ok(!same);
});

test('distanceTolerance растёт с дальностью и настраивается на метр глубины', () => {
  assert.equal(distanceTolerance(0.02, 0), 0.02);
  assert.ok(Math.abs(distanceTolerance(0.02, 2) - 0.028) < 1e-12);
  assert.ok(Math.abs(distanceTolerance(0.02, 2, 0.01) - 0.04) < 1e-12);
});

test('findPlanes находит пол из 2000 точек, невязка мала', () => {
  const r = rng(5);
  const pts: number[] = [];
  for (let i = 0; i < 2000; i++) pts.push(r() * 3 - 1.5, -0.6 + (r() - 0.5) * 0.004, 1 + r() * 3);
  const found = findPlanes(Float32Array.from(pts), 0.02, 5, 0.1);
  assert.equal(found.length, 1);
  assert.ok(Math.abs(Math.abs(found[0].plane.d) - 0.6) < 0.02);
  assert.ok(found[0].share > 0.9);
  assert.ok(found[0].rmsMm < 3);
  assert.equal(found[0].inlierIdx.length, found[0].inliers);
});
