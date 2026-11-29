using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ForgotPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "order_status",
                table: "tbl_orders",
                type: "int",
                nullable: false,
                defaultValue: 2,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "tbl_user_forgot_password",
                columns: table => new
                {
                    user_fp_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_fp_user = table.Column<int>(type: "int", nullable: false),
                    user_fp_key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    user_fp_key_used = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    user_fp_expired_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_user_forgot_password", x => x.user_fp_id);
                    table.ForeignKey(
                        name: "FK_tbl_user_forgot_password_tbl_users_user_fp_user",
                        column: x => x.user_fp_user,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_forgot_password_user_fp_user",
                table: "tbl_user_forgot_password",
                column: "user_fp_user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_user_forgot_password");

            migrationBuilder.AlterColumn<int>(
                name: "order_status",
                table: "tbl_orders",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 2);
        }
    }
}
