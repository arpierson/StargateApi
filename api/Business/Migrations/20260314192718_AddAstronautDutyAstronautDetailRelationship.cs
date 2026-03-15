using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StargateAPI.Migrations
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute]

    /// <inheritdoc />
    public partial class AddAstronautDutyAstronautDetailRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentDutyTitle",
                table: "AstronautDetail");

            migrationBuilder.DropColumn(
                name: "CurrentRank",
                table: "AstronautDetail");

            migrationBuilder.AddColumn<int>(
                name: "CurrentDutyId",
                table: "AstronautDetail",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AstronautDetail_CurrentDutyId",
                table: "AstronautDetail",
                column: "CurrentDutyId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AstronautDetail_AstronautDuty_CurrentDutyId",
                table: "AstronautDetail",
                column: "CurrentDutyId",
                principalTable: "AstronautDuty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AstronautDetail_AstronautDuty_CurrentDutyId",
                table: "AstronautDetail");

            migrationBuilder.DropIndex(
                name: "IX_AstronautDetail_CurrentDutyId",
                table: "AstronautDetail");

            migrationBuilder.DropColumn(
                name: "CurrentDutyId",
                table: "AstronautDetail");

            migrationBuilder.AddColumn<string>(
                name: "CurrentDutyTitle",
                table: "AstronautDetail",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrentRank",
                table: "AstronautDetail",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
