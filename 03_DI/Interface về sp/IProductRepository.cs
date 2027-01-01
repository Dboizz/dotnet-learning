using System;
using System.Collections.Generic;
using System.Text;

interface IProductRepository {
    Task<List<Product>> LayTatCaAsync();
}
