using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avro.Diagrams.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "avro_diagrams");

            migrationBuilder.CreateTable(
                name: "diagrams",
                schema: "avro_diagrams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    DiagramType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagrams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_sessions",
                schema: "avro_diagrams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastActivity = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_sessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "comments",
                schema: "avro_diagrams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagramId = table.Column<Guid>(type: "uuid", nullable: false),
                    Author = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_comments_diagrams_DiagramId",
                        column: x => x.DiagramId,
                        principalSchema: "avro_diagrams",
                        principalTable: "diagrams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "versions",
                schema: "avro_diagrams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagramId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    Changes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versions_diagrams_DiagramId",
                        column: x => x.DiagramId,
                        principalSchema: "avro_diagrams",
                        principalTable: "diagrams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_comments_CreatedAt",
                schema: "avro_diagrams",
                table: "comments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_comments_DiagramId",
                schema: "avro_diagrams",
                table: "comments",
                column: "DiagramId");

            migrationBuilder.CreateIndex(
                name: "IX_diagrams_CreatedAt",
                schema: "avro_diagrams",
                table: "diagrams",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_diagrams_DiagramType",
                schema: "avro_diagrams",
                table: "diagrams",
                column: "DiagramType");

            migrationBuilder.CreateIndex(
                name: "IX_diagrams_UpdatedAt",
                schema: "avro_diagrams",
                table: "diagrams",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_user_sessions_LastActivity",
                schema: "avro_diagrams",
                table: "user_sessions",
                column: "LastActivity");

            migrationBuilder.CreateIndex(
                name: "IX_user_sessions_SessionId",
                schema: "avro_diagrams",
                table: "user_sessions",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_versions_CreatedAt",
                schema: "avro_diagrams",
                table: "versions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_versions_DiagramId",
                schema: "avro_diagrams",
                table: "versions",
                column: "DiagramId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "comments",
                schema: "avro_diagrams");

            migrationBuilder.DropTable(
                name: "user_sessions",
                schema: "avro_diagrams");

            migrationBuilder.DropTable(
                name: "versions",
                schema: "avro_diagrams");

            migrationBuilder.DropTable(
                name: "diagrams",
                schema: "avro_diagrams");
        }
    }
}
