import assert from 'node:assert/strict';
import { test } from 'node:test';
import { format } from './format.ts';
import type { Report } from './report.ts';

const base = (): Report => ({
  tracker: 'kinect-sdk-2',
  version: '2.0',
  engine: null,
  scenario: 'arms',
  frames: 10,
  durationS: 0.3,
  fpsDevice: 30,
  dtDeviceMs: { mean: 33.3, std: 0.5, max: 34 },
  fpsHost: 30,
  framesWithUser: 10,
  jointNoiseCm: {},
  boneLengthCm: {},
  states: { tracked: 1 },
  confMean: null,
  floorPlane: null,
  shoulderSignChanges: 0,
  repeatability: null,
});

test('в тексте отчёта трекер, кадры и частота устройства', () => {
  const text = format(base());
  assert.match(text, /Трекер: kinect-sdk-2 2.0, сценарий: arms/);
  assert.match(text, /Кадров: 10, длительность: 0.3 с/);
  assert.match(text, /частота по часам устройства: 30.0 кадр\/с/);
});

test('без плоскости пола и повторов выводятся заглушки', () => {
  const text = format(base());
  assert.match(text, /Плоскость пола: трекер не отдаёт/);
  assert.match(text, /Повторы движения рук: не найдены/);
});

test('плоскость пола и кости выводятся с двумя знаками', () => {
  const r = base();
  r.floorPlane = { mean: [0, 0.98, 0.17, -1.2], std: [0, 0, 0, 0] };
  r.boneLengthCm = { 'upper-arm-L': { mean: 22.4, std: 0.1 } };
  const text = format(r);
  assert.match(text, /Плоскость пола a,b,c,d: 0.00, 0.98, 0.17, -1.20/);
  assert.match(text, /upper-arm-L: 22.4, 0.10/);
});

test('движок и средняя уверенность добавляются в строки', () => {
  const r = base();
  r.engine = 'nui';
  r.confMean = 0.87;
  const text = format(r);
  assert.match(text, /Трекер: kinect-sdk-2 2.0 \(nui\)/);
  assert.match(text, /уверенность в среднем 0.87/);
});
