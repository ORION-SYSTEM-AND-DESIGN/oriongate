using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace OrionGate.DBL.Repositories
{
    public interface IPaymentRespository
    {

        #region outward payments

        #region BackOffice
        Task<BODeposit> GetBODepositDbtrAdd(BODeposit req);
        Task<BODeposit> GetBODepositCdtrAdd(BODeposit req);
        Task<BODeposit> GetBODepositCdtrOther(BODeposit req);
        Task<BODeposit> GetBODepositMakerOut(string txnno, int CreatedBy);
        Task<BODeposit> GetBODepositCBS(BODeposit req);
        Task<IEnumerable<BODeposit>> GetBODeposits(BODeposit model);
        Task<BODeposit> GetBODepositByTxnNo(string txnno, int CreatedBy = 0);
        Task<BODeposit> GetBODepositPurge(string txnno, string reasons, int CreatedBy);
        Task<BODeposit> GetBODepositRswitchUpdate(string txnno, int RStatId, string RStatDesc);
        Task<IEnumerable<BODeposit>> GetBODepositApprovals(BODeposit model);
        Task<GenericModel> MakeBODepositActionAsync(string txnno, int action, string reason, int makerid);

        Task<IEnumerable<BODeposit>> GetBODepositHistory(BODeposit model);

        #endregion
        Task<IEnumerable<OutwardPaymentModel>> GetOutwardPayments(OutTxnFilterModel model);
        Task<OutwardPaymentModel> GetOutwardPaymentView(string txnno, int CreatedBy = 0);
        #endregion

        #region inward payments
        Task<IEnumerable<InwardPaymentModel>> GetInwardPayments(RptFilterModel model);

        Task<TransferView> GetInwardPaymentView(string txnno, int CreatedBy = 0);
        #endregion

        #region  Common
        Task<IEnumerable<GenericVModel>> GetDBoardDataAsync();
        #endregion

    }
}
