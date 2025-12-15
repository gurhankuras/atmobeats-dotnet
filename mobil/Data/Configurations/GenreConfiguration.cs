
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mobil.Entities;

namespace mobil.Data.Configurations;

public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        // Table name
        builder.ToTable("genre");

        // Primary Key
        builder.HasKey(g => g.Id);

        // Id - Auto increment (IDENTITY)
        builder.Property(g => g.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("id");

        builder.Property(g => g.Key)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("key");

        builder.HasIndex(g => g.Key)
            .IsUnique();
        
        builder.Property(g => g.Seed)
            .HasMaxLength(100)
            .HasColumnName("seed");
        
        builder.Property(g => g.ParentGenreId)
            
            .HasColumnName("parent_genre_id");

        builder.HasOne(g => g.ParentGenre)
            .WithMany()
            .HasForeignKey(g => g.ParentGenreId)
            .HasConstraintName("fk_genre_parent_genre")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName("is_active");

        builder.Property(g => g.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(g => g.UpdatedAt)
            .IsRequired()
            .HasColumnName("updated_at");
    }
}

