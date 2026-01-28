using Microsoft.EntityFrameworkCore;

namespace MarketingApp.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<MarketingBrief> MarketingBriefs => Set<MarketingBrief>();
}

public class MarketingBrief
{
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public string Audience { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
