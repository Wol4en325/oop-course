using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;

namespace ClinicApp;

public class Clinic
{
    public string Name { get; set; }
    public string Address { get; set; }

    public PatientManager Patients { get; } = new PatientManager();
    public DoctorManager Doctors { get; } = new DoctorManager();
    public AppointmentManager Appointments { get; } = new AppointmentManager();
    public MedicalRecordManager MedicalRecords { get; } = new MedicalRecordManager();
    public BillingManager Billing { get; }
    public WaitingQueue<Patient> WaitingRoom { get; } = new WaitingQueue<Patient>();
    public AnalyticsManager Analytics { get; }
    public ReportManager Reports { get; }
    public TreatmentPlanManager TreatmentPlans { get; } = new TreatmentPlanManager();
    public ClinicLogger Logger { get; }
    public ClinicExporter Exporter { get; }
    public PatientPassportWriter Passport { get; }
    public SessionEventTracker Tracker { get; }
    public AppointmentPipeline Pipeline { get; } = new AppointmentPipeline();

    public Clinic(string name, string address)
    {
        Name = name;
        Address = address;
        Logger = new ClinicLogger();
        Exporter = new ClinicExporter(this);
        Billing = new BillingManager(Appointments);
        Analytics = new AnalyticsManager(Appointments, Doctors, Patients);
        Reports = new ReportManager(Appointments, Doctors, Patients);
        Passport = new PatientPassportWriter(this);
        Tracker = new SessionEventTracker(this);
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        Appointments.AppointmentBooked += Logger.OnAppointmentBooked;
        Appointments.AppointmentCancelled += Logger.OnAppointmentCancelled;
        Appointments.AppointmentCompleted += Logger.OnAppointmentCompleted;
        Appointments.UrgentAppointmentBooked += Logger.OnUrgentAppointmentBooked;
        Patients.PatientAdded += Logger.OnPatientAdded;
        Billing.PaymentReceived += Logger.OnPaymentReceived;
        TreatmentPlans.PlanCompleted += Logger.OnPlanCompleted;

        Patients.PatientAdded += Passport.OnPatientAdded;
        Appointments.AppointmentCompleted += Passport.OnAppointmentCompleted;
        TreatmentPlans.PlanCompleted += Passport.OnPlanCompleted;

        Patients.PatientAdded += Tracker.OnPatientAdded;
        Appointments.AppointmentBooked += Tracker.OnAppointmentBooked;
        Appointments.UrgentAppointmentBooked += Tracker.OnUrgentAppointmentBooked;
        Appointments.AppointmentCancelled += Tracker.OnAppointmentCancelled;
        Appointments.AppointmentCompleted += Tracker.OnAppointmentCompleted;
        Billing.PaymentReceived += Tracker.OnPaymentReceived;
        TreatmentPlans.PlanCompleted += Tracker.OnPlanCompleted;
    }

    public Clinic() : this("Default Clinic", "Unknown")
    {
    }
}
