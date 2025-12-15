using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mobil.Entities;

namespace mobil.Data.Configurations;

public class GenreTranslationConfiguration : IEntityTypeConfiguration<GenreTranslation>
{
    public void Configure(EntityTypeBuilder<GenreTranslation> builder)
    {
        // Table name
        builder.ToTable("genre_translation");

        // Primary Key
        builder.HasKey(g => g.Id);

        // Id - Auto increment (IDENTITY)
        builder.Property(g => g.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("id");

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("name");
        
        builder.Property(g => g.LanguageCode)
            .IsRequired()
            .HasMaxLength(5)
            .HasColumnName("language_code");
        
        builder.Property(g => g.Description)
            .HasMaxLength(100)
            .HasColumnName("description");
        
        builder.Property(g => g.GenreId)
            .IsRequired()
            .HasColumnName("genre_id");

        builder.HasOne(g => g.Genre)
            .WithMany()
            .HasForeignKey(g => g.GenreId)
            .HasConstraintName("fk_genre_translation_genre")
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(g => new { g.GenreId, g.LanguageCode })
            .IsUnique();

        builder.Property(g => g.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(g => g.UpdatedAt)
            .IsRequired()
            .HasColumnName("updated_at");
    }
}