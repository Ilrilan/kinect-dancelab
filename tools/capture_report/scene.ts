// Анализ сцены по записи глубины (папка прогона depthcolor): шум датчика, плоскости пола и стен, стабильность неподвижных поверхностей.
// Запуск: node tools/capture_report/scene.ts <папка прогона> [--json]
// Нужны run.json, depth.bin; skeleton.jsonl даёт параметры камеры и плоскость пола трекера для сравнения.
// Сущности разнесены по модулям: run_io (чтение записи), noise (шум), geometry (геометрия),
// planes (поиск плоскостей RANSAC), cloud (облако точек), analyze (сводный отчёт).
// Здесь фасад: реэкспорты прежних экспортов для читателей, текст отчёта и CLI.
import { analyzeScene } from './analyze.ts';
import { readDepth, readSceneHints } from './run_io.ts';
import type { SceneReport } from './analyze.ts';

export { DEFAULT_INTRINSICS, readDepth, readSceneHints } from './run_io.ts';
export type { DepthCube, Intrinsics } from './run_io.ts';
export { noiseByDistance, pixelStats } from './noise.ts';
export type { NoiseBin, PixelStats } from './noise.ts';
export { backproject, cross, fitPlane } from './geometry.ts';
export type { Plane } from './geometry.ts';
export { distanceTolerance, findPlanes, rng } from './planes.ts';
export type { FoundPlane } from './planes.ts';
export { meanCloud, planeExtent } from './cloud.ts';
export { analyzeScene } from './analyze.ts';
export type { SceneReport } from './analyze.ts';

export function formatScene(r: SceneReport): string {
  const out: string[] = [];
  out.push(
    `Кадров глубины: ${r.frames}, ${r.size[0]}x${r.size[1]}, параметры камеры ${r.intrinsicsFromTracker ? 'от трекера' : 'типовые'}: fx ${r.intrinsics.fx.toFixed(1)}, fy ${r.intrinsics.fy.toFixed(1)}, cx ${r.intrinsics.cx.toFixed(1)}, cy ${r.intrinsics.cy.toFixed(1)}`,
  );
  out.push(`Пикселей без данных больше чем в половине кадров: ${(r.invalidPixelShare * 100).toFixed(1)}%`);
  out.push('Шум глубины (std по времени у неподвижных пикселей), мм:');
  for (const b of r.noise)
    out.push(
      `  ${b.fromM.toFixed(1)}-${b.toM.toFixed(1)} м: медиана ${b.stdMmMedian.toFixed(2)}, 90-й процентиль ${b.stdMmP90.toFixed(2)}, пикселей ${b.pixels}`,
    );
  out.push(
    r.floorFromTracker
      ? `Пол по данным трекера: нормаль ${r.floorFromTracker.normal.join(', ')}, высота сенсора ${r.floorFromTracker.heightM} м`
      : 'Пол по данным трекера: нет',
  );
  out.push('Найденные плоскости (по глубине):');
  for (const p of r.planes) {
    out.push(
      `  ${p.kind}: протяжённость ${p.extentM[0]} на ${p.extentM[1]} м, расстояние ${p.distanceM} м, доля точек ${(p.share * 100).toFixed(1)}%, невязка ${p.rmsMm} мм, нормаль ${p.normal.join(', ')}${p.angleToTrackerFloorDeg !== null ? `, угол к полу трекера ${p.angleToTrackerFloorDeg}°` : ''}`,
    );
    if (p.driftMmPerS !== null) out.push(`      стабильность: дрейф ${p.driftMmPerS} мм/с, разброс по кадрам ${p.perFrameOffsetStdMm} мм`);
  }
  out.push(
    r.floorVsTracker
      ? `Пол по глубине против трекера: угол между нормалями ${r.floorVsTracker.normalAngleDeg}°, разница высоты ${r.floorVsTracker.heightDiffMm} мм`
      : 'Пол по глубине не найден или нет данных трекера для сравнения',
  );
  if (r.roomHeightM !== null) out.push(`Высота помещения (пол плюс потолок по глубине): ${r.roomHeightM} м`);
  for (const a of r.wallAnglesDeg) out.push(`Угол между стенами ${a.a + 1} и ${a.b + 1}: ${a.deg}°`);
  return out.join('\n');
}

if (process.argv[1] && process.argv[1].endsWith('scene.ts')) {
  const dir = process.argv[2];
  if (!dir) {
    console.error('Использование: node tools/capture_report/scene.ts <папка прогона> [--json]');
    process.exit(1);
  }
  const report = analyzeScene(readDepth(dir), readSceneHints(dir));
  console.log(process.argv.includes('--json') ? JSON.stringify(report, null, 2) : formatScene(report));
}
