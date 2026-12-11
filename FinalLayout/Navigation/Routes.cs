namespace FinalLayout.Navigation;

public static class Routes
{
    public const string Home = "/";
    public const string Dashboard = "/dashboard";
    public const string NotFound = "/not-found";
    public const string HubTemplate = "/hub/{Key}";

    public const string MyPeople = "/people/my-people";
    public const string Onboard = "/people/onboard";
    public const string PeopleParameters = "/people/parameters";
    public const string OrganisationStructure = "/organisation-structure";
    public const string CustomFields = "/custom-fields";
    public const string Roles = "/roles-and-positions/roles";
    public const string Positions = "/roles-and-positions/positions";

    public const string AttendanceDashboard = "/attendance-dashboard";
    public const string AttendanceClockings = "/attendance-clockings";
    public const string AttendanceTimesheets = "/attendance-timesheets";
    public const string AttendanceAbsence = "/attendance-absence";

    public const string WorkingPatterns = "/patterns-and-classifications/working-patterns";
    public const string WorkingDayTemplates = "/patterns-and-classifications/working-day-templates";
    public const string WorkingPatternClassifications =
        "/patterns-and-classifications/working-pattern-classifications";
    public const string WorkingDayClassifications =
        "/patterns-and-classifications/working-day-classifications";
    public const string FlexitimeSchemes = "/flexitime-schemes";
    public const string CalculationRules = "/calculation-rules";

    public const string Payrolls = "/payrolls";
    public const string RoundingAndGracing = "/rounding-and-gracing";

    public static string Hub(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return $"/hub/{Uri.EscapeDataString(key)}";
    }

    public static string AppRelative(string path) => path == "/" ? "." : path.TrimStart('/');
}
