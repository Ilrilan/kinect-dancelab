import assert from 'node:assert/strict';
import { test } from 'node:test';
import { noiseByDistance, pixelStats } from './noise.ts';
import type { DepthCube } from './run_io.ts';

function cube(width: number, height: number, frames: number, values: number[][]): DepthCube {
  const data = new Uint16Array(frames * width * height);
  for (let f = 0; f < frames; f++) for (let i = 0; i < width * height; i++) data[f * width * height + i] = values[f][i];
  return { width, height, count: frames, data };
}

test('pixelStats: среднее, std и доля валидных кадров по пикселям', () => {
  const c = cube(2, 1, 4, [
    [1000, 0],
    [1000, 2000],
    [1000, 2200],
    [1000, 0],
  ]);
  const s = pixelStats(c);
  assert.equal(s.mean[0], 1000);
  assert.equal(s.std[0], 0);
  assert.equal(s.validFrac[0], 1);
  assert.equal(s.validFrac[1], 0.5);
  assert.ok(Math.abs(s.mean[1] - 2100) < 1e-6);
  assert.ok(Math.abs(s.std[1] - 141.42) < 0.01);
});

test('noiseByDistance: бины по средней дальности, порог по валидности', () => {
  const c = cube(3, 1, 4, [
    [1000, 2000, 0],
    [1000, 2200, 0],
    [1000, 0, 0],
    [1000, 0, 0],
  ]);
  const s = pixelStats(c);
  const strict = noiseByDistance(c, s, 0.5, 0.9);
  assert.equal(strict.length, 1);
  assert.equal(strict[0].fromM, 1);
  assert.equal(strict[0].toM, 1.5);
  assert.equal(strict[0].pixels, 1);
  assert.equal(strict[0].stdMmMedian, 0);
  assert.equal(strict[0].stdMmP90, 0);
  const loose = noiseByDistance(c, s, 0.5, 0.4);
  assert.equal(loose.length, 2);
  assert.equal(loose[1].fromM, 2);
  assert.equal(loose[1].pixels, 1);
  assert.ok(Math.abs(loose[1].stdMmMedian - 141.42) < 0.01);
});

test('noiseByDistance: без валидных пикселей ответ пустой', () => {
  const c = cube(1, 1, 2, [[0], [0]]);
  assert.deepEqual(noiseByDistance(c, pixelStats(c), 0.5, 0.9), []);
});
