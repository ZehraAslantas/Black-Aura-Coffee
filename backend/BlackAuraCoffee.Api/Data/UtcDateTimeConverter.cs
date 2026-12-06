using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BlackAuraCoffee.Api.Data
{
    public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(
                v => v,
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }
}