using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
namespace Fleet.Care.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
public static class ModelBuilderExtensions
{
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        builder.Entity<User>().ToTable("iam_users");
        builder.Entity<User>().HasKey(x => x.Id);
        builder.Entity<User>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<User>().Property(x => x.Username).IsRequired().HasMaxLength(200);
        builder.Entity<User>().HasIndex(x => x.Username).IsUnique();
        builder.Entity<User>().Property(x => x.PasswordHash).IsRequired().HasMaxLength(200);
        builder.Entity<User>().Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Entity<User>().Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Entity<User>().Property(x => x.Role).IsRequired().HasMaxLength(50);
        builder.Entity<User>().Property(x => x.IsActive).IsRequired();
        builder.Entity<User>().Property(x => x.CreatedAt).IsRequired();
        builder.Entity<User>().Property(x => x.UpdatedAt).IsRequired();

        builder.Entity<PasswordResetToken>().ToTable("iam_password_reset_tokens");
        builder.Entity<PasswordResetToken>().HasKey(x => x.Id);
        builder.Entity<PasswordResetToken>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<PasswordResetToken>().Property(x => x.TokenHash).IsRequired().HasMaxLength(64);
        builder.Entity<PasswordResetToken>().HasIndex(x => x.TokenHash).IsUnique();
        builder.Entity<PasswordResetToken>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
