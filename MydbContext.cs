using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProyectoPoWBackend.Models;

namespace ProyectoPoWBackend;

public partial class MydbContext : DbContext
{
    public MydbContext()
    {
    }

    public MydbContext(DbContextOptions<MydbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Playlist> Playlists { get; set; }

    public virtual DbSet<Response> Responses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("User Id=root;Host=localhost;Database=mydb;Password=3621;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.IdComment);

            entity.ToTable("comment", "mydb");

            entity.HasOne(d => d.Movie).WithMany(p => p.Comments)
                .HasForeignKey(d => d.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Comment_Movie1");

            entity.HasOne(d => d.Responses).WithMany(p => p.Comments)
                .HasForeignKey(d => d.ResponsesId)
                .HasConstraintName("fk_Comment_Response1");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Comment_User1");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.IdMovie);

            entity.ToTable("movie", "mydb");

            entity.Property(e => e.CoverPath)
                .HasMaxLength(45)
                .HasColumnType("varchar");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnType("varchar");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist);

            entity.ToTable("playlist", "mydb");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(45)
                .HasColumnType("varchar");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnType("varchar");

            entity.HasOne(d => d.Movies).WithMany(p => p.Playlists)
                .HasForeignKey(d => d.MoviesId)
                .HasConstraintName("fk_Playlist_Movie1");
        });

        modelBuilder.Entity<Response>(entity =>
        {
            entity.HasKey(e => e.IdResponse);

            entity.ToTable("response", "mydb");

            entity.HasOne(d => d.User).WithMany(p => p.Responses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Response_User1");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole);

            entity.ToTable("role", "mydb");

            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnType("varchar");
            entity.Property(e => e.Permissions).HasColumnType("set");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);

            entity.ToTable("user", "mydb");

            entity.Property(e => e.Active).HasDefaultValueSql("1");
            entity.Property(e => e.Created).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnType("varchar");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnType("varchar");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(100)
                .HasColumnType("varchar");

            entity.HasOne(d => d.Playlists).WithMany(p => p.Users)
                .HasForeignKey(d => d.PlaylistsId)
                .HasConstraintName("fk_User_Playlist1");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_User_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
