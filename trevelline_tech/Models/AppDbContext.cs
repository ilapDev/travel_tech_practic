using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace trevelline_tech.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Benefit> Benefits { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Companymedium> Companymedia { get; set; }

    public virtual DbSet<Contactsrequest> Contactsrequests { get; set; }

    public virtual DbSet<Devdirection> Devdirections { get; set; }

    public virtual DbSet<Devdirectionscategory> Devdirectionscategories { get; set; }

    public virtual DbSet<Hero> Heroes { get; set; }

    public virtual DbSet<Herostat> Herostats { get; set; }

    public virtual DbSet<Herosubtitle> Herosubtitles { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Office> Offices { get; set; }

    public virtual DbSet<Productstimeline> Productstimelines { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Usersrole> Usersroles { get; set; }

    public virtual DbSet<Vacancy> Vacancies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=trevel_tech;user=root;password=211103",
                ServerVersion.Parse("8.0.31-mysql"));
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb3_general_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<Benefit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("benefits");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(500);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("clients");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LogoUrl).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Companymedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("companymedia");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Media).HasMaxLength(150);
        });

        modelBuilder.Entity<Contactsrequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("contactsrequests");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(45);
            entity.Property(e => e.Message).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Devdirection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("devdirections");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnType("mediumtext");
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasMany(d => d.DevelopmentDirectionsCategories).WithMany(p => p.DevelopmentDirections)
                .UsingEntity<Dictionary<string, object>>(
                    "Devdirectionsall",
                    r => r.HasOne<Devdirectionscategory>().WithMany()
                        .HasForeignKey("DevelopmentDirectionsCategoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_development_directions_has_development_directions_category1"),
                    l => l.HasOne<Devdirection>().WithMany()
                        .HasForeignKey("DevelopmentDirectionsId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_development_directions_has_development_directions_category"),
                    j =>
                    {
                        j.HasKey("DevelopmentDirectionsId", "DevelopmentDirectionsCategoryId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("devdirectionsall");
                        j.HasIndex(new[] { "DevelopmentDirectionsCategoryId" }, "fk_development_directions_has_development_directions_catego_idx");
                        j.HasIndex(new[] { "DevelopmentDirectionsId" }, "fk_development_directions_has_development_directions_catego_idx1");
                        j.IndexerProperty<int>("DevelopmentDirectionsId").HasColumnName("development_directions_id");
                        j.IndexerProperty<int>("DevelopmentDirectionsCategoryId").HasColumnName("development_directions_category_id");
                    });
        });

        modelBuilder.Entity<Devdirectionscategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("devdirectionscategory");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasMaxLength(45);
        });

        modelBuilder.Entity<Hero>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hero");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasMaxLength(150);
        });

        modelBuilder.Entity<Herostat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("herostats");

            entity.HasIndex(e => e.HeroId, "fk_HeroStats_Hero1_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HeroId).HasColumnName("Hero_id");
            entity.Property(e => e.Label).HasMaxLength(50);
            entity.Property(e => e.Value).HasMaxLength(50);

            entity.HasOne(d => d.Hero).WithMany(p => p.Herostats)
                .HasForeignKey(d => d.HeroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_HeroStats_Hero1");
        });

        modelBuilder.Entity<Herosubtitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("herosubtitle");

            entity.HasIndex(e => e.HeroId, "fk_herosubtitle_hero_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HeroId).HasColumnName("hero_id");
            entity.Property(e => e.Text)
                .HasMaxLength(100)
                .HasColumnName("text");

            entity.HasOne(d => d.Hero).WithMany(p => p.Herosubtitles)
                .HasForeignKey(d => d.HeroId)
                .HasConstraintName("fk_herosubtitle_hero");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("location");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Office>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("offices");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PhotoUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Productstimeline>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productstimeline");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(45);
            entity.Property(e => e.Year).HasColumnType("year");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("team");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.LinkedinUrl).HasMaxLength(255);
            entity.Property(e => e.PhotoUrl).HasMaxLength(100);
            entity.Property(e => e.Position).HasMaxLength(45);
            entity.Property(e => e.TelegramUrl).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.UsersRoleId, "fk_Users_UsersRole1_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login).HasMaxLength(45);
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.UsersRoleId).HasColumnName("UsersRole_id");

            entity.HasOne(d => d.UsersRole).WithMany(p => p.Users)
                .HasForeignKey(d => d.UsersRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Users_UsersRole1");
        });

        modelBuilder.Entity<Usersrole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usersrole");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasMaxLength(45);
        });

        modelBuilder.Entity<Vacancy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("vacancies");

            entity.HasIndex(e => e.LocationId, "fk_vacancies_location1_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.VacancyUrl).HasMaxLength(200);

            entity.HasOne(d => d.Location).WithMany(p => p.Vacancies)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vacancies_location1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
