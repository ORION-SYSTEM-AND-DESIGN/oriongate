using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using OrionGate.ISO20022.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IRNDPSRepository
    {
        #region Outward Credit Payment
        Task<BaseEntity> AccountTransferRequestAddManualAsync(APICreditRequestManual req);
        Task<BaseEntity> AccountTransferRequestAddAsync(APICreditRequest req);
        Task<CreditTransferData> GetAccountTransferRequestAsync(string TxnNo);
        Task<BaseEntity> AccountTransferRequestUpdateAsync(APIRswitchResponse req);
        #endregion Credit

        #region Account Opening Request
        Task<BaseEntity> AccountOpenRequestAddManualAsync(string AccNo, int MakerId);
        Task<AccountOpenRequest> AccountOpenRequestAddAsync(APIAccountOpenRequest req);
        Task<AccountOpenRequest> GetAccountOpenRequestAsync(string TxnNo);
        Task<BaseEntity> AccountOpenRequestUpdateAsync(APIRswitchResponse req);
        #endregion  Account Opening Request

        #region Account Modification Request

        Task<AccountModifyRequest> AccountModifyRequestAddAsync(APIAccountModifyRequest req);
        Task<AccountModifyRequest> GetAccountModifyRequestAsync(string TxnNo);
        Task<BaseEntity> AccountModifyRequestUpdateAsync(APIRswitchResponse req);
        #endregion

        #region CallBack
        Task<BaseEntity> CreateIncomingCallBack(string rawdata);

        Task<BaseEntity> ProcessIncomingCallBack(string TxnNo);
        Task<BaseEntity> Create_CallBackResponseAddAsync(CallBackAddResponse req);

        Task<BaseEntity> ProcessReceived_Pac_008_CallBackAsync(InwardMessages.FIToFICstmrCdtTrf req);
        Task<BaseEntity> ProcessReceived_Pac_002_CallBackAsync(InwardMessages.FIToFIPmtStsRpt req);
        Task<BaseEntity> ProcessReceived_acmt_010_CallBackAsync(InwardMessages.AcctReqAck req);
        Task<BaseEntity> ProcessReceived_acmt_011_CallBackAsync(InwardMessages.AcctReqRjctn req);
        Task<BaseEntity> ProcessReceived_acmt_014_CallBackAsync(InwardMessages.AcctRpt req);
        Task<BaseEntity> ProcessReceived_acmt_006_CallBackAsync(InwardMessages.AcctMgmtStsRpt req);
        #endregion

        #region In Credit Payment Response 
        Task<BaseEntity> InCreditPaymentFeedBackStatusAddAsync(APIInCreditPaymentFeedbackRequest req);
        Task<InCreditPaymentResponse> GetInCreditPaymentFeedBackStatusAsync(string TxnNo);
        Task<BaseEntity> InCreditPaymentResponseStatusUpdateAsync(APIRswitchResponse req);
        #endregion

        #region Out Credit Payment Check Status 
        Task<BaseEntity> OutCreditPaymentCheckStatusRequestAddAsync(APIOutCreditPaymentCheckStatusRequest req);
        Task<CreditCheckPaymentStatRequest> GetOutCreditPaymentCheckStatusRequestAsync(string TxnNo);
        Task<BaseEntity> OutCreditPaymentCheckRequestUpdateAsync(APIRswitchResponse req);
        #endregion


        #region CBS Posting 
        Task<GenericModel> GetPostingDetails();
        Task<BaseEntity> UpdatePostingStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);
        BaseEntity UpdateRePostingStatus(string endtoend, int Status, string CBSRef, string CBSMessage, string cbsrespdata);
        #endregion

        #region Zigama         
        Task<GenericModel> GetZigamaData(string code);


        #endregion

        #region BOA
        Task<GenericModel> GetBOAPostingData(string MsgId);

        #endregion

        #region Coge 
        Task<GenericModel> GetCogeData(string MsgId);

        #endregion


        #region MTN
        Task<GenericModel> GetMTNPostData(string MsgId);
        Task<IEnumerable<GenericModel>> GetMTNRePostData();
        Task<GenericModel> GetMTNPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn);
        Task<BaseEntity> MTNUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);

        #endregion


        #region Copedu
        Task<GenericModel> GetCopeduPostData(string MsgId);
        Task<IEnumerable<GenericModel>> GetCopeduRePostData();
        Task<GenericModel> GetCopeduPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn);
        Task<BaseEntity> CopeduUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);

        #endregion


        #region Access

        Task<GenericModel> GetAccessPostData(string MsgId);
        Task<IEnumerable<GenericModel>> GetAccessRePostData();
        Task<GenericModel> GetAccessPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn);
        Task<BaseEntity> AccessUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);
        #endregion


        #region AB Bank
        Task<GenericModel> GetABBankPostData(string MsgId);
        Task<IEnumerable<GenericModel>> GetABBankRePostData();
        Task<GenericModel> GetABBankPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn);
        Task<BaseEntity> ABBankUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);
        #endregion

        #region NCBA Bank

        Task<GenericModel> GetNCBAPostData(string MsgId, string SessionId);
        Task<GenericModel> GetNCBAPostCBSSett();
        Task<IEnumerable<GenericModel>> GetNCBARePostData();
        Task<GenericModel> GetNCBATokenProcess(string TokenData, string TokenExpiry);
        #endregion

        #region BPR Bank
        Task<GenericModel> GetBPRPostData(string MsgId);
        Task<GenericModel> GetBPRPostCBSSett();
        Task<GenericModel> GetBPRPostOutData(string TxnNo);
        Task<BaseEntity> UpdatePostOutwardStatus(string Txnno, int Status, string CBSRef, string CBSMessage, string cbsrespdata);
        Task<BaseEntity> UpdatePostOutwardReversalStatus(string Txnno, int Status, string CBSRef, string CBSMessage, string cbsrespdata, string cbsreqdata);
        #endregion

        #region Usacco 
        Task<GenericModel> GetUsaccoPostData(string MsgId);
        Task<GenericModel> GetUsaccoPostCBSSett();

        #endregion

        #region Unguka
        Task<GenericModel> GetUngukaPostData(string MsgId);
        Task<GenericModel> GetUngukaPostCBSSett();
        Task<IEnumerable<GenericModel>> GetUngukaRePostData();
        #endregion

    }
}
