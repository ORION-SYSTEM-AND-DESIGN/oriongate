using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using System.Xml;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL
{
    public class InwardMessages : IDisposable
    {
        private string logFile { get; set; }
        private bool _disposed;
        public InwardMessages(string logfile)
        {
            logFile = logfile;
        }

        #region Public Methods
        /// <summary>
        /// acmt.006.001.06//Account Modification
        /// </summary>
        /// <param name="XML Data"></param>
        /// <returns></returns>
        public async Task<AcctMgmtStsRpt> Read_acmt_006_001_06Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new AcctMgmtStsRpt { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06");

                    // Parse and extract information from the XML
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:Id", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:CreDtTm", nsManager);
                    XmlNode RltdRefNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:RltdRef/iso:Ref", nsManager);
                    XmlNode stsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Sts", nsManager);
                    XmlNode rjctdRsnNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Rjctd/iso:Rsn/iso:Cd", nsManager);
                    XmlNode addtlRsnInfNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Rjctd/iso:AddtlRsnInf", nsManager);
                    string statusData = stsNode == null ? addtlRsnInfNode.InnerText : stsNode.InnerText;

                    if (msgIdNode != null && creDtTmNode != null)
                    {
                        resp = new AcctMgmtStsRpt
                        {
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            RltdRef = RltdRefNode.InnerText,
                            Sts = statusData == null || statusData == "" ? "Invalid Status/Missing" : statusData,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_acmt_006_001_06Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }
        //acmt.010.001.02
        public async Task<AcctReqAck> Read_acmt_010_001_02Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new AcctReqAck { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.010.001.02");
                    // Parse and extract information from the XML
                    //Refs
                    XmlNode reqTpNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:ReqTp", nsManager);
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:MsgId/iso:Id", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:MsgId/iso:CreDtTm", nsManager);
                    XmlNode prcIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:PrcId/iso:Id", nsManager);
                    XmlNode ackdMsgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:AckdMsgId/iso:Id", nsManager);
                    XmlNode txStsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Refs/iso:Sts", nsManager);
                    //Fr
                    XmlNode frIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:Fr/iso:Othr/iso:Id", nsManager);
                    //OrgId
                    XmlNode orgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:OrgId/iso:Othr/iso:Id", nsManager);
                    //AcctSvcrId
                    XmlNode acctSvcrIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqAck/iso:AcctSvcrId/iso:FinInstnId/iso:Othr/iso:Id", nsManager);

                    if (msgIdNode != null && creDtTmNode != null && prcIdNode != null && acctSvcrIdNode != null && orgIdNode != null && txStsNode != null)
                    {
                        resp = new AcctReqAck
                        {
                            ReqTp = reqTpNode.InnerText,
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            PrcId = prcIdNode.InnerText,
                            AckdMsgId = ackdMsgIdNode.InnerText,
                            Sts = txStsNode.InnerText,
                            FrId = frIdNode.InnerText,
                            OrgId = orgIdNode.InnerText,
                            AcctSvcrId = acctSvcrIdNode.InnerText,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_acmt_010_001_02Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        //acmt.011.001.02  AcctReqRjctn
        public async Task<AcctReqRjctn> Read_acmt_011_001_02Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new AcctReqRjctn { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.011.001.02");
                    // Parse and extract information from the XML
                    //Refs
                    XmlNode reqTpNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:RjctdReqTp", nsManager);
                    XmlNode rjctnRsnNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:RjctnRsn", nsManager);
                    XmlNode rjctdReqIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:RjctdReqId/iso:Id", nsManager);
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:MsgId/iso:Id", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:MsgId/iso:CreDtTm", nsManager);
                    XmlNode prcIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:PrcId/iso:Id", nsManager);
                    XmlNode attchdDocNmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:Refs/iso:AttchdDocNm", nsManager);
                    //AcctSvcrId
                    XmlNode acctSvcrIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:AcctSvcrId/iso:FinInstnId/iso:Othr/iso:Id", nsManager);
                    //OrgId
                    XmlNode orgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctReqRjctn/iso:OrgId/iso:Othr/iso:Id", nsManager);

                    if (msgIdNode != null && creDtTmNode != null && prcIdNode != null && acctSvcrIdNode != null && orgIdNode != null && rjctnRsnNode != null && orgIdNode != null && rjctdReqIdNode != null)
                    {
                        resp = new AcctReqRjctn
                        {
                            RjctdReqTp = reqTpNode.InnerText,
                            RjctnRsn = rjctnRsnNode.InnerText,
                            RjctdReqId = rjctdReqIdNode.InnerText,
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            PrcId = prcIdNode.InnerText,
                            AttchdDocNm = attchdDocNmNode.InnerText,
                            OrgId = orgIdNode.InnerText,
                            AcctSvcrId = acctSvcrIdNode.InnerText,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_acmt_011_001_02Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        //acmt.014.001.02 Accepted
        public async Task<AcctRpt> Read_acmt_014_001_02Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new AcctRpt { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.014.001.02");
                    // Parse and extract information from the XML
                    //Refs
                    XmlNode reqTpNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:ReqTp", nsManager);
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:MsgId/iso:Id", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:MsgId/iso:CreDtTm", nsManager);
                    XmlNode prcIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:PrcId/iso:Id", nsManager);
                    XmlNode ackdMsgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:AckdMsgId/iso:Id", nsManager);
                    XmlNode txStsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Refs/iso:Sts", nsManager);
                    //Fr
                    XmlNode frIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Fr/iso:Othr/iso:Id", nsManager);
                    //AcctSvcrId
                    XmlNode acctSvcrIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:AcctSvcrId/iso:FinInstnId/iso:Othr/iso:Id", nsManager);

                    //AcctId
                    XmlNode acctIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Rpt/iso:Acct/iso:Id/iso:Othr/iso:Id", nsManager);

                    //Ccy
                    XmlNode ccyNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctRpt/iso:Rpt/iso:Acct/iso:Ccy", nsManager);


                    if (msgIdNode != null && creDtTmNode != null && prcIdNode != null && acctSvcrIdNode != null && acctIdNode != null && txStsNode != null)
                    {
                        resp = new AcctRpt
                        {
                            ReqTp = reqTpNode.InnerText,
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            PrcId = prcIdNode.InnerText,
                            AckdMsgId = ackdMsgIdNode.InnerText,
                            FrId = frIdNode.InnerText,
                            AcctSvcrId = acctSvcrIdNode.InnerText,
                            AcctId = acctIdNode.InnerText,
                            Ccy = ccyNode.InnerText,
                            Sts = txStsNode.InnerText,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_acmt_014_001_02Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        //pacs.002.001.10
        public async Task<FIToFIPmtStsRpt> Read_pacs_002_001_10Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new FIToFIPmtStsRpt { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.10");
                    // Parse and extract information from the XML
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:GrpHdr/iso:MsgId", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:GrpHdr/iso:CreDtTm", nsManager);
                    XmlNode OrgnlInstrIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:TxInfAndSts/iso:OrgnlInstrId", nsManager);
                    XmlNode OrgnlEndToEndIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:TxInfAndSts/iso:OrgnlEndToEndId", nsManager);
                    XmlNode OrgnlTxIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:TxInfAndSts/iso:OrgnlTxId", nsManager);
                    XmlNode TxStsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFIPmtStsRpt/iso:TxInfAndSts/iso:TxSts", nsManager);

                    if (msgIdNode != null && creDtTmNode != null && OrgnlInstrIdNode != null && OrgnlEndToEndIdNode != null && OrgnlTxIdNode != null && TxStsNode != null)
                    {
                        resp = new FIToFIPmtStsRpt
                        {
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            OrgnlInstrId = OrgnlInstrIdNode.InnerText,
                            OrgnlEndToEndId = OrgnlEndToEndIdNode.InnerText,
                            OrgnlTxId = OrgnlTxIdNode.InnerText,
                            TxSts = TxStsNode.InnerText,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };
                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_pacs_002_001_10Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        //pacs.008.001.08 Inward Transfer
        public async Task<FIToFICstmrCdtTrf> Read_pacs_008_001_08Async(string ReqData)
        {
            return await Task.Run(() =>
            {
                var resp = new FIToFICstmrCdtTrf { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (ReqData == null)
                        throw new Exception("Null Request");
                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(ReqData);
                    // Parse and extract information from the XML  
                    // Create a namespace manager to handle XML namespaces
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.08");
                    // Parse and extract information from the XML
                    //GrpHdr                  
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:MsgId", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:CreDtTm", nsManager);
                    XmlNode nbOfTxsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:NbOfTxs", nsManager);
                    XmlNode sttlmInfNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:SttlmInf/iso:SttlmMtd", nsManager);
                    XmlNode instgAgtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:InstgAgt/iso:FinInstnId/iso:Othr/iso:Id", nsManager);
                    XmlNode instdAgtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:GrpHdr/iso:InstdAgt/iso:FinInstnId/iso:Othr/iso:Id", nsManager);
                    //CdtTrfTxInf
                    XmlNode instrIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:PmtId/iso:InstrId", nsManager);
                    XmlNode endToEndIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:PmtId/iso:EndToEndId", nsManager);
                    XmlNode txIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:PmtId/iso:TxId", nsManager);
                    XmlNode ctgyPurpNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:PmtTpInf/iso:CtgyPurp/iso:Cd", nsManager);
                    XmlNode intrBkSttlmAmtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:IntrBkSttlmAmt", nsManager);
                    XmlNode intrBkSttlmDtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:IntrBkSttlmDt", nsManager);
                    XmlNode chrgBrNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:ChrgBr", nsManager);
                    XmlNode initgPtyNmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:InitgPty/iso:Nm", nsManager);
                    XmlNode initgPtyIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:InitgPty/iso:Id/iso:OrgId/iso:Othr/iso:Id", nsManager);
                    XmlNode initgPtySchmeNmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:InitgPty/iso:Id/iso:OrgId/iso:Othr/iso:SchmeNm/iso:Cd", nsManager);
                    XmlNode dbtrNmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:Dbtr/iso:Nm", nsManager);
                    XmlNode dbtrAcctNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:DbtrAcct/iso:Id/iso:Othr/iso:Id", nsManager);
                    XmlNode dbtrAgtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:DbtrAgt/iso:FinInstnId/iso:Othr/iso:Id", nsManager);
                    XmlNode cdtrAgtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:CdtrAgt/iso:FinInstnId/iso:Othr/iso:Id", nsManager);
                    XmlNode cdtrNmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:Cdtr/iso:Nm", nsManager);
                    XmlNode cdtrAcctAcctNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:CdtrAcct/iso:Id/iso:Othr/iso:Id", nsManager);
                    XmlNode purpNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:Purp/iso:Cd", nsManager);
                    XmlNode ustrdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:RmtInf/iso:Ustrd", nsManager);
                    XmlNode strdCdOrPrtryNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:RmtInf/iso:Strd/iso:RfrdDocInf/iso:Tp/iso:CdOrPrtry/iso:Cd", nsManager);
                    XmlNode strdNbNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:RmtInf/iso:Strd/iso:RfrdDocInf/iso:Nb", nsManager);
                    XmlNode rltdDtNode = xmlDoc.SelectSingleNode("//iso:Document/iso:FIToFICstmrCdtTrf/iso:CdtTrfTxInf/iso:RmtInf/iso:Strd/iso:RfrdDocInf/iso:RltdDt", nsManager);

                    //string currency = intrBkSttlmAmtNode.Attributes["Ccy"]?.Value;
                    //string amount = intrBkSttlmAmtNode.InnerText;

                    if (msgIdNode != null && creDtTmNode != null && instrIdNode != null && endToEndIdNode != null && txIdNode != null && intrBkSttlmAmtNode != null && dbtrAcctNode != null && cdtrAcctAcctNode != null)
                    {
                        resp = new FIToFICstmrCdtTrf
                        {
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            NbOfTxs = nbOfTxsNode.InnerText,
                            SttlmInf = sttlmInfNode.InnerText,
                            InstgAgt = instgAgtNode.InnerText,
                            InstdAgt = instdAgtNode.InnerText,

                            InstrId = instrIdNode.InnerText,
                            EndToEndId = endToEndIdNode.InnerText,
                            TxId = txIdNode.InnerText,
                            CtgyPurp = ctgyPurpNode.InnerText,
                            IntrBkSttlmAmt = intrBkSttlmAmtNode.InnerText,
                            Ccy = intrBkSttlmAmtNode.Attributes["Ccy"]?.Value,
                            IntrBkSttlmDt = intrBkSttlmDtNode.InnerText,
                            ChrgBr = chrgBrNode.InnerText,
                            InitgPtyNm = initgPtyNmNode.InnerText,
                            InitgPtyId = initgPtyIdNode.InnerText,
                            InitgPtySchmeNm = initgPtySchmeNmNode.InnerText,
                            DbtrNm = dbtrNmNode.InnerText,
                            DbtrAcctId = dbtrAcctNode.InnerText,
                            DbtrAgt = dbtrAgtNode.InnerText,
                            CdtrAgt = cdtrAgtNode.InnerText,
                            CdtrNm = cdtrNmNode.InnerText,
                            CdtrAcct = cdtrAcctAcctNode.InnerText,
                            Purp = purpNode.InnerText,
                            Ustrd = ustrdNode.InnerText,
                            StrdCdOrPrtry = strdCdOrPrtryNode.InnerText,
                            StrdNb = strdNbNode.InnerText,
                            RltdDt = rltdDtNode.InnerText,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "InwardMessages.Read_pacs_008_001_08Async()-Error", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }


        #endregion
        #region Private Methods
        public class BaseResponse
        {
            [NotMapped, JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [NotMapped, JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [NotMapped, JsonProperty("respdata")]
            public string respdata { get; set; }

            public int Code { get; set; }

            public string referenceno { get; set; }

        }


        public class AcctMgmtStsRpt : BaseResponse
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string RltdRef { get; set; }
            public string Sts { get; set; }

        }
        public class FIToFIPmtStsRpt : BaseResponse
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string OrgnlInstrId { get; set; }
            public string OrgnlEndToEndId { get; set; }
            public string OrgnlTxId { get; set; }
            public string TxSts { get; set; }
        }
        public class AcctReqAck : BaseResponse
        {
            public string ReqTp { get; set; }
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string PrcId { get; set; }
            public string AckdMsgId { get; set; }
            public string Sts { get; set; }
            public string FrId { get; set; }
            public string OrgId { get; set; }
            public string AcctSvcrId { get; set; }
        }
        public class AcctReqRjctn : BaseResponse
        {
            public string RjctdReqTp { get; set; }
            public string RjctnRsn { get; set; }
            public string RjctdReqId { get; set; }
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string PrcId { get; set; }
            public string AttchdDocNm { get; set; }
            public string AcctSvcrId { get; set; }
            public string OrgId { get; set; }

        }

        public class AcctRpt : BaseResponse
        {
            public string ReqTp { get; set; }
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string PrcId { get; set; }
            public string AckdMsgId { get; set; }
            public string Sts { get; set; }
            public string FrId { get; set; }
            public string AcctSvcrId { get; set; }
            public string AcctId { get; set; }
            public string Ccy { get; set; }
        }
        public class FIToFICstmrCdtTrf : BaseResponse
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string NbOfTxs { get; set; }
            public string SttlmInf { get; set; }
            public string InstgAgt { get; set; }
            public string InstdAgt { get; set; }
            public string InstrId { get; set; }
            public string EndToEndId { get; set; }
            public string TxId { get; set; }
            public string CtgyPurp { get; set; }
            public string IntrBkSttlmAmt { get; set; }
            public string Ccy { get; set; }
            public string IntrBkSttlmDt { get; set; }
            public string ChrgBr { get; set; }
            public string InitgPtyNm { get; set; }
            public string InitgPtyId { get; set; }
            public string InitgPtySchmeNm { get; set; }
            public string DbtrNm { get; set; }
            public string DbtrAcctId { get; set; }
            public string DbtrAgt { get; set; }
            public string CdtrAgt { get; set; }
            public string CdtrNm { get; set; }
            public string CdtrAcct { get; set; }
            public string Purp { get; set; }
            public string Ustrd { get; set; }
            public string StrdCdOrPrtry { get; set; }
            public string StrdNb { get; set; }
            public string RltdDt { get; set; }

        }

        public class FIToFIPmtRvsl : BaseResponse
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string Authstn { get; set; }
            public string NbOfTxs { get; set; }
            public string CtrlSum { get; set; }
            public bool GrpRvsl { get; set; }
            public string TtlRvsdIntrBkSttlmAmt { get; set; }
            public string Ccy { get; set; }
            public string SttlmInf { get; set; }
            public string InstgAgt { get; set; }
            public string InstdAgt { get; set; }
            public string OrgnlMsgId { get; set; }
            public string OrgnlMsgNmId { get; set; }
            public string OrgnlCreDtTm { get; set; }
            public string OrgtrNm { get; set; }
            public string OrgId { get; set; }

            public string RvslId { get; set; }
            public string OrgnlInstrId { get; set; }
            public string OrgnlEndToEndId { get; set; }
            public string OrgnlTxId { get; set; }
            public string OrgnlIntrBkSttlmAmt { get; set; }
            public string RvsdIntrBkSttlmAmt { get; set; }
            public string IntrBkSttlmDt { get; set; }
            public string RvsdInstdAmt { get; set; }
            public string Rsn { get; set; }


            public string InstrId { get; set; }
            public string EndToEndId { get; set; }
            public string TxId { get; set; }

            public string CtgyPurp { get; set; }
            public string IntrBkSttlmAmt { get; set; }

            public string ChrgBr { get; set; }
            public string InitgPtyNm { get; set; }
            public string InitgPtyId { get; set; }
            public string InitgPtySchmeNm { get; set; }
            public string DbtrNm { get; set; }
            public string DbtrAcctId { get; set; }
            public string DbtrAgt { get; set; }
            public string CdtrAgt { get; set; }
            public string CdtrNm { get; set; }
            public string CdtrAcct { get; set; }
            public string Purp { get; set; }
            public string Ustrd { get; set; }
            public string StrdCdOrPrtry { get; set; }
            public string StrdNb { get; set; }
            public string RltdDt { get; set; }

        }


        #endregion
        public void Dispose()
        {
            dispose(true);
            GC.SuppressFinalize(this);
        }

        private void dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        ~InwardMessages()
        {
            dispose(false);
        }
    }
}
