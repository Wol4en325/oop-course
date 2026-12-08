using System.Collections.Generic;
using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public AnalyticsManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        Appointment[] appointments = _appointments.GetAll();

        return Enumerable.Range(0, _doctors.Count)
            .Select(i => _doctors[i])
            .Where(doctor => doctor != null)
            .Select(doctor =>
            {
                Doctor currentDoctor = doctor!;

                Appointment[] doctorAppointments = appointments
                    .Where(a => a.DoctorId == currentDoctor.Id)
                    .ToArray();

                int appointmentCount = doctorAppointments.Count();
                decimal totalRevenue = doctorAppointments.Sum(a => a.GetCost());

                DateTime lastAppointmentDate = doctorAppointments.Any()
                    ? doctorAppointments.Max(a => a.ScheduledAt)
                    : DateTime.MinValue;

                return new DoctorStats(
                    currentDoctor.Id,
                    currentDoctor.FullName,
                    appointmentCount,
                    totalRevenue,
                    lastAppointmentDate
                );
            });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        Appointment[] appointments = _appointments.GetAll();
        Patient[] patients = _patients.GetAll();

        return patients.Select(patient =>
        {
            Appointment[] patientAppointments = appointments
                .Where(a => a.PatientId == patient.Id)
                .ToArray();

            int visitCount = patientAppointments.Count();
            decimal totalSpent = patientAppointments.Sum(a => a.GetCost());

            DateTime lastVisitDate = patientAppointments.Any()
                ? patientAppointments.Max(a => a.ScheduledAt)
                : DateTime.MinValue;

            return new PatientStats(
                patient.Id,
                patient.FullName,
                visitCount,
                totalSpent,
                lastVisitDate
            );
        });
    }
}