// Единый счётчик строк кода без комментариев и пустых строк.
// Точный перенос алгоритма временного скрипта ведущего: числа обязаны совпадать с ним.
// Известное приближение: кавычка внутри комментария может сбить состояние строкового
// литерала (как и во временном скрипте), поэтому числа совпадают с ним в том числе
// в этом известном отклонении от строгого лексера.
// Запуск из корня репозитория: node tools/code_size/code_size.ts [limit]
import fs from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

const TOP_DIRS = ['tools', 'src', 'tests'];
const SKIP_DIRS = new Set(['bin', 'obj', 'node_modules', '.pm', 'data']);
const EXTS = new Set(['.cs', '.ts', '.js', '.cjs', '.mjs']);
const DEFAULT_LIMIT = 200;

export interface FileInfo {
  path: string;
  code: number;
  total: number;
}

export interface Summary {
  limit: number;
  files: number;
  over: FileInfo[];
  mid: number;
  total: number;
}

export function countCodeLines(text: string, isCs: boolean): number {
  const lines = text.replace(/\r\n?/g, '\n').split('\n');
  let inBlock = false;
  let count = 0;
  for (const line of lines) {
    let out = '';
    let inStr = false;
    let q = '';
    for (let i = 0; i < line.length; i++) {
      const c = line[i];
      if (inBlock) {
        if (c === '*' && line[i + 1] === '/') {
          inBlock = false;
          i++;
        }
        continue;
      }
      if (inStr) {
        out += c;
        if (c === '\\') {
          out += line[i + 1] ?? '';
          i++;
        } else if (c === q) {
          inStr = false;
        }
        continue;
      }
      if (c === '/' && line[i + 1] === '/') break;
      if (c === '/' && line[i + 1] === '*') {
        inBlock = true;
        i++;
        continue;
      }
      if (c === '"' || c === "'" || (!isCs && c === '`')) {
        inStr = true;
        q = c;
      }
      out += c;
    }
    if (out.trim() !== '') count++;
  }
  return count;
}

function totalLines(text: string): number {
  const lines = text.replace(/\r\n?/g, '\n').split('\n');
  if (lines.length > 0 && lines[lines.length - 1] === '') lines.pop();
  return lines.length;
}

export function listSourceFiles(root: string): string[] {
  const out: string[] = [];
  for (const top of TOP_DIRS) {
    const dir = path.join(root, top);
    if (!fs.existsSync(dir)) continue;
    walk(dir, root, out);
  }
  return out.sort();
}

function walk(dir: string, root: string, out: string[]): void {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (e.isDirectory()) {
      if (!SKIP_DIRS.has(e.name)) walk(path.join(dir, e.name), root, out);
      continue;
    }
    if (!e.isFile() || !EXTS.has(path.extname(e.name))) continue;
    if (e.name.endsWith('.d.ts')) continue;
    out.push(path.relative(root, path.join(dir, e.name)).split(path.sep).join('/'));
  }
}

export function bandStart(limit: number): number {
  return Math.floor((limit * 3) / 4) + 1;
}

export function summarize(root: string, limit: number): Summary {
  const s: Summary = { limit, files: 0, over: [], mid: 0, total: 0 };
  for (const rel of listSourceFiles(root)) {
    const text = fs.readFileSync(path.join(root, rel), 'utf8');
    const code = countCodeLines(text, rel.endsWith('.cs'));
    s.files++;
    s.total += code;
    if (code > limit) s.over.push({ path: rel, code, total: totalLines(text) });
    else if (code >= bandStart(limit)) s.mid++;
  }
  s.over.sort((a, b) => b.code - a.code);
  return s;
}

export function formatSummary(s: Summary): string {
  const lines = [`files: ${s.files}; over ${s.limit} code lines: ${s.over.length}; ${bandStart(s.limit)}-${s.limit}: ${s.mid}; total code lines: ${s.total}`];
  for (const f of s.over) {
    lines.push(`${String(f.code).padStart(6)}  ${f.path}  (total ${f.total})`);
  }
  return lines.join('\n');
}

export function parseLimit(arg: string | undefined): number | null {
  if (arg === undefined) return DEFAULT_LIMIT;
  if (!/^\d+$/.test(arg)) return null;
  const n = Number(arg);
  return n >= 1 && n <= 100000 ? n : null;
}

function main(): void {
  const limit = parseLimit(process.argv[2]);
  if (limit === null) {
    console.error(`Неверный предел "${process.argv[2] ?? ''}": нужно целое от 1 до 100000`);
    process.exit(2);
  }
  // Корень репозитория: три уровня выше файла скрипта (tools/code_size/code_size.ts).
  const root = path.resolve(import.meta.dirname, '..', '..');
  console.log(formatSummary(summarize(root, limit)));
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main();
