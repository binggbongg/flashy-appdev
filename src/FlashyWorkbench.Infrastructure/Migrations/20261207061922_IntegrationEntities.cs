using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashyWorkbench.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IntegrationEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "anki_connections",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CollectionKey = table.Column<Guid>(type: "uuid", nullable: false),
                    ConnectionName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ProfileName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsAutoSyncEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastSyncedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anki_connections", x => x.Id);
                    table.UniqueConstraint("AK_anki_connections_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_anki_connections_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "google_sheet_connections",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SpreadsheetId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SheetId = table.Column<int>(type: "integer", nullable: false),
                    SheetName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SpreadsheetName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsAutoSyncEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LastSyncedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_google_sheet_connections", x => x.Id);
                    table.UniqueConstraint("AK_google_sheet_connections_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_google_sheet_connections_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "anki_note_mappings",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnkiConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnkiNoteId = table.Column<long>(type: "bigint", nullable: false),
                    NoteTypeName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    QuestionFieldName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AnswerFieldName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    LastSyncedContentVersion = table.Column<long>(type: "bigint", nullable: true),
                    LastSyncedContentJson = table.Column<string>(type: "jsonb", nullable: true),
                    LastSyncedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anki_note_mappings", x => x.Id);
                    table.UniqueConstraint("AK_anki_note_mappings_UserId_AnkiConnectionId_Id", x => new { x.UserId, x.AnkiConnectionId, x.Id });
                    table.ForeignKey(
                        name: "FK_anki_note_mappings_anki_connections_UserId_AnkiConnectionId",
                        columns: x => new { x.UserId, x.AnkiConnectionId },
                        principalSchema: "flashy",
                        principalTable: "anki_connections",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_anki_note_mappings_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "google_sheet_mappings",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    GoogleSheetConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastKnownRowNumber = table.Column<int>(type: "integer", nullable: true),
                    DeveloperMetadataId = table.Column<int>(type: "integer", nullable: true),
                    LastSyncedContentVersion = table.Column<long>(type: "bigint", nullable: true),
                    LastSyncedContentJson = table.Column<string>(type: "jsonb", nullable: true),
                    LastSyncedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_google_sheet_mappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_google_sheet_mappings_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_google_sheet_mappings_google_sheet_connections_UserId_Googl~",
                        columns: x => new { x.UserId, x.GoogleSheetConnectionId },
                        principalSchema: "flashy",
                        principalTable: "google_sheet_connections",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sync_jobs",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    GoogleSheetConnectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    AnkiConnectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Source = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Target = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    JobType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PayloadJson = table.Column<string>(type: "jsonb", nullable: true),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    MaxAttempts = table.Column<int>(type: "integer", nullable: false),
                    ProcessedCount = table.Column<int>(type: "integer", nullable: false),
                    SuccessCount = table.Column<int>(type: "integer", nullable: false),
                    FailureCount = table.Column<int>(type: "integer", nullable: false),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true),
                    NextRetryAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LeaseExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LeaseToken = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_jobs", x => x.Id);
                    table.UniqueConstraint("AK_sync_jobs_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_sync_jobs_anki_connections_UserId_AnkiConnectionId",
                        columns: x => new { x.UserId, x.AnkiConnectionId },
                        principalSchema: "flashy",
                        principalTable: "anki_connections",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sync_jobs_google_sheet_connections_UserId_GoogleSheetConnec~",
                        columns: x => new { x.UserId, x.GoogleSheetConnectionId },
                        principalSchema: "flashy",
                        principalTable: "google_sheet_connections",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sync_jobs_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "flashy",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "anki_cards",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnkiConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnkiNoteMappingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalCardId = table.Column<long>(type: "bigint", nullable: false),
                    DeckName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CardOrdinal = table.Column<int>(type: "integer", nullable: true),
                    CardType = table.Column<int>(type: "integer", nullable: true),
                    Queue = table.Column<int>(type: "integer", nullable: true),
                    DueValue = table.Column<long>(type: "bigint", nullable: true),
                    NextReviewAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IntervalDays = table.Column<int>(type: "integer", nullable: true),
                    EaseFactor = table.Column<int>(type: "integer", nullable: true),
                    Repetitions = table.Column<int>(type: "integer", nullable: true),
                    Lapses = table.Column<int>(type: "integer", nullable: true),
                    IsDue = table.Column<bool>(type: "boolean", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                    LastImportedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anki_cards", x => x.Id);
                    table.UniqueConstraint("AK_anki_cards_UserId_Id", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_anki_cards_anki_connections_UserId_AnkiConnectionId",
                        columns: x => new { x.UserId, x.AnkiConnectionId },
                        principalSchema: "flashy",
                        principalTable: "anki_connections",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_anki_cards_anki_note_mappings_UserId_AnkiConnectionId_AnkiN~",
                        columns: x => new { x.UserId, x.AnkiConnectionId, x.AnkiNoteMappingId },
                        principalSchema: "flashy",
                        principalTable: "anki_note_mappings",
                        principalColumns: new[] { "UserId", "AnkiConnectionId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sync_conflicts",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyncJobId = table.Column<Guid>(type: "uuid", nullable: true),
                    IncomingSource = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    LocalContentVersion = table.Column<long>(type: "bigint", nullable: false),
                    BaseContentVersion = table.Column<long>(type: "bigint", nullable: true),
                    BaseContentJson = table.Column<string>(type: "jsonb", nullable: true),
                    LocalContentJson = table.Column<string>(type: "jsonb", nullable: false),
                    IncomingContentJson = table.Column<string>(type: "jsonb", nullable: false),
                    ResolvedContentJson = table.Column<string>(type: "jsonb", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_conflicts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sync_conflicts_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sync_conflicts_sync_jobs_UserId_SyncJobId",
                        columns: x => new { x.UserId, x.SyncJobId },
                        principalSchema: "flashy",
                        principalTable: "sync_jobs",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sync_logs",
                schema: "flashy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyncJobId = table.Column<Guid>(type: "uuid", nullable: false),
                    FlashcardId = table.Column<Guid>(type: "uuid", nullable: true),
                    Level = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EventType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    DetailsJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sync_logs_flashcards_UserId_FlashcardId",
                        columns: x => new { x.UserId, x.FlashcardId },
                        principalSchema: "flashy",
                        principalTable: "flashcards",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sync_logs_sync_jobs_UserId_SyncJobId",
                        columns: x => new { x.UserId, x.SyncJobId },
                        principalSchema: "flashy",
                        principalTable: "sync_jobs",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_anki_cards_AnkiConnectionId_ExternalCardId",
                schema: "flashy",
                table: "anki_cards",
                columns: new[] { "AnkiConnectionId", "ExternalCardId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anki_cards_UserId_AnkiConnectionId_AnkiNoteMappingId",
                schema: "flashy",
                table: "anki_cards",
                columns: new[] { "UserId", "AnkiConnectionId", "AnkiNoteMappingId" });

            migrationBuilder.CreateIndex(
                name: "IX_anki_cards_UserId_IsArchived_NextReviewAt",
                schema: "flashy",
                table: "anki_cards",
                columns: new[] { "UserId", "IsArchived", "NextReviewAt" });

            migrationBuilder.CreateIndex(
                name: "IX_anki_connections_UserId_CollectionKey",
                schema: "flashy",
                table: "anki_connections",
                columns: new[] { "UserId", "CollectionKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anki_note_mappings_AnkiConnectionId_AnkiNoteId",
                schema: "flashy",
                table: "anki_note_mappings",
                columns: new[] { "AnkiConnectionId", "AnkiNoteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anki_note_mappings_AnkiConnectionId_FlashcardId",
                schema: "flashy",
                table: "anki_note_mappings",
                columns: new[] { "AnkiConnectionId", "FlashcardId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anki_note_mappings_UserId_FlashcardId",
                schema: "flashy",
                table: "anki_note_mappings",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_google_sheet_connections_UserId_SpreadsheetId_SheetId",
                schema: "flashy",
                table: "google_sheet_connections",
                columns: new[] { "UserId", "SpreadsheetId", "SheetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_google_sheet_mappings_GoogleSheetConnectionId_FlashcardId",
                schema: "flashy",
                table: "google_sheet_mappings",
                columns: new[] { "GoogleSheetConnectionId", "FlashcardId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_google_sheet_mappings_UserId_FlashcardId",
                schema: "flashy",
                table: "google_sheet_mappings",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_google_sheet_mappings_UserId_GoogleSheetConnectionId",
                schema: "flashy",
                table: "google_sheet_mappings",
                columns: new[] { "UserId", "GoogleSheetConnectionId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_conflicts_UserId_FlashcardId",
                schema: "flashy",
                table: "sync_conflicts",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_conflicts_UserId_Status_CreatedAt",
                schema: "flashy",
                table: "sync_conflicts",
                columns: new[] { "UserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_conflicts_UserId_SyncJobId",
                schema: "flashy",
                table: "sync_conflicts",
                columns: new[] { "UserId", "SyncJobId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_Status_NextRetryAt_CreatedAt",
                schema: "flashy",
                table: "sync_jobs",
                columns: new[] { "Status", "NextRetryAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_UserId_AnkiConnectionId",
                schema: "flashy",
                table: "sync_jobs",
                columns: new[] { "UserId", "AnkiConnectionId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_UserId_CreatedAt",
                schema: "flashy",
                table: "sync_jobs",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_UserId_GoogleSheetConnectionId",
                schema: "flashy",
                table: "sync_jobs",
                columns: new[] { "UserId", "GoogleSheetConnectionId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_SyncJobId_CreatedAt",
                schema: "flashy",
                table: "sync_logs",
                columns: new[] { "SyncJobId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_UserId_FlashcardId",
                schema: "flashy",
                table: "sync_logs",
                columns: new[] { "UserId", "FlashcardId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_UserId_SyncJobId",
                schema: "flashy",
                table: "sync_logs",
                columns: new[] { "UserId", "SyncJobId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anki_cards",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "google_sheet_mappings",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "sync_conflicts",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "sync_logs",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "anki_note_mappings",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "sync_jobs",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "anki_connections",
                schema: "flashy");

            migrationBuilder.DropTable(
                name: "google_sheet_connections",
                schema: "flashy");
        }
    }
}
