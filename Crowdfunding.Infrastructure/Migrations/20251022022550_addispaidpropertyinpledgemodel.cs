using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crowdfunding.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addispaidpropertyinpledgemodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Pledges",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PaymentIntentId",
                table: "Pledges",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Pledges");

            migrationBuilder.DropColumn(
                name: "PaymentIntentId",
                table: "Pledges");
        }
    }
}
