import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';
import { cursorList } from './cursor-list';
import { cursorTrail } from './list-address';

const load = vi.fn();

@Component({ template: '', changeDetection: ChangeDetectionStrategy.OnPush })
class Page {
  readonly name = input<string>();
  readonly cursor = input([], { transform: cursorTrail });
  readonly list = cursorList<{ id: string }, { name?: string }>({
    path: '/things',
    pageSize: 2,
    cursor: this.cursor,
    filter: () => ({ name: this.name() }),
    load,
  });
}

describe('cursorList', () => {
  let harness: RouterTestingHarness;
  let page: Page;

  beforeEach(() => {
    load
      .mockReset()
      .mockImplementation(({ cursor }) =>
        of({ items: [{ id: 'x' }], nextCursor: cursor === 'c1' ? null : 'c1' }),
      );
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'things', component: Page }], withComponentInputBinding()),
      ],
    });
  });

  async function open(url: string): Promise<void> {
    harness = await RouterTestingHarness.create();
    page = await harness.navigateByUrl(url, Page);
    await harness.fixture.whenStable();
  }

  const url = () => TestBed.inject(Router).url;

  it('goes forward and back, and keeps the filter in the address', async () => {
    await open('/things?name=a');
    expect(load).toHaveBeenCalledWith({ name: 'a', limit: 2, cursor: undefined });
    page.list.next();
    await vi.waitFor(() => expect(url()).toBe('/things?name=a&cursor=c1'));
    await harness.fixture.whenStable();
    expect(page.list.pageNumber()).toBe(2);
    expect(page.list.hasNext()).toBe(false);
    page.list.previous();
    await vi.waitFor(() => expect(url()).toBe('/things?name=a'));
  });

  it('starts again from the first page with another filter, and leaves out empty values', async () => {
    await open('/things?name=a&cursor=c1');
    page.list.filter({ name: 'b' });
    await vi.waitFor(() => expect(url()).toBe('/things?name=b'));
    page.list.filter({ name: '' });
    await vi.waitFor(() => expect(url()).toBe('/things'));
  });

  it('has no rows after an error', async () => {
    load.mockReturnValue(throwError(() => new Error('no')));
    await open('/things');
    expect(page.list.error()).toBeTruthy();
    expect(page.list.rows()).toEqual([]);
    expect(page.list.hasNext()).toBe(false);
    page.list.next();
    expect(url()).toBe('/things');
  });
});
