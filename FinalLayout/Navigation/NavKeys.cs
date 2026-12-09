namespace FinalLayout.Navigation;

public static class NavKeys
{
    public const string Home = "home";
    public const string Dashboard = "dashboard";

    public static class People
    {
        public const string Group = "people";
        public const string Hub = "people.hub";
        public const string MyPeople = "people.my-people";
        public const string Onboard = "people.onboard";
        public const string Parameters = "people.parameters";
        public const string OrganisationStructure = "people.organisation-structure";
        public const string CustomFields = "people.custom-fields";

        public static class RolesAndPositions
        {
            public const string Hub = "people.roles-and-positions";
            public const string Roles = "people.roles-and-positions.roles";
            public const string Positions = "people.roles-and-positions.positions";
        }
    }

    public static class Attendance
    {
        public const string Group = "attendance";
        public const string Dashboard = "attendance.dashboard";
        public const string Clockings = "attendance.clockings";
        public const string Timesheets = "attendance.timesheets";
        public const string Absence = "attendance.absence";
    }

    public static class Scheduling
    {
        public const string Group = "scheduling";
        public const string FlexitimeSchemes = "scheduling.flexitime-schemes";
        public const string CalculationRules = "scheduling.calculation-rules";

        public static class PatternsAndClassifications
        {
            public const string Hub = "scheduling.patterns-and-classifications";
            public const string WorkingPatterns =
                "scheduling.patterns-and-classifications.working-patterns";
            public const string Templates = "scheduling.patterns-and-classifications.templates";
            public const string PatternClassifications =
                "scheduling.patterns-and-classifications.pattern-classifications";
            public const string DayClassifications =
                "scheduling.patterns-and-classifications.day-classifications";
        }
    }

    public static class PayAndRules
    {
        public const string Group = "pay-and-rules";
        public const string Payrolls = "pay-and-rules.payrolls";
        public const string RoundingAndGracing = "pay-and-rules.rounding-and-gracing";
    }
}
