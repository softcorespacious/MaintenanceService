using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MaintenanceService.Constants;

namespace MaintenanceService.Validation;

/// <summary>
/// Validates that a string value is contained in the configured allowed values (case-sensitive).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AllowedValuesAttribute : ValidationAttribute
{
    private readonly string[] _allowedValues;

    public AllowedValuesAttribute(string[] allowedValues)
    {
        _allowedValues = allowedValues ?? throw new ArgumentNullException(nameof(allowedValues));
    }

    /// <summary>
    /// Validates the supplied value.
    /// </summary>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not string s)
        {
            return new ValidationResult(BuildErrorMessage(value));
        }

        if (_allowedValues.Contains(s))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(BuildErrorMessage(s));
    }

    private string BuildErrorMessage(object? value)
    {
        var accepted = string.Join(MaintenanceConstants.Validation.ListSeparator, _allowedValues);
        return string.Format(MaintenanceConstants.Validation.AllowedValuesErrorTemplate, value, accepted);
    }
}

