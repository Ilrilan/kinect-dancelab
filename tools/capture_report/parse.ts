// Типы и разбор записи замеров слоя захвата (skeleton.jsonl): первая строка заголовок, остальные кадры.
export interface Joint {
  name: string;
  x: number;
  y: number;
  z: number;
  conf?: number | null;
  state?: string;
}
export interface Frame {
  n: number;
  deviceTimeUs: number;
  hostTimeUtcTicks: number;
  users: { id: number; joints: Joint[] }[];
  scene?: { floorPlane?: number[]; other?: Record<string, unknown> };
}
export interface Header {
  tracker: { id: string; version: string; engine?: string };
  sensor: { id: string; serial?: string };
  scenario: string;
  recordedAtUtc: string;
}

export function parse(text: string): { header: Header; frames: Frame[] } {
  const lines = text.split(/\r?\n/).filter((l) => l.length > 0);
  const header = JSON.parse(lines[0]) as Header & { kind: string };
  if (header.kind !== 'header') throw new Error('первая строка не header');
  const frames = lines.slice(1).map((l) => JSON.parse(l) as Frame);
  return { header, frames };
}
