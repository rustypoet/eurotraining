namespace EuroTraining.Api.Domain;

public enum CourseDomain
{
    Constructii,
    Alimentar,
    Servicii,
    IndustrieUsoara,
    Comert,
    Tic
}

public enum ProgramType
{
    Calificare,
    CalificareNivel2,
    Perfectionare,
    Initiere
}

public enum EducationLevel
{
    InvatamantDeBaza,
    InvatamantMinim,
    StudiiGenerale,
    StudiiSuperioareLicenta,
    StudiiSuperioareMaster
}

public enum SeriesStatus
{
    Open,
    Full,
    InProgress,
    Completed,
    Cancelled
}

public enum EnrollmentStatus
{
    Pending,
    Approved,
    Rejected,
    Waitlisted,
    Cancelled
}

public enum DocumentType
{
    CarteIdentitate,
    DiplomaStudii,
    Cazier,
    Fotografie,
    Alt
}

public enum DocumentStatus
{
    Pending,
    Approved,
    Rejected
}

public enum InstallmentStatus
{
    Pending,
    Paid,
    Overdue
}

public enum InvoiceStatus
{
    Issued,
    Cancelled
}

public enum LeadStatus
{
    Interesat,
    Contactat,
    Inscris,
    Abandonat
}

public enum RoomType
{
    Teorie,
    Atelier,
    Laborator
}

public enum PaymentMethod
{
    Card,
    Transfer,
    Numerar,
    Voucher
}

public enum UserRole
{
    Admin,
    Operator,
    Trainer,
    Student
}

public enum VoucherStatus
{
    Active,
    Disabled,
    Expired,
    Used
}
