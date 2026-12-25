import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, CodeBlock } from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { indentJson } from '@alvorpay/shared/utilities';
import { ApiExchange, isSuccess } from '../api-exchange';

const TEXTS = defineTranslations({
  pt: {
    status: 'Estado HTTP',
    duration: 'Duração',
    milliseconds: (value: string) => `${value} ms`,
    at: 'Data',
    traceId: 'ID de rastreio',
    request: 'Pedido',
    response: 'Resposta',
  },
  en: {
    status: 'HTTP status',
    duration: 'Duration',
    milliseconds: (value) => `${value} ms`,
    at: 'Date',
    traceId: 'Trace ID',
    request: 'Request',
    response: 'Response',
  },
});

/** A request and its answer, laid out as HTTP messages. */
@Component({
  selector: 'dt-exchange',
  imports: [Badge, CodeBlock],
  templateUrl: './exchange.html',
  styleUrl: './exchange.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Exchange {
  readonly exchange = input.required<ApiExchange>();
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly format = inject(Formatter);
  protected readonly success = computed(() => isSuccess(this.exchange()));
  protected readonly request = computed(() => {
    const { method, path, requestHeaders, requestBody } = this.exchange();
    return message(`${method} ${path}`, requestHeaders, requestBody);
  });
  protected readonly response = computed(() => {
    const { status, responseHeaders, responseBody } = this.exchange();
    return message(`HTTP ${status}`, responseHeaders, responseBody);
  });
}

function message(
  firstLine: string,
  headers: Readonly<Record<string, string>>,
  body: string | null,
): string {
  const head = [firstLine, ...Object.entries(headers).map(([name, value]) => `${name}: ${value}`)];
  return [head.join('\n'), ...(body ? [indentJson(body)] : [])].join('\n\n');
}
