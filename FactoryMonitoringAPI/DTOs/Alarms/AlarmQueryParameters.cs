using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Alarms
{
    public class AlarmQueryParameters : IValidatableObject 
    {
        [Range(1, int.MaxValue)]
        public int? MachineId { get; set; }

        [EnumDataType(typeof(AlarmSeverity))]
        public AlarmSeverity? Severity { get; set; }

        public bool? IsAcknowledged { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        [RegularExpression("^(?i:asc|desc)$")]
        public string SortDirection { get; set; } = "desc";

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (From.HasValue && To.HasValue && From.Value > To.Value)
            {
                yield return new ValidationResult(
                    "The From value must be earlier than or equal to the To value.",
                    new[] { nameof(From), nameof(To) });
            }
        }
    }
}
