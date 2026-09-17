using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendanceTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStringLengthCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_ClassName_Length",
                table: "Students",
                sql: "length(\"ClassName\") > 0 AND length(\"ClassName\") <= 50");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_Email_Length",
                table: "Students",
                sql: "length(\"Email\") <= 256");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_FirstName_Length",
                table: "Students",
                sql: "length(\"FirstName\") > 0 AND length(\"FirstName\") <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_LastName_Length",
                table: "Students",
                sql: "length(\"LastName\") > 0 AND length(\"LastName\") <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_PhoneNumber_Length",
                table: "Students",
                sql: "length(\"PhoneNumber\") <= 20");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_Section_Length",
                table: "Students",
                sql: "length(\"Section\") > 0 AND length(\"Section\") <= 50");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Students_StudentCode_Length",
                table: "Students",
                sql: "length(\"StudentCode\") > 0 AND length(\"StudentCode\") <= 32");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AttendanceRecords_Remarks_Length",
                table: "AttendanceRecords",
                sql: "length(\"Remarks\") <= 500");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_ClassName_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_Email_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_FirstName_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_LastName_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_PhoneNumber_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_Section_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Students_StudentCode_Length",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_AttendanceRecords_Remarks_Length",
                table: "AttendanceRecords");
        }
    }
}
