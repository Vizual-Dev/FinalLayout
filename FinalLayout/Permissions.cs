namespace FinalLayout;

public static class Permissions
{
    public static class Roles
    {
        public const string Create = "Roles.Create";
        public const string View = "Roles.View";
        public const string Edit = "Roles.Edit";
        public const string Delete = "Roles.Delete";

        public const string Manage = "Roles.Manage";
        public const string Admin = "Roles.Admin";
    }

    public static class Positions
    {
        public const string Create = "Positions.Create";
        public const string View = "Positions.View";
        public const string Edit = "Positions.Edit";
        public const string Delete = "Positions.Delete";

        public const string Manage = "Positions.Manage";
        public const string Admin = "Positions.Admin";
    }

    public static class HolidaySchemes
    {
        public const string Create = "HolidaySchemes.Create";
        public const string View = "HolidaySchemes.View";
        public const string Edit = "HolidaySchemes.Edit";
        public const string Delete = "HolidaySchemes.Delete";

        public const string Manage = "HolidaySchemes.Manage";
        public const string Admin = "HolidaySchemes.Admin";
    }

    public static class SickSchemes
    {
        public const string Create = "SickSchemes.Create";
        public const string View = "SickSchemes.View";
        public const string Edit = "SickSchemes.Edit";
        public const string Delete = "SickSchemes.Delete";

        public const string Manage = "SickSchemes.Manage";
        public const string Admin = "SickSchemes.Admin";
    }

    public static class OrganisationStructures
    {
        public const string Create = "OrganisationStructures.Create";
        public const string View = "OrganisationStructures.View";
        public const string Edit = "OrganisationStructures.Edit";
        public const string Delete = "OrganisationStructures.Delete";
        public const string Move = "OrganisationStructures.Move";

        public const string Manage = "OrganisationStructures.Manage";
        public const string Admin = "OrganisationStructures.Admin";
    }

    public static class WorkingPatterns
    {
        public const string Create = "WorkingPatterns.Create";
        public const string View = "WorkingPatterns.View";
        public const string Edit = "WorkingPatterns.Edit";
        public const string Delete = "WorkingPatterns.Delete";

        public const string Manage = "WorkingPatterns.Manage";
        public const string Admin = "WorkingPatterns.Admin";
    }

    public static class FlexitimeSchemes
    {
        public const string Create = "FlexitimeSchemes.Create";
        public const string View = "FlexitimeSchemes.View";
        public const string Edit = "FlexitimeSchemes.Edit";
        public const string Delete = "FlexitimeSchemes.Delete";

        public const string Manage = "FlexitimeSchemes.Manage";
        public const string Admin = "FlexitimeSchemes.Admin";
    }

    public static class Overtime
    {
        public static class Factors
        {
            public const string Create = "Overtime.Factors.Create";
            public const string View = "Overtime.Factors.View";
            public const string Edit = "Overtime.Factors.Edit";
            public const string Delete = "Overtime.Factors.Delete";

            public const string Manage = "Overtime.Factors.Manage";
            public const string Admin = "Overtime.Factors.Admin";
        }

        public static class TimeZones
        {
            public const string Create = "Overtime.TimeZones.Create";
            public const string View = "Overtime.TimeZones.View";
            public const string Edit = "Overtime.TimeZones.Edit";
            public const string Delete = "Overtime.TimeZones.Delete";

            public const string Manage = "Overtime.TimeZones.Manage";
            public const string Admin = "Overtime.TimeZones.Admin";
        }

        public static class FactorPaymentRules
        {
            public const string Create = "Overtime.FactorPaymentRules.Create";
            public const string View = "Overtime.FactorPaymentRules.View";
            public const string Edit = "Overtime.FactorPaymentRules.Edit";
            public const string Delete = "Overtime.FactorPaymentRules.Delete";

            public const string Manage = "Overtime.FactorPaymentRules.Manage";
            public const string Admin = "Overtime.FactorPaymentRules.Admin";
        }

        public static class TriggerRules
        {
            public const string Create = "Overtime.TriggerRules.Create";
            public const string View = "Overtime.TriggerRules.View";
            public const string Edit = "Overtime.TriggerRules.Edit";
            public const string Delete = "Overtime.TriggerRules.Delete";

            public const string Manage = "Overtime.TriggerRules.Manage";
            public const string Admin = "Overtime.TriggerRules.Admin";
        }

        public static class AuthorizationRules
        {
            public const string Create = "Overtime.AuthorizationRules.Create";
            public const string View = "Overtime.AuthorizationRules.View";
            public const string Edit = "Overtime.AuthorizationRules.Edit";
            public const string Delete = "Overtime.AuthorizationRules.Delete";

            public const string Manage = "Overtime.AuthorizationRules.Manage";
            public const string Admin = "Overtime.AuthorizationRules.Admin";
        }

        public const string Manage = "Overtime.Manage";
        public const string Admin = "Overtime.Admin";
    }

    public static class Payrolls
    {
        public const string Create = "Payrolls.Create";
        public const string View = "Payrolls.View";
        public const string Edit = "Payrolls.Edit";
        public const string Delete = "Payrolls.Delete";

        public const string Manage = "Payrolls.Manage";
        public const string Admin = "Payrolls.Admin";
    }

    public static class People
    {
        private const string Key = "People";

        public const string Create = Key + ".Create";
        public const string View = Key + ".View";
        public const string Edit = Key + ".Edit";
        public const string Delete = Key + ".Delete";

        public const string Manage = Key + ".Manage";
        public const string Admin = Key + ".Admin";

        public static class Employment
        {
            public const string Key = People.Key + ".Employment";
            public const string MarkAsLeft = Key + ".MarkAsLeft";
            public const string Reinstate = Key + ".Reinstate";
        }

        public static class Restricted
        {
            public static class View
            {
                public const string Key = People.Key + ".Restricted.View";
                public const string Address = Key + ".Address";
                public const string DateOfBirth = Key + ".DateOfBirth";
            }

            public static class Edit
            {
                public const string Key = People.Key + ".Restricted.Edit";
                public const string Address = Key + ".Address";
                public const string DateOfBirth = Key + ".DateOfBirth";
            }
        }

        public static class Sensitive
        {
            public static class View
            {
                public const string Key = People.Key + ".Sensitive.View";
                public const string EmailAddress = Key + ".EmailAddress";
                public const string PayrollNumber = Key + ".PayrollNumber";
            }

            public static class Edit
            {
                public const string Key = People.Key + ".Sensitive.Edit";
                public const string EmailAddress = Key + ".EmailAddress";
                public const string PayrollNumber = Key + ".PayrollNumber";
            }
        }
    }

    public static class Holidays
    {
        public const string Approve = "Holidays.Approve";
        public const string Book = "Holidays.Book";
        public const string Cancel = "Holidays.Cancel";

        public const string Request = "Holidays.Request";
    }

    public static class Timesheets
    {
        public const string Approve = "Timesheets.Approve";
        public const string Submit = "Timesheets.Submit";
        public const string Modify = "Timesheets.Modify";

        public const string Submission = "Timesheets.Submission";
    }

    public static class Payroll
    {
        public const string Extract = "Payroll.Extract";
    }

    public static class Reports
    {
        public const string Execute = "Reports.Execute";
        public const string Design = "Reports.Design";
    }

    public static class System
    {
        public static class TimeTravel
        {
            private const string Key = "System.TimeTravel";
            public const string View = Key + ".View";
            public const string Manage = Key + ".Manage";
        }
    }

    public static class Profile
    {
        private const string Key = "Profile";
        public const string View = Key + ".View";
        public const string UploadImage = Key + ".UploadImage";
        public const string Edit = Key + ".Edit";

        public const string Manage = Key + ".Manage";

        public static class Restricted
        {
            public static class Edit
            {
                public const string Key = Profile.Key + ".Restricted.Edit";
                public const string Name = Key + ".Name";
                public const string GenderIdentity = Key + ".GenderIdentity";
                public const string Preferences = Key + ".Preferences";
                public const string Address = Key + ".Address";
                public const string PersonalEmail = Key + ".PersonalEmail";
                public const string PersonalCommunicationDetails =
                    Key + ".PersonalCommunicationDetails";
                public const string WorkCommunicationDetails = Key + ".WorkCommunicationDetails";

                public static class NextOfKin
                {
                    public const string Key = Profile.Key + ".Restricted.Edit.NextOfKin";
                    public const string Create = Key + ".Create";
                    public const string View = Key + ".View";
                    public const string Edit = Key + ".Edit";
                    public const string Delete = Key + ".Delete";
                }
            }
        }
    }

    public static class Clockings
    {
        public const string WebClocking = "Clockings.WebClocking";
    }
}
