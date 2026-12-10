using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Products.DTOs;

public record ProductDto(int Id, string Name, decimal Price, int Stock);
public record CreateProductDto(string Name, decimal Price, int Stock);
public record UpdateProductDto(int Id, string Name, decimal Price, int Stock);
