using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashyWorkbench.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PracticeTestEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "practice_tests",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyllabusId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    GenerationMode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GenerationSettingsJson = table.Column<string>(type: "jsonb", nullable: true),
                    RequestedQuestionCount = table.Column<int>(type: "integer", nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "integer", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_practice_tests", x => x.Id);
                    table.UniqueConstraint("AK_practice_tests_UserId_Id", x => new { x.UserId, x.Id });
                    table.CheckConstraint("CK_practice_tests_question_count", "\"RequestedQuestionCount\" > 0");
                    table.CheckConstraint("CK_practice_tests_time_limit", "\"TimeLimitMinutes\" IS NULL OR \"TimeLimitMinutes\" > 0");
                    table.ForeignKey(
                        name: "FK_practice_tests_syllabuses_UserId_SyllabusId",
                        columns: x => new { x.UserId, x.SyllabusId },
                        principalSchema: "flashy",
                        principalTable: "syllabuses",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_practice_tests_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "question_groups",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticeTestId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Instructions = table.Column<string>(type: "text", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_groups", x => x.Id);
                    table.UniqueConstraint("AK_question_groups_UserId_PracticeTestId_Id", x => new { x.UserId, x.PracticeTestId, x.Id });
                    table.CheckConstraint("CK_question_groups_sort_order", "\"SortOrder\" >= 0");
                    table.ForeignKey(
                        name: "FK_question_groups_practice_tests_UserId_PracticeTestId",
                        columns: x => new { x.UserId, x.PracticeTestId },
                        principalSchema: "flashy",
                        principalTable: "practice_tests",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "test_attempts",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticeTestId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    AttemptNumber = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    MaxScore = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_test_attempts", x => x.Id);
                    table.UniqueConstraint("AK_test_attempts_UserId_PracticeTestId_Id", x => new { x.UserId, x.PracticeTestId, x.Id });
                    table.CheckConstraint("CK_test_attempts_attempt_number", "\"AttemptNumber\" > 0");
                    table.CheckConstraint("CK_test_attempts_duration", "\"DurationSeconds\" IS NULL OR \"DurationSeconds\" >= 0");
                    table.CheckConstraint("CK_test_attempts_expiration", "\"ExpiresAt\" IS NULL OR \"ExpiresAt\" >= \"StartedAt\"");
                    table.CheckConstraint("CK_test_attempts_max_score", "\"MaxScore\" > 0");
                    table.CheckConstraint("CK_test_attempts_score", "\"Score\" IS NULL OR (\"Score\" >= 0 AND \"Score\" <= \"MaxScore\")");
                    table.ForeignKey(
                        name: "FK_test_attempts_practice_tests_UserId_PracticeTestId",
                        columns: x => new { x.UserId, x.PracticeTestId },
                        principalSchema: "flashy",
                        principalTable: "practice_tests",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "test_questions",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticeTestId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionGroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceFlashcardId = table.Column<Guid>(type: "uuid", nullable: true),
                    SyllabusTopicId = table.Column<Guid>(type: "uuid", nullable: true),
                    TopicNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    QuestionType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    QuestionText = table.Column<string>(type: "text", nullable: false),
                    CorrectAnswer = table.Column<string>(type: "text", nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: true),
                    AcceptedAnswersJson = table.Column<string>(type: "jsonb", nullable: true),
                    SourceContentVersion = table.Column<long>(type: "bigint", nullable: true),
                    Points = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 1.0m),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_test_questions", x => x.Id);
                    table.UniqueConstraint("AK_test_questions_UserId_PracticeTestId_Id", x => new { x.UserId, x.PracticeTestId, x.Id });
                    table.CheckConstraint("CK_test_questions_points", "\"Points\" > 0");
                    table.CheckConstraint("CK_test_questions_sort_order", "\"SortOrder\" >= 0");
                    table.ForeignKey(
                        name: "FK_test_questions_flashcards_UserId_SourceFlashcardId",
                        columns: x => new { x.UserId, x.SourceFlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_test_questions_question_groups_UserId_PracticeTestId_Questi~",
                        columns: x => new { x.UserId, x.PracticeTestId, x.QuestionGroupId },
                        principalSchema: "flashy",
                        principalTable: "question_groups",
                        principalColumns: new[] { "UserId", "PracticeTestId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_test_questions_syllabus_topics_UserId_SyllabusTopicId",
                        columns: x => new { x.UserId, x.SyllabusTopicId },
                        principalSchema: "flashy",
                        principalTable: "syllabus_topics",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "test_question_options",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticeTestId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    OptionText = table.Column<string>(type: "text", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_test_question_options", x => x.Id);
                    table.UniqueConstraint("AK_test_question_options_UserId_PracticeTestId_TestQuestionId_~", x => new { x.UserId, x.PracticeTestId, x.TestQuestionId, x.Id });
                    table.CheckConstraint("CK_test_question_options_sort_order", "\"SortOrder\" >= 0");
                    table.ForeignKey(
                        name: "FK_test_question_options_test_questions_UserId_PracticeTestId_~",
                        columns: x => new { x.UserId, x.PracticeTestId, x.TestQuestionId },
                        principalSchema: "flashy",
                        principalTable: "test_questions",
                        principalColumns: new[] { "UserId", "PracticeTestId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "test_attempt_answers",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticeTestId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestAttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SelectedOptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    AnswerText = table.Column<string>(type: "text", nullable: true),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    PointsAwarded = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    AnsweredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GradedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_test_attempt_answers", x => x.Id);
                    table.CheckConstraint("CK_test_attempt_answers_input", "\"SelectedOptionId\" IS NULL OR \"AnswerText\" IS NULL");
                    table.CheckConstraint("CK_test_attempt_answers_points", "\"PointsAwarded\" IS NULL OR \"PointsAwarded\" >= 0");
                    table.ForeignKey(
                        name: "FK_test_attempt_answers_test_attempts_UserId_PracticeTestId_Te~",
                        columns: x => new { x.UserId, x.PracticeTestId, x.TestAttemptId },
                        principalSchema: "flashy",
                        principalTable: "test_attempts",
                        principalColumns: new[] { "UserId", "PracticeTestId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_test_attempt_answers_test_question_options_UserId_PracticeT~",
                        columns: x => new { x.UserId, x.PracticeTestId, x.TestQuestionId, x.SelectedOptionId },
                        principalSchema: "flashy",
                        principalTable: "test_question_options",
                        principalColumns: new[] { "UserId", "PracticeTestId", "TestQuestionId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_test_attempt_answers_test_questions_UserId_PracticeTestId_T~",
                        columns: x => new { x.UserId, x.PracticeTestId, x.TestQuestionId },
                        principalSchema: "flashy",
                        principalTable: "test_questions",
                        principalColumns: new[] { "UserId", "PracticeTestId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_practice_tests_UserId_IsArchived_CreatedAt",
                schema: "flashy",
                table: "practice_tests",
                columns: new[] { "UserId", "IsArchived", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_practice_tests_UserId_SyllabusId",
                schema: "flashy",
                table: "practice_tests",
                columns: new[] { "UserId", "SyllabusId" });

            migrationBuilder.CreateIndex(
                name: "IX_question_groups_PracticeTestId_SortOrder",
                schema: "flashy",
                table: "question_groups",
                columns: new[] { "PracticeTestId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_test_attempt_answers_TestAttemptId_TestQuestionId",
                schema: "flashy",
                table: "test_attempt_answers",
                columns: new[] { "TestAttemptId", "TestQuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_test_attempt_answers_UserId_PracticeTestId_TestAttemptId",
                schema: "flashy",
                table: "test_attempt_answers",
                columns: new[] { "UserId", "PracticeTestId", "TestAttemptId" });

            migrationBuilder.CreateIndex(
                name: "IX_test_attempt_answers_UserId_PracticeTestId_TestQuestionId_S~",
                schema: "flashy",
                table: "test_attempt_answers",
                columns: new[] { "UserId", "PracticeTestId", "TestQuestionId", "SelectedOptionId" });

            migrationBuilder.CreateIndex(
                name: "IX_test_attempts_PracticeTestId_AttemptNumber",
                schema: "flashy",
                table: "test_attempts",
                columns: new[] { "PracticeTestId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_test_attempts_UserId_Status_StartedAt",
                schema: "flashy",
                table: "test_attempts",
                columns: new[] { "UserId", "Status", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_test_question_options_TestQuestionId",
                schema: "flashy",
                table: "test_question_options",
                column: "TestQuestionId",
                unique: true,
                filter: "\"IsCorrect\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_test_question_options_TestQuestionId_SortOrder",
                schema: "flashy",
                table: "test_question_options",
                columns: new[] { "TestQuestionId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_test_questions_QuestionGroupId_SortOrder",
                schema: "flashy",
                table: "test_questions",
                columns: new[] { "QuestionGroupId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_test_questions_UserId_PracticeTestId_QuestionGroupId",
                schema: "flashy",
                table: "test_questions",
                columns: new[] { "UserId", "PracticeTestId", "QuestionGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_test_questions_UserId_SourceFlashcardId",
                schema: "flashy",
                table: "test_questions",
                columns: new[] { "UserId", "SourceFlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_test_questions_UserId_SyllabusTopicId",
                schema: "flashy",
                table: "test_questions",
                columns: new[] { "UserId", "SyllabusTopicId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "test_attempt_answers",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "test_attempts",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "test_question_options",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "test_questions",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "question_groups",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "practice_tests",
                schema: "flashy");
        }
    }
}
