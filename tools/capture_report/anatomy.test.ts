import assert from 'node:assert/strict';
import { test } from 'node:test';
import { armRepeatability, boneLengths, isMissing, shoulderSignChanges } from './anatomy.ts';
import type { Frame, Joint } from './parse.ts';

const joint = (name: string, x: number, y: number, conf: number | null = 1): Joint => ({ name, x, y, z: 2.5, conf, state: 'tracked' });
const frame = (n: number, joints: Joint[]): Frame => ({
  n,
  deviceTimeUs: Math.round((n / 30) * 1e6),
  hostTimeUtcTicks: 637000000000000000 + Math.round((n / 30) * 1e7),
  users: [{ id: 1, joints }],
});

test('длины костей считаются по парам суставов трекера', () => {
  const people = [
    { id: 1, joints: [joint('ShoulderLeft', -0.2, 1.4), joint('ElbowLeft', -0.3, 1.2)] },
    { id: 1, joints: [joint('ShoulderLeft', -0.2, 1.4), joint('ElbowLeft', -0.3, 1.2)] },
  ];
  const bones = boneLengths('kinect-sdk-2', people);
  assert.ok(Math.abs(bones['upper-arm-L'].mean - 22.36) < 0.01);
  assert.equal(bones['upper-arm-L'].std, 0);
});

test('неизвестный трекер даёт пустые длины костей', () => {
  assert.deepEqual(boneLengths('no-such', []), {});
});

test('пропущенные суставы (нули, conf 0) не входят в длины костей', () => {
  const missing = [{ id: 1, joints: [joint('LeftKnee', 0.1, -0.5), joint('LeftAnkle', 0, 0, 0)] }];
  assert.equal(boneLengths('nuitrack', missing)['shin-L'], undefined);
  const found = [{ id: 1, joints: [joint('LeftKnee', 0.1, -0.5), joint('LeftAnkle', 0.2, -0.7)] }];
  assert.ok(boneLengths('nuitrack', found)['shin-L']);
});

test('isMissing: conf 0 или нулевая точка пропущены, обычный сустав нет', () => {
  assert.equal(isMissing({ name: 'a', x: 0, y: 0, z: 0, conf: 0 }), true);
  assert.equal(isMissing({ name: 'a', x: 0, y: 0, z: 0 }), true);
  assert.equal(isMissing({ name: 'a', x: 0, y: 0, z: 2.5, conf: null }), false);
  assert.equal(isMissing(joint('WristLeft', 0.4, 1.2)), false);
});

test('смена сторон плеч считается по знаку разности x', () => {
  const people = [
    { id: 1, joints: [joint('ShoulderLeft', -0.2, 1.4), joint('ShoulderRight', 0.2, 1.4)] },
    { id: 1, joints: [joint('ShoulderLeft', 0.2, 1.4), joint('ShoulderRight', -0.2, 1.4)] },
  ];
  assert.equal(shoulderSignChanges('kinect-sdk-2', people), 1);
});

test('неизвестный трекер: смен плеч ноль', () => {
  assert.equal(shoulderSignChanges('no-such', []), 0);
});

test('повторы движения рук: период по синусоиде', () => {
  const frames: Frame[] = [];
  for (let n = 0; n < 300; n++) {
    const t = n / 30;
    const lift = 0.5 + 0.4 * Math.sin((2 * Math.PI * t) / 2);
    frames.push(frame(n, [joint('WristLeft', -0.4, lift + 0.6), joint('WristRight', 0.4, lift + 0.6)]));
  }
  const r = armRepeatability('kinect-sdk-2', frames);
  assert.ok(r);
  assert.ok(r.peaks >= 4);
  assert.ok(Math.abs(r.periodS.mean - 2) < 0.1);
  assert.ok(r.periodS.std < 0.1);
});

test('повторы: малый размах, мало кадров или нет таблицы дают null', () => {
  const flat: Frame[] = [];
  for (let n = 0; n < 300; n++) flat.push(frame(n, [joint('WristLeft', -0.4, 1.2), joint('WristRight', 0.4, 1.2)]));
  assert.equal(armRepeatability('kinect-sdk-2', flat), null);
  const single = [frame(0, [joint('WristLeft', -0.4, 1.2), joint('WristRight', 0.4, 1.2)])];
  assert.equal(armRepeatability('kinect-sdk-2', single), null);
  assert.equal(armRepeatability('no-such', []), null);
});
