using Telerik.SvgIcons;

namespace FinalLayout.Navigation;

public static class AppNavigation
{
    public static NavigationTree Build() =>
        new NavigationBuilder()
            .Page(NavKeys.Home, "Home", Routes.Home, SvgIcon.Home, "Welcome to Captureit")
            .Page(
                NavKeys.Dashboard,
                "Dashboard",
                Routes.Dashboard,
                SvgIcon.Dashboard,
                "Overview and key metrics"
            )
            .Group(NavKeys.People.Group, "People", g =>
                g.Hub(
                        NavKeys.People.Hub,
                        "People",
                        SvgIcon.Users,
                        h =>
                            h.Page(
                                    NavKeys.People.MyPeople,
                                    "My People",
                                    Routes.MyPeople,
                                    SvgIcon.Users,
                                    "Manage employee records.",
                                    [new NavAction("Onboard", Routes.Onboard, SvgIcon.Plus)]
                                )
                                .Page(
                                    NavKeys.People.Onboard,
                                    "Onboard",
                                    Routes.Onboard,
                                    SvgIcon.User,
                                    "Onboard a new person to the system."
                                )
                                .Page(
                                    NavKeys.People.Parameters,
                                    "People Parameters",
                                    Routes.PeopleParameters,
                                    SvgIcon.Gear,
                                    "Manage titles, sexes, genders and pronouns."
                                ),
                        "Use the options below to manage people",
                        [new NavAction("Onboard", Routes.Onboard, SvgIcon.Plus)]
                    )
                    .Page(
                        NavKeys.People.OrganisationStructure,
                        "Organisation Structure",
                        Routes.OrganisationStructure,
                        SvgIcon.Buildings,
                        "View and manage your organisation structure"
                    )
                    .Page(
                        NavKeys.People.CustomFields,
                        "Custom Fields",
                        Routes.CustomFields,
                        SvgIcon.Buildings,
                        "View and manage your custom fields"
                    )
                    .Hub(
                        NavKeys.People.RolesAndPositions.Hub,
                        "Roles & Positions",
                        SvgIcon.SecurityCheck,
                        h =>
                            h.Page(
                                    NavKeys.People.RolesAndPositions.Roles,
                                    "Roles",
                                    Routes.Roles,
                                    SvgIcon.Users,
                                    "Define reusable business roles and responsibilities."
                                )
                                .Page(
                                    NavKeys.People.RolesAndPositions.Positions,
                                    "Positions",
                                    Routes.Positions,
                                    SvgIcon.Buildings,
                                    "Manage organisational positions and structure."
                                ),
                        "Use the options below to manage roles, positions and related access settings"
                    )
            )
            .Group(NavKeys.Attendance.Group, "Attendance & Time", g =>
                g.Page(
                        NavKeys.Attendance.Dashboard,
                        "Attendance Dashboard",
                        Routes.AttendanceDashboard,
                        SvgIcon.Dashboard,
                        "Live and historical attendance data"
                    )
                    .Page(
                        NavKeys.Attendance.Clockings,
                        "Clockings",
                        Routes.AttendanceClockings,
                        SvgIcon.Clock,
                        "Demo Clockings"
                    )
                    .Page(
                        NavKeys.Attendance.Timesheets,
                        "Timesheets",
                        Routes.AttendanceTimesheets,
                        SvgIcon.Clock,
                        "Submit a timesheet"
                    )
                    .Page(
                        NavKeys.Attendance.Absence,
                        "Absence",
                        Routes.AttendanceAbsence,
                        SvgIcon.Plane,
                        "Submit an absence request"
                    )
            )
            .Group(NavKeys.Scheduling.Group, "Scheduling", g =>
                g.Hub(
                        NavKeys.Scheduling.PatternsAndClassifications.Hub,
                        "Patterns & Classifications",
                        SvgIcon.CalendarDate,
                        h =>
                            h.Page(
                                    NavKeys.Scheduling.PatternsAndClassifications.WorkingPatterns,
                                    "Working Patterns",
                                    Routes.WorkingPatterns,
                                    SvgIcon.CalendarDate,
                                    "Define reusable working patterns for your employees."
                                )
                                .Page(
                                    NavKeys.Scheduling.PatternsAndClassifications.Templates,
                                    "Working Day Templates",
                                    Routes.WorkingDayTemplates,
                                    SvgIcon.GridLayout,
                                    "Maintain reusable templates that define the working day structure."
                                )
                                .Page(
                                    NavKeys
                                        .Scheduling
                                        .PatternsAndClassifications
                                        .PatternClassifications,
                                    "Working Pattern Classifications",
                                    Routes.WorkingPatternClassifications,
                                    SvgIcon.GroupBox,
                                    "Manage the classifications used by your working patterns."
                                )
                                .Page(
                                    NavKeys
                                        .Scheduling
                                        .PatternsAndClassifications
                                        .DayClassifications,
                                    "Working Day Classifications",
                                    Routes.WorkingDayClassifications,
                                    SvgIcon.GroupBox,
                                    "Manage the classifications used by your working day templates."
                                ),
                        "Use the options below to manage patterns, templates and classifications"
                    )
                    .Page(
                        NavKeys.Scheduling.FlexitimeSchemes,
                        "Flexitime Schemes",
                        Routes.FlexitimeSchemes,
                        SvgIcon.CalendarDate,
                        "Configure overtime rules and payments"
                    )
                    .Page(
                        NavKeys.Scheduling.CalculationRules,
                        "Calculation Rules",
                        Routes.CalculationRules,
                        SvgIcon.Calculator,
                        "Configure rounding, gracing and overtime calculation rules"
                    )
            )
            .Group(NavKeys.PayAndRules.Group, "Pay & Rules", g =>
                g.Page(
                        NavKeys.PayAndRules.Payrolls,
                        "Payrolls",
                        Routes.Payrolls,
                        SvgIcon.CalendarDate,
                        "Configure payroll periods and settings"
                    )
                    .Page(
                        NavKeys.PayAndRules.RoundingAndGracing,
                        "Rounding and Gracing",
                        Routes.RoundingAndGracing,
                        SvgIcon.CalendarDate,
                        "Manage rounding and gracing"
                    )
            )
            .Build();
}
