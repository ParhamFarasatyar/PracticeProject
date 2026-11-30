using PracticeProject.Domain.BaseInfo.Logs;
using System.Data.Entity.ModelConfiguration;

namespace PracticeProject.Persistence.EntityConfigurations.Logs
{
    public class LogConfiguration : EntityTypeConfiguration<Log>
    {
        public LogConfiguration()
        {
            ToTable("Logs");

            HasKey(l => l.Id);

            Property(l => l.Date).IsRequired();

            Property(l => l.Location).IsOptional().HasMaxLength(2000);

            Property(l => l.Ip).IsOptional().HasMaxLength(45);

            Property(l => l.Description).IsRequired().IsMaxLength();

            Property(l => l.ExceptionType).IsOptional().HasMaxLength(500);

            Property(l => l.StackTrace).IsOptional().IsMaxLength();

            Property(l => l.RequestMethod).IsOptional().HasMaxLength(10);

            Property(l => l.UserId).IsOptional();

            Property(l => l.UserAgent).IsOptional().HasMaxLength(1000);
        }
    }
}
