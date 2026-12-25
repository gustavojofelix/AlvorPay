import { TestBed } from '@angular/core/testing';
import { CodeBlock } from './code-block';
import { tokenise } from './tokenise';

const CODE = `# Create
curl "$URL" -d '{
  "amount": 15000,
  "note": null
}'`;

describe('CodeBlock', () => {
  afterEach(() => vi.unstubAllGlobals());

  async function render(writeText: () => Promise<void>) {
    localStorage.clear();
    vi.stubGlobal('navigator', { clipboard: { writeText } });
    const fixture = TestBed.createComponent(CodeBlock);
    fixture.componentRef.setInput('code', CODE);
    fixture.componentRef.setInput('label', 'cURL');
    await fixture.whenStable();
    return { fixture, root: fixture.nativeElement as HTMLElement };
  }

  it('shows the code exactly, and marks its parts', async () => {
    const { root } = await render(vi.fn());
    expect(root.querySelector('pre')?.textContent).toBe(CODE);
    expect(root.querySelector('.comment')?.textContent).toBe('# Create');
    expect(root.querySelector('.name')?.textContent).toBe('"amount"');
    expect(tokenise('{"a": "1:2"}').map(({ kind }) => kind)).toEqual([
      'plain',
      'name',
      'plain',
      'text',
      'plain',
    ]);
  });

  it('does not take part of an identifier for a number', () => {
    expect(tokenise('/payments/0197-7000-8000')).toHaveLength(1);
  });

  it('copies all of it and says so, until the code changes', async () => {
    const writeText = vi.fn().mockResolvedValue(undefined);
    const { fixture, root } = await render(writeText);
    root.querySelector('button')?.click();
    await vi.waitFor(() => expect(root.textContent).toContain('Copiado'));
    expect(writeText).toHaveBeenCalledWith(CODE);
    fixture.componentRef.setInput('code', 'other');
    await fixture.whenStable();
    expect(root.textContent).not.toContain('Copiado');
  });

  it('says so when the browser refuses', async () => {
    const { root } = await render(() => Promise.reject(new Error()));
    root.querySelector('button')?.click();
    await vi.waitFor(() => expect(root.textContent).toContain('Selecione o texto'));
  });
});
