// Числовые помощники отчёта: среднее, выборочное СКО, расстояние между суставами, форматирование чисел.
import type { Joint } from './parse.ts';

export const mean = (a: number[]): number => (a.length ? a.reduce((s, v) => s + v, 0) / a.length : NaN);
export const std = (a: number[]): number => {
  if (a.length < 2) return NaN;
  const m = mean(a);
  return Math.sqrt(a.reduce((s, v) => s + (v - m) ** 2, 0) / (a.length - 1));
};

export function dist(a: Joint, b: Joint): number {
  return Math.hypot(a.x - b.x, a.y - b.y, a.z - b.z);
}

export const f1 = (v: number): string => (Number.isFinite(v) ? v.toFixed(1) : 'n/a');
export const f2 = (v: number): string => (Number.isFinite(v) ? v.toFixed(2) : 'n/a');
