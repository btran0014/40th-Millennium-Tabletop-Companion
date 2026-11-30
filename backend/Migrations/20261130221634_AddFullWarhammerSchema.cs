using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddFullWarhammerSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WoundStat",
                table: "Units",
                newName: "Wounds");

            migrationBuilder.RenameColumn(
                name: "ToughnesStat",
                table: "Units",
                newName: "Toughness");

            migrationBuilder.RenameColumn(
                name: "SaveStat",
                table: "Units",
                newName: "PointsCost");

            migrationBuilder.RenameColumn(
                name: "PointCost",
                table: "Units",
                newName: "ObjectiveControl");

            migrationBuilder.RenameColumn(
                name: "ObjectiveControlStat",
                table: "Units",
                newName: "Movement");

            migrationBuilder.RenameColumn(
                name: "MovementStat",
                table: "Units",
                newName: "ModelCount");

            migrationBuilder.RenameColumn(
                name: "LeadershipStat",
                table: "Units",
                newName: "Leadership");

            migrationBuilder.RenameColumn(
                name: "InvulnerableSaveStat",
                table: "Units",
                newName: "ArmorSave");

            migrationBuilder.AddColumn<string>(
                name: "ExternalSlug",
                table: "Units",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvulnSave",
                table: "Units",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Units",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Factions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalSlug",
                table: "Factions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Factions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Weapons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UnitId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    WeaponType = table.Column<string>(type: "text", nullable: false),
                    RangeWeapon = table.Column<string>(type: "text", nullable: false),
                    Attacks = table.Column<string>(type: "text", nullable: false),
                    WBSkill = table.Column<int>(type: "integer", nullable: false),
                    Strength = table.Column<int>(type: "integer", nullable: false),
                    ArmorPenetration = table.Column<int>(type: "integer", nullable: false),
                    Damage = table.Column<string>(type: "text", nullable: false),
                    Keywords = table.Column<string>(type: "text", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weapons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Weapons_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArmyLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    FactionId = table.Column<int>(type: "integer", nullable: false),
                    BattleSize = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmyLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArmyLists_Factions_FactionId",
                        column: x => x.FactionId,
                        principalTable: "Factions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArmyLists_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArmyListUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ArmyListId = table.Column<int>(type: "integer", nullable: false),
                    UnitId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmyListUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArmyListUnits_ArmyLists_ArmyListId",
                        column: x => x.ArmyListId,
                        principalTable: "ArmyLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArmyListUnits_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Units_ExternalSlug",
                table: "Units",
                column: "ExternalSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Factions_ExternalSlug",
                table: "Factions",
                column: "ExternalSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Factions_Name",
                table: "Factions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArmyLists_FactionId",
                table: "ArmyLists",
                column: "FactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmyLists_UserId",
                table: "ArmyLists",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmyListUnits_ArmyListId",
                table: "ArmyListUnits",
                column: "ArmyListId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmyListUnits_UnitId",
                table: "ArmyListUnits",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Weapons_UnitId",
                table: "Weapons",
                column: "UnitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArmyListUnits");

            migrationBuilder.DropTable(
                name: "Weapons");

            migrationBuilder.DropTable(
                name: "ArmyLists");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Units_ExternalSlug",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Factions_ExternalSlug",
                table: "Factions");

            migrationBuilder.DropIndex(
                name: "IX_Factions_Name",
                table: "Factions");

            migrationBuilder.DropColumn(
                name: "ExternalSlug",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "InvulnSave",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Factions");

            migrationBuilder.DropColumn(
                name: "ExternalSlug",
                table: "Factions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Factions");

            migrationBuilder.RenameColumn(
                name: "Wounds",
                table: "Units",
                newName: "WoundStat");

            migrationBuilder.RenameColumn(
                name: "Toughness",
                table: "Units",
                newName: "ToughnesStat");

            migrationBuilder.RenameColumn(
                name: "PointsCost",
                table: "Units",
                newName: "SaveStat");

            migrationBuilder.RenameColumn(
                name: "ObjectiveControl",
                table: "Units",
                newName: "PointCost");

            migrationBuilder.RenameColumn(
                name: "Movement",
                table: "Units",
                newName: "ObjectiveControlStat");

            migrationBuilder.RenameColumn(
                name: "ModelCount",
                table: "Units",
                newName: "MovementStat");

            migrationBuilder.RenameColumn(
                name: "Leadership",
                table: "Units",
                newName: "LeadershipStat");

            migrationBuilder.RenameColumn(
                name: "ArmorSave",
                table: "Units",
                newName: "InvulnerableSaveStat");
        }
    }
}
