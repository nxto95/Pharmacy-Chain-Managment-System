
using Application.Identity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Application.Identity.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(user => user.Id);

            builder.HasIndex(user => user.Email).IsUnique();
            builder.HasIndex(user => user.Username).IsUnique();

            builder.Property(user => user.Id).ValueGeneratedNever();
            builder.Property(user => user.Email).HasColumnType("VARCHAR(255)").HasMaxLength(255);
            builder.Property(user => user.PasswordHash).HasColumnType("VARCHAR(255)").HasMaxLength(255);
            builder.Property(user => user.Username).HasColumnType("VARCHAR(55)").HasMaxLength(55);
            builder.Property(user => user.CreatedAt).ValueGeneratedNever();
            builder.Property(user => user.IsDeleted).HasDefaultValue(false);
        }
    }
}