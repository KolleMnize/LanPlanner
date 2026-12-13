using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanPlanner.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLanParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "lan_parties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Start = table.Column<DateOnly>(type: "date", nullable: false),
                    End = table.Column<DateOnly>(type: "date", nullable: false),
                    VotingIsOpen = table.Column<bool>(type: "boolean", nullable: false),
                    IsEnded = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_parties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lan_party_participants",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanPartyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsModerator = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_party_participants", x => new { x.LanPartyId, x.UserId });
                    table.ForeignKey(
                        name: "FK_lan_party_participants_lan_parties_LanPartyId",
                        column: x => x.LanPartyId,
                        principalTable: "lan_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_party_participants_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lan_party_proposals",
                columns: table => new
                {
                    GameModeId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanPartyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_party_proposals", x => new { x.LanPartyId, x.GameModeId });
                    table.ForeignKey(
                        name: "FK_lan_party_proposals_lan_parties_LanPartyId",
                        column: x => x.LanPartyId,
                        principalTable: "lan_parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lan_party_vetos",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanPartyId = table.Column<Guid>(type: "uuid", nullable: false),
                    GameModeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_party_vetos", x => new { x.LanPartyId, x.GameModeId, x.UserId });
                    table.ForeignKey(
                        name: "FK_lan_party_vetos_lan_party_participants_LanPartyId_UserId",
                        columns: x => new { x.LanPartyId, x.UserId },
                        principalTable: "lan_party_participants",
                        principalColumns: new[] { "LanPartyId", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_party_vetos_lan_party_proposals_LanPartyId_GameModeId",
                        columns: x => new { x.LanPartyId, x.GameModeId },
                        principalTable: "lan_party_proposals",
                        principalColumns: new[] { "LanPartyId", "GameModeId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_party_vetos_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lan_party_votes",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanPartyId = table.Column<Guid>(type: "uuid", nullable: false),
                    GameModeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Direction = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_party_votes", x => new { x.LanPartyId, x.GameModeId, x.UserId });
                    table.ForeignKey(
                        name: "FK_lan_party_votes_lan_party_participants_LanPartyId_UserId",
                        columns: x => new { x.LanPartyId, x.UserId },
                        principalTable: "lan_party_participants",
                        principalColumns: new[] { "LanPartyId", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_party_votes_lan_party_proposals_LanPartyId_GameModeId",
                        columns: x => new { x.LanPartyId, x.GameModeId },
                        principalTable: "lan_party_proposals",
                        principalColumns: new[] { "LanPartyId", "GameModeId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_party_votes_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_lan_party_participants_UserId",
                table: "lan_party_participants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_lan_party_vetos_LanPartyId_UserId",
                table: "lan_party_vetos",
                columns: new[] { "LanPartyId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lan_party_vetos_UserId",
                table: "lan_party_vetos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_lan_party_votes_LanPartyId_UserId",
                table: "lan_party_votes",
                columns: new[] { "LanPartyId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_lan_party_votes_UserId",
                table: "lan_party_votes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lan_party_vetos");

            migrationBuilder.DropTable(
                name: "lan_party_votes");

            migrationBuilder.DropTable(
                name: "lan_party_participants");

            migrationBuilder.DropTable(
                name: "lan_party_proposals");

            migrationBuilder.DropTable(
                name: "lan_parties");
        }
    }
}
