using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendanceTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAndApplicationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UsernameNormalized = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LastLoginAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    FailedLoginAttempts = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                    table.CheckConstraint("CK_Admins_PasswordHash_Length", "length(\"PasswordHash\") > 0");
                    table.CheckConstraint("CK_Admins_Singleton", "\"Id\" = 1");
                    table.CheckConstraint("CK_Admins_Username_Length", "length(\"Username\") > 0 AND length(\"Username\") <= 50");
                    table.CheckConstraint("CK_Admins_UsernameNormalized_Length", "length(\"UsernameNormalized\") > 0 AND length(\"UsernameNormalized\") <= 50");
                });

            migrationBuilder.CreateTable(
                name: "ApplicationSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false),
                    InstitutionName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    InstitutionAddress = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    ContactInformation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    AttendanceThreshold = table.Column<int>(type: "INTEGER", nullable: false),
                    CompactTables = table.Column<bool>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSettings", x => x.Id);
                    table.CheckConstraint("CK_ApplicationSettings_Address_Length", "length(\"InstitutionAddress\") <= 250");
                    table.CheckConstraint("CK_ApplicationSettings_Contact_Length", "length(\"ContactInformation\") <= 200");
                    table.CheckConstraint("CK_ApplicationSettings_InstitutionName_Length", "length(\"InstitutionName\") > 0 AND length(\"InstitutionName\") <= 100");
                    table.CheckConstraint("CK_ApplicationSettings_Singleton", "\"Id\" = 1");
                    table.CheckConstraint("CK_ApplicationSettings_Threshold_Range", "\"AttendanceThreshold\" >= 1 AND \"AttendanceThreshold\" <= 100");
                });

            migrationBuilder.InsertData(
                table: "ApplicationSettings",
                columns: new[] { "Id", "AttendanceThreshold", "CompactTables", "ContactInformation", "InstitutionAddress", "InstitutionName", "UpdatedAt" },
                values: new object[] { 1, 75, false, null, null, "Your Institution", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_UsernameNormalized",
                table: "Admins",
                column: "UsernameNormalized",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "ApplicationSettings");
        }
    }
}
