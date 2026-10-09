using System;
using COMP2139_ICE.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace COMP2139_ICE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261009090000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "9.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63)
            .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        modelBuilder.Entity("COMP2139_ICE.Models.Project", b =>
        {
            b.Property<int>("ProjectId")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
            b.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.Property<string>("Description").IsRequired().HasMaxLength(1000).HasColumnType("character varying(1000)");
            b.Property<DateTime?>("StartDate").HasColumnType("date");
            b.Property<DateTime?>("EndDate").HasColumnType("date");
            b.Property<string>("Status").HasMaxLength(50).HasColumnType("character varying(50)");
            b.HasKey("ProjectId");
            b.ToTable("Projects");
        });
    }
}
