using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactoryMonitoringAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMachineStatusHistoryAndRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Machines",  
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateTable(
                name: "MachineStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatus = table.Column<int>(type: "int", nullable: true),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineStatusHistories_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MachineStatusHistories_MachineId_ChangedAt",
                table: "MachineStatusHistories",
                columns: new[] { "MachineId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MachineStatusHistories_NewStatus",
                table: "MachineStatusHistories",
                column: "NewStatus");

            // Baseline history record for each existing machine
            migrationBuilder.Sql(
                """
                INSERT INTO [MachineStatusHistories] ([MachineId], [PreviousStatus], [NewStatus], [ChangedAt], [Reason])
                SELECT [Id], NULL, [Status], [CreatedAt], NULL
                FROM [Machines];
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MachineStatusHistories");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Machines");
        }
    }
}