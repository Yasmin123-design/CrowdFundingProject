using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crowdfunding.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addisrejectproprtyincampaignmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "Campaigns",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "Campaigns");
        }
    }
}
