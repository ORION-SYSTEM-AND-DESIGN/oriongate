using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using OrionGate.ISO20022.Messages;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace OrionGate.DBL.Repositories
{
    public interface ILookupRepository
    {

        #region Account Lookup         
        Task<AccountRequest> AccountLookUpByAccountNoRequestAddAsync(APIAccountLookUpRequest req, int Maker = 0);
        Task<BaseEntity> AccountLookUpByMSISDNRequestAddAsync(APIAccountLookUpMSISDNRequest req);
        Task<AccountRequest> GetAccountLookUpAccountPhoneNoAsync(string TxnNo);
        Task<BaseEntity> AccountLookUpRequestUpdateAsync(APIRswitchResponse req);
        Task<IEnumerable<OTCAccountLookUpView>> AccountLookUpRequestViewAsync(OTCQuery req);
        Task<List<AccountLookUpRequest>> GetAccountLookUpRequests(LookUpFilterModel model);
        Task<AccountLookUpRequest> GetAccountLookUpByTxnNo(string TxnNo, int createdby);

        #endregion
        #region BackOffice Account LookUp
        Task<GenericModel> GetBOAccountLookUpAdd(BOAccountLookUpInfo req);
        Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpView(int CreatedBy);
        Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpRequests(LookUpFilterModel model);
        Task<BOAccountLookUpInfo> GetBOAccountLookUpRequestByTxnNo(string TxnNo, int id, int CreatedBy);
        Task<GenericModel> BOAccountLookUpRequestAdd(APIAccountLookUpRequest req, int createdby);
        #endregion

    }
}
