using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SenderId)
                   .IsRequired()
                   .HasMaxLength(450);

            builder.Property(x => x.ReceiverId)
                   .IsRequired()
                   .HasMaxLength(450);

            builder.Property(x => x.Content)
                   .IsRequired()
                   .HasMaxLength(2000);

            builder.Property(x => x.IsSeen)
                   .HasDefaultValue(false);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasOne(x => x.Conversation)
                   .WithMany(x => x.Messages)
                   .HasForeignKey(x => x.ConversationId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ConversationId);

            builder.HasIndex(x => x.SenderId);

            builder.HasIndex(x => x.ReceiverId);

            builder.HasIndex(x => new
            {
                x.ReceiverId,
                x.IsSeen
            });
        }
    }
}
