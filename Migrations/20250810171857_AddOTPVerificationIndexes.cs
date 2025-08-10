using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OTPGenerationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddOTPVerificationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OTPRecords_Destination_IsUsed_ExpiresAt",
                table: "OTPRecords");

            migrationBuilder.CreateIndex(
                name: "IX_OTPRecords_Cleanup",
                table: "OTPRecords",
                columns: new[] { "IsUsed", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_OTPRecords_Verification",
                table: "OTPRecords",
                columns: new[] { "Destination", "OTPCode", "IsUsed", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OTPRecords_Cleanup",
                table: "OTPRecords");

            migrationBuilder.DropIndex(
                name: "IX_OTPRecords_Verification",
                table: "OTPRecords");

            migrationBuilder.CreateIndex(
                name: "IX_OTPRecords_Destination_IsUsed_ExpiresAt",
                table: "OTPRecords",
                columns: new[] { "Destination", "IsUsed", "ExpiresAt" });
        }
    }
}
