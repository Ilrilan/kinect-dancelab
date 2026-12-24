import assert from 'node:assert/strict';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { after, test } from 'node:test';
import { readDepth, readSceneHints } from './run_io.ts';

const depthDir = mkdtempSync(join(tmpdir(), 'scene-io-depth-'));
const hintsDir = mkdtempSync(join(tmpdir(), 'scene-io-hints-'));
after(() => {
  rmSync(depthDir, { recursive: true, force: true });
  rmSync(hintsDir, { recursive: true, force: true });
});

test('readDepth читает синтетический куб глубины', () => {
  writeFileSync(join(depthDir, 'run.json'), JSON.stringify({ frames: { depth: { count: 2, width: 2, height: 1 } } }));
  writeFileSync(join(depthDir, 'depth.bin'), Buffer.from([1, 0, 2, 0, 3, 0, 4, 0]));
  const c = readDepth(depthDir);
  assert.deepEqual([c.width, c.height, c.count], [2, 1, 2]);
  assert.deepEqual([...c.data], [1, 2, 3, 4]);
});

test('readDepth падает, когда размер depth.bin не совпадает с run.json', () => {
  writeFileSync(join(depthDir, 'depth.bin'), Buffer.alloc(3));
  assert.throws(() => readDepth(depthDir), /байт/);
});

test('readSceneHints без skeleton.jsonl возвращает пустые подсказки', () => {
  assert.deepEqual(readSceneHints(hintsDir), { intrinsics: null, floor: null });
});

test('readSceneHints собирает параметры камеры и усредняет плоскость пола', () => {
  const lines = [
    JSON.stringify({ frame: 0, scene: { other: { depthFx: 100, depthFy: 200, depthCx: 10, depthCy: 20 }, floorPlane: [0, 1, 0, 1] } }),
    JSON.stringify({ frame: 1, scene: { floorPlane: [0, 3, 0, 3] } }),
    JSON.stringify({ noframe: true }),
  ];
  writeFileSync(join(hintsDir, 'skeleton.jsonl'), lines.join('\n'));
  const h = readSceneHints(hintsDir);
  assert.deepEqual(h.intrinsics, { fx: 100, fy: 200, cx: 10, cy: 20 });
  assert.deepEqual(h.floor, [0, 2, 0, 2]);
});
