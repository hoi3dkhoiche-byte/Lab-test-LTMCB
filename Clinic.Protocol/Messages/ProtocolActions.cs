namespace Clinic.Protocol.Messages;

public static class ProtocolActions
{
    // Station & Sync (D4)
    public const string AuthStation = "AUTH_STATION";
    public const string SyncState = "SYNC_STATE";

    // Reception (D1, D3, D5)
    public const string SearchPatient = "SEARCH_PATIENT";
    public const string RegisterPatient = "REGISTER_PATIENT";

    // Room 1 - Examination (D2, D3, D6)
    public const string CallNextRoom1 = "CALL_NEXT_ROOM1";
    public const string GetPatientHistory = "GET_PATIENT_HISTORY";
    public const string OrderAudiometry = "ORDER_AUDIOMETRY";
    public const string OrderEndoscopy = "ORDER_ENDOSCOPY";
    public const string CompleteExam = "COMPLETE_EXAM";

    // Room 2 - Audiometry (D2)
    public const string CallNextRoom2 = "CALL_NEXT_ROOM2";
    public const string SubmitAudiometry = "SUBMIT_AUDIOMETRY";

    // Room 3 - Endoscopy (D3, D6)
    public const string CallNextRoom3 = "CALL_NEXT_ROOM3";
    public const string SubmitEndoscopy = "SUBMIT_ENDOSCOPY";

    // Pharmacy - Room 4 (D7)
    public const string CallPharmacy = "CALL_PHARMACY";
    public const string DispenseMedicine = "DISPENSE_MEDICINE";

    // Chunked Binary File Transfer (D6)
    public const string FileUploadStart = "FILE_UPLOAD_START";
    public const string FileUploadEnd = "FILE_UPLOAD_END";
    public const string FileDownloadRequest = "FILE_DOWNLOAD_REQUEST";
    public const string FileDownloadStart = "FILE_DOWNLOAD_START";
    public const string FileDownloadEnd = "FILE_DOWNLOAD_END";

    // Server Push Events
    public const string PushStateUpdated = "PUSH_STATE_UPDATED";
    public const string PushQueueUpdated = "PUSH_QUEUE_UPDATED";
    public const string PushPatientUpdated = "PUSH_PATIENT_UPDATED";
    public const string PushNotification = "PUSH_NOTIFICATION";
}
