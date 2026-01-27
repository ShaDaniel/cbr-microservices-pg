using Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Infrastructure;

public class Repository : DbContext
{
    public Repository(DbContextOptions options) : base(options)
    {

    }
    public DbSet<CurrencyRate> CurrencyRates { get; set; }
    public DbSet<User> Users { get; set; }
}
