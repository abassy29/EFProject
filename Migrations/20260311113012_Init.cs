using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EF_Project.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: false),
                    Territory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DescInText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescInHTML = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductLines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportsToId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Employees_ReportsToId",
                        column: x => x.ReportsToId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employees_Offices_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "Offices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scale = table.Column<int>(type: "int", nullable: false),
                    Vendor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PdtDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyInStock = table.Column<int>(type: "int", nullable: false),
                    BuyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MSRP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductLineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_ProductLines_ProductLineId",
                        column: x => x.ProductLineId,
                        principalTable: "ProductLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShippedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Order_Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    PriceEach = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Order_Products_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Order_Products_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Offices",
                columns: new[] { "Id", "Address1", "Address2", "City", "Country", "Phone", "PostalCode", "State", "Territory" },
                values: new object[,]
                {
                    { new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2001"), "5th Avenue", "Floor 10", "New York", "USA", "+1 212 555 1122", 10001, "NY", "North America" },
                    { new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2002"), "Alexanderplatz", "", "Berlin", "Germany", "+49 30 334455", 10178, "Berlin", "Europe" },
                    { new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2003"), "Sheikh Zayed Road", "Office 501", "Dubai", "UAE", "+971 4 998877", 0, "Dubai", "Middle East" },
                    { new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2004"), "King Street", "", "Toronto", "Canada", "+1 416 445566", 55220, "Ontario", "North America" },
                    { new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2005"), "Marina Bay", "", "Singapore", "Singapore", "+65 778899", 18956, "Singapore", "Asia" }
                });

            migrationBuilder.InsertData(
                table: "ProductLines",
                columns: new[] { "Id", "DescInHTML", "DescInText", "Image" },
                values: new object[,]
                {
                    { new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0001"), "<p>Luxury Cars Collection</p>", "Luxury Cars", "luxury_cars.jpg" },
                    { new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0002"), "<p>Sport Motorcycles</p>", "Sport Bikes", "sport_bikes.jpg" },
                    { new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0003"), "<p>Modern Aircraft</p>", "Jet Aircraft", "jet_aircraft.jpg" },
                    { new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0004"), "<p>Military Ships</p>", "Warships", "warships.jpg" },
                    { new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0005"), "<p>High Speed Trains</p>", "Electric Trains", "electric_trains.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeId", "ReportsToId" },
                values: new object[] { new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3001"), "mjohnson@models.com", "x1000", "Michael", "CEO", "Johnson", new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2001"), null });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BuyPrice", "MSRP", "Name", "PdtDescription", "ProductLineId", "QtyInStock", "Scale", "Vendor" },
                values: new object[,]
                {
                    { new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1001"), 150.50m, "350.00", "Lamborghini Aventador", "Super luxury sports car", new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0001"), 40, 15, "Auto Elite" },
                    { new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1002"), 200.00m, "500.00", "Rolls Royce Phantom", "Luxury classic vehicle", new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0001"), 20, 15, "Royal Motors" },
                    { new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1003"), 70.00m, "160.00", "Yamaha R1", "High performance bike", new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0002"), 60, 12, "Speed Motors" },
                    { new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1004"), 220.00m, "450.00", "F-16 Falcon", "Military fighter jet", new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0003"), 12, 20, "AeroTech" },
                    { new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1005"), 90.00m, "200.00", "Bullet Train Model", "Japanese high-speed train", new Guid("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0005"), 35, 18, "RailSpeed" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeId", "ReportsToId" },
                values: new object[,]
                {
                    { new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3002"), "asmith@models.com", "x2000", "Anna", "Sales Manager", "Smith", new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2001"), new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3001") },
                    { new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3003"), "kschneider@models.com", "x3000", "Karl", "Sales Rep", "Schneider", new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2002"), new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3002") },
                    { new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3004"), "ohassan@models.com", "x4000", "Omar", "Sales Rep", "Hassan", new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2003"), new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3002") },
                    { new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3005"), "ebrown@models.com", "x5000", "Emily", "Sales Rep", "Brown", new Guid("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2004"), new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3002") }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address1", "Address2", "City", "Country", "CreditLimit", "EmployeeId", "FirstName", "LastName", "Name", "Phone", "PostalCode", "State" },
                values: new object[,]
                {
                    { new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04001"), "Oxford Street", "", "London", "UK", 50000m, new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3003"), "James", "Taylor", "Future Models", "5551234", 1000, "" },
                    { new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04002"), "Downtown", "", "Dubai", "UAE", 75000m, new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3004"), "Ali", "Ahmed", "Elite Collectors", "5556789", 2000, "" },
                    { new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04003"), "Queen Street", "", "Toronto", "Canada", 62000m, new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3005"), "Chris", "Wilson", "Model World", "5553333", 3000, "Ontario" },
                    { new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04004"), "Gran Via", "", "Madrid", "Spain", 45000m, new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3003"), "Maria", "Lopez", "Toy Universe", "5559999", 28001, "" },
                    { new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04005"), "Orchard Road", "", "Singapore", "Singapore", 80000m, new Guid("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3004"), "Wei", "Chen", "Collectors Hub", "5558888", 4000, "" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Comments", "CustomerId", "OrderDate", "RequiredDate", "ShippedDate", "Status" },
                values: new object[,]
                {
                    { new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15001"), "Priority shipping", new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04001"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15002"), "", new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04002"), new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15003"), "Handle with care", new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04003"), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15004"), "Preparing order", new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04004"), new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15005"), "", new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04005"), new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CustomerId", "PaymentDate" },
                values: new object[,]
                {
                    { new Guid("d1830387-b1e2-bfc5-0281-8e7f5fe37001"), 670m, new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04001"), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("d1830387-b1e2-bfc5-0281-8e7f5fe37002"), 500m, new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04002"), new DateTime(2025, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("d1830387-b1e2-bfc5-0281-8e7f5fe37003"), 450m, new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04003"), new DateTime(2025, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("d1830387-b1e2-bfc5-0281-8e7f5fe37004"), 600m, new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04004"), new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("d1830387-b1e2-bfc5-0281-8e7f5fe37005"), 200m, new Guid("ae50d054-7ebf-8e92-df5e-5b4c2cb04005"), new DateTime(2025, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Order_Products",
                columns: new[] { "Id", "OrderId", "PriceEach", "ProductId", "Qty" },
                values: new object[,]
                {
                    { new Guid("c072f276-a0d1-afb4-f170-7d6e4ed26001"), new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15001"), 350m, new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1001"), 1 },
                    { new Guid("c072f276-a0d1-afb4-f170-7d6e4ed26002"), new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15001"), 160m, new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1003"), 2 },
                    { new Guid("c072f276-a0d1-afb4-f170-7d6e4ed26003"), new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15002"), 500m, new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1002"), 1 },
                    { new Guid("c072f276-a0d1-afb4-f170-7d6e4ed26004"), new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15003"), 450m, new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1004"), 1 },
                    { new Guid("c072f276-a0d1-afb4-f170-7d6e4ed26005"), new Guid("bf61e165-8fc0-9fa3-e06f-6c5d3dc15004"), 200m, new Guid("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1005"), 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_EmployeeId",
                table: "Customers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_OfficeId",
                table: "Employees",
                column: "OfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ReportsToId",
                table: "Employees",
                column: "ReportsToId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_OrderId",
                table: "Order_Products",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_ProductId",
                table: "Order_Products",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CustomerId",
                table: "Payments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductLineId",
                table: "Products",
                column: "ProductLineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Order_Products");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "ProductLines");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Offices");
        }
    }
}
