using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreWeb.Migrations
{
    /// <inheritdoc />
    public partial class initialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks_Mst",
                columns: table => new
                {
                    Task_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Task_UserId = table.Column<int>(type: "int", nullable: false),
                    Task_Status = table.Column<int>(type: "int", nullable: false),
                    Task_Priority = table.Column<int>(type: "int", nullable: false),
                    Task_Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Task_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Task_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Task_StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Task_TimeTaken = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Task_DueDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks_Mst", x => x.Task_Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    User_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Phone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.User_Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks_Mst");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
