
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScpPortal.Domain.Entities;

namespace ScpPortal.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .ValueGeneratedOnAdd();

        builder.Property(user => user.Email)
            .IsRequired()
            .HasColumnType("text");

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.Password)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(user => user.FirstName)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(user => user.LastName)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(user => user.FullName)
            .HasColumnType("text");

        builder.Property(user => user.IsSuperAdmin)
            .HasDefaultValue(false);

        builder.Property(user => user.IsAdmin)
            .HasDefaultValue(false);

        builder.Property(user => user.PasswordResetToken)
            .HasColumnType("text");

        builder.Property(user => user.PasswordResetTokenExpiresAt);

        builder.Property(user => user.EmailProofToken)
            .HasColumnType("text");

        builder.Property(user => user.EmailProofTokenExpiresAt);

        builder.Property(user => user.UserImage)
            .HasColumnType("text");

        builder.Property(user => user.JobTitle)
            .HasColumnType("text");

        builder.Property(user => user.Department)
            .HasColumnType("text");

        builder.Property(user => user.Location)
            .HasColumnType("text");

        builder.Property(user => user.PhoneNumber)
            .HasColumnType("text");

        builder.Property(user => user.Extension)
            .HasColumnType("text");

        builder.Property(user => user.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(user => user.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
