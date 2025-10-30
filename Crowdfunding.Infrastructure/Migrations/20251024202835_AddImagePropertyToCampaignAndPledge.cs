using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crowdfunding.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePropertyToCampaignAndPledge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Pledges",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Image",
                table: "Pledges");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "Campaigns");
        }
    }
}
