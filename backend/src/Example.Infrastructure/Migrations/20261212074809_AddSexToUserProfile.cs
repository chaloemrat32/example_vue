using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Example.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSexToUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "user_profiles");

            migrationBuilder.AddColumn<string>(
                name: "Sex",
                table: "user_profiles",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sex",
                table: "user_profiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "user_profiles",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
