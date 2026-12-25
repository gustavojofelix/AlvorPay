export type RichTextPart =
  | { readonly kind: 'text' | 'code'; readonly text: string }
  | { readonly kind: 'link'; readonly text: string; readonly link: string };

export function parseRichText(source: string): readonly RichTextPart[] {
  return source
    .split(/(`[^`]+`|\[[^\]]+\]\(\/[^)]*\))/)
    .filter((part) => part !== '')
    .map((part) => {
      const link = /^\[(.+)\]\((.+)\)$/.exec(part);
      if (link) {
        return { kind: 'link', text: link[1], link: link[2] };
      }
      return part.length > 2 && part.startsWith('`') && part.endsWith('`')
        ? { kind: 'code', text: part.slice(1, -1) }
        : { kind: 'text', text: part };
    });
}
