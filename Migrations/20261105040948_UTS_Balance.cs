using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace visual2_1125170080.Migrations
{
    /// <inheritdoc />
    public partial class UTS_Balance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Balances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Balances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Balances_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BalanceHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BalanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastAmount = table.Column<double>(type: "double precision", nullable: false),
                    AmountDiff = table.Column<double>(type: "double precision", nullable: false),
                    CurrentAmount = table.Column<double>(type: "double precision", nullable: false),
                    TransactionName = table.Column<string>(type: "text", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeleteAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BalanceHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BalanceHistories_Balances_BalanceId",
                        column: x => x.BalanceId,
                        principalTable: "Balances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreateAt", "CreateBy", "DeleteAt", "DeleteBy", "Description", "IsDeleted", "Name", "UpdateAt", "UpdateBy" },
                values: new object[] { new Guid("a0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Role untuk data seed Balance", false, "Nasabah", null, null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CoopCode", "CoopName", "CreateAt", "CreateBy", "DeleteAt", "DeleteBy", "Email", "FirstName", "IsDeleted", "IsSystemMaster", "LastName", "PasswordHash", "PasswordSalt", "RoleId", "UpdateAt", "UpdateBy", "Username" },
                values: new object[] { new Guid("b0000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "nasabah.seed@uts.local", "Nasabah", false, false, "Seed", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), null, null, "nasabah_seed" });

            migrationBuilder.InsertData(
                table: "Balances",
                columns: new[] { "Id", "Amount", "UserId" },
                values: new object[] { new Guid("c0000000-0000-0000-0000-000000000001"), 1500000.0, new Guid("b0000000-0000-0000-0000-000000000001") });

            migrationBuilder.InsertData(
                table: "BalanceHistories",
                columns: new[] { "Id", "AmountDiff", "BalanceId", "CreateAt", "CreateBy", "CurrentAmount", "DeleteAt", "DeleteBy", "IsDeleted", "LastAmount", "TransactionName", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { new Guid("d0000000-0000-0000-0000-000000000001"), 2000000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, 2000000.0, null, null, false, 0.0, "Setor Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000002"), -500000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, 1500000.0, null, null, false, 2000000.0, "Tarik Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000003"), -250000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 5, 13, 0, 0, 0, DateTimeKind.Utc), null, 1250000.0, null, null, false, 1500000.0, "Transfer", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000004"), 1000000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, 2250000.0, null, null, false, 1250000.0, "Setor Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000005"), -350000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 15, 15, 0, 0, 0, DateTimeKind.Utc), null, 1900000.0, null, null, false, 2250000.0, "Pembayaran Listrik", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000006"), -400000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 20, 11, 0, 0, 0, DateTimeKind.Utc), null, 1500000.0, null, null, false, 1900000.0, "Transfer", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BalanceHistories_BalanceId",
                table: "BalanceHistories",
                column: "BalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Balances_UserId",
                table: "Balances",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BalanceHistories");

            migrationBuilder.DropTable(
                name: "Balances");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000001"));
        }
    }
}
