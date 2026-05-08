using OrionGate.DBL.Repositories;
using System;
namespace OrionGate.DBL.UOW
{
    public class UnitOfWork : IUnitOfWork
    {
        private string connString;
        private string logFile;
        private int _dbType;

        private bool _disposed;
        private ISecurityRepository securityRepository;
        private ICustomerRepository customerRepository;
        private IGenericRepository genericRepository;
        private ISupervisorRepository supervisorRepository;
        private IHomeRepository homeRepository;
        private IRNDPSRepository rndpsRepository;
        private IPaymentRespository paymentRepository;
        private IRefRepository refRepository;
        private IServiceRepository serviceRepository;
        private IReportRepository reportRepository;
        private IClientRepository clientRepository;
        private ILookupRepository lookupRepository;
        public ILookupRepository LookupRepository
        {
            get { return lookupRepository ?? (lookupRepository = new LookupRepository(connString, _dbType, logFile)); }
        }
        public IHomeRepository HomeRepository
        {
            get { return homeRepository ?? (homeRepository = new HomeRepository(connString, _dbType, logFile)); }
        }
        public IServiceRepository ServiceRepository
        {
            get { return serviceRepository ?? (serviceRepository = new ServiceRepository(connString, _dbType, logFile)); }
        }
        public IReportRepository ReportRepository
        {
            get { return reportRepository ?? (reportRepository = new ReportRepository(connString, _dbType, logFile)); }
        }
        public IRefRepository RefRepository
        {
            get { return refRepository ?? (refRepository = new RefRepository(connString, _dbType, logFile)); }
        }
        public IRNDPSRepository RndpsRepository
        {
            get { return rndpsRepository ?? (rndpsRepository = new RNDPSRepository(connString, _dbType, logFile)); }
        }

        public ISecurityRepository SecurityRepository
        {
            get { return securityRepository ?? (securityRepository = new SecurityRepository(connString, _dbType, logFile)); }
        }

        public ICustomerRepository CustomerRepository
        {
            get { return customerRepository ?? (customerRepository = new CustomerRepository(connString, _dbType, logFile)); }
        }

        public IGenericRepository GenericRepository
        {
            get { return genericRepository ?? (genericRepository = new GenericRepository(connString, _dbType, logFile)); }
        }

        public ISupervisorRepository SupervisorRepository
        {
            get { return supervisorRepository ?? (supervisorRepository = new SupervisorRepository(connString, _dbType, logFile)); }
        }
        public IPaymentRespository PaymentRepository
        {
            get { return paymentRepository ?? (paymentRepository = new PaymentRespository(connString, _dbType, logFile)); }
        }

        public IClientRepository ClientRepository
        {
            get { return clientRepository ?? (clientRepository = new ClientRepository(connString, _dbType, logFile)); }
        }


        public UnitOfWork(string connectionString, int dbType, string logfilename)
        {
            connString = connectionString;
            _dbType = dbType;
            logFile = logfilename;
        }

        public void Reset()
        {
            securityRepository = null;
            customerRepository = null;
            genericRepository = null;
            supervisorRepository = null;
            homeRepository = null;
            rndpsRepository = null;
            paymentRepository = null;
            refRepository = null;
            serviceRepository = null;
            reportRepository = null;
            clientRepository = null;
            lookupRepository = null;
        }

        public void Dispose()
        {
            dispose(true);
            GC.SuppressFinalize(this);
        }

        private void dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {

                }
                _disposed = true;
            }
        }

        ~UnitOfWork()
        {
            dispose(false);
        }
    }
}
