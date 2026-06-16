using EuroTraining.Api.Domain;

namespace EuroTraining.Api.Services;

public static class Labels
{
    public static string ForDomain(CourseDomain d) => d switch
    {
        CourseDomain.Constructii => "Construcții și Industrie",
        CourseDomain.Alimentar => "Alimentar",
        CourseDomain.Servicii => "Servicii",
        CourseDomain.IndustrieUsoara => "Industrie ușoară",
        CourseDomain.Comert => "Comerț",
        CourseDomain.Tic => "TIC",
        _ => d.ToString()
    };

    public static string ForProgramType(ProgramType p) => p switch
    {
        ProgramType.Calificare => "Calificare",
        ProgramType.CalificareNivel2 => "Calificare Nivel 2",
        ProgramType.Perfectionare => "Perfecționare",
        ProgramType.Initiere => "Inițiere",
        _ => p.ToString()
    };

    public static string ForEducationLevel(EducationLevel e) => e switch
    {
        EducationLevel.InvatamantDeBaza => "Învățământ de bază",
        EducationLevel.InvatamantMinim => "Învățământ minim",
        EducationLevel.StudiiGenerale => "Studii generale",
        EducationLevel.StudiiSuperioareLicenta => "Studii superioare licență",
        EducationLevel.StudiiSuperioareMaster => "Studii superioare master",
        _ => e.ToString()
    };

    public static string ForEnrollmentStatus(EnrollmentStatus s) => s switch
    {
        EnrollmentStatus.Pending => "În așteptare",
        EnrollmentStatus.Approved => "Aprobat",
        EnrollmentStatus.Rejected => "Respins",
        EnrollmentStatus.Waitlisted => "Listă de așteptare",
        EnrollmentStatus.Cancelled => "Anulat",
        _ => s.ToString()
    };

    public static string ForSeriesStatus(SeriesStatus s) => s switch
    {
        SeriesStatus.Open => "Deschisă",
        SeriesStatus.Full => "Plină",
        SeriesStatus.InProgress => "În desfășurare",
        SeriesStatus.Completed => "Finalizată",
        SeriesStatus.Cancelled => "Anulată",
        _ => s.ToString()
    };

    public static string ForInstallmentStatus(InstallmentStatus s) => s switch
    {
        InstallmentStatus.Pending => "De plată",
        InstallmentStatus.Paid => "Plătită",
        InstallmentStatus.Overdue => "Restantă",
        _ => s.ToString()
    };

    public static string ForLeadStatus(LeadStatus s) => s switch
    {
        LeadStatus.Interesat => "Interesat",
        LeadStatus.Contactat => "Contactat",
        LeadStatus.Inscris => "Înscris",
        LeadStatus.Abandonat => "Abandonat",
        _ => s.ToString()
    };
}
