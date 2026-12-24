import assert from 'node:assert/strict';
import { test } from 'node:test';
import { dist, f1, f2, mean, std } from './metrics.ts';
import type { Joint } from './parse.ts';

test('mean считает среднее, на пустом списке NaN', () => {
  assert.equal(mean([1, 2, 3]), 2);
  assert.ok(Number.isNaN(mean([])));
});

test('std считает выборочное СКО, на одной точке NaN', () => {
  assert.equal(std([1, 2, 3]), 1);
  assert.ok(Number.isNaN(std([5])));
});

test('dist считает евклидово расстояние по трём осям', () => {
  const a: Joint = { name: 'a', x: 0, y: 0, z: 0 };
  const b: Joint = { name: 'b', x: 3, y: 4, z: 0 };
  assert.equal(dist(a, b), 5);
});

test('f1 и f2 округляют число, NaN и бесконечность дают n/a', () => {
  assert.equal(f1(1.23), '1.2');
  assert.equal(f2(1.234), '1.23');
  assert.equal(f1(Number.NaN), 'n/a');
  assert.equal(f2(Number.POSITIVE_INFINITY), 'n/a');
});
