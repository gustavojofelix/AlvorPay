using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;

internal sealed class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable("inbox_messages");
        builder.HasKey(message => new { message.Consumer, message.MessageId }).HasName("pk_inbox_messages");
        builder.Property(message => message.Consumer).HasColumnName("consumer").HasMaxLength(200);
        builder.Property(message => message.MessageId).HasColumnName("message_id");
        builder.Property(message => message.ProcessedAt).HasColumnName("processed_at");
    }
}
