using OrionGate.DBL.Repositories;

namespace OrionGate.DBL.UOW
{
    public interface IUnitOfWork
    {
        ISecurityRepository SecurityRepository { get; }
        ICustomerRepository CustomerRepository { get; }
        IGenericRepository GenericRepository { get; }
        ISupervisorRepository SupervisorRepository { get; }
        IHomeRepository HomeRepository { get; }
        IRNDPSRepository RndpsRepository { get; }
        IPaymentRespository PaymentRepository { get; }
        IRefRepository RefRepository { get; }
        IServiceRepository ServiceRepository { get; }
        IReportRepository ReportRepository { get; }
        IClientRepository ClientRepository { get; }
        ILookupRepository LookupRepository { get; }
        void Reset();
    }
}
