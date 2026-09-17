using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;
using StudentAttendanceTracker.Models;

#nullable disable

namespace StudentAttendanceTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentAccountsAndRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "Admins",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "StudentAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StudentId = table.Column<int>(type: "INTEGER", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UsernameNormalized = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    MustChangePassword = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LastLoginAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    FailedLoginAttempts = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAccounts", x => x.Id);
                    table.CheckConstraint("CK_StudentAccounts_PasswordHash_Length", "length(\"PasswordHash\") > 0");
                    table.CheckConstraint("CK_StudentAccounts_StudentId_Positive", "\"StudentId\" > 0");
                    table.CheckConstraint("CK_StudentAccounts_Username_Length", "length(\"Username\") > 0 AND length(\"Username\") <= 50");
                    table.CheckConstraint("CK_StudentAccounts_UsernameNormalized_Length", "length(\"UsernameNormalized\") > 0 AND length(\"UsernameNormalized\") <= 50");
                    table.ForeignKey(
                        name: "FK_StudentAccounts_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentAccounts_StudentId",
                table: "StudentAccounts",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAccounts_UsernameNormalized",
                table: "StudentAccounts",
                column: "UsernameNormalized",
                unique: true);

            // Development/demo credentials only. Both rows are flagged for a forced
            // password change on first sign-in. Existing student data is never modified.
            var adminHash = new PasswordHasher<Admin>()
                .HashPassword(new Admin(), Admin.DemoPassword);
            var studentHash = new PasswordHasher<StudentAccount>()
                .HashPassword(new StudentAccount(), StudentAccount.DemoPassword);
            var seededAt = "2026-11-24 00:00:00+00:00";

            migrationBuilder.Sql($@"
UPDATE ""Admins""
SET ""Username"" = '{Admin.DemoUsername}',
    ""UsernameNormalized"" = '{Admin.DemoUsername.ToUpperInvariant()}',
    ""PasswordHash"" = '{adminHash}',
    ""UpdatedAt"" = '{seededAt}',
    ""FailedLoginAttempts"" = 0,
    ""LockoutEnd"" = NULL,
    ""MustChangePassword"" = 1
WHERE ""Id"" = 1;

INSERT INTO ""Admins""
    (""Id"", ""Username"", ""UsernameNormalized"", ""PasswordHash"", ""CreatedAt"",
     ""UpdatedAt"", ""LastLoginAt"", ""FailedLoginAttempts"", ""LockoutEnd"", ""MustChangePassword"")
SELECT 1, '{Admin.DemoUsername}', '{Admin.DemoUsername.ToUpperInvariant()}', '{adminHash}',
       '{seededAt}', NULL, NULL, 0, NULL, 1
WHERE NOT EXISTS (SELECT 1 FROM ""Admins"" WHERE ""Id"" = 1);

INSERT INTO ""Students""
    (""StudentCode"", ""FirstName"", ""LastName"", ""ClassName"", ""Section"",
     ""EnrollmentDate"", ""IsActive"", ""CreatedAt"")
SELECT '{StudentAccount.DemoStudentCode}', 'Demo', 'Student', 'Demo', 'A',
       '2026-01-01', 1, '{seededAt}'
WHERE NOT EXISTS (SELECT 1 FROM ""Students"" WHERE ""StudentCode"" = '{StudentAccount.DemoStudentCode}');

INSERT INTO ""StudentAccounts""
    (""StudentId"", ""Username"", ""UsernameNormalized"", ""PasswordHash"", ""IsActive"",
     ""MustChangePassword"", ""CreatedAt"", ""UpdatedAt"", ""LastLoginAt"",
     ""FailedLoginAttempts"", ""LockoutEnd"")
SELECT s.""Id"", '{StudentAccount.DemoUsername}', '{StudentAccount.DemoUsername.ToUpperInvariant()}',
       '{studentHash}', 1, 1, '{seededAt}', NULL, NULL, 0, NULL
FROM ""Students"" s
WHERE s.""StudentCode"" = '{StudentAccount.DemoStudentCode}'
  AND NOT EXISTS (SELECT 1 FROM ""StudentAccounts"" a WHERE a.""StudentId"" = s.""Id"")
  AND NOT EXISTS (SELECT 1 FROM ""StudentAccounts"" a
                  WHERE a.""UsernameNormalized"" = '{StudentAccount.DemoUsername.ToUpperInvariant()}');
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentAccounts");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "Admins");
        }
    }
}
