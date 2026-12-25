import { Article, Block } from '../article';
import { parseRichText } from '../rich-text/parse-rich-text';
import { DOCUMENTATION_PAGES } from './pages';

/** The addresses of the developer portal that are not articles. */
const TOOLS = ['/api-keys', '/webhooks', '/sandbox'];

/** What must be the same in every language: structure, code, and values between backticks. */
function shape(article: Article) {
  return article.sections.map(({ id, blocks }) => ({ id, blocks: blocks.map(shapeOf) }));
}

function shapeOf(block: Block): unknown {
  switch (block.kind) {
    case 'text':
    case 'note':
      return [block.kind, marked(block.text)];
    case 'list':
    case 'steps':
      return [block.kind, block.items.map(marked)];
    case 'table':
      return [block.kind, block.headings.length, block.rows.map((row) => row.map(marked))];
    case 'links':
      return [block.kind, block.links.map(({ link, icon }) => [link, icon])];
    case 'code':
      return [block.kind, block.code];
    default:
      return block;
  }
}

const marked = (text: string) =>
  parseRichText(text)
    .filter(({ kind }) => kind !== 'text')
    .map((part) => (part.kind === 'link' ? part.link : part.text))
    .sort();

describe.each(DOCUMENTATION_PAGES)('$path', ({ article }) => {
  it('says the same in both languages', () => {
    expect(shape(article.en)).toEqual(shape(article.pt));
  });

  it('has unique sections, complete tables, and links that exist', () => {
    const ids = article.pt.sections.map(({ id }) => id);
    expect(new Set(ids).size).toBe(ids.length);
    const addresses = [...DOCUMENTATION_PAGES.map(({ path }) => path), ...TOOLS];
    for (const block of article.pt.sections.flatMap(({ blocks }) => blocks)) {
      if (block.kind === 'table') {
        expect(block.rows.every((row) => row.length === block.headings.length)).toBe(true);
      }
      if (block.kind === 'links') {
        expect(addresses).toEqual(expect.arrayContaining(block.links.map(({ link }) => link)));
      }
    }
    const links = [...JSON.stringify(article.pt).matchAll(/\]\((\/[^)]*)\)/g)];
    expect(addresses).toEqual(expect.arrayContaining(links.map(([, link]) => link)));
  });

  it('shows no value that looks like a real key or secret', () => {
    expect(JSON.stringify(article)).not.toMatch(
      /alvp_(sandbox|live)_[0-9a-f]{16}|whsec_(?!test\b)\w/,
    );
  });
});
