// Чтение записи прогона: куб глубины из run.json и depth.bin, подсказки трекера из skeleton.jsonl (параметры камеры, плоскость пола).
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

export interface Intrinsics {
  fx: number;
  fy: number;
  cx: number;
  cy: number;
}
export interface DepthCube {
  width: number;
  height: number;
  count: number;
  data: Uint16Array; // count * width * height, миллиметры, 0 = нет данных
}

// Типовые параметры камеры глубины Kinect v2, если в записи нет своих.
export const DEFAULT_INTRINSICS: Intrinsics = { fx: 366.0, fy: 366.0, cx: 256.0, cy: 212.0 };

export function readDepth(dir: string): DepthCube {
  const run = JSON.parse(readFileSync(join(dir, 'run.json'), 'utf8'));
  const info = run.frames?.depth;
  if (!info || !info.count) throw new Error('в run.json нет кадров глубины');
  const buf = readFileSync(join(dir, 'depth.bin'));
  const expected = info.count * info.width * info.height * 2;
  if (buf.length !== expected) throw new Error(`depth.bin: ${buf.length} байт, ожидалось ${expected}`);
  const data = new Uint16Array(buf.buffer.slice(buf.byteOffset, buf.byteOffset + buf.length));
  return { width: info.width, height: info.height, count: info.count, data };
}

export function readSceneHints(dir: string): { intrinsics: Intrinsics | null; floor: number[] | null } {
  const p = join(dir, 'skeleton.jsonl');
  if (!existsSync(p)) return { intrinsics: null, floor: null };
  let intrinsics: Intrinsics | null = null;
  const floors: number[][] = [];
  for (const line of readFileSync(p, 'utf8').split(/\r?\n/)) {
    if (!line || !line.includes('"frame"')) continue;
    const f = JSON.parse(line);
    const o = f.scene?.other;
    if (!intrinsics && o && typeof o.depthFx === 'number') intrinsics = { fx: o.depthFx, fy: o.depthFy, cx: o.depthCx, cy: o.depthCy };
    if (Array.isArray(f.scene?.floorPlane)) floors.push(f.scene.floorPlane);
  }
  const floor = floors.length ? [0, 1, 2, 3].map((i) => floors.reduce((s, p2) => s + p2[i], 0) / floors.length) : null;
  return { intrinsics, floor };
}
