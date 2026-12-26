import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, Tone } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { I18n } from '@alvorpay/shared/services';
import { STATUS_NAMES, StatusKind } from './status-names';

interface Look {
  readonly tone: Tone;
  readonly icon: IconName;
}

const GOOD: Look = { tone: 'success', icon: 'success' };
const WAITING: Look = { tone: 'warning', icon: 'waiting' };
const BAD: Look = { tone: 'danger', icon: 'error' };
const OVER: Look = { tone: 'neutral', icon: 'cancelled' };

const LOOKS: Readonly<Record<StatusKind, Readonly<Record<string, Look>>>> = {
  verification: { NOT_SUBMITTED: OVER, SUBMITTED: WAITING, VERIFIED: GOOD, REJECTED: BAD },
  application: { ACTIVE: GOOD, DISABLED: OVER },
  user: { INVITED: WAITING, ACTIVE: GOOD, DISABLED: OVER },
  delivery: { PENDING: WAITING, DELIVERED: GOOD, DEAD: BAD, CANCELLED: OVER },
  batch: { PENDING: WAITING, COMPLETED: GOOD, FAILED: BAD, SUPERSEDED: OVER },
  subscription: { ACTIVE: GOOD, CANCELLED: OVER },
  invoice: {
    DRAFT: { tone: 'neutral', icon: 'info' },
    ISSUED: WAITING,
    PAID: GOOD,
    VOID: OVER,
  },
  health: { HEALTHY: GOOD, DEGRADED: WAITING, DOWN: BAD, UNKNOWN: OVER },
};

/** The status of anything that staff manage. */
@Component({
  selector: 'adm-status-badge',
  imports: [Badge],
  templateUrl: './status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatusBadge {
  /** What has the status, because the same word can mean different things. */
  readonly kind = input.required<StatusKind>();
  readonly status = input.required<string>();
  private readonly names = inject(I18n).texts(STATUS_NAMES);
  protected readonly look = computed(() => LOOKS[this.kind()][this.status()] ?? OVER);
  protected readonly name = computed(() => {
    const names: Readonly<Record<string, string>> = this.names()[this.kind()];
    return names[this.status()] ?? this.status();
  });
}
