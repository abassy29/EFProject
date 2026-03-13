using EF_Project.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace EFProjectFinal.Data.Context
{
    public class MyDbContext : DbContext
    {


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=.;DataBase=EFProject;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var productLine1 = Guid.Parse("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0001");
            var productLine2 = Guid.Parse("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0002");
            var productLine3 = Guid.Parse("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0003");
            var productLine4 = Guid.Parse("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0004");
            var productLine5 = Guid.Parse("6a1f8c10-3a7b-4a5e-9b1a-1f0d8e7c0005");

            var product1 = Guid.Parse("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1001");
            var product2 = Guid.Parse("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1002");
            var product3 = Guid.Parse("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1003");
            var product4 = Guid.Parse("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1004");
            var product5 = Guid.Parse("7b2d9d21-4b8c-5b6f-ac2b-2e1f9f8d1005");

            var office1 = Guid.Parse("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2001");
            var office2 = Guid.Parse("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2002");
            var office3 = Guid.Parse("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2003");
            var office4 = Guid.Parse("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2004");
            var office5 = Guid.Parse("8c3eae32-5c9d-6c70-bd3c-3f2a0a9e2005");

            var employee1 = Guid.Parse("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3001");
            var employee2 = Guid.Parse("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3002");
            var employee3 = Guid.Parse("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3003");
            var employee4 = Guid.Parse("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3004");
            var employee5 = Guid.Parse("9d4fbf43-6dae-7d81-ce4d-4a3b1baf3005");

            var customer1 = Guid.Parse("ae50d054-7ebf-8e92-df5e-5b4c2cb04001");
            var customer2 = Guid.Parse("ae50d054-7ebf-8e92-df5e-5b4c2cb04002");
            var customer3 = Guid.Parse("ae50d054-7ebf-8e92-df5e-5b4c2cb04003");
            var customer4 = Guid.Parse("ae50d054-7ebf-8e92-df5e-5b4c2cb04004");
            var customer5 = Guid.Parse("ae50d054-7ebf-8e92-df5e-5b4c2cb04005");

            var order1 = Guid.Parse("bf61e165-8fc0-9fa3-e06f-6c5d3dc15001");
            var order2 = Guid.Parse("bf61e165-8fc0-9fa3-e06f-6c5d3dc15002");
            var order3 = Guid.Parse("bf61e165-8fc0-9fa3-e06f-6c5d3dc15003");
            var order4 = Guid.Parse("bf61e165-8fc0-9fa3-e06f-6c5d3dc15004");
            var order5 = Guid.Parse("bf61e165-8fc0-9fa3-e06f-6c5d3dc15005");

            var orderProduct1 = Guid.Parse("c072f276-a0d1-afb4-f170-7d6e4ed26001");
            var orderProduct2 = Guid.Parse("c072f276-a0d1-afb4-f170-7d6e4ed26002");
            var orderProduct3 = Guid.Parse("c072f276-a0d1-afb4-f170-7d6e4ed26003");
            var orderProduct4 = Guid.Parse("c072f276-a0d1-afb4-f170-7d6e4ed26004");
            var orderProduct5 = Guid.Parse("c072f276-a0d1-afb4-f170-7d6e4ed26005");

            var payment1 = Guid.Parse("d1830387-b1e2-bfc5-0281-8e7f5fe37001");
            var payment2 = Guid.Parse("d1830387-b1e2-bfc5-0281-8e7f5fe37002");
            var payment3 = Guid.Parse("d1830387-b1e2-bfc5-0281-8e7f5fe37003");
            var payment4 = Guid.Parse("d1830387-b1e2-bfc5-0281-8e7f5fe37004");
            var payment5 = Guid.Parse("d1830387-b1e2-bfc5-0281-8e7f5fe37005");



            var productLines = new List<ProductLine>
            {
                new ProductLine { Id = productLine1, DescInText = "Luxury Cars", DescInHTML = "<p>Luxury Cars Collection</p>", Image = "luxury_cars.jpg" },
                new ProductLine { Id = productLine2, DescInText = "Sport Bikes", DescInHTML = "<p>Sport Motorcycles</p>", Image = "sport_bikes.jpg" },
                new ProductLine { Id = productLine3, DescInText = "Jet Aircraft", DescInHTML = "<p>Modern Aircraft</p>", Image = "jet_aircraft.jpg" },
                new ProductLine { Id = productLine4, DescInText = "Warships", DescInHTML = "<p>Military Ships</p>", Image = "warships.jpg" },
                new ProductLine { Id = productLine5, DescInText = "Electric Trains", DescInHTML = "<p>High Speed Trains</p>", Image = "electric_trains.jpg" }
            };


            var products = new List<Product>
            {
                new Product { Id = product1, ProductLineId = productLine1, Name = "Lamborghini Aventador", Scale = 15, Vendor = "Auto Elite", PdtDescription = "Super luxury sports car", QtyInStock = 40, BuyPrice = 150.50m, MSRP = "350.00" },

                new Product { Id = product2, ProductLineId = productLine1, Name = "Rolls Royce Phantom", Scale = 15, Vendor = "Royal Motors", PdtDescription = "Luxury classic vehicle", QtyInStock = 20, BuyPrice = 200.00m, MSRP = "500.00" },

                new Product { Id = product3, ProductLineId = productLine2, Name = "Yamaha R1", Scale = 12, Vendor = "Speed Motors", PdtDescription = "High performance bike", QtyInStock = 60, BuyPrice = 70.00m, MSRP = "160.00" },

                new Product { Id = product4, ProductLineId = productLine3, Name = "F-16 Falcon", Scale = 20, Vendor = "AeroTech", PdtDescription = "Military fighter jet", QtyInStock = 12, BuyPrice = 220.00m, MSRP = "450.00" },

                new Product { Id = product5, ProductLineId = productLine5, Name = "Bullet Train Model", Scale = 18, Vendor = "RailSpeed", PdtDescription = "Japanese high-speed train", QtyInStock = 35, BuyPrice = 90.00m, MSRP = "200.00" }
            };


                        // Offices
                        var offices = new List<Office>
            {
                new Office { Id = office1, City = "New York", Phone = "+1 212 555 1122", Address1 = "5th Avenue", Address2 = "Floor 10", State = "NY", Country = "USA", PostalCode = 10001, Territory = "North America" },

                new Office { Id = office2, City = "Berlin", Phone = "+49 30 334455", Address1 = "Alexanderplatz", Address2 = "", State = "Berlin", Country = "Germany", PostalCode = 10178, Territory = "Europe" },

                new Office { Id = office3, City = "Dubai", Phone = "+971 4 998877", Address1 = "Sheikh Zayed Road", Address2 = "Office 501", State = "Dubai", Country = "UAE", PostalCode = 00000, Territory = "Middle East" },

                new Office { Id = office4, City = "Toronto", Phone = "+1 416 445566", Address1 = "King Street", Address2 = "", State = "Ontario", Country = "Canada", PostalCode = 55220, Territory = "North America" },

                new Office { Id = office5, City = "Singapore", Phone = "+65 778899", Address1 = "Marina Bay", Address2 = "", State = "Singapore", Country = "Singapore", PostalCode = 018956, Territory = "Asia" }
            };


            var employees = new List<Employee>
            {
                new Employee { Id = employee1, OfficeId = office1, ReportsToId = null, LastName = "Johnson", FirstName = "Michael", Extension = "x1000", Email = "mjohnson@models.com", JobTitle = "CEO" },

                new Employee { Id = employee2, OfficeId = office1, ReportsToId = employee1, LastName = "Smith", FirstName = "Anna", Extension = "x2000", Email = "asmith@models.com", JobTitle = "Sales Manager" },

                new Employee { Id = employee3, OfficeId = office2, ReportsToId = employee2, LastName = "Schneider", FirstName = "Karl", Extension = "x3000", Email = "kschneider@models.com", JobTitle = "Sales Rep" },

                new Employee { Id = employee4, OfficeId = office3, ReportsToId = employee2, LastName = "Hassan", FirstName = "Omar", Extension = "x4000", Email = "ohassan@models.com", JobTitle = "Sales Rep" },

                new Employee { Id = employee5, OfficeId = office4, ReportsToId = employee2, LastName = "Brown", FirstName = "Emily", Extension = "x5000", Email = "ebrown@models.com", JobTitle = "Sales Rep" }
            };


           var customers = new List<Customer>
            {
                new Customer { Id = customer1, EmployeeId = employee3, Name = "Future Models", LastName = "Taylor", FirstName = "James", Phone = "5551234", Address1 = "Oxford Street", Address2 = "", City = "London", State = "", PostalCode = 1000, Country = "UK", CreditLimit = 50000m },

                new Customer { Id = customer2, EmployeeId = employee4, Name = "Elite Collectors", LastName = "Ahmed", FirstName = "Ali", Phone = "5556789", Address1 = "Downtown", Address2 = "", City = "Dubai", State = "", PostalCode = 2000, Country = "UAE", CreditLimit = 75000m },

                new Customer { Id = customer3, EmployeeId = employee5, Name = "Model World", LastName = "Wilson", FirstName = "Chris", Phone = "5553333", Address1 = "Queen Street", Address2 = "", City = "Toronto", State = "Ontario", PostalCode = 3000, Country = "Canada", CreditLimit = 62000m },

                new Customer { Id = customer4, EmployeeId = employee3, Name = "Toy Universe", LastName = "Lopez", FirstName = "Maria", Phone = "5559999", Address1 = "Gran Via", Address2 = "", City = "Madrid", State = "", PostalCode = 28001, Country = "Spain", CreditLimit = 45000m },

                new Customer { Id = customer5, EmployeeId = employee4, Name = "Collectors Hub", LastName = "Chen", FirstName = "Wei", Phone = "5558888", Address1 = "Orchard Road", Address2 = "", City = "Singapore", State = "", PostalCode = 4000, Country = "Singapore", CreditLimit = 80000m }
            };


                        
             var orders = new List<Order>
            {
                new Order { Id = order1, CustomerId = customer1, OrderDate = new DateTime(2025,1,10), RequiredDate = new DateTime(2025,1,20), ShippedDate = new DateTime(2025,1,15), Status = 1, Comments = "Priority shipping" },

                new Order { Id = order2, CustomerId = customer2, OrderDate = new DateTime(2025,2,5), RequiredDate = new DateTime(2025,2,18), ShippedDate = new DateTime(2025,2,12), Status = 1, Comments = "" },

                new Order { Id = order3, CustomerId = customer3, OrderDate = new DateTime(2025,3,1), RequiredDate = new DateTime(2025,3,15), ShippedDate = new DateTime(2025,3,10), Status = 1, Comments = "Handle with care" },

                new Order { Id = order4, CustomerId = customer4, OrderDate = new DateTime(2025,4,8), RequiredDate = new DateTime(2025,4,20), ShippedDate = DateTime.MinValue, Status = 0, Comments = "Preparing order" },

                new Order { Id = order5, CustomerId = customer5, OrderDate = new DateTime(2025,5,12), RequiredDate = new DateTime(2025,5,25), ShippedDate = new DateTime(2025,5,18), Status = 1, Comments = "" }
            };


             var orderProducts = new List<Order_Product>
            {
                new Order_Product { Id = orderProduct1, OrderId = order1, ProductId = product1, Qty = 1, PriceEach = 350m },

                new Order_Product { Id = orderProduct2, OrderId = order1, ProductId = product3, Qty = 2, PriceEach = 160m },

                new Order_Product { Id = orderProduct3, OrderId = order2, ProductId = product2, Qty = 1, PriceEach = 500m },

                new Order_Product { Id = orderProduct4, OrderId = order3, ProductId = product4, Qty = 1, PriceEach = 450m },

                new Order_Product { Id = orderProduct5, OrderId = order4, ProductId = product5, Qty = 3, PriceEach = 200m }
            };


            var payments = new List<Payment>
            {
                new Payment { Id = payment1, CustomerId = customer1, PaymentDate = new DateTime(2025,1,25), Amount = 670m },

                new Payment { Id = payment2, CustomerId = customer2, PaymentDate = new DateTime(2025,2,22), Amount = 500m },

                new Payment { Id = payment3, CustomerId = customer3, PaymentDate = new DateTime(2025,3,30), Amount = 450m },

                new Payment { Id = payment4, CustomerId = customer4, PaymentDate = new DateTime(2025,4,15), Amount = 600m },

                new Payment { Id = payment5, CustomerId = customer5, PaymentDate = new DateTime(2025,5,30), Amount = 200m }
            };
        
            modelBuilder.Entity<ProductLine>().HasData(productLines);
            modelBuilder.Entity<Product>().HasData(products);
            modelBuilder.Entity<Office>().HasData(offices);      
            modelBuilder.Entity<Employee>().HasData(employees);  
            modelBuilder.Entity<Customer>().HasData(customers);  
            modelBuilder.Entity<Order>().HasData(orders);
            modelBuilder.Entity<Order_Product>().HasData(orderProducts);
            modelBuilder.Entity<Payment>().HasData(payments);
             modelBuilder.ApplyConfigurationsFromAssembly(typeof(DbContext).Assembly);

        }


        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductLine> ProductLines { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Order_Product> Order_Products { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
    }
}
