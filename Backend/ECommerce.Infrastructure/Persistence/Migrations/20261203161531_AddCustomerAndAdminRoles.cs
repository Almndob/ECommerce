
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Persistence.Migrations
{
    public partial class AddCustomerAndAdminRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed Customer Role
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[]
                {
                    "Id",
                    "Name",
                    "NormalizedName",
                    "ConcurrencyStamp"
                },
                values: new object[]
                {
                    "11111111-1111-1111-1111-111111111111",
                    "Customer",
                    "CUSTOMER",
                    "22222222-2222-2222-2222-222222222222"
                }
            );

            // Seed Admin Role
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[]
                {
                    "Id",
                    "Name",
                    "NormalizedName",
                    "ConcurrencyStamp"
                },
                values: new object[]
                {
                    "33333333-3333-3333-3333-333333333333",
                    "Admin",
                    "ADMIN",
                    "44444444-4444-4444-4444-444444444444"
                }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111"
            );

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333"
            );
        }
    }
}
