using System.Text.RegularExpressions;

public class Product {
    public int ID { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string[] Colors { get; set; }
    public int Brand { get; set; }

    public Product(int iD, string name, double price, string[] colors, int brand)
    {
        ID = iD;
        Name = name;
        Price = price;
        Colors = colors;
        Brand = brand;
    }

    public override string ToString()
    {
        return $"{ID,3}, {Name,15}, {Price,6}, {Brand,2}, {string.Join(",", Colors)}";
    }
}

public class Brand {
    public string Name { get; set; }
    public int ID { get; set; }
}

class Program {
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var brands = new List<Brand>() {
            new Brand{ID = 1, Name = "Công ty AAA"},
            new Brand{ID = 2, Name = "Công ty BBB"},
            new Brand{ID = 4, Name = "Công ty CCC"},
        };

        var products = new List<Product>()
        {
            new Product(1, "Bàn trà",    400, new string[] {"Xám", "Xanh"},         2),
            new Product(2, "Tranh treo", 400, new string[] {"Vàng", "Xanh"},        1),
            new Product(3, "Đèn trùm",   500, new string[] {"Trắng"},               3),
            new Product(4, "Bàn học",    200, new string[] {"Trắng", "Xanh"},       1),
            new Product(5, "Túi da",     300, new string[] {"Đỏ", "Đen", "Vàng"},   2),
            new Product(6, "Giường ngủ", 500, new string[] {"Trắng"},               2),
            new Product(7, "Tủ áo",      600, new string[] {"Trắng"},               3),
        };
        //-------------------------------------------------------------
        //Lesson1: tạo và dùng câu query cơ bản và sử dụng lambda P1
        //Console.WriteLine("=== QUERY 1 ===");
        //var query1 = from p1 in products
        //             where p1.Price >= 500
        //             select p1;
        //foreach (var item in query1) {
        //    Console.WriteLine(item);
        //}

        //Console.WriteLine("=== QUERY 2 ===");
        //var query2 = from p2 in products
        //             where p2.Brand == 2
        //             orderby p2.Price descending
        //             select p2.Name;
        //foreach (var item in query2) {
        //    Console.WriteLine(item);
        //}

        //Console.WriteLine("=== QUERY 3 ===");
        //Console.Write("Nhập ID: ");
        //int id = int.Parse(Console.ReadLine()!);
        //var query3 = from p3 in products
        //             where p3.ID == id
        //             select p3;
        //if (!query3.Any()) {
        //    Console.WriteLine("Không tìm thấy");
        //}
        //else {
        //    foreach (var item in query3) {
        //        Console.WriteLine(item.Name);
        //    }
        //}

        //Console.WriteLine("=== QUERY 4 ===");
        //var query = from p4 in products
        //            group p4 by p4.Brand into g
        //            select new()
        //            {
        //                MaHang = g.Key,
        //                SoLuong = g.Count(),
        //                Gia = g.Sum(p => p.Price)
        //            };
        //foreach (var item in query)
        //    Console.WriteLine($"Mã sản phẩm: {item.MaHang}: {item.SoLuong} sản phẩm, tổng {item.Gia}");

        //----------------------------------------------------------------
        //Console.WriteLine("=== QUERY 1 ===");
        //var query1 = products
        //    .Where(p => p.Price < 400)
        //    .Select(p => p.Name);
        //foreach (var product in query1) {
        //    Console.WriteLine(product);
        //}

        //Console.WriteLine("=== QUERY 2 ===");
        //var query2 = products
        //    .OrderBy(p => p.Price)
        //    .Select(p => p.Name);
        //foreach (var product in query2) {
        //    Console.WriteLine(product);
        //}

        //Console.WriteLine("=== QUERY 3 ===");
        //var query3 = products
        //    .Where(p => p.Colors.Contains("Trắng"))
        //    .OrderByDescending(p => p.Price)
        //    .Select(p => p.Name);
        //foreach (var product in query3) {
        //    Console.WriteLine(product);
        //}

        //---------------------------------------------------------------
        //Lesson2: dùng query với lambda P2

        //Console.WriteLine("=== QUERY 4 ===");
        //var query4 = products
        //    .GroupBy(p => p.Brand)
        //    .OrderBy(g => g.Key)
        //    .Select(g => new
        //    {
        //        MaHang = g.Key,
        //        CaoNhat = g.Max(sp => sp.Price),
        //        TrungBinh = g.Average(sp => sp.Price),
        //    });

        //foreach (var product in query4) {
        //    Console.WriteLine($"Hãng: {product.MaHang}, cao nhat: {product.CaoNhat}, trung binh: {product.TrungBinh}");
        //}

        //Console.WriteLine("=== QUERY 5 ===");
        //var query5 = products
        //    .Where(p => p.Price >= 400)
        //    .Join(brands,
        //    p => p.Brand,
        //    b => b.ID,
        //    (p, b) => new
        //    {
        //        SanPham = p.Name,
        //        TenHang = b.Name
        //    });

        //foreach(var product in query5) {
        //    Console.WriteLine($"Sản phẩm: {product.SanPham} - Tên hãng: {product.TenHang}");
        //}

        //Console.WriteLine("=== QUERY 6 ===");
        //var query6 = products
        //    .GroupBy(p => p.Brand)
        //    .OrderByDescending(g => g.Count())
        //    .Select(g => new
        //    {
        //        MaHang = g.Key,
        //        SoLuongSP = g.Count(),
        //        ThapNhat = g.Min(sp => sp.Price)
        //    });
        //foreach (var item in query6) {
        //    Console.WriteLine($"Hãng {item.MaHang}: {item.SoLuongSP} sản phẩm, thấp nhất {item.ThapNhat}");
        //}

        //Console.WriteLine("=== QUERY7 ===");
        //var query7 = products
        //    .GroupBy(p => p.Price)
        //    .Where(g => g.Count() >= 2)
        //    .Select(g => new
        //    {
        //        Gia = g.Key,
        //        SoLuongSP = g.Count()
        //    });
        //foreach(var item in query7) {
        //    Console.WriteLine($"Giá {item.Gia}: {item.SoLuongSP} sản phẩm");
        //}

        //Console.WriteLine("=== QUERY8 ===");
        //var query8 = products
        //    .Where(p => p.Price < 400)
        //    .OrderBy(p => p.Price)
        //    .Join(brands,
        //    p => p.Brand,
        //    b => b.ID,
        //    (p, b) => new
        //    {
        //        TenSP = p.Name,
        //        Gia = p.Price,
        //        TenHang = b.Name
        //    });
        //foreach(var product in query8) {
        //    Console.WriteLine($"{product.TenSP} - {product.Gia} - {product.TenHang}");
        //}

        //Console.WriteLine("=== QUERY9 ===");
        //var query9 = products
        //    .Join(brands,
        //    p => p.Brand,
        //    b => b.ID,
        //    (p, b) => new
        //    {
        //        TenHang = b.Name,
        //        Gia = p.Price
        //    })
        //    .GroupBy(g => g.TenHang)
        //    .Select(g => new
        //    {
        //        TenHang = g.Key,
        //        TongSP = g.Sum(sp => sp.Gia)
        //    })
        //    .OrderBy(g => g.TenHang);
        //foreach(var product in query9) {
        //    Console.WriteLine($"{product.TenHang}: {product.TongSP}");
        //}
    }
}