using System.ComponentModel.DataAnnotations;

namespace FinalLayout.Pages.Onboarding;

public sealed class OnboardPersonCommand
{
    public string? Identifier { get; set; }

    // who
    public int? TitleId { get; set; }

    [Required]
    public required string FirstName { get; set; }
    public string? MiddleNames { get; set; }

    [Required]
    public required string Surname { get; set; }
    public string? KnownAs { get; set; }
    public int? SexId { get; set; }
    public int? GenderId { get; set; }
    public int? PronounsId { get; set; }

    public DateTime? DateOfBirth { get; set; }

    // contact details
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }
    public string? AddressLine4 { get; set; }
    public string? AddressLine5 { get; set; }
    public string? Postcode { get; set; }

    public required string Email { get; set; }
    public string? TelephoneNumber { get; set; }
    public string? MobileNumber { get; set; }

    public string? WorkEmail { get; set; }
    public string? WorkTelephoneNumber { get; set; }
    public string? WorkMobileNumber { get; set; }

    // position
    public required int OrganisationStructureId { get; set; }
    public required Guid PositionId { get; set; }
    public required int PositionTypeId { get; set; }
    public DateTime PositionStartDate { get; set; }
    public DateTime? PositionFinishDate { get; set; }
    public DateTime? ProbationStartDate { get; set; }
    public DateTime? ProbationEndDate { get; set; }
    public int? AgencyId { get; set; }
    public Guid? ReportsToPositionId { get; set; }
    public int? PayrollId { get; set; }
    public DateTime CrossReferenceSchemeStartDate { get; set; }
    public DateTime EmploymentStartDate { get; set; }
    public DateTime? StartContinuousServiceDate { get; set; }

    // next of kin
    public List<NextOfKinDto> NextOfKin { get; set; } = [];

    // login
    public bool CreateLogin { get; set; }
}

public record NextOfKinDto : IHasClientSideId
{
    public Guid ClientSideId { get; set; }
    public int RelationshipId { get; set; }
    public int? TitleId { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleNames { get; set; }
    public required string Surname { get; set; }
    public string? KnownAs { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }
    public string? AddressLine4 { get; set; }
    public string? AddressLine5 { get; set; }
    public string? Postcode { get; set; }
    public required string Email { get; set; }
    public string? TelephoneNumber { get; set; }
    public string? MobileNumber { get; set; }
}

public interface IHasClientSideId
{
    Guid ClientSideId { get; set; }
}
