export type CodeTokenKind = 'plain' | 'comment' | 'name' | 'text' | 'value';

export interface CodeToken {
  readonly kind: CodeTokenKind;
  readonly text: string;
}

const PARTS =
  /(?<comment>^[ \t]*(?:\/\/|#).*$)|(?<name>"(?:\\.|[^"\\\n])*"(?=\s*:))|(?<text>"(?:\\.|[^"\\\n])*"|'(?:\\.|[^'\\\n])*'|`[^`]*`)|(?<value>(?<![\w-])(?:true|false|null|\d+)(?![\w-]))/gm;

/** Marks what JSON, shell commands and C-like languages have in common. It does not know any language. */
export function tokenise(code: string): readonly CodeToken[] {
  const tokens: CodeToken[] = [];
  let end = 0;
  for (const match of code.matchAll(PARTS)) {
    if (match.index > end) {
      tokens.push({ kind: 'plain', text: code.slice(end, match.index) });
    }
    const kind = Object.entries(match.groups ?? {}).find(([, text]) => text !== undefined)?.[0];
    tokens.push({ kind: kind as CodeTokenKind, text: match[0] });
    end = match.index + match[0].length;
  }
  return end < code.length ? [...tokens, { kind: 'plain', text: code.slice(end) }] : tokens;
}
