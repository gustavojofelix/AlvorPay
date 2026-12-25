import { Directive, ModelSignal, Provider, Type, forwardRef, inject, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Field } from '../field/field';

/**
 * What every form control shares: a value that works with Reactive Forms or `[(value)]`,
 * and the connection to the surrounding field.
 */
@Directive()
export abstract class ValueControl<T> implements ControlValueAccessor {
  abstract readonly value: ModelSignal<T>;
  protected abstract readonly emptyValue: T;
  protected readonly field = inject(Field, { optional: true });
  protected readonly disabled = signal(false);
  protected onTouched: () => void = () => undefined;
  private onChange: (value: T) => void = () => undefined;

  /** Forms write null after a reset. */
  writeValue(value: T | null): void {
    this.value.set(value ?? this.emptyValue);
  }

  registerOnChange(handler: (value: T) => void): void {
    this.onChange = handler;
  }

  registerOnTouched(handler: () => void): void {
    this.onTouched = handler;
  }

  setDisabledState(disabled: boolean): void {
    this.disabled.set(disabled);
  }

  protected change(value: T): void {
    this.value.set(value);
    this.onChange(value);
  }
}

export function provideValueControl(control: () => Type<unknown>): Provider {
  return { provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(control), multi: true };
}
