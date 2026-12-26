import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import qrcode from 'qrcode-generator';

/** Drawn in the browser, because the value is a secret that no image service may see. */
@Component({
  selector: 'auth-qr-code',
  templateUrl: './qr-code.html',
  styleUrl: './qr-code.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QrCode {
  readonly value = input.required<string>();
  /** What the code is for. It is the only text a screen reader gets. */
  readonly label = input.required<string>();
  protected readonly drawing = computed(() => {
    const code = qrcode(0, 'M');
    code.addData(this.value());
    code.make();
    const size = code.getModuleCount();
    const rows = Array.from({ length: size }, (_, row) => row);
    const path = rows
      .flatMap((row) =>
        rows
          .filter((column) => code.isDark(row, column))
          .map((column) => `M${column} ${row}h1v1h-1z`),
      )
      .join('');
    // Readers need an empty margin of four modules.
    return { path, viewBox: `-4 -4 ${size + 8} ${size + 8}` };
  });
}
