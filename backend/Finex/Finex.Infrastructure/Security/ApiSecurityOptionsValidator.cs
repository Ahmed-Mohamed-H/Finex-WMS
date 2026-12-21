using Microsoft.Extensions.Options;

namespace Finex.Infrastructure.Security
{
    public sealed class ApiSecurityOptionsValidator : IValidateOptions<ApiSecurityOptions>
    {
        private const int MinSecretLength = 32;

        public ValidateOptionsResult Validate(string? name, ApiSecurityOptions options)
        {
            if (options is null)
            {
                return ValidateOptionsResult.Fail(
                    $"{ApiSecurityOptions.SectionName} options must be configured.");
            }

            if (string.IsNullOrWhiteSpace(options.CurrentSecret) ||
                options.CurrentSecret.AsSpan().Trim().Length < MinSecretLength)
            {
                return ValidateOptionsResult.Fail(
                    $"{ApiSecurityOptions.SectionName}:CurrentSecret must be configured and contain at least {MinSecretLength} non-whitespace characters.");
            }

            if (!string.IsNullOrEmpty(options.PreviousSecret) &&
                options.PreviousSecret.AsSpan().Trim().Length < MinSecretLength)
            {
                return ValidateOptionsResult.Fail(
                    $"{ApiSecurityOptions.SectionName}:PreviousSecret must contain at least {MinSecretLength} non-whitespace characters when configured (leave null or empty to disable).");
            }

            return ValidateOptionsResult.Success;
        }
    }
}