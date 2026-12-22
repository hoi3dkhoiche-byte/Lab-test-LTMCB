namespace Clinic.Protocol.Models;

public static class StationRole
{
    public const string Reception = "RECEPTION";
    public const string Room1 = "ROOM1";
    public const string Room2 = "ROOM2";
    public const string Room3 = "ROOM3";
    public const string Pharmacy = "PHARMACY";
}

public static class RegistrationType
{
    public const string Appointment = "APPOINTMENT";
    public const string WalkIn = "WALK_IN";
}

public static class PatientStatus
{
    public const string WaitingRoom1 = "WAITING_ROOM1";
    public const string InExamRoom1 = "IN_EXAM_ROOM1";
    public const string WaitingRoom2 = "WAITING_ROOM2";
    public const string InRoom2 = "IN_ROOM2";
    public const string WaitingRoom3 = "WAITING_ROOM3";
    public const string InRoom3 = "IN_ROOM3";
    public const string ReturnedRoom1 = "RETURNED_ROOM1";
    public const string WaitingPharmacy = "WAITING_PHARMACY";
    public const string CalledPharmacy = "CALLED_PHARMACY";
    public const string Completed = "COMPLETED";

    public static string ToDisplayText(string? status) => status switch
    {
        WaitingRoom1 => "Chờ phòng 1",
        InExamRoom1 => "Đang khám P1",
        WaitingRoom2 => "Chờ phòng 2",
        InRoom2 => "Đang đo thính lực",
        WaitingRoom3 => "Chờ phòng 3",
        InRoom3 => "Đang nội soi",
        ReturnedRoom1 => "Đã quay lại P1",
        WaitingPharmacy => "Chờ quầy thuốc",
        CalledPharmacy => "Mời đến lấy thuốc",
        Completed => "Hoàn tất",
        _ => status ?? string.Empty
    };
}

public sealed class AuthStationRequest
{
    public string Role { get; set; } = string.Empty;
    public string StationId { get; set; } = string.Empty;
}

public sealed class AuthStationResponse
{
    public string StationId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ServerTimeUtc { get; set; }
}

public sealed class PatientDto
{
    public string PatientId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public string Gender { get; set; } = "Nam";
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    /// <summary>NONE | AUDIOMETRY | ENDOSCOPY</summary>
    public string PendingOrderType { get; set; } = "NONE";
    public string? PendingOrderNote { get; set; }
    public bool HasAppointment { get; set; }
    public DateTime? AppointmentTime { get; set; }
    public string? SuggestedRegistrationType { get; set; }
}

public sealed class QueueItemDto
{
    public string VisitId { get; set; } = string.Empty;
    public int QueueNumber { get; set; }
    public string RegistrationType { get; set; } = Models.RegistrationType.WalkIn;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string CurrentRoom { get; set; } = string.Empty;
    public string Status { get; set; } = PatientStatus.WaitingRoom1;
    public int QueuePosition { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool HasAudiometry { get; set; }
    public bool HasEndoscopy { get; set; }
}

public sealed class ClinicStatsDto
{
    public int TotalRegistered { get; set; }
    public int WaitingRoom1 { get; set; }
    public int InExamRoom1 { get; set; }
    public int WaitingRoom2 { get; set; }
    public int WaitingRoom3 { get; set; }
    public int ReturnedRoom1 { get; set; }
    public int WaitingPharmacy { get; set; }
    public int Completed { get; set; }
}

public sealed class ClinicStateSnapshotDto
{
    public List<QueueItemDto> AllVisits { get; set; } = new();
    public List<QueueItemDto> Room1Queue { get; set; } = new();
    public List<QueueItemDto> Room2Queue { get; set; } = new();
    public List<QueueItemDto> Room3Queue { get; set; } = new();
    public List<QueueItemDto> PharmacyQueue { get; set; } = new();
    public ClinicStatsDto Stats { get; set; } = new();
}

public sealed class SearchPatientRequest
{
    public string Keyword { get; set; } = string.Empty;
}

public sealed class SearchPatientResponse
{
    public List<PatientDto> Patients { get; set; } = new();
}

public sealed class RegisterPatientRequest
{
    public string? PatientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public string Gender { get; set; } = "Nam";
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string RegistrationType { get; set; } = Models.RegistrationType.WalkIn;
    public DateTime? AppointmentTime { get; set; }
}

public sealed class RegisterPatientResponse
{
    public string VisitId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public int QueueNumber { get; set; }
    public string AssignedRoom { get; set; } = StationRole.Room1;
    public int QueuePosition { get; set; }
    public bool IsDuplicateRetry { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class CallNextResponse
{
    public QueueItemDto? Visit { get; set; }
    public PatientDto? Patient { get; set; }
    public string? Message { get; set; }
}

public sealed class OrderSubclinicalRequest
{
    public string VisitId { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public sealed class PrescriptionItemDto
{
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
}

public sealed class CompleteExamRequest
{
    public string VisitId { get; set; } = string.Empty;
    public string Symptoms { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new();
    public bool HasFollowUp { get; set; }
    public DateTime? FollowUpDate { get; set; }
    /// <summary>NONE | AUDIOMETRY | ENDOSCOPY</summary>
    public string NextVisitOrder { get; set; } = "NONE";
}

public sealed class VisitHistoryDto
{
    public string VisitId { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string? NextVisitOrder { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new();
}

public sealed class EndoscopyRecordDto
{
    public string RecordId { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; }
    public string Description { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Sha256 { get; set; } = string.Empty;
}

public sealed class AudiometryRecordDto
{
    public string RecordId { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; }
    public string Conclusion { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Sha256 { get; set; } = string.Empty;
}

public sealed class PatientHistoryRequest
{
    public string PatientId { get; set; } = string.Empty;
}

public sealed class PatientHistoryResponse
{
    public PatientDto? Patient { get; set; }
    public List<VisitHistoryDto> Visits { get; set; } = new();
    public List<EndoscopyRecordDto> EndoscopyRecords { get; set; } = new();
    public List<AudiometryRecordDto> AudiometryRecords { get; set; } = new();
}

public sealed class SubmitAudiometryRequest
{
    public string VisitId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string Conclusion { get; set; } = string.Empty;
}

public sealed class SubmitEndoscopyRequest
{
    public string VisitId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class CallPharmacyRequest
{
    public string VisitId { get; set; } = string.Empty;
}

public sealed class CallPharmacyResponse
{
    public QueueItemDto? Visit { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new();
    public bool HasFollowUp { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public string? NextVisitOrder { get; set; }
}

public sealed class DispenseMedicineRequest
{
    public string? VisitId { get; set; }
    public int? QueueNumber { get; set; }
}

public sealed class FileUploadStartRequest
{
    public string TransferId { get; set; } = string.Empty;
    public string VisitId { get; set; } = string.Empty;
    /// <summary>ENDOSCOPY | AUDIOMETRY</summary>
    public string ResultType { get; set; } = "ENDOSCOPY";
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Sha256 { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class FileUploadEndRequest
{
    public string TransferId { get; set; } = string.Empty;
    public int TotalChunks { get; set; }
}

public sealed class FileUploadAckResponse
{
    public string FileId { get; set; } = string.Empty;
    public string Sha256 { get; set; } = string.Empty;
    public long FileSize { get; set; }
}

public sealed class FileDownloadRequest
{
    public string FileId { get; set; } = string.Empty;
}

public sealed class FileDownloadStartPush
{
    public string TransferId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Sha256 { get; set; } = string.Empty;
}

public sealed class FileDownloadEndPush
{
    public string TransferId { get; set; } = string.Empty;
    public int TotalChunks { get; set; }
}

public sealed class GenericOkResponse
{
    public string Message { get; set; } = string.Empty;
}

public sealed class PushNotificationPayload
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = "info";
}
