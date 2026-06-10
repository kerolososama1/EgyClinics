using EgyClinics.Interface;

namespace EgyClinics.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IClinicRepository ClinicRepo { get; }
        public IDoctorRepository DoctorRepo { get; }
        public IPatientRepository PatientRepo { get; }
        public IAppointmentRepository AppointmentRepo { get; }
        public IReportRepository ReportRepo { get; }
        public IDoctorDaysOffRepository DoctorDaysOffRepo { get; }
        public IDoctorWorkingHoursRepository DoctorWorkingHoursRepo { get; }
        public IPaymentRepository PaymentRepo { get; }

        public Task Save();
    }
}
