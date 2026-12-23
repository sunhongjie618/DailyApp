using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DailyApp.WebApi
{
    public class MyDesignTimeDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
    {
        public MyDbContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<MyDbContext> builder1 = new DbContextOptionsBuilder<MyDbContext>();
            string str = "Server=.;Database=WpfDailyApp;Trusted_Connection=True";
            builder1.UseSqlServer(str);
            MyDbContext ctx = new MyDbContext(builder1.Options);
            return ctx;
         }
    }
}
