using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashyWorkbench.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StudyAndSyllabusEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "review_history",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnkiCardId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalReviewId = table.Column<long>(type: "bigint", nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    ReviewType = table.Column<int>(type: "integer", nullable: true),
                    PreviousIntervalRaw = table.Column<int>(type: "integer", nullable: true),
                    NewIntervalRaw = table.Column<int>(type: "integer", nullable: true),
                    EaseFactor = table.Column<int>(type: "integer", nullable: true),
                    ReviewDurationMs = table.Column<int>(type: "integer", nullable: true),
                    ImportedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_review_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_review_history_anki_cards_UserId_AnkiCardId",
                        columns: x => new { x.UserId, x.AnkiCardId },
                        principalSchema: "flashy",
                        principalTable: "anki_cards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "syllabuses",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Subject = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_syllabuses", x => x.Id);
                    table.UniqueConstraint("AK_syllabuses_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_syllabuses_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "syllabus_topics",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyllabusId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentTopicId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    TargetCardCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Weight = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: false, defaultValue: 1.0m),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_syllabus_topics", x => x.Id);
                    table.UniqueConstraint("AK_syllabus_topics_UserId_Id", x => new { x.UserId, x.Id });
                    table.UniqueConstraint("AK_syllabus_topics_UserId_SyllabusId_Id", x => new { x.UserId, x.SyllabusId, x.Id });
                    table.CheckConstraint("CK_syllabus_topics_parent", "\"ParentTopicId\" IS NULL OR \"ParentTopicId\" <> \"Id\"");
                    table.CheckConstraint("CK_syllabus_topics_target_card_count", "\"TargetCardCount\" >= 0");
                    table.CheckConstraint("CK_syllabus_topics_weight", "\"Weight\" > 0");
                    table.ForeignKey(
                        name: "FK_syllabus_topics_syllabus_topics_UserId_SyllabusId_ParentTop~",
                        columns: x => new { x.UserId, x.SyllabusId, x.ParentTopicId },
                        principalSchema: "flashy",
                        principalTable: "syllabus_topics",
                        principalColumns: new[] { "UserId", "SyllabusId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_syllabus_topics_syllabuses_UserId_SyllabusId",
                        columns: x => new { x.UserId, x.SyllabusId },
                        principalSchema: "flashy",
                        principalTable: "syllabuses",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "flashcard_topics",
                schema: "flashy",
                columns: table => new
                {
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyllabusTopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_flashcard_topics", x => new { x.FlashcardId, x.SyllabusTopicId });
                    table.ForeignKey(
                        name: "FK_flashcard_topics_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_flashcard_topics_syllabus_topics_UserId_SyllabusTopicId",
                        columns: x => new { x.UserId, x.SyllabusTopicId },
                        principalSchema: "flashy",
                        principalTable: "syllabus_topics",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_flashcard_topics_UserId_FlashcardId",
                schema: "flashy",
                table: "flashcard_topics",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_flashcard_topics_UserId_SyllabusTopicId",
                schema: "flashy",
                table: "flashcard_topics",
                columns: new[] { "UserId", "SyllabusTopicId" });

            migrationBuilder.CreateIndex(
                name: "IX_review_history_AnkiCardId_ExternalReviewId",
                schema: "flashy",
                table: "review_history",
                columns: new[] { "AnkiCardId", "ExternalReviewId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_review_history_AnkiCardId_ReviewedAt",
                schema: "flashy",
                table: "review_history",
                columns: new[] { "AnkiCardId", "ReviewedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_review_history_UserId_AnkiCardId",
                schema: "flashy",
                table: "review_history",
                columns: new[] { "UserId", "AnkiCardId" });

            migrationBuilder.CreateIndex(
                name: "IX_review_history_UserId_ReviewedAt",
                schema: "flashy",
                table: "review_history",
                columns: new[] { "UserId", "ReviewedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_syllabus_topics_UserId_SyllabusId_ParentTopicId_SortOrder",
                schema: "flashy",
                table: "syllabus_topics",
                columns: new[] { "UserId", "SyllabusId", "ParentTopicId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_syllabuses_UserId_Name",
                schema: "flashy",
                table: "syllabuses",
                columns: new[] { "UserId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "flashcard_topics",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "review_history",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "syllabus_topics",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "syllabuses",
                schema: "flashy");
        }
    }
}
