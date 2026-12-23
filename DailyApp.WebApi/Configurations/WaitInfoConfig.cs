using DailyApp.WebApi.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyApp.WebApi.Configurations
{
    public class WaitInfoConfig : IEntityTypeConfiguration<WaitInfo>
    {
        public void Configure(EntityTypeBuilder<WaitInfo> builder)
        {
            builder.ToTable("T_WaitInfos");
            builder.HasKey(w => w.WaitId);
            builder.Property(w => w.Content).HasMaxLength(400);
        }
    }
}
