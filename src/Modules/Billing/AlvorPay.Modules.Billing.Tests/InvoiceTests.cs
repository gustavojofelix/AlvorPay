using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Tests;

public sealed class InvoiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 1, 15);

    [Fact]
    public void Totals_are_the_exact_sum_of_the_lines()
    {
        Invoice invoice = Draft();

        Assert.True(invoice.AddLine("Plan", 1, 150000, 24000, Now).IsSuccess);
        Assert.True(invoice.AddLine("Setup", 3, 333, 1, Now).IsSuccess);

        Assert.Equal(150999, invoice.NetMinorUnits);
        Assert.Equal(24001, invoice.TaxMinorUnits);
        Assert.Equal(175000, invoice.TotalMinorUnits);
    }

    [Theory]
    [InlineData(" ", 1, 1, 0)]
    [InlineData("Line", 0, 1, 0)]
    [InlineData("Line", 1, -1, 0)]
    [InlineData("Line", 1, 1, -1)]
    [InlineData("Line", 1_000_000, Plan.MaxAmount, 0)]
    public void Invalid_lines_are_refused(string description, int quantity, long price, long tax) =>
        Assert.Equal(BillingErrors.InvalidLine, Draft().AddLine(description, quantity, price, tax, Now).Error);

    [Fact]
    public void An_invoice_needs_a_line_and_a_due_date_that_is_not_over()
    {
        Invoice invoice = Draft();
        Assert.Equal(BillingErrors.InvoiceIncomplete, invoice.CanIssue(Today, Today).Error);
        invoice.AddLine("Plan", 1, 1, 0, Now);

        Assert.Equal(BillingErrors.InvoiceIncomplete, invoice.CanIssue(Today.AddDays(-1), Today).Error);
        Assert.True(invoice.CanIssue(Today, Today).IsSuccess);
    }

    [Fact]
    public void An_issued_invoice_can_only_be_paid_or_cancelled()
    {
        Invoice invoice = Draft();
        invoice.AddLine("Plan", 1, 1, 0, Now);
        Assert.Equal(BillingErrors.InvoiceNotIssued, invoice.MarkPaid("BANK-1", "user:1", Now).Error);
        invoice.Issue("2026-000001", Today, "user:1", Now);

        Assert.Equal(BillingErrors.InvoiceNotDraft, invoice.AddLine("More", 1, 1, 0, Now).Error);
        Assert.Equal(BillingErrors.InvalidNote, invoice.MarkPaid(" ", "user:1", Now).Error);
        Assert.True(invoice.MarkPaid("BANK-1", "user:1", Now).IsSuccess);
        Assert.Equal(BillingErrors.InvoiceNotCancellable, invoice.Cancel("Mistake", "user:1", Now).Error);
        Assert.Equal(
            [InvoiceStatus.Draft, InvoiceStatus.Issued, InvoiceStatus.Paid],
            invoice.Events.Select(change => change.ToStatus));
    }

    private static Invoice Draft() =>
        Invoice.Draft(Guid.NewGuid(), null, Today, Today.AddMonths(1), "user:1", Now).Value;
}
