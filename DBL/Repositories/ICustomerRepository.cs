using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface ICustomerRepository
    {
        #region BackOffice Account Opening
        Task<IEnumerable<BOAccountOpeningRequest>> GetBOAccountOpeningRequests(AccountOpenFilterModel model);
        Task<BOAccountOpeningRequest> GetBOAccountOpeningRequestByTxnNo(string TxnNo, int CreatedBy);
        Task<ISO20022.Messages.AccountOpenRequest> BOAccountOpeningRequestAdd(APIAccountOpenRequest req, int CreatedBy);
        Task<GenericModel> GetBOAccountMngtParams(int CreatedBy);
        Task<AcctReqAck> GetAcctReqAck(string txnid);
        Task<AcctReqAcp> GetAcctReqAcp(string txnid);
        Task<AcctRpt> GetAcctRpt(string txnid);
        Task<AcctReqRjctn> GetAcctReqRjctn(string txnid);
        #endregion


        #region BackOffice Account Modification
        Task<IEnumerable<BOAccountModifyRequestData>> GetBOAccountModifyRequests(AccountOpenFilterModel model, int CreatedBy);
        Task<BOAccountModifyRequestData> GetBOAccountModifyRequestByTxnNo(string TxnNo, int CreatedBy);
        Task<GenericModel> BOAccountModifyRequestAdd(APIAccountModifyRequest req, int CreatedBy);
        #endregion



    }
}
