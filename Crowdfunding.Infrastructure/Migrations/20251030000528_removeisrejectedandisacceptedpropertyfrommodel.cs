using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crowdfunding.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removeisrejectedandisacceptedpropertyfrommodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "Campaigns");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Campaigns",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "Campaigns",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
