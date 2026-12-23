using DailyApp.WebApi.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyApp.WebApi.Configurations
{
    public class MemoInfoConfig : IEntityTypeConfiguration<MemoInfo>
    {
        public void Configure(EntityTypeBuilder<MemoInfo> builder)
        {
            builder.ToTable("T_MenmoInfos");
            builder.HasKey(x => x.MemoId);
            builder.Property(x => x.Title).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Content).IsRequired();
        }
    }
}
