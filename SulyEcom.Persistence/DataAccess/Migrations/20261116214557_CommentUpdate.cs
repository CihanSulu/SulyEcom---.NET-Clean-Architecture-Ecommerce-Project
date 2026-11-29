using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CommentUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "comment_approved",
                table: "tbl_product_comments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "comment_approved",
                table: "tbl_product_comments");
        }
    }
}
