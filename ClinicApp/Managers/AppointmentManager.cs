using ClinicApp.Enums;
using ClinicApp.Utils;
using ClinicApp.Models;
using ClinicApp.Interfaces;
using ClinicApp.Events;
namespace ClinicApp.Managers;

public class AppointmentManager
{
    public event EventHandler<AppointmentEventArgs>? AppointmentBooked;
    public event EventHandler<AppointmentEventArgs>? AppointmentCancelled;
    public event EventHandler<AppointmentEventArgs>? AppointmentCompleted;
    public event EventHandler<AppointmentEventArgs>? UrgentAppointmentBooked;
    private const int MaxAppointments = 100;
    private Appointment[] _appointments = new Appointment[MaxAppointments];
    private int _count = 0;

    public int Count
    {
        get
        {
            return _count;
        }
    }

    public Appointment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
            {
                return null;
            }
            return _appointments[index];
        }
    }

    public void Add(Appointment appointment)
    {
        if (_count >= MaxAppointments)
        {
            return;
        }

        _appointments[_count] = appointment;
        _count++;
    }

        public RegularAppointment Book(int patientId, int doctorId, DateTime scheduledAt, int durationMinutes = 30)
    {
        RegularAppointment appointment = new RegularAppointment(patientId, doctorId, scheduledAt, durationMinutes);
        AddAndNotify(appointment);
        return appointment;
    }

    public UrgentAppointment BookUrgent(int patientId, int doctorId, DateTime scheduledAt, string urgencyNote = "", int durationMinutes = 30)
    {
        UrgentAppointment appointment = new UrgentAppointment(patientId, doctorId, scheduledAt, urgencyNote, durationMinutes);
        AddAndNotify(appointment);
        return appointment;
    }

    public SpecialistAppointment BookSpecialist(int patientId, int doctorId, DateTime scheduledAt, string topic = "", int durationMinutes = 45)
    {
        SpecialistAppointment appointment = new SpecialistAppointment(patientId, doctorId, scheduledAt, topic, durationMinutes);
        AddAndNotify(appointment);
        return appointment;
    }
    private void AddAndNotify(Appointment appointment)
    {
        int previousCount = _count;
        Add(appointment);

        if (_count > previousCount)
        {
            AppointmentEventArgs args = new AppointmentEventArgs(
                appointment.Id,
                appointment.PatientId,
                appointment.DoctorId,
                appointment.ScheduledAt,
                appointment.Notes
            );

            AppointmentBooked?.Invoke(this, args);

            if (appointment is UrgentAppointment)
            {
                UrgentAppointmentBooked?.Invoke(this, args);
            }
        }
    }
    public bool Cancel(int appointmentId, string reason = "")
    {
        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].Id == appointmentId)
            {
                Appointment appointment = _appointments[i];

                if (!appointment.Cancel(reason))
                {
                    return false;
                }

                AppointmentEventArgs args = new AppointmentEventArgs(
                    appointment.Id,
                    appointment.PatientId,
                    appointment.DoctorId,
                    appointment.ScheduledAt,
                    appointment.Notes
                );

                AppointmentCancelled?.Invoke(this, args);
                return true;
            }
        }

        return false;
    }

    public bool Complete(int appointmentId)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].Id == appointmentId)
            {
                Appointment appointment = _appointments[i];

                if (!appointment.Complete())
                {
                    return false;
                }

                AppointmentEventArgs args = new AppointmentEventArgs(
                    appointment.Id,
                    appointment.PatientId,
                    appointment.DoctorId,
                    appointment.ScheduledAt,
                    appointment.Notes
                );

                AppointmentCompleted?.Invoke(this, args);
                return true;
            }
        }

        return false;
    }

    public int CancelAll(Appointment[] items, string reason = "")
    {
        int cancelledCount = 0;

        for (int i = 0; i < items.Length; i++)
        {
            if (Cancel(items[i].Id, reason))
            {
                cancelledCount++;
            }
        }

        return cancelledCount;
    }
    public Appointment[] GetByDate(DateTime date)
    {
        int foundCount = 0;
        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].ScheduledAt.Date == date.Date)
            {
                foundCount++;
            }
        }

        Appointment[] result = new Appointment[foundCount];
        int idx = 0;
        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].ScheduledAt.Date == date.Date)
            {
                result[idx++] = _appointments[i];
            }
        }

        return result;
    }

    public Appointment[] GetByDate(int year, int month, int day)
    {
        return GetByDate(new DateTime(year, month, day));
    }

    public Appointment[] GetByPatient(int patientId)
    {
        int foundCount = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].PatientId == patientId)
            {
                foundCount++;
            }
        }

        Appointment[] result = new Appointment[foundCount];
        int index = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i].PatientId == patientId)
            {
                result[index++] = _appointments[i];
            }
        }

        return result;
    }
    public Appointment[] GetUrgent()
    {
        int count = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is UrgentAppointment)
                count++;
        }

        Appointment[] result = new Appointment[count];
        int index = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is UrgentAppointment)
                result[index++] = _appointments[i];
        }

        return result;
    }

    public Appointment[] GetSpecialist()
    {
        int count = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is SpecialistAppointment)
                count++;
        }

        Appointment[] result = new Appointment[count];
        int index = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is SpecialistAppointment)
                result[index++] = _appointments[i];
        }

        return result;
    }

    public Appointment[] GetRegular()
    {
        int count = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is RegularAppointment)
                count++;
        }

        Appointment[] result = new Appointment[count];
        int index = 0;

        for (int i = 0; i < _count; i++)
        {
            if (_appointments[i] is RegularAppointment)
                result[index++] = _appointments[i];
        }

        return result;
    }

    public void DisplayAppointment(Appointment appointment)
    {
        Console.WriteLine(appointment);
    }
    public Appointment[] GetAll()
    {
        Appointment[] result = new Appointment[_count];

        for (int i = 0; i < _count; i++)
        {
            result[i] = _appointments[i];
        }

        return result;
    }

    public static int CancelAll(ICancellable[] items, string reason = "")
    {
        int cancelledCount = 0;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].Cancel(reason))
            {
                cancelledCount++;
            }
        }

        return cancelledCount;
    }
}
