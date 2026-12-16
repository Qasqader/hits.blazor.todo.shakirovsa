using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketBookingApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalSeats = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConfirmationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    SeatNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Category", "Description", "Price", "StartsAt", "Title", "TotalSeats", "Venue" },
                values: new object[,]
                {
                    { 1, "Концерт", "Живой оркестр и рок-хиты в одном вечере.", 2500m, new DateTime(2026, 12, 20, 19, 0, 0, 0, DateTimeKind.Unspecified), "Концерт «Симфония рока»", 6, "КЗ «Октябрьский»" },
                    { 2, "Театр", "Классическая постановка по Чехову.", 1800m, new DateTime(2026, 12, 27, 18, 30, 0, 0, DateTimeKind.Unspecified), "Спектакль «Вишнёвый сад»", 6, "Драмтеатр" },
                    { 3, "Стендап", "Открытый микрофон и лучшие комики города.", 3200m, new DateTime(2027, 1, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), "Стендап-вечер", 6, "Клуб «Атмосфера»" }
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "BookingId", "EventId", "Price", "SeatNumber", "Status" },
                values: new object[,]
                {
                    { 1, null, 1, 2500m, "Ряд 1, место 1", 0 },
                    { 2, null, 1, 2500m, "Ряд 1, место 2", 0 },
                    { 3, null, 1, 2500m, "Ряд 1, место 3", 0 },
                    { 4, null, 1, 2500m, "Ряд 2, место 1", 0 },
                    { 5, null, 1, 2500m, "Ряд 2, место 2", 0 },
                    { 6, null, 1, 2500m, "Ряд 2, место 3", 0 },
                    { 7, null, 2, 1800m, "Ряд 1, место 1", 0 },
                    { 8, null, 2, 1800m, "Ряд 1, место 2", 0 },
                    { 9, null, 2, 1800m, "Ряд 1, место 3", 0 },
                    { 10, null, 2, 1800m, "Ряд 2, место 1", 0 },
                    { 11, null, 2, 1800m, "Ряд 2, место 2", 0 },
                    { 12, null, 2, 1800m, "Ряд 2, место 3", 0 },
                    { 13, null, 3, 3200m, "Ряд 1, место 1", 0 },
                    { 14, null, 3, 3200m, "Ряд 1, место 2", 0 },
                    { 15, null, 3, 3200m, "Ряд 1, место 3", 0 },
                    { 16, null, 3, 3200m, "Ряд 2, место 1", 0 },
                    { 17, null, 3, 3200m, "Ряд 2, место 2", 0 },
                    { 18, null, 3, 3200m, "Ряд 2, место 3", 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId",
                table: "Bookings",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_BookingId",
                table: "Tickets",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_EventId",
                table: "Tickets",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");
        }
    }
}
