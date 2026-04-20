using Microsoft.EntityFrameworkCore;
using Lecture_04.Models;
using Microsoft.Extensions.Configuration;

namespace Lecture_04.Data;

public class AppDbContext: DbContext
{
    public DbSet<Wallet> Wallets { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json")
                                                                      .Build();

        var connectionString = configuration.GetSection("constr").Value;
    
        optionsBuilder.UseSqlServer(connectionString);
    }
}
