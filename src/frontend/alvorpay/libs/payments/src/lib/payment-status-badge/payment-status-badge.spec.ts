import { TestBed } from '@angular/core/testing';
import { I18n } from '@alvorpay/shared/services';
import { PAYMENT_STATUSES } from '../payment';
import { PaymentStatusBadge } from './payment-status-badge';

describe('PaymentStatusBadge', () => {
  it('names every status in words, with an icon', () => {
    TestBed.inject(I18n).choose('en');
    const fixture = TestBed.createComponent(PaymentStatusBadge);
    const texts = PAYMENT_STATUSES.map((status) => {
      fixture.componentRef.setInput('status', status);
      fixture.detectChanges();
      expect(fixture.nativeElement.querySelector('svg')).not.toBeNull();
      return fixture.nativeElement.textContent.trim();
    });
    expect(new Set(texts).size).toBe(PAYMENT_STATUSES.length);
    expect(texts).toContain('Processing');
  });
});
