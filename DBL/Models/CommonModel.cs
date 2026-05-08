using Newtonsoft.Json;
using OrionGate.DBL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace OrionGate.DBL.Models
{
    public class APISettingData : BaseEntity
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "EndPointName")]
        public string EndPointName { get; set; }
        [Display(Name = "EndPointValue")]
        public string EndPointValue { get; set; }

        [Display(Name = "EndPointAuthValue")]
        public string EndPointAuthValue { get; set; }
        [Display(Name = "EndPointUsr")]
        public string EndPointUsr { get; set; }
        [Display(Name = "EndPointPwd")]
        public string EndPointPwd { get; set; }
        [Display(Name = "Descr")]
        public string Descr { get; set; }
        [Display(Name = "MakerId")]
        public int MakerId { get; set; }

        [Display(Name = "CreatedDate")]
        public DateTime CreatedDate { get; set; }
        [Display(Name = "ModifierId")]
        public int ModifierId { get; set; }
        [Display(Name = "Modifier")]
        public string Modifier { get; set; }
        [Display(Name = "ModifyDate")]
        public DateTime ModifyDate { get; set; }
        [Display(Name = "StatusId")]
        public int StatusId { get; set; }
        [Display(Name = "StatusName")]
        public string StatusName { get; set; }
    }

    #region BackOffice Account LookUp
    public class BOAAccountLookUpRequest : BaseEntity
    {

        public BOAccountLookUpData data { get; set; }
        public BOAccountLookupGetAcct.GetAcct reqcontent { get; set; }
        public BOAccountLookupRtrAcct.RtrAcct respcontent { get; set; }

        public BOAAccountLookUpRequest()
        {
            data = new BOAccountLookUpData();
            reqcontent = new BOAccountLookupGetAcct.GetAcct();
            respcontent = new BOAccountLookupRtrAcct.RtrAcct();
        }
    }
    public class BOAccountLookUpData : BaseEntity
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("MsgId")]
        public string MsgId { get; set; }

        public string TxnNo { get; set; }

        [Column("CreDtTm")]
        public DateTime CreDtTm { get; set; }
        [Column("ReqTpId")]
        public string ReqTpId { get; set; }
        [Column("MobNb")]
        public string MobNb { get; set; }
        [Column("AcctId")]
        public string AcctId { get; set; }
        [Column("BankId")]
        public string BankId { get; set; }
        public string RMsgId { get; set; }
        public string RStatId { get; set; }
        public string RStatDesc { get; set; }
        public string ReqMsg { get; set; }
        public string RespMsg { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }
        public string SearchText { get; set; }

        public string Data1 { get; set; }
        public string Data2 { get; set; }
        public string Data3 { get; set; }
        public string Data4 { get; set; }
        public string Data5 { get; set; }
        public string Data6 { get; set; }
        public string Data7 { get; set; }
        public string Data8 { get; set; }
        public string Data9 { get; set; }
        public string Data10 { get; set; }


    }

    public class BOAccountLookupGetAcct //camt.003.001.07
    {
        [XmlRoot(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class CanonicalizationMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignatureMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transform
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transforms
        {

            [XmlElement(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Transform> Transform;
        }

        [XmlRoot(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class DigestMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Reference
        {

            [XmlElement(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Transforms Transforms;

            [XmlElement(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public DigestMethod DigestMethod;

            [XmlElement(ElementName = "DigestValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string DigestValue;

            [XmlAttribute(AttributeName = "URI", Namespace = "")]
            public string URI;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignedInfo
        {

            [XmlElement(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public CanonicalizationMethod CanonicalizationMethod;

            [XmlElement(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignatureMethod SignatureMethod;

            [XmlElement(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Reference> Reference;
        }

        [XmlRoot(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class RSAKeyValue
        {

            [XmlElement(ElementName = "Modulus", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Modulus;

            [XmlElement(ElementName = "Exponent", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Exponent;
        }

        [XmlRoot(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyValue
        {

            [XmlElement(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public RSAKeyValue RSAKeyValue;
        }

        [XmlRoot(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class X509Data
        {

            [XmlElement(ElementName = "X509Certificate", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string X509Certificate;
        }

        [XmlRoot(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyInfo
        {

            [XmlElement(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyValue KeyValue;

            [XmlElement(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public X509Data X509Data;

            [XmlAttribute(AttributeName = "Id", Namespace = "")]
            public string Id;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Signature
        {

            [XmlElement(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignedInfo SignedInfo;

            [XmlElement(ElementName = "SignatureValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string SignatureValue;

            [XmlElement(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyInfo KeyInfo;

            [XmlAttribute(AttributeName = "ds", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string ds;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
        public class AppHdr
        {

            [XmlElement(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Signature Signature;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "MsgHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class MsgHdr
        {

            [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public string MsgId;

            [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public DateTime CreDtTm;
        }

        [XmlRoot(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class Othr
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public string Id;
        }

        [XmlRoot(ElementName = "EQ", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class EQ
        {

            [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public Othr Othr;
        }

        [XmlRoot(ElementName = "AcctId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class AcctId
        {

            [XmlElement(ElementName = "EQ", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public EQ EQ;
        }

        [XmlRoot(ElementName = "SchCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class SchCrit
        {

            [XmlElement(ElementName = "AcctId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public AcctId AcctId;
        }

        [XmlRoot(ElementName = "NewCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class NewCrit
        {

            [XmlElement(ElementName = "SchCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public SchCrit SchCrit;
        }

        [XmlRoot(ElementName = "AcctCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class AcctCrit
        {

            [XmlElement(ElementName = "NewCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public NewCrit NewCrit;
        }

        [XmlRoot(ElementName = "AcctQryDef", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class AcctQryDef
        {

            [XmlElement(ElementName = "AcctCrit", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public AcctCrit AcctCrit;
        }

        [XmlRoot(ElementName = "GetAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class GetAcct
        {

            [XmlElement(ElementName = "MsgHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public MsgHdr MsgHdr;

            [XmlElement(ElementName = "AcctQryDef", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public AcctQryDef AcctQryDef;
        }

        [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
        public class Document
        {

            [XmlElement(ElementName = "GetAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public GetAcct GetAcct;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "BusinessMessage", Namespace = "")]
        public class BusinessMessage
        {

            [XmlElement(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
            public AppHdr AppHdr;

            [XmlElement(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07")]
            public Document Document;
        }


    }

    public class BOAccountLookupRtrAcct//camt.004.001.08
    {

        [XmlRoot(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class CanonicalizationMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignatureMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transform
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transforms
        {

            [XmlElement(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Transform> Transform;
        }

        [XmlRoot(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class DigestMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Reference
        {

            [XmlElement(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Transforms Transforms;

            [XmlElement(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public DigestMethod DigestMethod;

            [XmlElement(ElementName = "DigestValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string DigestValue;

            [XmlAttribute(AttributeName = "URI", Namespace = "")]
            public string URI;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignedInfo
        {

            [XmlElement(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public CanonicalizationMethod CanonicalizationMethod;

            [XmlElement(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignatureMethod SignatureMethod;

            [XmlElement(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Reference> Reference;
        }

        [XmlRoot(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class RSAKeyValue
        {

            [XmlElement(ElementName = "Modulus", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Modulus;

            [XmlElement(ElementName = "Exponent", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Exponent;
        }

        [XmlRoot(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyValue
        {

            [XmlElement(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public RSAKeyValue RSAKeyValue;
        }

        [XmlRoot(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class X509Data
        {

            [XmlElement(ElementName = "X509Certificate", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string X509Certificate;
        }

        [XmlRoot(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyInfo
        {

            [XmlElement(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyValue KeyValue;

            [XmlElement(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public X509Data X509Data;

            [XmlAttribute(AttributeName = "Id", Namespace = "")]
            public string Id;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Signature
        {

            [XmlElement(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignedInfo SignedInfo;

            [XmlElement(ElementName = "SignatureValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string SignatureValue;

            [XmlElement(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyInfo KeyInfo;

            [XmlAttribute(AttributeName = "ds", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string ds;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "AppHdr", Namespace = "")]
        public class AppHdr
        {

            [XmlElement(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Signature Signature;

            [XmlAttribute(AttributeName = "Ah", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Ah;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "MsgHdr", Namespace = "")]
        public class MsgHdr
        {

            [XmlElement(ElementName = "MsgId", Namespace = "", IsNullable = true)]
            public string MsgId;
        }

        [XmlRoot(ElementName = "Othr", Namespace = "", IsNullable = true)]
        public class Othr
        {

            [XmlElement(ElementName = "Id", Namespace = "", IsNullable = true)]
            public string Id;
        }

        [XmlRoot(ElementName = "AcctId", Namespace = "", IsNullable = true)]
        public class AcctId
        {

            [XmlElement(ElementName = "Othr", Namespace = "", IsNullable = true)]
            public Othr Othr;
        }

        [XmlRoot(ElementName = "Id", Namespace = "", IsNullable = true)]
        public class Id
        {

            [XmlElement(ElementName = "PrvtId", Namespace = "", IsNullable = true)]
            public object PrvtId;
        }

        [XmlRoot(ElementName = "CtctDtls", Namespace = "", IsNullable = true)]
        public class CtctDtls
        {

            [XmlElement(ElementName = "Nm", Namespace = "", IsNullable = true)]
            public string Nm;

            [XmlElement(ElementName = "MobNb", Namespace = "", IsNullable = true)]
            public string MobNb;

            [XmlElement(ElementName = "EmailAdr", Namespace = "", IsNullable = true)]
            public string EmailAdr;
        }

        [XmlRoot(ElementName = "Ownr", Namespace = "", IsNullable = true)]
        public class Ownr
        {

            [XmlElement(ElementName = "PstlAdr", Namespace = "", IsNullable = true)]
            public object PstlAdr;

            [XmlElement(ElementName = "Id", Namespace = "", IsNullable = true)]
            public Id Id;

            [XmlElement(ElementName = "CtctDtls", Namespace = "", IsNullable = true)]
            public CtctDtls CtctDtls;
        }

        [XmlRoot(ElementName = "FinInstnId", Namespace = "", IsNullable = true)]
        public class FinInstnId
        {

            [XmlElement(ElementName = "Othr", Namespace = "", IsNullable = true)]
            public Othr Othr;
        }

        [XmlRoot(ElementName = "Svcr", Namespace = "", IsNullable = true)]
        public class Svcr
        {

            [XmlElement(ElementName = "FinInstnId", Namespace = "", IsNullable = true)]
            public FinInstnId FinInstnId;
        }

        [XmlRoot(ElementName = "Acct", Namespace = "", IsNullable = true)]
        public class Acct
        {

            [XmlElement(ElementName = "Ownr", Namespace = "", IsNullable = true)]
            public Ownr Ownr;

            [XmlElement(ElementName = "Svcr", Namespace = "", IsNullable = true)]
            public Svcr Svcr;
        }

        [XmlRoot(ElementName = "AcctOrErr", Namespace = "", IsNullable = true)]
        public class AcctOrErr
        {

            [XmlElement(ElementName = "Acct", Namespace = "", IsNullable = true)]
            public Acct Acct;
        }

        [XmlRoot(ElementName = "AcctRpt", Namespace = "", IsNullable = true)]
        public class AcctRpt
        {

            [XmlElement(ElementName = "AcctId", Namespace = "", IsNullable = true)]
            public AcctId AcctId;

            [XmlElement(ElementName = "AcctOrErr", Namespace = "", IsNullable = true)]
            public AcctOrErr AcctOrErr;
        }

        [XmlRoot(ElementName = "Err", Namespace = "", IsNullable = true)]
        public class Err
        {

            [XmlElement(ElementName = "Prtry", Namespace = "", IsNullable = true)]
            public string Prtry;
        }

        [XmlRoot(ElementName = "OprlErr", Namespace = "", IsNullable = true)]
        public class OprlErr
        {

            [XmlElement(ElementName = "Err", Namespace = "", IsNullable = true)]
            public Err Err;
        }

        [XmlRoot(ElementName = "RptOrErr", Namespace = "", IsNullable = true)]
        public class RptOrErr
        {

            [XmlElement(ElementName = "AcctRpt", Namespace = "", IsNullable = true)]
            public AcctRpt AcctRpt;

            [XmlElement(ElementName = "OprlErr", Namespace = "", IsNullable = true)]
            public OprlErr OprlErr;
        }

        [XmlRoot(ElementName = "RtrAcct", Namespace = "", IsNullable = true)]
        public class RtrAcct
        {

            [XmlElement(ElementName = "MsgHdr", Namespace = "", IsNullable = true)]
            public MsgHdr MsgHdr;

            [XmlElement(ElementName = "RptOrErr", Namespace = "", IsNullable = true)]
            public RptOrErr RptOrErr;
        }

        [XmlRoot(ElementName = "Document", Namespace = "")]
        public class Document
        {

            [XmlElement(ElementName = "RtrAcct", Namespace = "", IsNullable = true)]

            public RtrAcct RtrAcct;

            [XmlAttribute(AttributeName = "Doc", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Doc;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "BusinessMessage", Namespace = "")]
        public class BusinessMessage
        {

            [XmlElement(ElementName = "AppHdr", Namespace = "")]
            public AppHdr AppHdr;

            [XmlElement(ElementName = "Document", Namespace = "")]
            public Document Document;
        }



    }
    #endregion



    #region BackOffice Account Modification
    public class BOAccountModifyRequest : BaseEntity
    {

        public BOAccountModifyRequestData data { get; set; }
        public BOAcctModInstrContent.AcctModInstr reqcontent { get; set; }
        public BOAcctMgmtStsRptContent.AcctMgmtStsRpt respcontent { get; set; }

        public BOAccountModifyRequest()
        {
            data = new BOAccountModifyRequestData();
            reqcontent = new BOAcctModInstrContent.AcctModInstr();
            respcontent = new BOAcctMgmtStsRptContent.AcctMgmtStsRpt();
        }
    }

    public class BOAcctModInstrContent //acmt.003.001.07
    {

        [XmlRoot(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class CanonicalizationMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignatureMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transform
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transforms
        {

            [XmlElement(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Transform> Transform;
        }

        [XmlRoot(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class DigestMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Reference
        {

            [XmlElement(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Transforms Transforms;

            [XmlElement(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public DigestMethod DigestMethod;

            [XmlElement(ElementName = "DigestValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string DigestValue;

            [XmlAttribute(AttributeName = "URI", Namespace = "")]
            public string URI;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignedInfo
        {

            [XmlElement(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public CanonicalizationMethod CanonicalizationMethod;

            [XmlElement(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignatureMethod SignatureMethod;

            [XmlElement(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Reference> Reference;
        }

        [XmlRoot(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class RSAKeyValue
        {

            [XmlElement(ElementName = "Modulus", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Modulus;

            [XmlElement(ElementName = "Exponent", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Exponent;
        }

        [XmlRoot(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyValue
        {

            [XmlElement(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public RSAKeyValue RSAKeyValue;
        }

        [XmlRoot(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class X509Data
        {

            [XmlElement(ElementName = "X509Certificate", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string X509Certificate;
        }

        [XmlRoot(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyInfo
        {

            [XmlElement(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyValue KeyValue;

            [XmlElement(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public X509Data X509Data;

            [XmlAttribute(AttributeName = "Id", Namespace = "")]
            public string Id;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Signature
        {

            [XmlElement(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignedInfo SignedInfo;

            [XmlElement(ElementName = "SignatureValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string SignatureValue;

            [XmlElement(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyInfo KeyInfo;

            [XmlAttribute(AttributeName = "ds", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string ds;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
        public class AppHdr
        {

            [XmlElement(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Signature Signature;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class MsgId
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Id;

            [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public DateTime CreDtTm;
        }

        [XmlRoot(ElementName = "IdSrc", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class IdSrc
        {

            [XmlElement(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Prtry;
        }

        [XmlRoot(ElementName = "OthrPrtryId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class OthrPrtryId
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Id;

            [XmlElement(ElementName = "IdSrc", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public IdSrc IdSrc;
        }

        [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class Id
        {

            [XmlElement(ElementName = "OthrPrtryId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public OthrPrtryId OthrPrtryId;
        }

        [XmlRoot(ElementName = "SctyDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class SctyDtls
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public Id Id;
        }

        [XmlRoot(ElementName = "AcctSvcr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class AcctSvcr
        {

            [XmlElement(ElementName = "AnyBIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string AnyBIC;
        }

        [XmlRoot(ElementName = "OthrAcctSelctnData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class OthrAcctSelctnData
        {

            [XmlElement(ElementName = "SctyDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public SctyDtls SctyDtls;

            [XmlElement(ElementName = "AcctSvcr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public AcctSvcr AcctSvcr;
        }

        [XmlRoot(ElementName = "InvstmtAcctSelctn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class InvstmtAcctSelctn
        {

            [XmlElement(ElementName = "OthrAcctSelctnData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public OthrAcctSelctnData OthrAcctSelctnData;
        }

        [XmlRoot(ElementName = "IndvPrsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class IndvPrsn
        {

            [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Nm;
        }

        [XmlRoot(ElementName = "Pty", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class Pty
        {

            [XmlElement(ElementName = "IndvPrsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public IndvPrsn IndvPrsn;
        }

        [XmlRoot(ElementName = "KnowYourCstmrDBChck", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class KnowYourCstmrDBChck
        {

            [XmlElement(ElementName = "DBChck", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public bool DBChck;

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Id;
        }

        [XmlRoot(ElementName = "InvstrPrflVldtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class InvstrPrflVldtn
        {

            [XmlElement(ElementName = "KnowYourCstmrDBChck", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public KnowYourCstmrDBChck KnowYourCstmrDBChck;
        }

        [XmlRoot(ElementName = "ModfdInvstrPrflVldtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class ModfdInvstrPrflVldtn
        {

            [XmlElement(ElementName = "ModScpIndctn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string ModScpIndctn;

            [XmlElement(ElementName = "InvstrPrflVldtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public InvstrPrflVldtn InvstrPrflVldtn;
        }

        [XmlRoot(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class Tp
        {

            [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Cd;
        }

        [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class OthrId
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Id;

            [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public Tp Tp;
        }

        [XmlRoot(ElementName = "PmryComAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class PmryComAdr
        {

            [XmlElement(ElementName = "Email", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Email;

            [XmlElement(ElementName = "Mob", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Mob;
        }

        [XmlRoot(ElementName = "PmryOwnr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class PmryOwnr
        {

            [XmlElement(ElementName = "Pty", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public Pty Pty;

            [XmlElement(ElementName = "ModfdInvstrPrflVldtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public ModfdInvstrPrflVldtn ModfdInvstrPrflVldtn;

            [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public OthrId OthrId;

            [XmlElement(ElementName = "PmryComAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public PmryComAdr PmryComAdr;
        }

        [XmlRoot(ElementName = "PrncplAcctPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class PrncplAcctPty
        {

            [XmlElement(ElementName = "PmryOwnr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public PmryOwnr PmryOwnr;
        }

        [XmlRoot(ElementName = "ModfdAcctPties", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class ModfdAcctPties
        {

            [XmlElement(ElementName = "ModScpIndctn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string ModScpIndctn;

            [XmlElement(ElementName = "PrncplAcctPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public PrncplAcctPty PrncplAcctPty;
        }

        [XmlRoot(ElementName = "Xtnsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class Xtnsn
        {

            [XmlElement(ElementName = "PlcAndNm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string PlcAndNm;

            [XmlElement(ElementName = "Txt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public string Txt;
        }

        [XmlRoot(ElementName = "AcctModInstr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class AcctModInstr
        {

            [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public MsgId MsgId;

            [XmlElement(ElementName = "InvstmtAcctSelctn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public InvstmtAcctSelctn InvstmtAcctSelctn;

            [XmlElement(ElementName = "ModfdAcctPties", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public ModfdAcctPties ModfdAcctPties;

            [XmlElement(ElementName = "Xtnsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public Xtnsn Xtnsn;
        }

        [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
        public class Document
        {

            [XmlElement(ElementName = "AcctModInstr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public AcctModInstr AcctModInstr;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "BusinessMessage", Namespace = "")]
        public class BusinessMessage
        {

            [XmlElement(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
            public AppHdr AppHdr;

            [XmlElement(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07")]
            public Document Document;
        }


    }

    public class BOAcctMgmtStsRptContent//acmt.006.001.06
    {

        [XmlRoot(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class CanonicalizationMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignatureMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transform
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Transforms
        {

            [XmlElement(ElementName = "Transform", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Transform> Transform;
        }

        [XmlRoot(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class DigestMethod
        {

            [XmlAttribute(AttributeName = "Algorithm", Namespace = "")]
            public string Algorithm;
        }

        [XmlRoot(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Reference
        {

            [XmlElement(ElementName = "Transforms", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Transforms Transforms;

            [XmlElement(ElementName = "DigestMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public DigestMethod DigestMethod;

            [XmlElement(ElementName = "DigestValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string DigestValue;

            [XmlAttribute(AttributeName = "URI", Namespace = "")]
            public string URI;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class SignedInfo
        {

            [XmlElement(ElementName = "CanonicalizationMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public CanonicalizationMethod CanonicalizationMethod;

            [XmlElement(ElementName = "SignatureMethod", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignatureMethod SignatureMethod;

            [XmlElement(ElementName = "Reference", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public List<Reference> Reference;
        }

        [XmlRoot(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class RSAKeyValue
        {

            [XmlElement(ElementName = "Modulus", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Modulus;

            [XmlElement(ElementName = "Exponent", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string Exponent;
        }

        [XmlRoot(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyValue
        {

            [XmlElement(ElementName = "RSAKeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public RSAKeyValue RSAKeyValue;
        }

        [XmlRoot(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class X509Data
        {

            [XmlElement(ElementName = "X509Certificate", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string X509Certificate;
        }

        [XmlRoot(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class KeyInfo
        {

            [XmlElement(ElementName = "KeyValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyValue KeyValue;

            [XmlElement(ElementName = "X509Data", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public X509Data X509Data;

            [XmlAttribute(AttributeName = "Id", Namespace = "")]
            public string Id;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public class Signature
        {

            [XmlElement(ElementName = "SignedInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public SignedInfo SignedInfo;

            [XmlElement(ElementName = "SignatureValue", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public string SignatureValue;

            [XmlElement(ElementName = "KeyInfo", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public KeyInfo KeyInfo;

            [XmlAttribute(AttributeName = "ds", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string ds;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
        public class AppHdr
        {

            [XmlElement(ElementName = "Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
            public Signature Signature;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class MsgId
        {

            [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public string Id;

            [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public DateTime CreDtTm;
        }

        [XmlRoot(ElementName = "RltdRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class RltdRef
        {

            [XmlElement(ElementName = "Ref", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public string Ref;
        }

        [XmlRoot(ElementName = "Sts", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class StsData
        {

            [XmlElement(ElementName = "Sts", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public string Sts;
        }

        [XmlRoot(ElementName = "StsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class StsRpt
        {

            [XmlElement(ElementName = "Sts", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public StsData Sts;
        }

        [XmlRoot(ElementName = "AcctMgmtStsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class AcctMgmtStsRpt
        {

            [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public MsgId MsgId;

            [XmlElement(ElementName = "RltdRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public RltdRef RltdRef;

            [XmlElement(ElementName = "StsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public StsRpt StsRpt;
        }

        [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
        public class Document
        {

            [XmlElement(ElementName = "AcctMgmtStsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public AcctMgmtStsRpt AcctMgmtStsRpt;

            [XmlAttribute(AttributeName = "xmlns", Namespace = "")]
            public string xmlns;

            [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string xsi;

            [XmlAttribute(AttributeName = "schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
            public string schemaLocation;

            [XmlText]
            public string text;
        }

        [XmlRoot(ElementName = "BusinessMessage", Namespace = "")]
        public class BusinessMessage
        {

            [XmlElement(ElementName = "AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01")]
            public AppHdr AppHdr;

            [XmlElement(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06")]
            public Document Document;
        }


    }

    #endregion

    public class TransferView : BaseEntity
    {
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        [Column("TransferCode"), Display(Name = "Code")]
        public int TransferCode { get; set; }
        [Column("MessageId"), Display(Name = "MsgId")]
        public string MessageId { get; set; }
        [Column("CreateDate"), Display(Name = "CreDtTm")]
        public string CreateDate { get; set; }
        [Column("NbOfTxns"), Display(Name = "NbOfTxs")]
        public string NbOfTxns { get; set; }
        [Column("Settlement"), Display(Name = "SttlmMtd")]
        public string Settlement { get; set; }
        [Column("InstructingAgent"), Display(Name = "InstgAgt")]
        public string InstructingAgent { get; set; }
        [Column("InstructedAgent"), Display(Name = "InstdAgt")]
        public string InstructedAgent { get; set; }
        [Column("InstructionId"), Display(Name = "InstrId")]
        public string InstructionId { get; set; }
        [Column("EndToEndId"), Display(Name = "EndToEndId")]
        public string EndToEndId { get; set; }
        [Column("TransactionId"), Display(Name = "TxId")]
        public string TransactionId { get; set; }
        [Column("CategoryPurpose"), Display(Name = "CtgyPurp")]
        public string CategoryPurpose { get; set; }
        [Column("SettlementCurrency"), Display(Name = "Ccy")]
        public string SettlementCurrency { get; set; }
        [Column("SettlementAmount"), Display(Name = "IntrBkSttlmAmt")]
        public string SettlementAmount { get; set; }
        [Column("SettlementDate"), Display(Name = "IntrBkSttlmDt")]
        public string SettlementDate { get; set; }
        [Column("Charge"), Display(Name = "ChrgBr")]
        public string Charge { get; set; }
        [Column("InitiatingParty"), Display(Name = "InitiatingParty")]
        public string InitiatingParty { get; set; }
        [Column("InitiatingPartyId"), Display(Name = "InitiatingPartyId")]
        public string InitiatingPartyId { get; set; }
        [Column("InitiatingPartyScheme"), Display(Name = "InitiatingPartyScheme")]
        public string InitiatingPartyScheme { get; set; }
        [Column("DebtorName"), Display(Name = "DbtrNm")]
        public string DebtorName { get; set; }
        [Column("DebtorAccount"), Display(Name = "DbtrAcct")]
        public string DebtorAccount { get; set; }
        [Column("DebtorAgent"), Display(Name = "DbtrAgt")]
        public string DebtorAgent { get; set; }
        [Column("CreditorName"), Display(Name = "CdtrNm")]
        public string CreditorName { get; set; }
        [Column("CreditorAgent"), Display(Name = "CdtrAgt")]
        public string CreditorAgent { get; set; }
        [Column("CreditorAccount"), Display(Name = "CdtrAcct")]
        public string CreditorAccount { get; set; }
        [Column("PurposeCode"), Display(Name = "Purp")]
        public string PurposeCode { get; set; }
        [Column("UnstructuredRemittance"), Display(Name = "RmtInf")]
        public string UnstructuredRemittance { get; set; }
        [Column("RemittanceCode"), Display(Name = "RemittanceCode")]
        public string RemittanceCode { get; set; }
        [Column("RemittanceNumber"), Display(Name = "RemittanceNumber")]
        public string RemittanceNumber { get; set; }
        [Column("RemittanceDate"), Display(Name = "RemittanceDate")]
        public string RemittanceDate { get; set; }
        [Column("CBSMessage"), Display(Name = "CBSMessage")]
        public string CBSMessage { get; set; }
        [Column("Status"), Display(Name = "Status")]
        public int Status { get; set; }
        [Column("CBSRef"), Display(Name = "CBSRef")]
        public string CBSRef { get; set; }
        [Column("JsonData"), Display(Name = "JsonData")]
        public string JsonData { get; set; }
        [Column("ProcDate"), Display(Name = "ProcDate")]
        public DateTime ProcDate { get; set; }
        [Column("CBSRespData"), Display(Name = "CBSRespData")]
        public string CBSRespData { get; set; }
        [Column("RetryCount"), Display(Name = "RetryCount")]
        public int RetryCount { get; set; }

        public string SearchText { get; set; }

        public string Data1 { get; set; }
        public string Data2 { get; set; }
        public string Data3 { get; set; }
        public string Data4 { get; set; }
        public string Data5 { get; set; }
        public string Data6 { get; set; }
        public string Data7 { get; set; }
        public string Data8 { get; set; }
        public string Data9 { get; set; }
        public string Data10 { get; set; }
    }

    public class OutTransferRequestFailedModel
    {
        //{"txnno":"6604180886","txnid":"MTNA149037","OrgTxnId":"6604180886","respStatus":0,"respMessage":"ACSC"}

        [JsonProperty("txnno")]
        public string txnno { get; set; }
        [JsonProperty("txnid")]
        public string txnid { get; set; }
        [JsonProperty("OrgTxnId")]
        public string OrgTxnId { get; set; }
        [JsonProperty("respStatus")]
        public int respStatus { get; set; }
        [JsonProperty("respMessage")]
        public string respMessage { get; set; }
    }
    public class ReportFields
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string View { get; set; }
        public int Type { get; set; }
        public string Groups { get; set; }
        public string Fields { get; set; }
        public string Filter { get; set; }
        public string rptIdentity { get; set; }
        public int AllowDateFilter { get; set; }
        public int AllowAmountFilter { get; set; }
        public int AllowBankFilter { get; set; }
        public int AllowBranchFilter { get; set; }
        public int AllowDirectionFilter { get; set; }
        public int AllowCurrenyFilter { get; set; }
    }
}
