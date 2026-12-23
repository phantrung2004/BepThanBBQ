using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace BepThanBBQ.Web.Data.Migrations;
public partial class AddDishReviews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "DishReviews", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            DishId = table.Column<int>(type: "int", nullable: false),
            UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
            Rating = table.Column<int>(type: "int", nullable: false),
            Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
            IsVisible = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_DishReviews", x => x.Id);
            table.CheckConstraint("CK_DishReviews_Rating", "[Rating] BETWEEN 1 AND 5");
            table.ForeignKey("FK_DishReviews_Dishes_DishId", x => x.DishId, "Dishes", "Id", onDelete: ReferentialAction.Cascade);
            table.ForeignKey("FK_DishReviews_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });
        migrationBuilder.CreateIndex("IX_DishReviews_DishId_UserId", "DishReviews", new[] { "DishId", "UserId" }, unique: true);
        migrationBuilder.CreateIndex("IX_DishReviews_UserId", "DishReviews", "UserId");
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("DishReviews");
}
