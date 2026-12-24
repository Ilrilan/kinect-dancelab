import assert from 'node:assert/strict';
import { test } from 'node:test';
import { analyzeScene } from './analyze.ts';
import { DEFAULT_INTRINSICS, type DepthCube, type Intrinsics } from './run_io.ts';

const K: Intrinsics = { fx: 50, fy: 50, cx: 24, cy: 24 };
const W = 48;
const H = 48;

// Синтетический куб: только пол y = -0.5 м (виден в нижних строках кадра, луч вниз), без шума, все кадры одинаковые.
function floorCube(frames: number): DepthCube {
  const data = new Uint16Array(frames * W * H);
  for (let v = 0; v < H; v++) {
    const rayY = (K.cy - v) / K.fy;
    if (rayY >= 0) continue;
    const z = -0.5 / rayY;
    if (z < 0.3 || z > 3) continue;
    const mm = Math.round(z * 1000);
    for (let u = 0; u < W; u++) for (let f = 0; f < frames; f++) data[f * W * H + v * W + u] = mm;
  }
  return { width: W, height: H, count: frames, data };
}

test('сводный отчёт: пол по глубине совпадает с полом трекера, дрейф нулевой', () => {
  const rep = analyzeScene(floorCube(8), { intrinsics: K, floor: [0, 1, 0, 0.5] }, 30);
  assert.equal(rep.frames, 8);
  assert.deepEqual(rep.size, [48, 48]);
  assert.equal(rep.intrinsicsFromTracker, true);
  assert.equal(rep.invalidPixelShare, 0.688);
  const floors = rep.planes.filter((p) => p.kind === 'floor');
  assert.equal(floors.length, 1);
  assert.equal(floors[0].distanceM, 0.5);
  assert.equal(floors[0].driftMmPerS, 0);
  assert.equal(floors[0].perFrameOffsetStdMm, 0);
  assert.ok(rep.floorVsTracker !== null);
  assert.ok(rep.floorVsTracker.normalAngleDeg < 0.5);
  assert.ok(Math.abs(rep.floorVsTracker.heightDiffMm) < 1);
  assert.equal(rep.roomHeightM, null);
});

test('пол трекера нормализуется: единичная нормаль, положительная высота', () => {
  const rep = analyzeScene(floorCube(2), { intrinsics: K, floor: [0, 2, 0, 1] });
  assert.deepEqual(rep.floorFromTracker, { normal: [0, 1, 0], heightM: 0.5 });
});

test('без подсказок трекера берутся типовые параметры камеры и нет сравнения с полом', () => {
  const rep = analyzeScene(floorCube(2), { intrinsics: null, floor: null });
  assert.equal(rep.intrinsicsFromTracker, false);
  assert.deepEqual(rep.intrinsics, DEFAULT_INTRINSICS);
  assert.equal(rep.floorFromTracker, null);
  assert.equal(rep.floorVsTracker, null);
  assert.equal(rep.roomHeightM, null);
  assert.ok(rep.planes.length >= 1);
});
