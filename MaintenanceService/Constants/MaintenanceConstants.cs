using System.Collections.Generic;

namespace MaintenanceService.Constants;

/// <summary>
/// Single source of truth for shared string values used across the service.
/// </summary>
public static class MaintenanceConstants
{
    public static class Api
    {
        public static class Routes
        {
            public const string Health = "api/maintenance/health";
            public const string SoftwareBase = "api/software";
            public const string SoftwareById = "{id}";
            public const string HardwareBase = "api/hardware";
            public const string HardwareById = "{id}";
            public const string HardwareCondition = "{id}/condition";
        }

        public static class Headers
        {
            public const string UserRole = "X-User-Role";
            public const string UserId = "X-User-Id";
        }

        public static class Messages
        {
            public const string Forbidden = "You do not have permission to perform this action.";
            public const string UnexpectedError = "An unexpected error occurred.";
        }

        public static class ResponseFields
        {
            public const string Error = "error";
        }

        public static class Health
        {
            public const string Healthy = "healthy";
            public const string ServiceName = "MaintenanceService";
        }
    }

    public static class Configuration
    {
        public const string MaintenanceSettingsSection = "MaintenanceSettings";
    }

    public static class Cors
    {
        public const string PolicyName = "GatewayCors";
        public const string AllowedOrigin = "http://localhost:4200";
    }

    public static class Display
    {
        public const string MaskedSecret = "****";
    }

    public static class HttpClients
    {
        public const string NotificationClient = "NotificationClient";
    }

    public static class NotificationTypes
    {
        public const string SoftwareExpiry = "SoftwareExpiry";
        public const string HardwareWarranty = "HardwareWarranty";
    }

    public static class Logging
    {
        public const string AlertSent = "Expiry alert sent: {AlertType} for {ItemId}";
        public const string AlertSkippedMissingWebhook = "Expiry alert skipped: missing webhook URL";
        public const string ExpiryCheckJobStarting = "[ExpiryCheckJob] Starting expiry check...";
        public const string ExpiryCheckJobCompleted = "[ExpiryCheckJob] Completed — {softwareAlerts} software alerts, {hardwareAlerts} hardware alerts sent.";
        public const string ExpiryCheckJobError = "[ExpiryCheckJob] Error during expiry check cycle.";
    }

    public static class Validation
    {
        public const string AllowedValuesErrorTemplate = "Value '{0}' is not allowed. Accepted values are: {1}.";
        public const string ListSeparator = ", ";
    }

    public static class LabNames
    {
        public const string LabA = "Lab A";
        public const string LabB = "Lab B";
        public const string LabC = "Lab C";
        public const string LabD = "Lab D";
        public const string ServerRoom = "Server Room";

        public static readonly IReadOnlyList<string> All = new[]
        { LabA, LabB, LabC, LabD, ServerRoom };
    }

    public static class EquipmentTypes
    {
        public const string Computer = "Computer";
        public const string Printer = "Printer";
        public const string LCD = "LCD";
        public const string AC = "AC";
        public const string DigitalBoard = "Digital Board";

        public static readonly IReadOnlyList<string> All = new[]
        { Computer, Printer, LCD, AC, DigitalBoard };
    }

    public static class Condition
    {
        public const string Good = "Good";
        public const string NeedsRepair = "Needs Repair";
        public const string Decommissioned = "Decommissioned";

        public static readonly IReadOnlyList<string> All = new[]
        { Good, NeedsRepair, Decommissioned };
    }

    public static class Status
    {
        public const string Active = "Active";
        public const string ExpiringSoon = "Expiring Soon";
        public const string Expired = "Expired";

        public static readonly IReadOnlyList<string> All = new[]
        { Active, ExpiringSoon, Expired };
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string HOD = "HOD";
        public const string Instructor = "Instructor";
        public const string TechnicalStaff = "TechnicalStaff";
        public const string Student = "Student";
    }
}

