using InterviewDesk.Domain.Tickets;
using InterviewDesk.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InterviewDesk.Infrastructure.Persistence.Configurations;

internal sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.HasKey(ticket => ticket.Id);

        builder.Property(ticket => ticket.Number)
            .HasConversion(
                number => number.Value,
                value => new TicketNumber(value))
            .HasMaxLength(TicketNumber.MaxLength)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(ticket => ticket.Title)
            .HasMaxLength(Ticket.TitleMaxLength)
            .IsRequired();

        builder.Property(ticket => ticket.Description)
            .HasMaxLength(Ticket.DescriptionMaxLength)
            .IsRequired();

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion()
            .IsRequired();

        builder.HasIndex(ticket => ticket.Number)
            .IsUnique();

        builder.HasIndex(ticket => new { ticket.Status, ticket.CreatedAtUtc });

        builder.HasOne<TicketCategory>()
            .WithMany()
            .HasForeignKey(ticket => ticket.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(ticket => ticket.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(ticket => ticket.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ticket => ticket.Comments)
            .WithOne()
            .HasForeignKey(comment => comment.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(ticket => ticket.Comments)
            .HasField("_comments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
