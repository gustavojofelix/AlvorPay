import { Component, Type } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Checkbox } from '../checkbox/checkbox';
import { DatePicker } from '../date-picker/date-picker';
import { Field } from '../field/field';
import { Input } from '../input/input';
import { PasswordInput } from '../password-input/password-input';
import { RadioGroup } from '../radio-group/radio-group';
import { SearchInput } from '../search-input/search-input';
import { Select } from '../select/select';
import { Toggle } from '../toggle/toggle';

const OPTIONS = [
  { value: 'a', label: 'A' },
  { value: 'b', label: 'B' },
];

@Component({
  imports: [
    Checkbox,
    DatePicker,
    Field,
    Input,
    PasswordInput,
    RadioGroup,
    ReactiveFormsModule,
    SearchInput,
    Select,
    Toggle,
  ],
  template: `
    <ds-field label="Texto" [error]="error"><ds-input [formControl]="text" /></ds-field>
    <ds-field label="Senha">
      <ds-password-input autocomplete="new-password" [formControl]="password" />
    </ds-field>
    <ds-field label="Lista"><ds-select [options]="options" [formControl]="choice" /></ds-field>
    <ds-field label="Data"><ds-date-picker [formControl]="date" /></ds-field>
    <ds-search-input label="Pesquisar" [formControl]="search" />
    <ds-radio-group legend="Opção" [options]="options" [formControl]="radio" />
    <ds-checkbox [formControl]="checkbox">Aceito</ds-checkbox>
    <ds-toggle [formControl]="toggle">Ativo</ds-toggle>
  `,
})
class Host {
  readonly options = OPTIONS;
  readonly error = 'Corrija este campo.';
  readonly text = new FormControl('um');
  readonly password = new FormControl('segredo');
  readonly choice = new FormControl('b');
  readonly date = new FormControl('2026-01-15');
  readonly search = new FormControl('FT-1');
  readonly radio = new FormControl('b');
  readonly checkbox = new FormControl(true);
  readonly toggle = new FormControl(false);
}

describe('form controls', () => {
  async function render(component: Type<Host> = Host) {
    const fixture = TestBed.createComponent(component);
    await fixture.whenStable();
    const root: HTMLElement = fixture.nativeElement;
    const find = <T extends HTMLElement>(selector: string) => root.querySelector(selector) as T;
    return { fixture, root, find, host: fixture.componentInstance };
  }

  it('show the values of the form', async () => {
    const { find } = await render();
    expect(find<HTMLInputElement>('ds-input input').value).toBe('um');
    expect(find<HTMLSelectElement>('select').value).toBe('b');
    expect(find<HTMLInputElement>('input[type=date]').value).toBe('2026-01-15');
    expect(find<HTMLInputElement>('input[type=radio][value=b]').checked).toBe(true);
    expect(find<HTMLInputElement>('input[type=checkbox]').checked).toBe(true);
    expect(find<HTMLInputElement>('input[role=switch]').checked).toBe(false);
  });

  it('send changes back to the form', async () => {
    const { find, host } = await render();
    const text = find<HTMLInputElement>('ds-input input');
    text.value = 'dois';
    text.dispatchEvent(new Event('input'));
    const select = find<HTMLSelectElement>('select');
    select.value = 'a';
    select.dispatchEvent(new Event('change'));
    find('input[type=radio][value=a]').click();
    find('ds-checkbox input').click();
    find('input[role=switch]').click();
    expect([host.text.value, host.choice.value, host.radio.value]).toEqual(['dois', 'a', 'a']);
    expect([host.checkbox.value, host.toggle.value]).toEqual([false, true]);
  });

  it('become empty after a reset, and can be disabled', async () => {
    const { fixture, find, host } = await render();
    host.text.reset();
    host.choice.disable();
    await fixture.whenStable();
    expect(find<HTMLInputElement>('ds-input input').value).toBe('');
    expect(find<HTMLSelectElement>('select').disabled).toBe(true);
  });

  it('are connected to their label and error', async () => {
    const { root, find } = await render();
    const control = find<HTMLInputElement>('ds-input input');
    expect(root.querySelector(`label[for="${control.id}"]`)?.textContent).toBe('Texto');
    expect(control.getAttribute('aria-invalid')).toBe('true');
    expect(
      root.querySelector(`#${control.getAttribute('aria-describedby')}`)?.textContent,
    ).toContain('Corrija este campo.');
  });

  it('reveal and hide a password', async () => {
    const { fixture, find } = await render();
    const button = find('ds-password-input button');
    expect(find<HTMLInputElement>('ds-password-input input').type).toBe('password');
    button.click();
    await fixture.whenStable();
    expect(find<HTMLInputElement>('ds-password-input input').type).toBe('text');
    expect(button.getAttribute('aria-label')).toBe('Ocultar palavra-passe');
  });

  it('clear a search and keep the focus in it', async () => {
    const { fixture, find, host } = await render();
    document.body.appendChild(fixture.nativeElement);
    find('ds-search-input button').click();
    await fixture.whenStable();
    expect(host.search.value).toBe('');
    expect(document.activeElement).toBe(find('ds-search-input input'));
    expect(find('ds-search-input button')).toBeNull();
  });
});
