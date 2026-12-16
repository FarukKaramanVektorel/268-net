using System;
using System.Collections.Generic;
using System.Text;

namespace LinqToObject
{ 

    public record Customer(int Id, string Name, string City, string Segment);

    public record Order(int Id, int CustomerId, string ProductName, decimal Amount, DateTime OrderDate);

    public record DiscountRule(string City, string Segment, decimal Rate);

    public static class FakeData
    {
        public static List<Customer> Customers { get; } =
        [
            new(1, "Ayşe Yılmaz", "Ankara", "Kurumsal"),
        new(2, "Mehmet Kaya", "İstanbul", "Bireysel"),
        new(3, "Zeynep Demir", "İzmir", "Kurumsal"),
        new(4, "Can Öztürk", "Ankara", "Bireysel"),
        new(5, "Elif Şahin", "Bursa", "Kurumsal") // Hiç siparişi yok (Left Join testi için)
        ];

        public static List<Order> Orders { get; } =
        [
            new(101, 1, "Laptop", 45000m, new DateTime(2026, 11, 10)),
        new(102, 1, "Monitör", 12500m, new DateTime(2026, 11, 15)),
        new(103, 2, "Klavye", 2200m, new DateTime(2026, 11, 18)),
        new(104, 3, "Sunucu Kabini", 85000m, new DateTime(2026, 12, 01)),
        new(105, 4, "Kulaklık", 3400m, new DateTime(2026, 12, 05)),
        new(106, 99, "Bilinmeyen Müşteri Ürünü", 900m, new DateTime(2026, 12, 08)) // Eşleşmeyen CustomerId
        ];

        public static List<DiscountRule> DiscountRules { get; } =
        [
            new("Ankara", "Kurumsal", 0.15m),
        new("İstanbul", "Bireysel", 0.05m),
        new("İzmir", "Kurumsal", 0.10m),
        new("Ankara", "Bireysel", 0.08m)
        ];
    }
}
