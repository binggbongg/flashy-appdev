using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashyWorkbench.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CoreEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ContentVersion",
                schema: "flashy",
                table: "flashcards",
                type: "bigint",
                nullable: false,
                defaultValue: 1L);

            migrationBuilder.AddColumn<Guid>(
                name: "DeckId",
                schema: "flashy",
                table: "flashcards",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Explanation",
                schema: "flashy",
                table: "flashcards",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                schema: "flashy",
                table: "flashcards",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "flashy",
                table: "flashcards",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_flashcards_UserId_Id",
                schema: "flashy",
                table: "flashcards",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "decks",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_decks", x => x.Id);
                    table.UniqueConstraint("AK_decks_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_decks_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags", x => x.Id);
                    table.UniqueConstraint("AK_tags_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_tags_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "flashcard_tags",
                schema: "flashy",
                columns: table => new
                {
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_flashcard_tags", x => new { x.FlashcardId, x.TagId });
                    table.ForeignKey(
                        name: "FK_flashcard_tags_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_flashcard_tags_tags_UserId_TagId",
                        columns: x => new { x.UserId, x.TagId },
                        principalSchema: "flashy",
                        principalTable: "tags",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_flashcards_UserId_DeckId_IsArchived",
                schema: "flashy",
                table: "flashcards",
                columns: new[] { "UserId", "DeckId", "IsArchived" });

            migrationBuilder.CreateIndex(
                name: "IX_decks_UserId_Name",
                schema: "flashy",
                table: "decks",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_flashcard_tags_UserId_FlashcardId",
                schema: "flashy",
                table: "flashcard_tags",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_flashcard_tags_UserId_TagId",
                schema: "flashy",
                table: "flashcard_tags",
                columns: new[] { "UserId", "TagId" });

            migrationBuilder.CreateIndex(
                name: "IX_tags_UserId_Name",
                schema: "flashy",
                table: "tags",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_flashcards_decks_UserId_DeckId",
                schema: "flashy",
                table: "flashcards",
                columns: new[] { "UserId", "DeckId" },
                principalSchema: "flashy",
                principalTable: "decks",
                principalColumns: new[] { "UserId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_flashcards_decks_UserId_DeckId",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropTable(
                name: "decks",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "flashcard_tags",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "tags",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "users",
                schema: "flashy");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_flashcards_UserId_Id",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropIndex(
                name: "IX_flashcards_UserId_DeckId_IsArchived",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropColumn(
                name: "ContentVersion",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropColumn(
                name: "DeckId",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropColumn(
                name: "Explanation",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                schema: "flashy",
                table: "flashcards");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "flashy",
                table: "flashcards");
        }
    }
}
