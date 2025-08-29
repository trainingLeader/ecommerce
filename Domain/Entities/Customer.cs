using System;
using Domain.ValuesObjects;

namespace Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string? FirstName { get; set; } = default!;
    public string? LastName { get; set; } = default!;
    public Email Email { get; set; }
    private Customer() { }
}
