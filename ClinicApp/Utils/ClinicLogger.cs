using System.Text;
using ClinicApp.Events;
namespace ClinicApp.Utils;

public class ClinicLogger
{
    private readonly string _logPath;

    public ClinicLogger(string logPath = "clinic.log")
    {
        _logPath = logPath;
    }

    public void LogInfo(string message)
    {
        WriteLog("INFO", message);
    }

    public void LogWarning(string message)
    {
        WriteLog("WARN", message);
    }

    public void LogError(string message)
    {
        WriteLog("ERROR", message);
    }

    private void WriteLog(string level, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string formattedLevel = level.PadRight(5);
        string line = $"[{timestamp}] [{formattedLevel}] {message}{Environment.NewLine}";

        File.AppendAllText(_logPath, line, Encoding.UTF8);
    }

    public string[] GetLastLines(int n)
    {
        if (!File.Exists(_logPath) || n <= 0)
            return new string[0];

        string[] lines = File.ReadAllLines(_logPath, Encoding.UTF8);
        int startIndex = Math.Max(0, lines.Length - n);
        int resultLength = lines.Length - startIndex;
        string[] result = new string[resultLength];

        for (int i = 0; i < resultLength; i++)
            result[i] = lines[startIndex + i];

        return result;
    }

    public void Clear()
    {
        if (File.Exists(_logPath))
            File.Delete(_logPath);
    }

    public bool Exists()
    {
        return File.Exists(_logPath);
    }

    public void OnAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        LogInfo("Appointment booked. ID: " + e.AppointmentId +
            ", patient: " + e.PatientId + ", doctor: " + e.DoctorId);
    }

    public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
    {
        LogInfo("Appointment cancelled. ID: " + e.AppointmentId +
            ", patient: " + e.PatientId);
    }

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
    {
        LogInfo("Appointment completed. ID: " + e.AppointmentId +
            ", patient: " + e.PatientId);
    }

    public void OnUrgentAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        string message = "Urgent appointment booked. ID: " + e.AppointmentId +
            ", patient: " + e.PatientId + ", doctor: " + e.DoctorId;

        LogWarning(message);

        string directory = Path.Combine("alerts");
        Directory.CreateDirectory(directory);

        string fileName = "urgent_" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt";
        string path = Path.Combine(directory, fileName);

        string line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " +
            message + Environment.NewLine;

        File.AppendAllText(path, line, Encoding.UTF8);
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e)
    {
        LogInfo("Patient added. ID: " + e.PatientId + ", name: " + e.FullName);
    }

    public void OnPaymentReceived(object? sender, PaymentEventArgs e)
    {
        LogInfo("Payment received. Appointment ID: " + e.AppointmentId +
            ", amount: " + e.Amount.ToString("F2"));
    }

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
    {
        LogInfo("Treatment plan completed. ID: " + e.PlanId +
            ", patient: " + e.PatientId + ", diagnosis: " + e.Diagnosis);
    }
}
