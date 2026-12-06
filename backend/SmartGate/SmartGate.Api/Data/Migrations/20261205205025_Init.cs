using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SmartGate.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "access_events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    captured_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    raw_text = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    plate_text = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    is_valid_format = table.Column<bool>(type: "boolean", nullable: false),
                    access_granted = table.Column<bool>(type: "boolean", nullable: false),
                    decision_reason = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    det_confidence = table.Column<float>(type: "real", nullable: true),
                    ocr_confidence = table.Column<float>(type: "real", nullable: true),
                    bbox_x1 = table.Column<int>(type: "integer", nullable: true),
                    bbox_y1 = table.Column<int>(type: "integer", nullable: true),
                    bbox_x2 = table.Column<int>(type: "integer", nullable: true),
                    bbox_y2 = table.Column<int>(type: "integer", nullable: true),
                    image_path = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    inference_time_ms = table.Column<int>(type: "integer", nullable: true),
                    processing_time_ms = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_access_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "whitelist_plates",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    plate_number = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    owner_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    valid_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    valid_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_whitelist_plates", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_access_events_captured_at",
                table: "access_events",
                column: "captured_at");

            migrationBuilder.CreateIndex(
                name: "ix_access_events_plate_text",
                table: "access_events",
                column: "plate_text");

            migrationBuilder.CreateIndex(
                name: "ix_whitelist_plates_plate_number",
                table: "whitelist_plates",
                column: "plate_number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_events");

            migrationBuilder.DropTable(
                name: "whitelist_plates");
        }
    }
}
