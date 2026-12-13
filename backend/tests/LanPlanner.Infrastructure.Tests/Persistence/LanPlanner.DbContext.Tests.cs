using LanPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Tests.Persistence;

[TestClass]
public partial class LanPlannerDbContextTests
{
    private LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }
}
