using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //add seeding data for customer
            migrationBuilder.InsertData(
                table:"AspNetRoles",
                columns: new[] {"Id","Name", "NormalizedName", "ConcurrencyStamp" },
                values: new object[] {Guid.NewGuid().ToString(), "Customer", "Customer".ToUpper(), Guid.NewGuid().ToString() }
                );

            //add seeding data for adminn
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
                values: new object[] { Guid.NewGuid().ToString(), "Admin", "Admin".ToUpper(), Guid.NewGuid().ToString() }
                ); 

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)


        {
            migrationBuilder.Sql("DELETE FROM [AspNetRoles]");
        }
    }
}
