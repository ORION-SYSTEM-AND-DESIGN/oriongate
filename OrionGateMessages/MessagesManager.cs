using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using accclose = OrionGate.ISO20022.AccountClosingRequest;
using accmod = OrionGate.ISO20022.AccountModificationInstruction;
using accmod_AddProxyid = OrionGate.ISO20022.AccountModificationInstruction_AddProxy_id_existing_account_id;
using accmod_updateProxyid = OrionGate.ISO20022.AccountModificationInstruction_update_existing_Proxy_id;
using accop = OrionGate.ISO20022.AccountOpeningRequest;
using Cr = OrionGate.ISO20022.CreditTransfer;
using CrPayFeedbackA = OrionGate.ISO20022.CreditPaymentFeedBack_PNGACCPT;
using CrPayFeedbackR = OrionGate.ISO20022.CreditPaymentFeedBack_REJECTED;
using Crrvs = OrionGate.ISO20022.CreditPaymentreversal;
using CrStat = OrionGate.ISO20022.CreditCheckPaymentStatusRequest;
using reqAccNo = OrionGate.ISO20022.GetAccountByAccountNo;
using reqMSISDN = OrionGate.ISO20022.GetAccountByMSISDN;

namespace OrionGate.ISO20022.Messages
{
    public class MessagesManager
    {
        public string Create_AccountOpeningRequest(AccountOpenRequest data)
        {
            accop.ActiveCurrencyCode currencyCode;
            currencyCode = (accop.ActiveCurrencyCode)Enum.Parse(typeof(accop.ActiveCurrencyCode), data.ccy);
            var doc = new accop.BusinessMessage
            {
                BodyAppHdr = new accop.AppHdr { },
                BodyDocument = new accop.Document
                {
                    AcctOpngReq = new accop.AccountOpeningRequestV02
                    {
                        Refs = new accop.References4
                        {
                            MsgId = new accop.MessageIdentification1 { Id = data.MsgId, CreDtTm = data.CreDtTm },
                            PrcId = new accop.MessageIdentification1 { Id = data.TxnId, CreDtTm = data.CreDtTm },
                            AttchdDocNm = data.acctcode.ToString()
                        },
                        Acct = new accop.CustomerAccount4
                        {
                            Id = new accop.AccountIdentification4Choice { Othr = new accop.GenericAccountIdentification1 { Id = data.AcctId } },
                            Nm = data.acctnm,
                            Sts = data.acctStat,
                            Ccy = currencyCode,
                        },
                        AcctSvcrId = new accop.BranchAndFinancialInstitutionIdentification5
                        {
                            FinInstnId = new accop.FinancialInstitutionIdentification8 { Othr = new accop.GenericFinancialIdentification1 { Id = data.bkId } },
                        },
                        Org = new accop.Organisation12
                        {
                            FullLglNm = data.idno,
                            CtryOfOpr = data.ctryofopr,
                            RegnDt = data.OrgRegnDt,
                            LglAdr = new accop.PostalAddress6 { AdrTp = accop.AddressType2Code.BIZZ },
                            OrgId = new accop.OrganisationIdentification8
                            {
                                AnyBIC = data.BankBIC,// "ZCSSRWRW",
                                Othr = new accop.GenericOrganisationIdentification1 { Id = data.acctcode.ToString(), SchmeNm = new accop.OrganisationIdentificationSchemeName1Choice { Cd = data.acctcode.ToString() }, Issr = data.acctcode.ToString() }
                            },
                            Sndr = new accop.PartyIdentification40
                            {
                                PstlAdr = new accop.PostalAddress6 { AdrTp = accop.AddressType2Code.HOME },
                                Id = new accop.PersonIdentification5
                                {

                                    DtAndPlcOfBirth = new accop.DateAndPlaceOfBirth { BirthDt = data.dob, CtryOfBirth = data.ctryofbirth, CityOfBirth = data.cityofbirth },
                                    Othr = new accop.GenericPersonIdentification1 { Id = data.idno },
                                },
                                CtctDtls = new accop.ContactDetails2
                                {
                                    Nm = data.acctnm,
                                    MobNb = data.phoneno,
                                    EmailAdr = data.emailadr,
                                    Othr = data.othrinfo
                                },
                            },
                        },
                        SplmtryData = new accop.Organisation12ProxyId
                        {
                            PlcAndNm = data.PlcAndNm,
                            Envlp = new accop.OrganisationProxyIdEnvlp { text = new accop.OrganisationProxyIdEnvlpValue { value = data.ProxyId } }
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }

        public string Create_AccountModifyRequest(AccountModifyRequest data)
        {
            var doc = new accmod.BusinessMessage
            {
                BodyAppHdr = new accmod.AppHdr { },
                BodyDocument = new accmod.Document
                {
                    AcctModInstr = new accmod.AccountModificationV02
                    {
                        MsgId = new accmod.MsgIdData { Id = data.MsgId, CreDtTm = data.CreDtTm },
                        InvstmtAcctSelctn = new accmod.InvstmtAcctSelctnData
                        {
                            OthrAcctSelctnData = new accmod.OthrAcctSelctnData1
                            {
                                SctyDtls = new accmod.SctyDtlsData1 { Id = new accmod.SctyDtlsIdData1 { OthrPrtryId = new accmod.SctyDtlsOthrPrtryIdData1 { Id = data.AcctId, IdSrc = new accmod.IdSrcPartyData { Prtry = data.BkName } } } },
                                AcctSvcr = new accmod.AcctSvcrData1 { AnyBIC = data.BkCode },
                            },
                        },
                        ModfdAcctPties = new accmod.ModfdAcctPtiesData
                        {
                            ModScpIndctn = data.ModScpIndctnheader,
                            PrncplAcctPty = new accmod.PrncplAcctPtyData
                            {
                                PmryOwnr = new accmod.PmryOwnrData
                                {
                                    Pty = new accmod.PmryOwnr_PtyData { IndvPrsn = new accmod.PmryOwnr_Pty_IndvPrsn_Data { Nm = data.AcctName } },
                                    ModfdInvstrPrflVldtn = new accmod.PmryOwnr_ModfdInvstrPrflVldtnData
                                    {
                                        ModScpIndctn = data.ModScpIndctnbody,
                                        InvstrPrflVldtn = new accmod.PmryOwnr_ModfdInvstr_InvstrPrflVldtnData
                                        {
                                            KnowYourCstmrDBChck = new accmod.PmryOwnr_ModfdInvstr_InvstrPrflVldtn_DBCheckData
                                            {
                                                DBChck = false,
                                                Id = data.loginpwd
                                            }
                                        },
                                    },
                                    OthrId = new accmod.PmryOwnr_OthrIdData
                                    {
                                        Id = data.othrinfo,
                                        Tp = new accmod.PmryOwnr_OthrId_Tp_Data
                                        {
                                            Cd = data.loginpwd,
                                            Prtry = new accmod.PmryOwnr_OthrId_Tp_PrtryData
                                            {
                                                Id = data.acctcode.ToString(),
                                                Issr = data.acctcode.ToString()
                                            },
                                        },
                                    },
                                    PmryComAdr = new accmod.PmryOwnr_PmryComAdrData
                                    {
                                        Email = data.AcctEmail,
                                        Mob = data.AcctPhoneNo
                                    },
                                },
                            },
                        },
                        // Xtnsn = new accmod.XtnsnData { PlcAndNm = data.XtnsnPlcAndNm, Txt = data.XtnsnTxt, },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }

        public string Create_AccountModificationInstruction_update_existing_Proxy_id(AccountModifyRequest data)
        {
            var doc = new accmod_updateProxyid.BusinessMessage
            {
                BodyAppHdr = new accmod_updateProxyid.AppHdr { },
                BodyDocument = new accmod_updateProxyid.Document
                {
                    AcctModInstr = new accmod_updateProxyid.AccountModificationV02
                    {
                        MsgId = new accmod_updateProxyid.MsgIdData { Id = data.MsgId, CreDtTm = data.CreDtTm },
                        InvstmtAcctSelctn = new accmod_updateProxyid.InvstmtAcctSelctnData
                        {
                            AcctId = data.AcctId,
                            OthrAcctSelctnData = new accmod_updateProxyid.OthrAcctSelctnData
                            {
                                SctyDtls = new accmod_updateProxyid.SctyDtls
                                {
                                    Id = new accmod_updateProxyid.SctyDtlsId
                                    {
                                        OthrPrtryId = new accmod_updateProxyid.OthrPrtryId { Id = data.AcctId, IdSrc = new accmod_updateProxyid.IdSrc { Prtry = data.BIC } }
                                    }
                                },
                                AcctSvcr = new accmod_updateProxyid.AcctSvcr { PrtryId = new accmod_updateProxyid.PrtryId { Id = data.BkCode } },
                            },
                        },
                        ModfdAcctPties = new accmod_updateProxyid.ModfdAcctPtiesData
                        {
                            ModScpIndctn = data.ModScpIndctnheader,
                        },
                        XtnsnINSE = new accmod_updateProxyid.XtnsnData { PlcAndNm = "INSE|nickname", Txt = data.ProxyId, },
                        XtnsnDEL = new accmod_updateProxyid.XtnsnData { PlcAndNm = "DELT|nickname", Txt = data.XtnsnTxtDEL, },
                        //XtnsnINSE = new accmod_updateProxyid.XtnsnData { PlcAndNm = data.XtnsnPlcAndNmINSE, Txt = data.ProxyId, }, 
                        //XtnsnDEL = new accmod_updateProxyid.XtnsnData { PlcAndNm = data.XtnsnPlcAndNmDEL, Txt = data.XtnsnTxtDEL, },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }
        public string Create_AccountModificationInstruction_AddProxy_id_existing_to_account_id(AccountModifyRequest data)
        {
            var doc = new accmod_AddProxyid.BusinessMessage
            {
                BodyAppHdr = new accmod_AddProxyid.AppHdr { },
                BodyDocument = new accmod_AddProxyid.Document
                {
                    AcctModInstr = new accmod_AddProxyid.AccountModificationV02
                    {
                        MsgId = new accmod_AddProxyid.MsgIdData { Id = data.MsgId, CreDtTm = data.CreDtTm },
                        InvstmtAcctSelctn = new accmod_AddProxyid.InvstmtAcctSelctnData
                        {
                            AcctId = data.AcctId,
                            OthrAcctSelctnData = new accmod_AddProxyid.OthrAcctSelctnData
                            {
                                SctyDtls = new accmod_AddProxyid.SctyDtls
                                {
                                    Id = new accmod_AddProxyid.SctyDtlsId
                                    {
                                        OthrPrtryId = new accmod_AddProxyid.OthrPrtryId { Id = data.AcctId, IdSrc = new accmod_AddProxyid.IdSrc { Prtry = data.BIC } }
                                    }
                                },
                                AcctSvcr = new accmod_AddProxyid.AcctSvcr { PrtryId = new accmod_AddProxyid.PrtryId { Id = data.BkCode } },
                            },
                        },
                        ModfdAcctPties = new accmod_AddProxyid.ModfdAcctPtiesData
                        {
                            ModScpIndctn = data.ModScpIndctnheader,
                        },
                        XtnsnINSE = new accmod_AddProxyid.XtnsnData { PlcAndNm = "INSE|nickname", Txt = data.ProxyId, }
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }

        public string Create_AccountClosingInstruction(AccountModifyRequest data)
        {
            var doc = new accclose.BusinessMessage
            {
                BodyAppHdr = new accclose.AppHdr { },
                BodyDocument = new accclose.Document
                {
                    AcctClsgReq = new accclose.AccountClosingV02
                    {
                        Refs = new accclose.RefsData
                        {
                            MsgId = new accclose.MsgIdData { Id = data.MsgId, CreDtTm = data.CreDtTm },
                            PrcId = new accclose.MsgIdData { Id = data.MsgId, CreDtTm = data.CreDtTm },
                            AttchdDocNm = data.acctcode.ToString()
                        },
                        Fr = new accclose.FrData
                        {
                            Othr = new accclose.OthrData { Id = data.BkCode }
                        },
                        AcctId = new accclose.AcctIdData
                        {
                            Id = new accclose.OthrAcctIdIdData { Othr = new accclose.OthrAcctIdData { Id = data.AcctId } },
                            Nm = data.AcctName,
                            Ccy = data.Ccy
                        },
                        AcctSvcrId = new accclose.AcctSvcrIdData
                        {
                            FinInstnId = new accclose.FinInstnIdData { Othr = new accclose.FinInstnIdOthrData { Id = data.BkCode } }
                        },
                        OrgId = new accclose.OrgIdData
                        {
                            OrgId = new accclose.OrgIdOrgIdData { Othr = new accclose.OrgIdOthrData { Id = data.acctcode.ToString(), Issr = data.acctcode.ToString(), SchmeNm = new accclose.OrgIdOthrSchmeNmData { Cd = data.acctcode.ToString() } } }
                        },
                        CtrctDts = new accclose.CtrctDtsData
                        {
                            TrgtClsgDt = data.CreDtTm,
                            RmvlInd = true,
                            UrgcyFlg = true,
                        },
                        BalTrfAcct = new accclose.BalTrfAcctData
                        {
                            Id = new accclose.BalTrfAcctIdData { Othr = new accclose.BalTrfAcctOthrData { Id = data.BkCode } },
                            Ccy = data.Ccy,
                        },
                        TrfAcctSvcrId = new accclose.TrfAcctSvcrIdData
                        {
                            FinInstnId = new accclose.FinInstnIdData { Othr = new accclose.FinInstnIdOthrData { Id = data.BkCode } },
                            BrnchId = new accclose.BrnchIdData { Id = data.BkCode, Nm = data.BkName }
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }


        public string Create_GetAccountLookUpByAccountNo(AccountRequest data)
        {
            DateTime _CreDtTm = DateTime.UtcNow;
            var doc = new reqAccNo.BusinessMessage
            {
                BodyAppHdr = new reqAccNo.AppHdr { },
                BodyDocument = new reqAccNo.Document
                {
                    GetAcct = new reqAccNo.GetAccountV07
                    {
                        MsgHdr = new reqAccNo.MessageHeader9 { MsgId = data.MsgId, CreDtTm = _CreDtTm, },
                        AcctQryDef = new reqAccNo.AccountQuery3
                        {
                            AcctCrit = new reqAccNo.AccountCriteria3Choice
                            {
                                NewCrit = new reqAccNo.AccountNewCriteria
                                {
                                    SchCrit = new reqAccNo.CashAccountSearchCriteria7
                                    {
                                        AcctId = new reqAccNo.AcctIdData { EQ = new reqAccNo.GenericOther { Othr = new reqAccNo.GenericIdentification1 { Id = data.AcctId } } },
                                        //AcctOwnr = new reqAccNo.AcctOwnrData { CtctDtls = new reqAccNo.Contact4 { MobNb = data.MobNb } },
                                        //AcctSvcr = new reqAccNo.BranchAndFinancialInstitutionIdentification5 { FinInstnId = new reqAccNo.GenericOther { Othr = new reqAccNo.GenericIdentification1 { Id = data.BankId } } }
                                    },
                                },
                            },
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;

        }
        public string Create_GetAccountLookUpByMSISDN(AccountRequest data)
        {
            DateTime _CreDtTm = DateTime.UtcNow;
            var doc = new reqMSISDN.BusinessMessage
            {
                BodyAppHdr = new reqMSISDN.AppHdr { },
                BodyDocument = new reqMSISDN.Document
                {
                    GetAcct = new reqMSISDN.GetAccountV07
                    {
                        MsgHdr = new reqMSISDN.MessageHeader9 { MsgId = data.MsgId, CreDtTm = _CreDtTm, },
                        AcctQryDef = new reqMSISDN.AccountQuery3
                        {
                            AcctCrit = new reqMSISDN.AccountCriteria3Choice
                            {
                                NewCrit = new reqMSISDN.AccountNewCriteria
                                {
                                    SchCrit = new reqMSISDN.CashAccountSearchCriteria7
                                    {
                                        AcctId = new reqMSISDN.AcctIdData { EQ = new reqMSISDN.GenericOther { Othr = new reqMSISDN.GenericIdentification1 { Id = data.MobNb } } },
                                        //AcctOwnr = new reqMSISDN.AcctOwnrData { CtctDtls = new reqMSISDN.Contact4 { MobNb = data.MobNb } },
                                    },
                                },
                            },
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;

        }
        public string Create_CreditTransfer(CreditTransferData data)
        {
            Cr.ActiveCurrencyCode currencyCode;
            currencyCode = (Cr.ActiveCurrencyCode)Enum.Parse(typeof(Cr.ActiveCurrencyCode), data.Ccy);
            var doc = new Cr.BusinessMessage
            {
                BodyAppHdr = new Cr.AppHdr { },
                BodyDocument = new Cr.Document
                {
                    FIToFICstmrCdtTrf = new Cr.FIToFICustomerCreditTransferV09
                    {
                        GrpHdr = new Cr.GroupHeader93
                        {
                            MsgId = data.MsgId,
                            CreDtTm = data.CreDtTm,
                            NbOfTxs = 1,
                            SttlmInf = new Cr.SettlementInstruction7 { SttlmMtd = data.SttlmMtd },
                            InstgAgt = new Cr.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new Cr.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Cr.GenericIdentify { Id = data.DbtrAgt } } },
                            InstdAgt = new Cr.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new Cr.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Cr.GenericIdentify { Id = data.CdtrAgt } } },
                        },
                        CdtTrfTxInf = new Cr.CreditTransferTransaction43
                        {
                            PmtId = new Cr.PaymentIdentification13 { InstrId = data.InstrId, EndToEndId = data.EndToEndId, TxId = data.TxId },
                            PmtTpInf = new Cr.PaymentTypeInformation28 { CtgyPurp = new Cr.CategoryPurpose1Choice { Cd = data.CtgyPurp } },
                            IntrBkSttlmAmt = new Cr.ActiveCurrencyAndAmount { Ccy = currencyCode, Value = data.IntrBkSttlmAmt.ToString() },
                            IntrBkSttlmDt = data.IntrBkSttlmDt,
                            ChrgBr = data.ChrgBr,
                            InitgPty = new Cr.PartyIdentificationInitgPty
                            {
                                Nm = data.InitgPtyNm,
                                Id = new Cr.PartyIdentificationInitgPtyOrgId
                                {
                                    OrgId = new Cr.PartyIdentificationInitgPtyOrgOther
                                    {
                                        Othr = new Cr.PartyIdentificationInitgPtyOrgOtherDetails { Id = data.OrgId, SchmeNm = new Cr.PartyIdentificationInitgPtyOrgOtherDetailsSchema { Cd = data.SchmeNm } },
                                    },
                                },
                            },
                            Dbtr = new Cr.PartyIdentification135Name { Nm = data.DbtrNm },
                            DbtrAcct = new Cr.PartyIdentification135Id { Id = new Cr.PartyIdentification135IdChoice { Othr = new Cr.GenericIdentify { Id = data.DbtrAcct } } },
                            DbtrAgt = new Cr.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new Cr.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Cr.GenericIdentify { Id = data.DbtrAgt } }, },
                            CdtrAgt = new Cr.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new Cr.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Cr.GenericIdentify { Id = data.CdtrAgt } }, },
                            Cdtr = new Cr.PartyIdentification135Name { Nm = data.Cdtr },
                            CdtrAcct = new Cr.PartyIdentification135Id { Id = new Cr.PartyIdentification135IdChoice { Othr = new Cr.GenericIdentify { Id = data.CdtrAcct } } },
                            Purp = new Cr.Purpose2Choice { Cd = data.Purp },
                            RmtInf = new Cr.RemittanceInformation16
                            {
                                Ustrd = data.RmtInfUstrd,
                                Strd = new Cr.StructuredRemittanceInformation16
                                {
                                    RfrdDocInf = new Cr.ReferredDocumentInformation7
                                    {
                                        Tp = new Cr.ReferredDocumentType4 { CdOrPrtry = new Cr.CreditorReferenceType1Choice { Cd = data.RmtInfStrd } },
                                        Nb = data.RfrdDocInfNb,
                                        RltdDt = data.RfrdDocInfRltdDt,
                                    },
                                },
                            },
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                //xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }
        public string Create_CreditPaymentreversal(CreditReversalData data, string destFile)
        {
            Crrvs.ActiveCurrencyCode currencyCode;
            currencyCode = (Crrvs.ActiveCurrencyCode)Enum.Parse(typeof(Crrvs.ActiveCurrencyCode), data.CcyId);
            DateTime _CreDtTm = DateTime.UtcNow;
            var doc = new Crrvs.BusinessMessageBody
            {
                BodyAppHdr = new Crrvs.AppHdr { Signature = new Crrvs.AppHdrSignature { } },
                BodyDocument = new Crrvs.Document
                {
                    FIToFIPmtRvsl = new Crrvs.FIToFIPaymentReversalV10
                    {
                        GrpHdr = new Crrvs.GroupHeader89
                        {
                            MsgId = data.MsgId,
                            CreDtTm = _CreDtTm,
                            NbOfTxs = 1,
                            IntrBkSttlmDt = data.IntrBkSttlmDt,
                            SttlmInf = new Crrvs.SettlementInstruction7 { SttlmMtd = Crrvs.SettlementMethod1Code.CLRG },
                            InstgAgt = new Crrvs.BranchAndFinancialInstitutionIdentification6
                            {
                                FinInstnId = new Crrvs.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Crrvs.GenericIdentify { Id = data.InstgAgt } }
                            },
                            InstdAgt = new Crrvs.BranchAndFinancialInstitutionIdentification6
                            {
                                FinInstnId = new Crrvs.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Crrvs.GenericIdentify { Id = data.InstdAgt } }
                            },
                        },
                        OrgnlGrpInf = new Crrvs.OriginalGroupHeader16
                        {
                            OrgnlMsgId = data.OrgnlMsgId,
                            OrgnlMsgNmId = data.OrgnlMsgNmId,
                            OrgnlCreDtTm = data.OrgnlCreDtTm
                        },
                        TxInf = new Crrvs.PaymentTransaction119
                        {
                            RvslId = data.RvslId,
                            OrgnlEndToEndId = data.OrgnlEndToEndId,
                            OrgnlTxId = data.OrgnlTxId,
                            RvsdIntrBkSttlmAmt = new Crrvs.ActiveCurrencyAndAmount { Ccy = currencyCode, Value = data.RvsdIntrBkSttlmAmt.ToString() },
                            RvsdInstdAmt = new Crrvs.ActiveCurrencyAndAmount { Ccy = currencyCode, Value = data.RvsdInstdAmt.ToString() },
                            RvslRsnInf = new Crrvs.PaymentReversalReason9
                            {
                                Orgtr = new Crrvs.PartyIdentification135 { Id = new Crrvs.Party38Choice { OrgId = new Crrvs.OrganisationIdentification29 { Othr = new Crrvs.GenericIdentify { Id = data.RvslRsnInfOthrId } } } },
                                Rsn = new Crrvs.ReversalReason4Choice { Cd = data.RvslRsnInfRs },

                            },
                            OrgnlTxRef = new Crrvs.OriginalTransactionReference31
                            {
                                MndtRltdInf = new Crrvs.MandateRelatedData1Choice { MndtId = data.OrgnlTxRefMndtId },
                                DbtrAcct = new Crrvs.CashAccount38 { Id = new Crrvs.AccountIdentification4Choice { Othr = new Crrvs.GenericIdentify { Id = data.OrgnlTxRefDbtrAcct } } },
                                DbtrAgt = new Crrvs.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new Crrvs.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new Crrvs.GenericIdentify { Id = data.OrgnlTxRefDbtrAgt } } },
                            },
                        },
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(destFile);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                xDoc.Descendants().Where(p => p.IsEmpty | string.IsNullOrEmpty(p.Value)).Remove();
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();

                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }
        public string Create_InCreditPaymentResponse_PNGACCPT(InCreditPaymentResponse data)
        {
            var doc = new CrPayFeedbackA.BusinessMessage
            {
                BodyAppHdr = new CrPayFeedbackA.AppHdr { },
                BodyDocument = new CrPayFeedbackA.Document
                {
                    FIToFIPmtStsRpt = new CrPayFeedbackA.FIToFIPaymentStatusReportV09
                    {
                        GrpHdr = new CrPayFeedbackA.GroupHeader93 { MsgId = data.MsgId, CreDtTm = data.CreDtTm, },
                        TxInfAndSts = new CrPayFeedbackA.PaymentStatusReportData { OrgnlInstrId = data.OrgnlInstrId, OrgnlEndToEndId = data.OrgnlEndToEndId, OrgnlTxId = data.OrgnlTxId, TxSts = data.TxSts }
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();
                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }
        public string Create_InCreditPaymentResponse_REJECTED(InCreditPaymentResponse data)
        {
            var doc = new CrPayFeedbackR.BusinessMessage
            {
                BodyAppHdr = new CrPayFeedbackR.AppHdr { },
                BodyDocument = new CrPayFeedbackR.Document
                {
                    FIToFIPmtStsRpt = new CrPayFeedbackR.FIToFIPaymentStatusReportV09
                    {
                        GrpHdr = new CrPayFeedbackR.GroupHeader93 { MsgId = data.MsgId, CreDtTm = data.CreDtTm, },
                        TxInfAndSts = new CrPayFeedbackR.PaymentStatusReportData { StsId = data.StsId, OrgnlEndToEndId = data.OrgnlEndToEndId, OrgnlTxId = data.OrgnlTxId, }
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();
                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }
        public string Create_CheckCreditPaymentStatusRequest(CreditCheckPaymentStatRequest data)
        {
            var doc = new CrStat.BusinessMessage
            {

                BodyAppHdr = new CrStat.AppHdr { },
                BodyDocument = new CrStat.Document
                {
                    FIToFIPmtStsReq = new CrStat.FIToFIPaymentStatusRequestV04
                    {
                        GrpHdr = new CrStat.GroupHeader91 { MsgId = data.MsgId, CreDtTm = data.CreDtTm, },
                        TxInf = new CrStat.PaymentTransaction121
                        {
                            OrgnlEndToEndId = data.OrgnlEndToEndId,
                            InstgAgt = new CrStat.BranchAndFinancialInstitutionIdentification6 { FinInstnId = new CrStat.BranchAndFinancialInstitutionIdentificationGeneric { Othr = new CrStat.GenericIdentification1 { Id = data.BankId } } }
                        }
                    },
                },
            };
            Exception exxml;
            if (doc.SaveToFile(data.destFile, out exxml))
            {
                XDocument xDoc = XDocument.Load(data.destFile, LoadOptions.PreserveWhitespace);
                if (xDoc.Root != null)
                {
                    List<XAttribute> k = xDoc.Root.Attributes().ToList();
                    XAttribute xsd = k[0];
                    XAttribute xsi = k[1];
                    if (xDoc.Root.HasAttributes)
                    {
                        var xsiAttribute = xDoc.Root.Attribute(xsi.Name);
                        if (xsiAttribute != null) xsiAttribute.Remove();

                        var xAttribute = xDoc.Root.Attribute(xsd.Name);
                        if (xAttribute != null) xAttribute.Remove();
                    }
                }
                if (xDoc.Root != null) xDoc.Root.Attributes().Reverse();
                XmlWriterSettings xws = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                using (XmlWriter xw = XmlWriter.Create(data.destFile, xws))
                    xDoc.Save(xw);
            }
            return data.MsgId;
        }



    }


    public class AccountModifyRequest : MSgRespEntity
    {
        public string TxnNo { get; set; }
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string AcctId { get; set; }
        public string AcctName { get; set; }
        public string BkCode { get; set; }
        public string BkName { get; set; }
        public string BIC { get; set; }
        public string AcctPhoneNo { get; set; }
        public string AcctEmail { get; set; }

        public string XtnsnPlcAndNm { get; set; }
        public string XtnsnTxt { get; set; }

        public string XtnsnPlcAndNmINSE { get; set; }
        public string XtnsnTxtINSE { get; set; }

        public string XtnsnPlcAndNmDEL { get; set; }
        public string XtnsnTxtDEL { get; set; }
        public int OperationType { get; set; }
        public string loginusr { get; set; }
        public string loginpwd { get; set; }
        public int acctcode { get; set; }
        public string AttchdDocNm { get; set; }
        public string ProxyId { get; set; }
        public string ModScpIndctnheader { get; set; }
        public string ModScpIndctnbody { get; set; }
        public string othrinfo { get; set; }
        public string Ccy { get; set; }



    }
    public class AccountOpenRequest : MSgRespEntity
    {
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string TxnId { get; set; }
        public string TxnNo { get; set; }
        public int acctcode { get; set; }
        public string AcctId { get; set; }
        public string acctnm { get; set; }
        public string ccy { get; set; }
        public string bkId { get; set; }
        public string bkNm { get; set; }
        public string BankBIC { get; set; }
        public DateTime OrgRegnDt { get; set; }
        public string acctStat { get; set; }
        public string AdrTp { get; set; }
        public string Issr { get; set; }
        public DateTime dob { get; set; }
        public string cityofbirth { get; set; }
        public string ctryofbirth { get; set; }
        public string ctryofopr { get; set; }
        public string idno { get; set; }
        public string phoneno { get; set; }
        public string emailadr { get; set; }
        public string othrinfo { get; set; }
        public string ProxyId { get; set; }
        public string PlcAndNm { get; set; }

    }
    public class AccountRequest : MSgRespEntity
    {
        public string MsgId { get; set; }
        public string TxnNo { get; set; }
        public DateTime CreDtTm { get; set; }
        public string ReqTpId { get; set; }
        public string MobNb { get; set; }
        public string AcctId { get; set; }
        public string BankId { get; set; }
    }
    public enum CurrencyType
    {

        RWF = 1,
        USD = 2,
        GBP = 3,
        EUR = 4,
        KES = 5,
        UGX = 6,
        TZS = 7,
        BIF = 8
    }
    public enum PaymentChannel
    {
        USSD = 30,
        MOBILE_BANK = 31,
        BRANCH = 32,
        INTERNET_BANK = 33,
        BACK_OFFICE = 34,
        ATM = 35,
        KIOSK = 36,
        POS_MERCHANT = 37,
        POS_AGENT = 38,
        MPOS_MERCHANT = 39,
        MPOS_AGENT = 40,
        ECOM = 41
    }
    public class CreditTransferData : MSgRespEntity
    {
        public string Code { get; set; }
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public int NbOfTxs { get; set; }
        public string SttlmMtd { get; set; }
        public string InstgAgt { get; set; }
        public string InstdAgt { get; set; }
        public string InstrId { get; set; }
        public string EndToEndId { get; set; }
        public string TxId { get; set; }
        public string CtgyPurp { get; set; }
        public string Ccy { get; set; }
        public decimal IntrBkSttlmAmt { get; set; }
        public DateTime IntrBkSttlmDt { get; set; }
        public string InitgPtyNm { get; set; }
        public string ChrgBr { get; set; }
        public string OrgId { get; set; }
        public string SchmeNm { get; set; }
        public string DbtrNm { get; set; }
        public string DbtrAcct { get; set; }
        public string DbtrAgt { get; set; }
        public string CdtrAgt { get; set; }
        public string Cdtr { get; set; }
        public string CdtrAcct { get; set; }
        public string Purp { get; set; }
        public string RmtInfUstrd { get; set; }
        public string RmtInfStrd { get; set; }
        public string RfrdDocInfTp { get; set; }
        public string RfrdDocInfNb { get; set; }
        public DateTime RfrdDocInfRltdDt { get; set; }
    }
    public class CreditReversalData : MSgRespEntity
    {
        public string MsgId { get; set; }
        public DateTime IntrBkSttlmDt { get; set; }
        public string InstgAgt { get; set; }
        public string InstdAgt { get; set; }
        public string CcyId { get; set; }
        public string OrgnlMsgId { get; set; }
        public string OrgnlMsgNmId { get; set; }
        public DateTime OrgnlCreDtTm { get; set; }
        public string RvslId { get; set; }
        public string OrgnlEndToEndId { get; set; }
        public string OrgnlTxId { get; set; }
        public decimal RvsdIntrBkSttlmAmt { get; set; }
        public decimal RvsdInstdAmt { get; set; }
        public string RvslRsnInfOthrId { get; set; }
        public string RvslRsnInfRs { get; set; }
        public string OrgnlTxRefMndtId { get; set; }
        public string OrgnlTxRefDbtrAcct { get; set; }
        public string OrgnlTxRefDbtrAgt { get; set; }
    }
    public class CreditCheckPayStatusData : MSgRespEntity
    {
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string OrgnlEndToEndId { get; set; }
        public string BankId { get; set; }
    }
    public class InCreditPaymentResponse : MSgRespEntity
    {
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string OrgnlInstrId { get; set; }
        public string OrgnlEndToEndId { get; set; }
        public string OrgnlTxId { get; set; }
        public string TxSts { get; set; }
        public string StsId { get; set; }
    }

    public class CreditCheckPaymentStatRequest : MSgRespEntity
    {
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string OrgnlEndToEndId { get; set; }
        public string BankId { get; set; }
    }

    public class MSgRespEntity
    {

        [NotMapped]
        public int RespStatus { get; set; }

        [NotMapped]
        public string RespMessage { get; set; }
        [NotMapped]
        public string destPath { get; set; }
        [NotMapped]
        public string destFile { get; set; }

        [NotMapped]
        public string RequestURL { get; set; }

        [NotMapped]
        public string CertPath { get; set; }
        [NotMapped]
        public string CertPwd { get; set; }
    }
    public class AcctMgmtStsRpt
    {

    }
}
