namespace EgyClinics.UnitOfWork
{
    public interface IUnitOfWork
    {
        IClinicRepository ClinicRepo { get; }
        IDoctorRepository DoctorRepo { get; }
        IPatientRepository PatientRepo { get; }
        IAppointmentRepository AppointmentRepo { get; }
        IReportRepository ReportRepo { get; }
        IDoctorDaysOffRepository DoctorDaysOffRepo { get; }
        IDoctorWorkingHoursRepository DoctorWorkingHoursRepo { get; }
        IPaymentRepository PaymentRepo { get; }

        Task Save();
    }
}
