using CardDb.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CardDb.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Card> Cards => Set<Card>();
    public DbSet<YugiohCardDetail> YugiohCardDetails => Set<YugiohCardDetail>();
    public DbSet<CardSet> CardSets => Set<CardSet>();
    public DbSet<CardPrint> CardPrints => Set<CardPrint>();
    public DbSet<UserCard> UserCards => Set<UserCard>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Card>(entity =>
        {
            entity.HasKey(card => card.Id);
            entity.Property(card => card.Name).HasMaxLength(256).IsRequired();
            entity.Property(card => card.ExternalId).HasMaxLength(64).IsRequired();
            entity.Property(card => card.Description).HasMaxLength(4096);
            entity.Property(card => card.ImageUrl).HasMaxLength(1024);
            entity.Property(card => card.SourceUrl).HasMaxLength(1024);
            entity.HasIndex(card => new { card.GameType, card.ExternalId }).IsUnique();
            entity.HasIndex(card => new { card.GameType, card.Name });
            entity.HasOne(card => card.YugiohDetails)
                .WithOne(details => details.Card)
                .HasForeignKey<YugiohCardDetail>(details => details.CardId);
        });

        builder.Entity<YugiohCardDetail>(entity =>
        {
            entity.HasKey(details => details.CardId);
            entity.Property(details => details.Type).HasMaxLength(128).IsRequired();
            entity.Property(details => details.FrameType).HasMaxLength(64).IsRequired();
            entity.Property(details => details.Race).HasMaxLength(64).IsRequired();
            entity.Property(details => details.Attribute).HasMaxLength(32);
            entity.Property(details => details.LinkMarkers).HasMaxLength(128);
            entity.Property(details => details.Archetype).HasMaxLength(128);
        });

        builder.Entity<CardSet>(entity =>
        {
            entity.HasKey(set => set.Id);
            entity.Property(set => set.Name).HasMaxLength(256).IsRequired();
            entity.Property(set => set.Code).HasMaxLength(32).IsRequired();
            entity.HasIndex(set => new { set.GameType, set.Code }).IsUnique();
        });

        builder.Entity<CardPrint>(entity =>
        {
            entity.HasKey(print => print.Id);
            entity.HasOne(print => print.Card)
                .WithMany(card => card.Prints)
                .HasForeignKey(print => print.CardId);
            entity.HasOne(print => print.CardSet)
                .WithMany(set => set.Prints)
                .HasForeignKey(print => print.CardSetId);
        });

        builder.Entity<UserCard>(entity =>
        {
            entity.HasKey(userCard => userCard.Id);
            entity.Property(userCard => userCard.UserId).HasMaxLength(128).IsRequired();
            entity.HasIndex(userCard => new { userCard.UserId, userCard.CardId, userCard.CardPrintId }).IsUnique();
            entity.HasOne(userCard => userCard.Card)
                .WithMany()
                .HasForeignKey(userCard => userCard.CardId);
            entity.HasOne(userCard => userCard.CardSet)
                .WithMany()
                .HasForeignKey(userCard => userCard.CardSetId);
            entity.HasOne(userCard => userCard.CardPrint)
                .WithMany()
                .HasForeignKey(userCard => userCard.CardPrintId);
        });
    }
}
