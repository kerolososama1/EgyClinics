using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Repository;

namespace EgyClinics.UnitOfWork
{
    public class UnitOFWork : IUnitOfWork
    {
        private readonly EgyClinicsDbContext context;
        private IClinicRepository? _ClinicRepo;
        private IDoctorRepository? _DoctorRepo;
        private IPaymentRepository? _PaymentRepo;
        private IPatientRepository? _PatientRepo;
        private IReportRepository? _ReportRepo;
        private IDoctorDaysOffRepository? _DoctorDaysOffRepo;
        private IDoctorWorkingHoursRepository? _DoctorWorkingHoursRepo;
        private IAppointmentRepository? _AppointmentRepo;
        public UnitOFWork(EgyClinicsDbContext _context)
        {
            this.context = _context;
        }
        public IClinicRepository ClinicRepo
        {
            get
            {
                if (_ClinicRepo == null)
                {
                    _ClinicRepo = new ClinicRepository(context);
                }
                return _ClinicRepo;
            }
        }
        public IDoctorRepository DoctorRepo
        {
            get
            {
                if (_DoctorRepo == null)
                {
                    _DoctorRepo = new DoctorRepository(context);
                }
                return _DoctorRepo;
            }
        }
        public IPatientRepository PatientRepo
        {
            get
            {
                if (_PatientRepo == null)
                {
                    _PatientRepo = new PatientRepository(context);
                }
                return _PatientRepo;
            }
        }
        public IAppointmentRepository AppointmentRepo
        {
            get
            {
                if (_AppointmentRepo == null)
                {
                    _AppointmentRepo = new AppointmentRepository(context);
                }
                return _AppointmentRepo;
            }
        }
        public IReportRepository ReportRepo
        {
            get
            {
                if (_ReportRepo == null)
                {
                    _ReportRepo = new ReportRepository(context);
                }
                return _ReportRepo;
            }
        }
        public IDoctorDaysOffRepository DoctorDaysOffRepo
        {
            get
            {
                if (_DoctorDaysOffRepo == null)
                {
                    _DoctorDaysOffRepo = new DoctorDaysOffRepository(context);
                }
                return _DoctorDaysOffRepo;
            }
        }
        public IDoctorWorkingHoursRepository DoctorWorkingHoursRepo
        {
            get
            {
                if (_DoctorWorkingHoursRepo == null)
                {
                    _DoctorWorkingHoursRepo = new DoctorWorkingHoursRepository(context);
                }
                return _DoctorWorkingHoursRepo;
            }
        }
        public IPaymentRepository PaymentRepo
        {
            get
            {
                if (_PaymentRepo == null)
                {
                    _PaymentRepo = new PaymentRepository(context);
                }
                return _PaymentRepo;
            }
        }
        public async Task Save()
        {
            await context.SaveChangesAsync();
        }
        public void Dispose()
        {
            context.Dispose();
        }
    }
}
