using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace visual2_1125170080.Migrations
{
    /// <inheritdoc />
    public partial class savingp9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SideMenus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Path = table.Column<string>(type: "text", nullable: true),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    ParentSideMenuId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_SideMenus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SideMenus_SideMenus_ParentSideMenuId",
                        column: x => x.ParentSideMenuId,
                        principalTable: "SideMenus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "bytea", nullable: true),
                    PasswordSalt = table.Column<byte[]>(type: "bytea", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    FirstName = table.Column<string>(type: "text", nullable: true),
                    LastName = table.Column<string>(type: "text", nullable: true),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsSystemMaster = table.Column<bool>(type: "boolean", nullable: false),
                    CoopName = table.Column<string>(type: "text", nullable: false),
                    CoopCode = table.Column<string>(type: "text", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeleteAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleMenus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    SideMenuId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleMenus", x => new { x.Id, x.RoleId, x.SideMenuId });
                    table.ForeignKey(
                        name: "FK_RoleMenus_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleMenus_SideMenus_SideMenuId",
                        column: x => x.SideMenuId,
                        principalTable: "SideMenus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountNumber = table.Column<string>(type: "text", nullable: false),
                    AccountName = table.Column<string>(type: "text", nullable: false),
                    Purpose = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinanceSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AdminFee = table.Column<double>(type: "double precision", nullable: false),
                    InhouseFee = table.Column<double>(type: "double precision", nullable: false),
                    AcrossFee = table.Column<double>(type: "double precision", nullable: false),
                    MinimumTransferAmount = table.Column<double>(type: "double precision", nullable: false),
                    MaximumTransferAmount = table.Column<double>(type: "double precision", nullable: false),
                    MaximumTransferLimit = table.Column<double>(type: "double precision", nullable: false),
                    MaximumTransferCount = table.Column<double>(type: "double precision", nullable: false),
                    CoopCode = table.Column<string>(type: "text", nullable: false),
                    CoopName = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_FinanceSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinanceSettings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Balances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Balances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Balances_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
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
                    IsOutgoing = table.Column<bool>(type: "boolean", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: false),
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
                table: "Balances",
                columns: new[] { "Id", "AccountId", "Amount" },
                values: new object[] { new Guid("c0000000-0000-0000-0000-000000000001"), null, 1500000.0 });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreateAt", "CreateBy", "DeleteAt", "DeleteBy", "Description", "IsDeleted", "Name", "UpdateAt", "UpdateBy" },
                values: new object[] { new Guid("a0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Role untuk data seed Balance", false, "Nasabah", null, null });

            migrationBuilder.InsertData(
                table: "BalanceHistories",
                columns: new[] { "Id", "AmountDiff", "BalanceId", "CreateAt", "CreateBy", "CurrentAmount", "DeleteAt", "DeleteBy", "IsDeleted", "IsOutgoing", "LastAmount", "Note", "TransactionName", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { new Guid("d0000000-0000-0000-0000-000000000001"), 2000000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, 2000000.0, null, null, false, false, 0.0, "", "Setor Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000002"), -500000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, 1500000.0, null, null, false, false, 2000000.0, "", "Tarik Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000003"), -250000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 5, 13, 0, 0, 0, DateTimeKind.Utc), null, 1250000.0, null, null, false, false, 1500000.0, "", "Transfer", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000004"), 1000000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, 2250000.0, null, null, false, false, 1250000.0, "", "Setor Tunai", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000005"), -350000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 15, 15, 0, 0, 0, DateTimeKind.Utc), null, 1900000.0, null, null, false, false, 2250000.0, "", "Pembayaran Listrik", null, null },
                    { new Guid("d0000000-0000-0000-0000-000000000006"), -400000.0, new Guid("c0000000-0000-0000-0000-000000000001"), new DateTime(2026, 10, 20, 11, 0, 0, 0, DateTimeKind.Utc), null, 1500000.0, null, null, false, false, 1900000.0, "", "Transfer", null, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CoopCode", "CoopName", "CreateAt", "CreateBy", "DeleteAt", "DeleteBy", "Email", "FirstName", "IsDeleted", "IsSystemMaster", "LastName", "PasswordHash", "PasswordSalt", "RoleId", "UpdateAt", "UpdateBy", "Username" },
                values: new object[] { new Guid("b0000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "nasabah.seed@uts.local", "Nasabah", false, false, "Seed", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), null, null, "nasabah_seed" });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_UserId",
                table: "Accounts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BalanceHistories_BalanceId",
                table: "BalanceHistories",
                column: "BalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Balances_AccountId",
                table: "Balances",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_FinanceSettings_UserId",
                table: "FinanceSettings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenus_RoleId",
                table: "RoleMenus",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenus_SideMenuId",
                table: "RoleMenus",
                column: "SideMenuId");

            migrationBuilder.CreateIndex(
                name: "IX_SideMenus_ParentSideMenuId",
                table: "SideMenus",
                column: "ParentSideMenuId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BalanceHistories");

            migrationBuilder.DropTable(
                name: "FinanceSettings");

            migrationBuilder.DropTable(
                name: "RoleMenus");

            migrationBuilder.DropTable(
                name: "Balances");

            migrationBuilder.DropTable(
                name: "SideMenus");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
