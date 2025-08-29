using System;
using Domain.ValuesObjects;

namespace Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string? Name { get; set; } = default!;
    public string? Description { get; set; }
    public Money Price { get; set; }
    public bool IsActive { get; set; }

    private Product() { } // EF
}
