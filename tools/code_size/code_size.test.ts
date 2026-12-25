import assert from 'node:assert/strict';
import { test } from 'node:test';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { countCodeLines, formatSummary, listSourceFiles, parseLimit, summarize } from './code_size.ts';

function makeTree(): string {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'code-size-'));
  const write = (rel: string, text: string): void => {
    const p = path.join(root, rel);
    fs.mkdirSync(path.dirname(p), { recursive: true });
    fs.writeFileSync(p, text);
  };
  write('tools/a.ts', 'x;\n');
  write('src/b.cs', 'y;\n');
  write('tests/c.js', 'z;\n');
  write('tools/deep/d.cjs', 'p;\n');
  write('src/sub/e.mjs', 'q;\n');
  write('tools/bin/skip.ts', 's;\n');
  write('src/obj/skip.cs', 's;\n');
  write('tests/node_modules/skip.js', 's;\n');
  write('tools/.pm/skip.cjs', 's;\n');
  write('tests/data/skip.mjs', 's;\n');
  write('src/types.d.ts', 's;\n');
  write('tools/readme.md', 'md\n');
  write('tests/tool.py', 'py\n');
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
  const write = (rel: string, text: string): void => {
    const p = path.join(root, rel);
    fs.mkdirSync(path.dirname(p), { recursive: true });
    fs.writeFileSync(p, text);
  };
  write('tools/big.ts', lines(300));
  write('tools/big2.ts', lines(250));
  write('tools/mid.ts', lines(180));
  write('src/small.cs', lines(100));
  write('src/commented.cs', 'a;\n// c\n/* d */\nb;\n');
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
