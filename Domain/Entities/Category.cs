using System;

namespace Domain.Entities;

public class Category
{
    public int Id { get; private set; }
    public string? Name { get; set; } = default!;
    private Category() { }
}
