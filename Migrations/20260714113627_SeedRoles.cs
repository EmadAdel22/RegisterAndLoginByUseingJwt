using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace loginRegisterJWT.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
       table: "AspNetRoles",
       columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
       values: new object[,]
       {
            {
                Guid.NewGuid().ToString(),
                "Admin",
                "ADMIN",
                Guid.NewGuid().ToString()
            },
            {
                Guid.NewGuid().ToString(),
                "User",
                "USER",
                Guid.NewGuid().ToString()
            }
       });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AspNetRoles WHERE Name IN ('Admin','User')");

        }
    }
}
