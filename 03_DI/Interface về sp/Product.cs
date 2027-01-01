using System;
using System.Collections.Generic;
using System.Text;

class Product {
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Price: {Price}";
    }

    public static List<Product> data()
    {
        var products = new List<Product>
        {
            new Product(1, "Bàn phím", 350),
            new Product(2, "Chuột", 150),
            new Product(3, "Màn hình", 3000),
            new Product(4, "Tai nghe", 500),
            new Product(5, "Webcam", 700),
        };
        return products.ToList();
    }
}
