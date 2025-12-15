using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mobil.Entities;

namespace mobil.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table name
        builder.ToTable("app_user");

        // Primary Key
        builder.HasKey(u => u.Id);

        // Id - Auto increment (IDENTITY)
        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();

        // Username - unique, not null, max length 150, column name: username
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("username");

        builder.HasIndex(u => u.Username)
            .IsUnique();

        // IsActive - not null, default true, column name: is_active
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName("is_active");

        // FirstName - nullable, max length 100, column name: first_name
        builder.Property(u => u.FirstName)
            .IsRequired(false)
            .HasMaxLength(100)
            .HasColumnName("first_name");

        // LastName - nullable, max length 100, column name: last_name
        builder.Property(u => u.LastName)
            .IsRequired(false)
            .HasMaxLength(100)
            .HasColumnName("last_name");

        // Email - nullable, max length 254, column name: email
        builder.Property(u => u.Email)
            .IsRequired(false)
            .HasMaxLength(254)
            .HasColumnName("email");

        // CountryCode - nullable, max length 4, column name: country_code
        builder.Property(u => u.CountryCode)
            .IsRequired(false)
            .HasMaxLength(4)
            .HasColumnName("country_code");

        // PhoneNumber - nullable, max length 15, column name: phone_number
        builder.Property(u => u.PhoneNumber)
            .IsRequired(false)
            .HasMaxLength(15)
            .HasColumnName("phone_number");

        // PhoneE164 - not mapped to database (Transient)
        builder.Ignore(u => u.PhoneE164);
    }
}

