using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using ClinicApp;
using ClinicApp.Enums;
using ClinicApp.Events;
using ClinicApp.Models;
using ClinicApp.Interfaces;
using ClinicApp.Managers;
using ClinicApp.Comparators;
using ClinicApp.Utils;
using ClinicApp.Extensions;

Clinic clinic = new Clinic("City Health Clinic", "Main St. 12");
clinic.Appointments.AppointmentBooked += OnAppointmentBookedConsole;

bool running = true;

while (running)
{
    Console.WriteLine("\n==============================================");
    Console.WriteLine("              CITY HEALTH CLINIC");
    Console.WriteLine("==============================================");
    Console.WriteLine("1. Patients       - registration, search");
    Console.WriteLine("2. Doctors        - staff, schedule");
    Console.WriteLine("3. Appointments   - visits, cancellations");
    Console.WriteLine("4. Medical records - diagnoses, prescriptions");
    Console.WriteLine("5. Billing        - payments, debts");
    Console.WriteLine("6. Waiting queue  - patient queue");
    Console.WriteLine("7. Report         - overall statistics");
    Console.WriteLine("8. Analytics      - sorted statistics");
    Console.WriteLine("9. Treatment plans - patient treatment plans");
    Console.WriteLine("10. Files         - logs and reports");
    Console.WriteLine("11. Reports       - detailed LINQ reports");
    Console.WriteLine("12. Filters - Func, Action, Pipeline");
    Console.WriteLine("0. Exit");
    Console.Write("Choose option: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                PatientsMenu(clinic);
                break;
            case "2":
                DoctorsMenu(clinic);
                break;
            case "3":
                AppointmentsMenu(clinic);
                break;
            case "4":
                MedicalRecordsMenu(clinic);
                break;
            case "5":
                BillingMenu(clinic);
                break;
            case "7":
                ReportMenu(clinic);
                break;
            case "8":
                AnalyticsMenu(clinic);
                break;
            case "9":
                TreatmentPlansMenu(clinic);
                break;
            case "6":
                WaitingRoomMenu(clinic);
                break;
            case "10":
                FilesMenu(clinic);
                break;
                        case "11":
                ReportsMenu(clinic);
                break;
            case "12":
                FunctionalMenu(clinic);
                break;
            case "0":
                clinic.Tracker.PrintSummary();
                clinic.Tracker.SaveSummary();
                running = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                clinic.Logger.LogWarning("Unknown main menu option: " + choice);
                break;
        }
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine("Error: " + e.Message);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine("Error: " + e.Message);
    }
    catch (FormatException e)
    {
        Console.WriteLine("Error: Invalid input format.");
        clinic.Logger.LogWarning("Invalid input format: " + e.Message);
    }
    catch (Exception e)
    {
        Console.WriteLine("Error: " + e.Message);
    }
}

void PatientsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Patients ---");
        Console.WriteLine("1. Add patient");
        Console.WriteLine("2. Show patients");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("First name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Last name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Date of birth (yyyy-MM-dd): ");
                DateTime dateOfBirth = DateTime.Parse(Console.ReadLine() ?? "");

                Console.WriteLine("Blood types: " + string.Join(", ", Enum.GetNames<BloodType>()));
                Console.Write("Blood type: ");
                BloodType bloodType = Enum.Parse<BloodType>(Console.ReadLine() ?? "", true);

                Console.Write("Phone (10 digits): ");
                string phone = Console.ReadLine() ?? "";

                Patient patient = new Patient(firstName, lastName, dateOfBirth, bloodType, phone);
                clinic.Patients.Add(patient);

                Console.WriteLine("Patient added. ID: " + patient.Id);
                break;
            }
            case "2":
                for (int i = 0; i < clinic.Patients.Count; i++)
                    Console.WriteLine(clinic.Patients[i]);
                break;

            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

void DoctorsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Doctors ---");
        Console.WriteLine("1. Add doctor");
        Console.WriteLine("2. Show doctors");
        Console.WriteLine("5. Show available hours");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("First name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Last name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.WriteLine("Specialities: " + string.Join(", ", Enum.GetNames<Speciality>()));
                Console.Write("Speciality: ");
                Speciality speciality = Enum.Parse<Speciality>(Console.ReadLine() ?? "", true);

                Console.Write("License number: ");
                string licenseNumber = Console.ReadLine() ?? "";

                Console.Write("Phone (10 digits): ");
                string phone = Console.ReadLine() ?? "";

                Console.Write("Work start hour (0-23): ");
                int start = int.Parse(Console.ReadLine() ?? "");

                Console.Write("Work end hour (1-24): ");
                int end = int.Parse(Console.ReadLine() ?? "");

                WorkSchedule schedule = new WorkSchedule(start, end);
                Doctor doctor = new Doctor(firstName, lastName, speciality, licenseNumber, phone);
                doctor.Schedule = schedule;
                clinic.Doctors.Add(doctor);
                clinic.Logger.LogInfo("Doctor added. ID: " + doctor.Id);

                Console.WriteLine("Doctor added. ID: " + doctor.Id);
                break;
            }
            case "2":
                for (int i = 0; i < clinic.Doctors.Count; i++)
                    Console.WriteLine(clinic.Doctors[i]);
                break;
            case "5":
            {
                Console.Write("Doctor ID: ");
                if (!int.TryParse(Console.ReadLine(), out int doctorId))
                {
                    Console.WriteLine("Invalid doctor ID.");
                    break;
                }

                Doctor? doctor = clinic.Doctors.FindById(doctorId);

                if (doctor == null)
                {
                    Console.WriteLine("Doctor not found.");
                    break;
                }

                Console.Write("Date (dd.MM.yyyy): ");
                string dateText = Console.ReadLine() ?? "";

                if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    Console.WriteLine("Invalid date. Use dd.MM.yyyy.");
                    break;
                }

                Console.Write("Number of slots: ");
                if (!int.TryParse(Console.ReadLine(), out int slotCount))
                {
                    Console.WriteLine("Invalid number of slots.");
                    break;
                }

                try
                {
                    ISchedulable schedulable = doctor;
                    DateTime[] slots = schedulable.GetAvailableSlots(date, slotCount);

                    Console.WriteLine("Available hours:");
                    foreach (DateTime slot in slots)
                        Console.WriteLine(slot.ToString("HH:mm"));
                }
                catch (ArgumentOutOfRangeException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }

                break;
            }

            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

void AppointmentsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Appointments ---");
        Console.WriteLine("1. Make appointment");
        Console.WriteLine("2. Show appointments");
        Console.WriteLine("8. Cancel all appointments for a patient");
        Console.WriteLine("9. Filter appointments by type");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("Patient ID: ");
                int patientId = int.Parse(Console.ReadLine() ?? "");

                Console.Write("Doctor ID: ");
                int doctorId = int.Parse(Console.ReadLine() ?? "");

                if (clinic.Patients.FindById(patientId) == null ||
                    clinic.Doctors.FindById(doctorId) == null)
                {
                    Console.WriteLine("Patient or doctor was not found.");
                    break;
                }

                Console.Write("Appointment date and time (yyyy-MM-dd HH:mm): ");
                DateTime scheduledAt = DateTime.Parse(Console.ReadLine() ?? "");

                Console.Write("Duration in minutes: ");
                int duration = int.Parse(Console.ReadLine() ?? "");

                Console.WriteLine("Appointment types:");
                Console.WriteLine("1. Regular");
                Console.WriteLine("2. Urgent");
                Console.WriteLine("3. Specialist");
                Console.Write("Choose type: ");
                string appointmentType = Console.ReadLine() ?? "";

                Appointment appointment;

                switch (appointmentType)
                {
                    case "2":
                        Console.Write("Urgency reason: ");
                        string urgencyNote = Console.ReadLine() ?? "";
                        appointment = clinic.Appointments.BookUrgent(patientId, doctorId, scheduledAt, urgencyNote, duration);
                        break;

                    case "3":
                        Console.Write("Consultation topic: ");
                        string topic = Console.ReadLine() ?? "";
                        appointment = clinic.Appointments.BookSpecialist(patientId, doctorId, scheduledAt, topic, duration);
                        break;

                    default:
                        appointment = clinic.Appointments.Book(patientId, doctorId, scheduledAt, duration);
                        break;
                }

                Console.Write("Is this a VIP patient? (y/n): ");
                string vipChoice = Console.ReadLine() ?? "";

                if (vipChoice.ToLower() == "y")
                {
                    appointment.DiscountMultiplier = 0.8m;
                }

                Console.WriteLine("Appointment added. ID: " + appointment.Id);
                Console.WriteLine(appointment);

                if (appointment is UrgentAppointment urgentAppointment)
                {
                    Appointment baseAppointment = urgentAppointment;
                    Console.WriteLine("Priority through Appointment: " + baseAppointment.GetPriority());
                    Console.WriteLine("Priority through UrgentAppointment: " + urgentAppointment.GetPriority());
                }
                break;
            }
            case "2":
                for (int i = 0; i < clinic.Appointments.Count; i++)
                    Console.WriteLine(clinic.Appointments[i]);
                break;

            case "9":
            {
                Console.WriteLine("1. Regular appointments");
                Console.WriteLine("2. Urgent appointments");
                Console.WriteLine("3. Specialist appointments");
                Console.Write("Choose type: ");

                string type = Console.ReadLine() ?? "";
                Appointment[] filteredAppointments = Array.Empty<Appointment>();

                switch (type)
                {
                    case "1":
                        filteredAppointments = clinic.Appointments.GetRegular();
                        break;
                    case "2":
                        filteredAppointments = clinic.Appointments.GetUrgent();
                        break;
                    case "3":
                        filteredAppointments = clinic.Appointments.GetSpecialist();
                        break;
                    default:
                        Console.WriteLine("Unknown appointment type.");
                        break;
                }

                if (type == "1" || type == "2" || type == "3")
                {
                    if (filteredAppointments.Length == 0)
                    {
                        Console.WriteLine("No appointments found.");
                    }
                    else
                    {
                        foreach (Appointment item in filteredAppointments)
                        {
                            clinic.Appointments.DisplayAppointment(item);
                        }
                    }
                }

                break;
            }
            case "8":
            {
                Console.Write("Patient ID: ");
                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Invalid patient ID.");
                    break;
                }

                Appointment[] appointments = clinic.Appointments.GetByPatient(patientId);

                Console.Write("Cancellation reason (press Enter for none): ");
                string reason = Console.ReadLine() ?? "";

                int cancelled = clinic.Appointments.CancelAll(appointments, reason);
                if (cancelled > 0)
                Console.WriteLine("Cancelled appointments: " + cancelled);
                break;
            }

            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

void MedicalRecordsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Medical Records ---");
        Console.WriteLine("1. Add diagnosis");
        Console.WriteLine("2. Add lab result");
        Console.WriteLine("3. Add prescription");
        Console.WriteLine("4. Show all medical records");
        Console.WriteLine("5. Show medical records by type");
        Console.WriteLine("6. Show medical records statistics");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                if (!TryGetRecordPeople(clinic, out int patientId, out int doctorId))
                    break;

                Console.Write("Date (yyyy-MM-dd): ");
                DateTime date = DateTime.Parse(Console.ReadLine() ?? "");

                Console.Write("Diagnosis code: ");
                string code = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Is chronic? (y/n): ");
                bool isChronic = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);

                Diagnosis diagnosis = new Diagnosis(patientId, doctorId, date, code, description, isChronic);
                clinic.MedicalRecords.AddRecord(diagnosis);

                Console.WriteLine("Diagnosis added. ID: " + diagnosis.Id);
                break;
            }
            case "2":
            {
                if (!TryGetRecordPeople(clinic, out int patientId, out int doctorId))
                    break;

                Console.Write("Date (yyyy-MM-dd): ");
                DateTime date = DateTime.Parse(Console.ReadLine() ?? "");

                Console.Write("Test name: ");
                string testName = Console.ReadLine() ?? "";

                Console.Write("Result: ");
                string result = Console.ReadLine() ?? "";

                Console.Write("Unit (optional): ");
                string unit = Console.ReadLine() ?? "";

                LabResult labResult = new LabResult(patientId, doctorId, date, testName, result, unit);
                clinic.MedicalRecords.AddRecord(labResult);

                Console.WriteLine("Lab result added. ID: " + labResult.Id);
                break;
            }
            case "3":
            {
                if (!TryGetRecordPeople(clinic, out int patientId, out int doctorId))
                    break;

                Console.Write("Date (yyyy-MM-dd): ");
                DateTime date = DateTime.Parse(Console.ReadLine() ?? "");

                Console.Write("Medication name: ");
                string medication = Console.ReadLine() ?? "";

                Console.Write("Instructions: ");
                string instructions = Console.ReadLine() ?? "";

                Console.Write("End date (yyyy-MM-dd, empty if none): ");
                string endDateText = Console.ReadLine() ?? "";
                DateTime? endDate = string.IsNullOrWhiteSpace(endDateText)
                    ? null
                    : DateTime.Parse(endDateText);

                Prescription prescription = new Prescription(
                    patientId, doctorId, date, medication, instructions, endDate);

                clinic.MedicalRecords.AddRecord(prescription);

                Console.WriteLine("Prescription added. ID: " + prescription.Id);
                break;
            }
            case "4":
                clinic.MedicalRecords.DisplayAllRecords();
                break;
            case "5":
            {
                Console.WriteLine("Types: Diagnosis, Lab Result, Prescription");
                Console.Write("Enter record type: ");
                string recordType = Console.ReadLine() ?? "";
                clinic.MedicalRecords.DisplayRecordsByType(recordType);
                break;
            }
            case "6":
                ShowMedicalRecordStatistics(clinic);
                break;

            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

bool TryGetRecordPeople(Clinic clinic, out int patientId, out int doctorId)
{
    Console.Write("Patient ID: ");
    if (!int.TryParse(Console.ReadLine(), out patientId))
    {
        Console.WriteLine("Invalid patient ID.");
        doctorId = 0;
        return false;
    }

    Console.Write("Doctor ID: ");
    if (!int.TryParse(Console.ReadLine(), out doctorId))
    {
        Console.WriteLine("Invalid doctor ID.");
        return false;
    }

    if (clinic.Patients.FindById(patientId) == null ||
        clinic.Doctors.FindById(doctorId) == null)
    {
        Console.WriteLine("Patient or doctor was not found.");
        return false;
    }

    return true;
}

void ShowMedicalRecordStatistics(Clinic clinic)
{
    Console.WriteLine("Total medical records: " + clinic.MedicalRecords.Count);
    Console.WriteLine("Active medical records: " + clinic.MedicalRecords.CountActiveRecords());
    Console.WriteLine("Diagnoses: " + clinic.MedicalRecords.CountRecordsByType("Diagnosis"));
    Console.WriteLine("Lab results: " + clinic.MedicalRecords.CountRecordsByType("Lab Result"));
    Console.WriteLine("Prescriptions: " + clinic.MedicalRecords.CountRecordsByType("Prescription"));
}

void BillingMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Billing ---");
        Console.WriteLine("1. Patient debt");
        Console.WriteLine("2. All unpaid appointments");
        Console.WriteLine("3. Pay appointment");
        Console.WriteLine("4. Total clinic debt");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("Patient ID: ");
                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Invalid patient ID.");
                    break;
                }

                IPayable[] unpaid = clinic.Billing.GetUnpaidByPatient(patientId);

                Console.WriteLine("Unpaid appointments for patient #" + patientId + ":");
                clinic.Billing.DisplayUnpaid(unpaid);
                Console.WriteLine("Debt: " + clinic.Billing.GetPatientDebt(patientId).ToString("F2") + " UAH");
                break;
            }
            case "2":
                clinic.Billing.DisplayUnpaid(clinic.Billing.GetAllUnpaid());
                break;
            case "3":
            {
                Console.Write("Appointment ID: ");
                if (!int.TryParse(Console.ReadLine(), out int appointmentId))
                {
                    Console.WriteLine("Invalid appointment ID.");
                    break;
                }

                if (clinic.Billing.PayAppointment(appointmentId))
                {
                    Console.WriteLine("Appointment paid.");
                }
                else
                {
                    Console.WriteLine("Payment failed: appointment not found, already paid or cancelled.");
                }

                break;
            }
            case "4":
                Console.WriteLine("Total clinic debt: " + clinic.Billing.GetTotalDebt().ToString("F2") + " UAH");
                break;

            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

void ReportMenu(Clinic clinic)
{
    Console.WriteLine("\n--- Clinic Report ---");
    Console.WriteLine("Patients: " + clinic.Patients.Count);
    Console.WriteLine("Doctors: " + clinic.Doctors.Count);
    Console.WriteLine("Appointments: " + clinic.Appointments.Count);
    ShowMedicalRecordStatistics(clinic);
    Console.WriteLine("Total clinic debt: " + clinic.Billing.GetTotalDebt().ToString("F2") + " UAH");
}



void WaitingRoomMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Waiting Room ---");
        Console.WriteLine("1. Add patient to queue");
        Console.WriteLine("2. Accept first patient");
        Console.WriteLine("3. Who is first?");
        Console.WriteLine("4. Show all patients in queue");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("Patient ID: ");

                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Invalid patient ID.");
                    break;
                }

                Patient? patient = clinic.Patients.FindById(patientId);

                if (patient == null)
                {
                    Console.WriteLine("Patient not found.");
                    break;
                }

                clinic.WaitingRoom.Enqueue(patient);
                Console.WriteLine(patient.FullName + " added to the waiting room.");
                break;
            }
            case "2":
            {
                try
                {
                    Patient patient = clinic.WaitingRoom.Dequeue();
                    Console.WriteLine("Accepted: " + patient.FullName);
                    Console.WriteLine("Patients remaining: " + clinic.WaitingRoom.Count);
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine(e.Message);
                }

                break;
            }
            case "3":
            {
                try
                {
                    Patient patient = clinic.WaitingRoom.Peek();
                    Console.WriteLine("First patient: " + patient.FullName);
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine(e.Message);
                }

                break;
            }
            case "4":
            {
                Patient[] patients = clinic.WaitingRoom.ToArray();

                if (patients.Length == 0)
                {
                    Console.WriteLine("Waiting room is empty.");
                    break;
                }

                for (int i = 0; i < patients.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + patients[i].FullName);
                }

                break;
            }
            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}
void AnalyticsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Analytics ---");
        Console.WriteLine("1. Doctors by appointment count");
        Console.WriteLine("2. Doctors by revenue");
        Console.WriteLine("3. Doctors by name");
        Console.WriteLine("4. Patients by visit count");
        Console.WriteLine("5. Patients by total spent");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);
                stats.Sort();
                foreach (DoctorStats item in stats)
                    Console.WriteLine(item);
                break;
            }
            case "2":
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);
                stats.Sort(new DoctorStatsByRevenue());
                foreach (DoctorStats item in stats)
                    Console.WriteLine(item);
                break;
            }
            case "3":
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);
                stats.Sort(new DoctorStatsByName());
                foreach (DoctorStats item in stats)
                    Console.WriteLine(item);
                break;
            }
            case "4":
            {
                List<PatientStats> stats = CollectPatientStats(clinic);
                stats.Sort();
                foreach (PatientStats item in stats)
                    Console.WriteLine(item);
                break;
            }
            case "5":
            {
                List<PatientStats> stats = CollectPatientStats(clinic);
                stats.Sort(new PatientStatsBySpent());
                foreach (PatientStats item in stats)
                    Console.WriteLine(item);
                break;
            }
            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

List<DoctorStats> CollectDoctorStats(Clinic clinic)
{
    List<DoctorStats> stats = new List<DoctorStats>();

    foreach (DoctorStats item in clinic.Analytics.ComputeDoctorStats())
        stats.Add(item);

    return stats;
}

List<PatientStats> CollectPatientStats(Clinic clinic)
{
    List<PatientStats> stats = new List<PatientStats>();

    foreach (PatientStats item in clinic.Analytics.ComputePatientStats())
        stats.Add(item);

    return stats;
}

void TreatmentPlansMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Treatment Plans ---");
        Console.WriteLine("1. Show all treatment plans");
        Console.WriteLine("2. Add treatment plan");
        Console.WriteLine("3. Show plans by patient");
        Console.WriteLine("4. Activate treatment plan");
        Console.WriteLine("5. Complete treatment plan");
        Console.WriteLine("6. Cancel treatment plan");
        Console.WriteLine("7. Show TreatmentPlan model info");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                TreatmentPlan[] plans = clinic.TreatmentPlans.GetAll();

                if (plans.Length == 0)
                {
                    Console.WriteLine("No treatment plans found.");
                    break;
                }

                foreach (TreatmentPlan plan in plans)
                {
                    Console.WriteLine(plan);
                }

                break;
            }
            case "2":
            {
                TreatmentPlan plan = FormBuilder.Build<TreatmentPlan>();

                if (clinic.Patients.FindById(plan.PatientId) == null)
                {
                    Console.WriteLine("Patient not found. Treatment plan was not added.");
                    break;
                }

                if (clinic.TreatmentPlans.Add(plan))
                {
                    Console.WriteLine("Treatment plan added. ID: " + plan.Id);
                }

                break;
            }
            case "3":
            {
                Console.Write("Patient ID: ");

                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Invalid patient ID.");
                    break;
                }

                TreatmentPlan[] plans = clinic.TreatmentPlans.GetByPatient(patientId);

                if (plans.Length == 0)
                {
                    Console.WriteLine("No treatment plans found for this patient.");
                    break;
                }

                foreach (TreatmentPlan plan in plans)
                {
                    Console.WriteLine(plan);
                }

                break;
            }
            case "4":
                ChangeTreatmentPlanStatus(clinic, 1);
                break;
            case "5":
                ChangeTreatmentPlanStatus(clinic, 2);
                break;
            case "6":
                ChangeTreatmentPlanStatus(clinic, 3);
                break;
            case "7":
                ModelValidator.PrintInfo(typeof(TreatmentPlan));
                break;
            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

void ChangeTreatmentPlanStatus(Clinic clinic, int action)
{
    Console.Write("Treatment plan ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid treatment plan ID.");
        return;
    }

    TreatmentPlan? plan = clinic.TreatmentPlans.GetById(id);

    if (plan == null)
    {
        Console.WriteLine("Р В РЎСџР В Р’В»Р В Р’В°Р В Р вЂ¦ Р В Р вЂ¦Р В Р’Вµ Р В Р’В·Р В Р вЂ¦Р В Р’В°Р В РІвЂћвЂ“Р В РўвЂР В Р’ВµР В Р вЂ¦Р В РЎвЂў");
        return;
    }

    bool changed = false;

    if (action == 1)
    {
        changed = plan.Activate();
    }
    else if (action == 2)
    {
        changed = clinic.TreatmentPlans.Complete(id);
    }
    else if (action == 3)
    {
        changed = plan.Cancel();
    }

    if (changed)
    {
        Console.WriteLine("Treatment plan status updated.");
        if (action != 2)
            clinic.Logger.LogInfo("Treatment plan status changed. ID: " + plan.Id);
        Console.WriteLine(plan);
    }
    else
    {
        Console.WriteLine("This status transition is not allowed.");
    }
}

void FilesMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Files ---");
        Console.WriteLine("1. Show last log lines");
        Console.WriteLine("2. Clear log");
        Console.WriteLine("3. Export all reports");
        Console.WriteLine("4. Import patients from CSV");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                Console.Write("Number of lines: ");

                if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
                {
                    Console.WriteLine("Enter a positive number.");
                    clinic.Logger.LogWarning("Invalid number entered for log display.");
                    break;
                }

                string[] lines = clinic.Logger.GetLastLines(count);

                if (lines.Length == 0)
                {
                    Console.WriteLine("Log is empty or does not exist.");
                }
                else
                {
                    foreach (string line in lines)
                        Console.WriteLine(line);
                }

                break;
            }
            case "2":
                clinic.Logger.Clear();
                Console.WriteLine("Log cleared.");
                break;
            case "3":
            {
                string[] paths = clinic.Exporter.ExportAll();

                Console.WriteLine("Reports exported:");

                for (int i = 0; i < paths.Length; i++)
                    Console.WriteLine(paths[i]);

                break;
            }
            case "4":
            {
                Console.Write("CSV file path: ");
                string? filePath = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(filePath))
                {
                    Console.WriteLine("File path cannot be empty.");
                    break;
                }

                CsvImporter importer = new CsvImporter();
                ImportResult result = importer.ImportPatients(clinic, filePath);

                result.Print();

                clinic.Logger.LogInfo(
                    "CSV import completed. Imported: " + result.Imported +
                    ", skipped: " + result.Skipped
                );

                break;
            }
            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}
static void OnAppointmentBookedConsole(object? sender, AppointmentEventArgs e)
{
    Console.WriteLine($"[EVENT] Appointment #{e.AppointmentId} created: patient #{e.PatientId} -> doctor #{e.DoctorId}, {e.ScheduledAt:dd.MM.yyyy HH:mm}");
}

void ReportsMenu(Clinic clinic)
{
    bool menuRunning = true;

    while (menuRunning)
    {
        Console.WriteLine("\n--- Reports ---");
        Console.WriteLine("1. Statistics by speciality");
        Console.WriteLine("2. Busiest doctor");
        Console.WriteLine("3. Patients with multiple visits");
        Console.WriteLine("4. Top 3 doctors by revenue");
        Console.WriteLine("5. Check urgent appointments");
        Console.WriteLine("6. Active specialities");
        Console.WriteLine("7. Monthly revenue");
        Console.WriteLine("0. Back");
        Console.Write("Choose option: ");

        switch (Console.ReadLine())
        {
            case "1":
            {
                SpecialityReport[] reports = clinic.Reports.GetSpecialityStats().ToArray();

                if (reports.Length == 0)
                    Console.WriteLine("No speciality reports found.");
                else
                    foreach (SpecialityReport report in reports)
                        Console.WriteLine(report);

                break;
            }
            case "2":
            {
                string? doctorName = clinic.Reports.FindBusiestDoctorName();

                if (doctorName == null)
                    Console.WriteLine("No doctors found.");
                else
                    Console.WriteLine("Busiest doctor: " + doctorName);

                break;
            }
            case "3":
            {
                Console.Write("Minimum number of visits: ");

                if (!int.TryParse(Console.ReadLine(), out int minVisits) || minVisits <= 0)
                {
                    Console.WriteLine("Enter a positive number.");
                    break;
                }

                string[] patients = clinic.Reports.GetPatientsWithMultipleVisits(minVisits).ToArray();

                if (patients.Length == 0)
                    Console.WriteLine("No patients found.");
                else
                    foreach (string patient in patients)
                        Console.WriteLine(patient);

                break;
            }
            case "4":
            {
                DoctorStats[] topEarners = clinic.Reports.GetTopEarners(3).ToArray();

                if (topEarners.Length == 0)
                    Console.WriteLine("No doctor statistics found.");
                else
                    foreach (DoctorStats doctor in topEarners)
                        Console.WriteLine(doctor);

                break;
            }
            case "5":
            {
                Console.WriteLine(
                    clinic.Reports.HasAnyUrgentAppointments()
                        ? "Urgent appointments exist."
                        : "No urgent appointments found."
                );

                break;
            }
            case "6":
            {
                Speciality[] specialities = clinic.Reports.GetActiveSpecialities().ToArray();

                if (specialities.Length == 0)
                    Console.WriteLine("No active specialities found.");
                else
                    foreach (Speciality speciality in specialities)
                        Console.WriteLine(ClinicFormatter.FormatSpeciality(speciality));

                break;
            }
            case "7":
            {
                var monthlyRevenue = clinic.Reports.GetMonthlyRevenue().ToArray();

                if (monthlyRevenue.Length == 0)
                    Console.WriteLine("No monthly revenue data found.");
                else
                    foreach (var item in monthlyRevenue)
                        Console.WriteLine($"{item.Year}-{item.Month:D2}: {item.Total:F2} UAH");

                break;
            }
            case "0":
                menuRunning = false;
                break;
            default:
                Console.WriteLine("Unknown menu option.");
                break;
        }
    }
}

static void FunctionalMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n========== FUNCTIONAL MENU ==========");
        Console.WriteLine("1. Unpaid appointments and total amount");
        Console.WriteLine("2. Upcoming appointments above a cost");
        Console.WriteLine("3. Adult patients");
        Console.WriteLine("4. Doctors with appointments");
        Console.WriteLine("5. Urgent AND upcoming appointments");
        Console.WriteLine("6. Urgent OR overdue appointments");
        Console.WriteLine("7. AppointmentProcessor.Combine");
        Console.WriteLine("8. Full AppointmentPipeline");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? choice = Console.ReadLine();
        var appointments = clinic.Appointments.GetAll();

        switch (choice)
        {
            case "1":
            {
                var unpaid = appointments.Unpaid().ToArray();

                Console.WriteLine("\nUnpaid appointments:");
                foreach (var appointment in unpaid)
                    Console.WriteLine($"Appointment ID: {appointment.Id}, Cost: {appointment.GetCost()}");

                Console.WriteLine($"Total unpaid amount: {unpaid.TotalCost()}");
                break;
            }

            case "2":
            {
                Console.Write("Enter minimum cost: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal minCost))
                {
                    Console.WriteLine("Invalid amount.");
                    break;
                }

                var result = appointments
                    .Upcoming()
                    .CostAbove(minCost)
                    .ToArray();

                Console.WriteLine($"\nFound {result.Length} appointments:");
                foreach (var appointment in result)
                    Console.WriteLine($"Appointment ID: {appointment.Id}, Cost: {appointment.GetCost()}");

                break;
            }

            case "3":
            {
                var adults = clinic.Patients.GetAll().Adults().ToArray();

                Console.WriteLine($"\nAdult patients: {adults.Length}");
                foreach (var patient in adults)
                    Console.WriteLine($"ID: {patient.Id}, Name: {patient.FullName}, Age: {patient.Age}");

                break;
            }

            case "4":
            {
                var doctors = new List<Doctor>();

                for (int i = 0; i < clinic.Doctors.Count; i++)
                {
                    var doctor = clinic.Doctors[i];
                    if (doctor != null)
                        doctors.Add(doctor);
                }

                var result = doctors.WithAppointments(appointments).ToArray();

                Console.WriteLine($"\nDoctors with appointments: {result.Length}");
                foreach (var doctor in result)
                    Console.WriteLine($"ID: {doctor.Id}, Name: {doctor.FullName}");

                break;
            }

            case "5":
            {
                var filter = new AppointmentFilter()
                    .Add(a => a is UrgentAppointment)
                    .And(a => a.IsUpcoming);

                var result = filter.Apply(appointments).ToArray();

                Console.WriteLine($"\nUrgent and upcoming appointments: {result.Length}");
                foreach (var appointment in result)
                    Console.WriteLine($"Appointment ID: {appointment.Id}");

                break;
            }

            case "6":
            {
                var filter = new AppointmentFilter()
                    .Add(a => a is UrgentAppointment)
                    .Or(a => a.ScheduledAt < DateTime.Now && !a.IsCancelled && !a.IsPaid);

                var result = filter.Apply(appointments).ToArray();

                Console.WriteLine($"\nUrgent or overdue appointments: {result.Length}");
                foreach (var appointment in result)
                    Console.WriteLine($"Appointment ID: {appointment.Id}");

                break;
            }

            case "7":
            {
                var processor = new AppointmentProcessor();

                processor.Combine(
                    a => Console.WriteLine($"First action: appointment {a.Id}"),
                    a => Console.WriteLine($"Second action: appointment {a.Id}")
                );

                processor.Execute(appointments);
                Console.WriteLine("Both actions executed.");
                break;
            }

            case "8":
            {
                int processed = clinic.Pipeline
                    .Reset()
                    .Filter(a => a.IsUpcoming)
                    .Filter(a => !a.IsPaid && !a.IsCancelled)
                    .Then(a => Console.WriteLine($"Processing appointment {a.Id}"))
                    .Execute(appointments);

                Console.WriteLine($"Processed appointments: {processed}");
                break;
            }

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}
