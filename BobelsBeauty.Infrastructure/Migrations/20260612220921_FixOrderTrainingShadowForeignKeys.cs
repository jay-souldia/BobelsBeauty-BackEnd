using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BobelsBeauty.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixOrderTrainingShadowForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders_OrderId1",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingDates_Trainings_TrainingId1",
                table: "TrainingDates");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingRequests_Trainings_TrainingId1",
                table: "TrainingRequests");

            migrationBuilder.DropIndex(
                name: "IX_TrainingRequests_TrainingId1",
                table: "TrainingRequests");

            migrationBuilder.DropIndex(
                name: "IX_TrainingDates_TrainingId1",
                table: "TrainingDates");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_OrderId1",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "TrainingId1",
                table: "TrainingRequests");

            migrationBuilder.DropColumn(
                name: "TrainingId1",
                table: "TrainingDates");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                table: "OrderItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TrainingId1",
                table: "TrainingRequests",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<Guid>(
                name: "TrainingId1",
                table: "TrainingDates",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<Guid>(
                name: "OrderId1",
                table: "OrderItems",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRequests_TrainingId1",
                table: "TrainingRequests",
                column: "TrainingId1");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingDates_TrainingId1",
                table: "TrainingDates",
                column: "TrainingId1");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId1",
                table: "OrderItems",
                column: "OrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId1",
                table: "OrderItems",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingDates_Trainings_TrainingId1",
                table: "TrainingDates",
                column: "TrainingId1",
                principalTable: "Trainings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingRequests_Trainings_TrainingId1",
                table: "TrainingRequests",
                column: "TrainingId1",
                principalTable: "Trainings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
