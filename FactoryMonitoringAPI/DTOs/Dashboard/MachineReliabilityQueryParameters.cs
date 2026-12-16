using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.DTOs.Dashboard
{
    public class MachineReliabilityQueryParameters : IValidatableObject
    {
        private DateTime? _from;

        public DateTime? From
        {
            get
            {
                var to = NormalizeToUtc(To ?? DateTime.UtcNow);
                return _from ?? GetDefaultFrom(to);
            }
            set => _from = value;
        }

        public DateTime? To { get; set; } = DateTime.UtcNow;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var to = NormalizeToUtc(To ?? DateTime.UtcNow);
            var from = NormalizeToUtc(_from ?? GetDefaultFrom(to));

            if (from >= to)
            {
                yield return new ValidationResult(
                    "From must be earlier than To.",
                    new[] { nameof(From), nameof(To) });
            }
            else if (to - from > TimeSpan.FromDays(365))
            {
                yield return new ValidationResult(
                    "The reliability window cannot exceed 365 days.",
                    new[] { nameof(From), nameof(To) });
            }
        }

        private static DateTime GetDefaultFrom(DateTime to)
        {
            return to < DateTime.MinValue.AddDays(30)
                ? DateTime.MinValue
                : to.AddDays(-30);
        }

        private static DateTime NormalizeToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
            };
        }
    }
}
