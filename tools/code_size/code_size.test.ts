import assert from 'node:assert/strict';
import { test } from 'node:test';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { bandStart, countCodeLines, formatSummary, listSourceFiles, parseLimit, summarize } from './code_size.ts';

function writeInto(root: string, rel: string, text: string): void {
  const p = path.join(root, rel);
  fs.mkdirSync(path.dirname(p), { recursive: true });
  fs.writeFileSync(p, text);
}

function makeTree(): string {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'code-size-'));
  writeInto(root, 'tools/a.ts', 'x;\n');
  writeInto(root, 'src/b.cs', 'y;\n');
  writeInto(root, 'tests/c.js', 'z;\n');
  writeInto(root, 'tools/deep/d.cjs', 'p;\n');
  writeInto(root, 'src/sub/e.mjs', 'q;\n');
  writeInto(root, 'tools/bin/skip.ts', 's;\n');
  writeInto(root, 'src/obj/skip.cs', 's;\n');
  writeInto(root, 'tests/node_modules/skip.js', 's;\n');
  writeInto(root, 'tools/.pm/skip.cjs', 's;\n');
  writeInto(root, 'tests/data/skip.mjs', 's;\n');
  writeInto(root, 'src/types.d.ts', 's;\n');
  writeInto(root, 'tools/readme.md', 'md\n');
  writeInto(root, 'tests/tool.py', 'py\n');
  return root;
}

function lines(n: number): string {
  return Array.from({ length: n }, (_, i) => `x${i};`).join('\n');
}

test('строчные комментарии // и /// отброшены', () => {
  assert.equal(countCodeLines('a; // хвост\n/// дока\nb;', false), 2);
});

test('блочный комментарий в одной строке отброшен', () => {
  assert.equal(countCodeLines('a; /* блок */ b;', false), 1);
  assert.equal(countCodeLines('/* только блок */', false), 0);
});

test('блочный комментарий на несколько строк отброшен целиком', () => {
  assert.equal(countCodeLines('a;\n/* строка 1\nстрока 2\n*/\nb;', false), 2);
});

test('код после закрывающей */ в той же строке считается', () => {
  assert.equal(countCodeLines('/* блок */ код;', false), 1);
});

test('литерал с // внутри считается и не обрезает строку', () => {
  assert.equal(countCodeLines('s = "http://x"; t = 1;', false), 1);
  assert.equal(countCodeLines("s = 'it // ok';", false), 1);
});

test('пустые строки и строки из пробелов отброшены', () => {
  assert.equal(countCodeLines('a;\n\n   \n\t\nb;', false), 2);
});

test('вход с CRLF даёт то же число, что с LF', () => {
  const lf = 'a; // x\nb;\n/* c */\nd;';
  assert.equal(countCodeLines(lf, false), 3);
  assert.equal(countCodeLines(lf.replaceAll('\n', '\r\n'), false), 3);
});

test('обратная кавычка открывает литерал в TS и обычный символ в C#', () => {
  const text = 'a = `/*`;\nb;';
  assert.equal(countCodeLines(text, false), 2);
  assert.equal(countCodeLines(text, true), 1);
});

test('кавычка с обратным слэшем внутри литерала не закрывает его', () => {
  const text = 'a = "b\\"; /*\nc;';
  assert.equal(countCodeLines(text, false), 2);
});

test('незакрытый литерал не переносит состояние на следующую строку', () => {
  assert.equal(countCodeLines('a = "не закрыт\nb;', false), 2);
});

test('обход берёт файлы пяти расширений в трёх папках и пропускает служебные', () => {
  const root = makeTree();
  try {
    const list = listSourceFiles(root);
    assert.deepEqual(list, ['src/b.cs', 'src/sub/e.mjs', 'tests/c.js', 'tools/a.ts', 'tools/deep/d.cjs']);
    assert.deepEqual(list, [...list].sort());
  } finally {
    fs.rmSync(root, { recursive: true, force: true });
  }
});

test('сводка, формат первой строки и порядок строк длиннее предела', () => {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'code-size-'));
  writeInto(root, 'tools/big.ts', lines(300));
  writeInto(root, 'tools/big2.ts', lines(250));
  writeInto(root, 'tools/mid.ts', lines(180));
  writeInto(root, 'src/small.cs', lines(100));
  writeInto(root, 'src/commented.cs', 'a;\n// c\n/* d */\nb;\n');
  try {
    const s = summarize(root, 200);
    assert.equal(s.files, 5);
    assert.equal(s.mid, 1);
    assert.equal(s.total, 832);
    assert.deepEqual(
      s.over.map((f) => f.path),
      ['tools/big.ts', 'tools/big2.ts'],
    );
    const out = formatSummary(s).split('\n');
    assert.equal(out[0], 'files: 5; over 200 code lines: 2; 151-200: 1; total code lines: 832');
    assert.equal(out[1], '   300  tools/big.ts  (total 300)');
    assert.equal(out[2], '   250  tools/big2.ts  (total 250)');
    assert.equal(out.length, 3);
  } finally {
    fs.rmSync(root, { recursive: true, force: true });
  }
});

test('полоса предупреждения считается от предела: 113 при пределе 150', () => {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'code-size-'));
  writeInto(root, 'tools/band.ts', lines(120));
  writeInto(root, 'tools/under.ts', lines(100));
  try {
    assert.equal(bandStart(150), 113);
    const s = summarize(root, 150);
    assert.equal(s.mid, 1);
    const out = formatSummary(s).split('\n');
    assert.equal(out[0], 'files: 2; over 150 code lines: 0; 113-150: 1; total code lines: 220');
  } finally {
    fs.rmSync(root, { recursive: true, force: true });
  }
});

test('разбор предела: умолчание, верное число, неверное значение', () => {
  assert.equal(parseLimit(undefined), 200);
  assert.equal(parseLimit('200'), 200);
  assert.equal(parseLimit('1'), 1);
  assert.equal(parseLimit('100000'), 100000);
  assert.equal(parseLimit('0'), null);
  assert.equal(parseLimit('100001'), null);
  assert.equal(parseLimit('abc'), null);
  assert.equal(parseLimit('12.5'), null);
  assert.equal(parseLimit('-3'), null);
  assert.equal(parseLimit(''), null);
});
