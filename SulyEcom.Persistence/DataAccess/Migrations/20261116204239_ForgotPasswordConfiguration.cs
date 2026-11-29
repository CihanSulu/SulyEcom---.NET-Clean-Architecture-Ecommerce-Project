using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ForgotPasswordConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "tbl_user_forgot_password",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "tbl_user_forgot_password",
                newName: "is_deleted");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "tbl_user_forgot_password",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "is_deleted",
                table: "tbl_user_forgot_password",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "tbl_user_forgot_password",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "tbl_user_forgot_password",
                newName: "IsDeleted");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateAt",
                table: "tbl_user_forgot_password",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "tbl_user_forgot_password",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);
        }
    }
}
