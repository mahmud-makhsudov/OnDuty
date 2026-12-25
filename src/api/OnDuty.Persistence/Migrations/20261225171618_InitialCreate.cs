using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnDuty.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Restaurants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Slug = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                TimeZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                BufferBeforeMinutes = table.Column<int>(type: "integer", nullable: false),
                BufferAfterMinutes = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Restaurants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Managers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Area = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                PhoneNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                PhotoKey = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Managers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Managers_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ScheduleDrafts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                WeekStart = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduleDrafts", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScheduleDrafts_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Shifts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ManagerId = table.Column<Guid>(type: "uuid", nullable: false),
                RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Start = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                End = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shifts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Shifts_Managers_ManagerId",
                    column: x => x.ManagerId,
                    principalTable: "Managers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Shifts_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DraftShifts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceShiftId = table.Column<Guid>(type: "uuid", nullable: true),
                ManagerId = table.Column<Guid>(type: "uuid", nullable: false),
                RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Start = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                End = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                ScheduleDraftId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DraftShifts", x => x.Id);
                table.ForeignKey(
                    name: "FK_DraftShifts_Managers_ManagerId",
                    column: x => x.ManagerId,
                    principalTable: "Managers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DraftShifts_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DraftShifts_ScheduleDrafts_ScheduleDraftId",
                    column: x => x.ScheduleDraftId,
                    principalTable: "ScheduleDrafts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DraftShifts_ManagerId",
            table: "DraftShifts",
            column: "ManagerId");

        migrationBuilder.CreateIndex(
            name: "IX_DraftShifts_RestaurantId",
            table: "DraftShifts",
            column: "RestaurantId");

        migrationBuilder.CreateIndex(
            name: "IX_DraftShifts_ScheduleDraftId",
            table: "DraftShifts",
            column: "ScheduleDraftId");

        migrationBuilder.CreateIndex(
            name: "IX_Managers_RestaurantId",
            table: "Managers",
            column: "RestaurantId");

        migrationBuilder.CreateIndex(
            name: "IX_Restaurants_Slug",
            table: "Restaurants",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleDrafts_RestaurantId_WeekStart",
            table: "ScheduleDrafts",
            columns: new[] { "RestaurantId", "WeekStart" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_ManagerId",
            table: "Shifts",
            column: "ManagerId");

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_RestaurantId_Date",
            table: "Shifts",
            columns: new[] { "RestaurantId", "Date" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DraftShifts");

        migrationBuilder.DropTable(
            name: "Shifts");

        migrationBuilder.DropTable(
            name: "ScheduleDrafts");

        migrationBuilder.DropTable(
            name: "Managers");

        migrationBuilder.DropTable(
            name: "Restaurants");
    }
}
