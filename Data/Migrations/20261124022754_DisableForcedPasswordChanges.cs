using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendanceTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class DisableForcedPasswordChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Clear only the seeded demo flags. No passwords, usernames or student links are changed.
            migrationBuilder.Sql(@"
UPDATE ""Admins""
SET ""MustChangePassword"" = 0
WHERE ""UsernameNormalized"" = 'ADMIN';

UPDATE ""StudentAccounts""
SET ""MustChangePassword"" = 0
WHERE ""UsernameNormalized"" = 'STUDENT';
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
UPDATE ""Admins""
SET ""MustChangePassword"" = 1
WHERE ""UsernameNormalized"" = 'ADMIN';

UPDATE ""StudentAccounts""
SET ""MustChangePassword"" = 1
WHERE ""UsernameNormalized"" = 'STUDENT';
");
        }
    }
}
