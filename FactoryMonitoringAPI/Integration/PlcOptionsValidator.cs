using Microsoft.Extensions.Options;

namespace FactoryMonitoringAPI.Integration
{
    public sealed class PlcOptionsValidator : IValidateOptions<PlcOptions>
    {
        public ValidateOptionsResult Validate(string? name, PlcOptions options)
        {
            return options.IsValid(out var failureMessage)
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(failureMessage);
        }
    }
}
