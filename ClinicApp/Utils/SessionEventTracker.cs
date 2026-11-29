using System.Text;
using ClinicApp.Events;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class SessionEventTracker
{
    private readonly Clinic _clinic;

    public int PatientsAdded { get; private set; }
    public int AppointmentsBooked { get; private set; }
    public int UrgentBooked { get; private set; }
    public int AppointmentsCancelled { get; private set; }
    public int AppointmentsCompleted { get; private set; }
    public int PaymentsReceived { get; private set; }
    public int PlansCompleted { get; private set; }

    public SessionEventTracker(Clinic clinic)
    {
        _clinic = clinic;
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e)
    {
        PatientsAdded++;
    }

    public void OnAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        AppointmentsBooked++;
    }

    public void OnUrgentAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        UrgentBooked++;
    }

    public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
    {
        AppointmentsCancelled++;

        if (!_clinic.WaitingRoom.IsEmpty)
        {
            Patient next = _clinic.WaitingRoom.Peek();
            Console.WriteLine($"[ЧЕРГА] Слот звільнився. Наступний: {next.FullName}");
        }
    }

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
    {
        AppointmentsCompleted++;
    }

    public void OnPaymentReceived(object? sender, PaymentEventArgs e)
    {
        PaymentsReceived++;
    }

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
    {
        PlansCompleted++;
    }

    public void PrintSummary()
    {
        Console.WriteLine(BuildSummary());
    }

    public void SaveSummary(string path = "session_summary.txt")
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, BuildSummary(), new UTF8Encoding(false));
    }

    private string BuildSummary()
    {
        StringBuilder summary = new StringBuilder();

        summary.AppendLine("=== Підсумок сесії ===");
        summary.AppendLine($"Дата формування: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        summary.AppendLine($"Пацієнтів додано:    {PatientsAdded}");
        summary.AppendLine($"Записів створено:    {AppointmentsBooked} (термінових: {UrgentBooked})");
        summary.AppendLine($"Скасовано:           {AppointmentsCancelled}");
        summary.AppendLine($"Завершено:           {AppointmentsCompleted}");
        summary.AppendLine($"Оплат:               {PaymentsReceived}");
        summary.AppendLine($"Планів завершено:    {PlansCompleted}");

        return summary.ToString();
    }
}