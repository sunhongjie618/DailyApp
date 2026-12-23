using DailyApp.WebApi.DataModel;
using Microsoft.EntityFrameworkCore;

namespace DailyApp.WebApi
{
    public class MyDbContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<MemoInfo> MemoInfos { get; set; }
        public DbSet<WaitInfo> WaitInfos { get; set; }
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        }
    }
}
