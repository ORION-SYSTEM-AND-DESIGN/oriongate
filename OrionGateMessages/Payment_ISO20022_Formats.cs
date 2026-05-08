using System;
using System.ComponentModel;
using System.IO;

namespace OrionGate.ISO20022.AccountOpeningRequest//acmt.007.001.02
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessageBody2 : EntityBase<BusinessMessageBody2>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessage BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BusinessMessage BusinessMessage
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.007.001.02", Order = 1)]

        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountOpeningRequestV02 AcctOpngReqField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountOpeningRequestV02 AcctOpngReq
        {
            get
            {
                return this.AcctOpngReqField;
            }
            set
            {
                this.AcctOpngReqField = value;
            }
        }
    }
    public partial class AccountOpeningRequestV02 : EntityBase<AccountOpeningRequestV02>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private References4 RefsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private CustomerAccount4 AcctField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification5 AcctSvcrIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Organisation12 OrgField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Organisation12ProxyId SplmtryDataField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public References4 Refs
        {
            get
            {
                return this.RefsField;
            }
            set
            {
                this.RefsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public CustomerAccount4 Acct
        {
            get
            {
                return this.AcctField;
            }
            set
            {
                this.AcctField = value;
            }
        }


        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public BranchAndFinancialInstitutionIdentification5 AcctSvcrId
        {
            get
            {
                return this.AcctSvcrIdField;
            }
            set
            {
                this.AcctSvcrIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public Organisation12 Org
        {
            get
            {
                return this.OrgField;
            }
            set
            {
                this.OrgField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public Organisation12ProxyId SplmtryData
        {
            get
            {
                return this.SplmtryDataField;
            }
            set
            {
                this.SplmtryDataField = value;
            }
        }
    }
    public partial class References4 : EntityBase<References4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private MessageIdentification1 MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MessageIdentification1 PrcIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AttchdDocNmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MessageIdentification1 MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public MessageIdentification1 PrcId
        {
            get
            {
                return this.PrcIdField;
            }
            set
            {
                this.PrcIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string AttchdDocNm
        {
            get
            {
                return this.AttchdDocNmField;
            }
            set
            {
                this.AttchdDocNmField = value;
            }
        }
    }
    public partial class MessageIdentification1 : EntityBase<MessageIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }

    public partial class CustomerAccount4 : EntityBase<CustomerAccount4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountIdentification4Choice IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string StsField;


        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyCode CcyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountIdentification4Choice Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string Sts
        {
            get
            {
                return this.StsField;
            }
            set
            {
                this.StsField = value;
            }
        }


        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public ActiveCurrencyCode Ccy
        {
            get
            {
                return this.CcyField;
            }
            set
            {
                this.CcyField = value;
            }
        }

    }
    public partial class AccountIdentification4Choice : EntityBase<AccountIdentification4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericAccountIdentification1 OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericAccountIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class GenericAccountIdentification1 : EntityBase<GenericAccountIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentification5 : EntityBase<BranchAndFinancialInstitutionIdentification5>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FinancialInstitutionIdentification8 FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FinancialInstitutionIdentification8 FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }

    }
    public partial class FinancialInstitutionIdentification8 : EntityBase<FinancialInstitutionIdentification8>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BICFIIdentifier BICFIField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ClearingSystemMemberIdentification2 ClrSysMmbIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericFinancialIdentification1 OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BICFIIdentifier BICFI
        {
            get
            {
                return this.BICFIField;
            }
            set
            {
                this.BICFIField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public ClearingSystemMemberIdentification2 ClrSysMmbId
        {
            get
            {
                return this.ClrSysMmbIdField;
            }
            set
            {
                this.ClrSysMmbIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public GenericFinancialIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class BICFIIdentifier : EntityBase<BICFIIdentifier>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public partial class ClearingSystemMemberIdentification2 : EntityBase<ClearingSystemMemberIdentification2>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public partial class GenericFinancialIdentification1 : EntityBase<GenericFinancialIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class Organisation12 : EntityBase<Organisation12>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string FullLglNmField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CtryOfOprField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime RegnDtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PostalAddress6 LglAdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationIdentification8 OrgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification40 SndrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string FullLglNm
        {
            get
            {
                return this.FullLglNmField;
            }
            set
            {
                this.FullLglNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string CtryOfOpr
        {
            get
            {
                return this.CtryOfOprField;
            }
            set
            {
                this.CtryOfOprField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 2)]
        public DateTime RegnDt
        {
            get
            {
                return this.RegnDtField;
            }
            set
            {
                this.RegnDtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public PostalAddress6 LglAdr
        {
            get
            {
                return this.LglAdrField;
            }
            set
            {
                this.LglAdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public OrganisationIdentification8 OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public PartyIdentification40 Sndr
        {
            get
            {
                return this.SndrField;
            }
            set
            {
                this.SndrField = value;
            }
        }

    }

    public partial class Organisation12ProxyId : EntityBase<Organisation12ProxyId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PlcAndNmField;


        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationProxyIdEnvlp EnvlpField;


        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string PlcAndNm
        {
            get
            {
                return this.PlcAndNmField;
            }
            set
            {
                this.PlcAndNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OrganisationProxyIdEnvlp Envlp
        {
            get
            {
                return this.EnvlpField;
            }
            set
            {
                this.EnvlpField = value;
            }
        }

    }

    public partial class OrganisationProxyIdEnvlp : EntityBase<OrganisationProxyIdEnvlp>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationProxyIdEnvlpValue textField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OrganisationProxyIdEnvlpValue text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }
    public partial class OrganisationProxyIdEnvlpValue : EntityBase<OrganisationProxyIdEnvlpValue>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string valueField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }
    public partial class PartyIdentification40 : EntityBase<PartyIdentification40>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PostalAddress6 PstlAdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PersonIdentification5 IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ContactDetails2 CtctDtlsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PostalAddress6 PstlAdr
        {
            get
            {
                return this.PstlAdrField;
            }
            set
            {
                this.PstlAdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PersonIdentification5 Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public ContactDetails2 CtctDtls
        {
            get
            {
                return this.CtctDtlsField;
            }
            set
            {
                this.CtctDtlsField = value;
            }
        }
    }

    public partial class PersonIdentification5 : EntityBase<PersonIdentification5>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateAndPlaceOfBirth DtAndPlcOfBirthField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericPersonIdentification1 OthrField;


        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public DateAndPlaceOfBirth DtAndPlcOfBirth
        {
            get
            {
                return this.DtAndPlcOfBirthField;
            }
            set
            {
                this.DtAndPlcOfBirthField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public GenericPersonIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }

    public partial class DateAndPlaceOfBirth : EntityBase<DateAndPlaceOfBirth>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime BirthDtField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CtryOfBirthField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CityOfBirthField;
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 0)]
        public DateTime BirthDt
        {
            get
            {
                return this.BirthDtField;
            }
            set
            {
                this.BirthDtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string CtryOfBirth
        {
            get
            {
                return this.CtryOfBirthField;
            }
            set
            {
                this.CtryOfBirthField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string CityOfBirth
        {
            get
            {
                return this.CityOfBirthField;
            }
            set
            {
                this.CityOfBirthField = value;
            }
        }

    }
    public partial class GenericPersonIdentification1 : EntityBase<GenericPersonIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PersonIdentificationSchemeName1Choice SchmeNmField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IssrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PersonIdentificationSchemeName1Choice SchmeNm
        {
            get
            {
                return this.SchmeNmField;
            }
            set
            {
                this.SchmeNmField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string Issr
        {
            get
            {
                return this.IssrField;
            }
            set
            {
                this.IssrField = value;
            }
        }
    }
    public partial class PersonIdentificationSchemeName1Choice : EntityBase<PersonIdentificationSchemeName1Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }
    public partial class ContactDetails2 : EntityBase<ContactDetails2>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmPrfxField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PhneNbField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MobNbField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string EmailAdrField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string NmPrfx
        {
            get
            {
                return this.NmPrfxField;
            }
            set
            {
                this.NmPrfxField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string PhneNb
        {
            get
            {
                return this.PhneNbField;
            }
            set
            {
                this.PhneNbField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public string MobNb
        {
            get
            {
                return this.MobNbField;
            }
            set
            {
                this.MobNbField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public string EmailAdr
        {
            get
            {
                return this.EmailAdrField;
            }
            set
            {
                this.EmailAdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public string Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class OrganisationIdentification8 : EntityBase<OrganisationIdentification8>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AnyBICField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericOrganisationIdentification1 OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string AnyBIC
        {
            get
            {
                return this.AnyBICField;
            }
            set
            {
                this.AnyBICField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public GenericOrganisationIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }

    public partial class GenericOrganisationIdentification1 : EntityBase<GenericOrganisationIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationIdentificationSchemeName1Choice SchmeNmField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IssrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OrganisationIdentificationSchemeName1Choice SchmeNm
        {
            get
            {
                return this.SchmeNmField;
            }
            set
            {
                this.SchmeNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string Issr
        {
            get
            {
                return this.IssrField;
            }
            set
            {
                this.IssrField = value;
            }
        }

    }

    public partial class OrganisationIdentificationSchemeName1Choice : EntityBase<OrganisationIdentificationSchemeName1Choice>
    {
        //Cd
        //    Prtry
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }
    public partial class PostalAddress6 : EntityBase<PostalAddress6>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AddressType2Code AdrTpField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AddressType2Code AdrTp
        {
            get
            {
                return this.AdrTpField;
            }
            set
            {
                this.AdrTpField = value;
            }
        }
    }
    public partial class ActiveCurrencyAndAmount : EntityBase<ActiveCurrencyAndAmount>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyCode ccyField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string valueField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public ActiveCurrencyCode Ccy
        {
            get
            {
                return this.ccyField;
            }
            set
            {
                this.ccyField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    public enum ActiveCurrencyCode
    {

        /// <remarks/>
        RWF,

        /// <remarks/>
        USD,

        /// <remarks/>
        EUR,

        /// <remarks/>
        GBP,

        /// <remarks/>
        JPY,

        /// <remarks/>
        KES,

        /// <remarks/>
        UGX,

        /// <remarks/>
        TSH,
    }
    public enum AddressType2Code
    {
        /// <remarks/>
        ADDR,

        /// <remarks/>
        PBOX,

        /// <remarks/>
        HOME,

        /// <remarks/>
        BIZZ,

        /// <remarks/>
        MLTO,

        /// <remarks/>
        DLVY
    }
    #endregion

}

namespace OrionGate.ISO20022.AccountModificationInstruction//need to be checked..acmt.003.001.07
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessageBody2 : EntityBase<BusinessMessageBody2>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessage BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BusinessMessage BusinessMessage
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07", Order = 1)]

        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountModificationV02 AcctModInstrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountModificationV02 AcctModInstr
        {
            get
            {
                return this.AcctModInstrField;
            }
            set
            {
                this.AcctModInstrField = value;
            }
        }
    }
    public partial class AccountModificationV02 : EntityBase<AccountModificationV02>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MsgIdData MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private InvstmtAcctSelctnData InvstmtAcctSelctnField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ModfdAcctPtiesData ModfdAcctPtiesField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private XtnsnData XtnsnField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MsgIdData MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public InvstmtAcctSelctnData InvstmtAcctSelctn
        {
            get
            {
                return this.InvstmtAcctSelctnField;
            }
            set
            {
                this.InvstmtAcctSelctnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public ModfdAcctPtiesData ModfdAcctPties
        {
            get
            {
                return this.ModfdAcctPtiesField;
            }
            set
            {
                this.ModfdAcctPtiesField = value;
            }
        }
        //[System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        //public XtnsnData Xtnsn
        //{
        //    get
        //    {
        //        return this.XtnsnField;
        //    }
        //    set
        //    {
        //        this.XtnsnField = value;
        //    }
        //}
    }

    #region MsgId
    public partial class MsgIdData : EntityBase<MsgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }

    #endregion

    #region InvstmtAcctSelctn
    public partial class InvstmtAcctSelctnData : EntityBase<InvstmtAcctSelctnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrAcctSelctnData1 OthrAcctSelctnDataField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrAcctSelctnData1 OthrAcctSelctnData
        {
            get
            {
                return this.OthrAcctSelctnDataField;
            }
            set
            {
                this.OthrAcctSelctnDataField = value;
            }
        }
    }
    public partial class OthrAcctSelctnData1 : EntityBase<OthrAcctSelctnData1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtlsData1 SctyDtlsField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctSvcrData1 AcctSvcrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtlsData1 SctyDtls
        {
            get
            {
                return this.SctyDtlsField;
            }
            set
            {
                this.SctyDtlsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AcctSvcrData1 AcctSvcr
        {
            get
            {
                return this.AcctSvcrField;
            }
            set
            {
                this.AcctSvcrField = value;
            }
        }
    }
    public partial class AcctSvcrData1 : EntityBase<AcctSvcrData1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AnyBICField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string AnyBIC
        {
            get
            {
                return this.AnyBICField;
            }
            set
            {
                this.AnyBICField = value;
            }
        }
    }
    public partial class SctyDtlsData1 : EntityBase<SctyDtlsData1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtlsIdData1 IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtlsIdData1 Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class SctyDtlsIdData1 : EntityBase<SctyDtlsIdData1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtlsOthrPrtryIdData1 OthrPrtryIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtlsOthrPrtryIdData1 OthrPrtryId
        {
            get
            {
                return this.OthrPrtryIdField;
            }
            set
            {
                this.OthrPrtryIdField = value;
            }
        }
    }
    public partial class SctyDtlsOthrPrtryIdData1 : EntityBase<SctyDtlsOthrPrtryIdData1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private IdSrcPartyData IdSrcField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public IdSrcPartyData IdSrc
        {
            get
            {
                return this.IdSrcField;
            }
            set
            {
                this.IdSrcField = value;
            }
        }
    }
    public partial class IdSrcPartyData : EntityBase<IdSrcPartyData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }

    }
    #endregion

    #region ModfdAcctPties
    public partial class ModfdAcctPtiesData : EntityBase<ModfdAcctPtiesData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string ModScpIndctnField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PrncplAcctPtyData PrncplAcctPtyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string ModScpIndctn
        {
            get
            {
                return this.ModScpIndctnField;
            }
            set
            {
                this.ModScpIndctnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PrncplAcctPtyData PrncplAcctPty
        {
            get
            {
                return this.PrncplAcctPtyField;
            }
            set
            {
                this.PrncplAcctPtyField = value;
            }
        }
    }
    public partial class PrncplAcctPtyData : EntityBase<PrncplAcctPtyData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnrData PmryOwnrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PmryOwnrData PmryOwnr
        {
            get
            {
                return this.PmryOwnrField;
            }
            set
            {
                this.PmryOwnrField = value;
            }
        }
    }
    public partial class PmryOwnrData : EntityBase<PmryOwnrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_PtyData PtyField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_ModfdInvstrPrflVldtnData ModfdInvstrPrflVldtnField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_OthrIdData OthrIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_PmryComAdrData PmryComAdrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PmryOwnr_PtyData Pty
        {
            get
            {
                return this.PtyField;
            }
            set
            {
                this.PtyField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PmryOwnr_ModfdInvstrPrflVldtnData ModfdInvstrPrflVldtn
        {
            get
            {
                return this.ModfdInvstrPrflVldtnField;
            }
            set
            {
                this.ModfdInvstrPrflVldtnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public PmryOwnr_OthrIdData OthrId
        {
            get
            {
                return this.OthrIdField;
            }
            set
            {
                this.OthrIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public PmryOwnr_PmryComAdrData PmryComAdr
        {
            get
            {
                return this.PmryComAdrField;
            }
            set
            {
                this.PmryComAdrField = value;
            }
        }
    }
    public partial class PmryOwnr_PtyData : EntityBase<PmryOwnr_PtyData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_Pty_IndvPrsn_Data IndvPrsnField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PmryOwnr_Pty_IndvPrsn_Data IndvPrsn
        {
            get
            {
                return this.IndvPrsnField;
            }
            set
            {
                this.IndvPrsnField = value;
            }
        }
    }
    public partial class PmryOwnr_Pty_IndvPrsn_Data : EntityBase<PmryOwnr_Pty_IndvPrsn_Data>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }
    }
    public partial class PmryOwnr_ModfdInvstrPrflVldtnData : EntityBase<PmryOwnr_ModfdInvstrPrflVldtnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string ModScpIndctnField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_ModfdInvstr_InvstrPrflVldtnData InvstrPrflVldtnField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string ModScpIndctn
        {
            get
            {
                return this.ModScpIndctnField;
            }
            set
            {
                this.ModScpIndctnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PmryOwnr_ModfdInvstr_InvstrPrflVldtnData InvstrPrflVldtn
        {
            get
            {
                return this.InvstrPrflVldtnField;
            }
            set
            {
                this.InvstrPrflVldtnField = value;
            }
        }
    }
    public partial class PmryOwnr_ModfdInvstr_InvstrPrflVldtnData : EntityBase<PmryOwnr_ModfdInvstr_InvstrPrflVldtnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_ModfdInvstr_InvstrPrflVldtn_DBCheckData KnowYourCstmrDBChckField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PmryOwnr_ModfdInvstr_InvstrPrflVldtn_DBCheckData KnowYourCstmrDBChck
        {
            get
            {
                return this.KnowYourCstmrDBChckField;
            }
            set
            {
                this.KnowYourCstmrDBChckField = value;
            }
        }
    }
    public partial class PmryOwnr_ModfdInvstr_InvstrPrflVldtn_DBCheckData : EntityBase<PmryOwnr_ModfdInvstr_InvstrPrflVldtn_DBCheckData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private bool DBChckField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public bool DBChck
        {
            get
            {
                return this.DBChckField;
            }
            set
            {
                this.DBChckField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class PmryOwnr_OthrIdData : EntityBase<PmryOwnr_OthrIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_OthrId_Tp_Data TpField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PmryOwnr_OthrId_Tp_Data Tp
        {
            get
            {
                return this.TpField;
            }
            set
            {
                this.TpField = value;
            }
        }
    }
    public partial class PmryOwnr_OthrId_Tp_Data : EntityBase<PmryOwnr_OthrId_Tp_Data>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PmryOwnr_OthrId_Tp_PrtryData PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PmryOwnr_OthrId_Tp_PrtryData Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }
    public partial class PmryOwnr_OthrId_Tp_PrtryData : EntityBase<PmryOwnr_OthrId_Tp_PrtryData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IssrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Issr
        {
            get
            {
                return this.IssrField;
            }
            set
            {
                this.IssrField = value;
            }
        }
    }
    public partial class PmryOwnr_PmryComAdrData : EntityBase<PmryOwnr_PmryComAdrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string EmailField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MobField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Email
        {
            get
            {
                return this.EmailField;
            }
            set
            {
                this.EmailField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Mob
        {
            get
            {
                return this.MobField;
            }
            set
            {
                this.MobField = value;
            }
        }
    }
    #endregion

    #region Xtnsn
    public partial class XtnsnData : EntityBase<XtnsnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PlcAndNmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string TxtField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string PlcAndNm
        {
            get
            {
                return this.PlcAndNmField;
            }
            set
            {
                this.PlcAndNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Txt
        {
            get
            {
                return this.TxtField;
            }
            set
            {
                this.TxtField = value;
            }
        }

    }
    #endregion

    #endregion

}

namespace OrionGate.ISO20022.AccountModificationInstruction_update_existing_Proxy_id
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessageBody2 : EntityBase<BusinessMessageBody2>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessage BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BusinessMessage BusinessMessage
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07", Order = 1)]

        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountModificationV02 AcctModInstrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountModificationV02 AcctModInstr
        {
            get
            {
                return this.AcctModInstrField;
            }
            set
            {
                this.AcctModInstrField = value;
            }
        }
    }
    public partial class AccountModificationV02 : EntityBase<AccountModificationV02>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MsgIdData MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private InvstmtAcctSelctnData InvstmtAcctSelctnField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ModfdAcctPtiesData ModfdAcctPtiesField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private XtnsnData XtnsnINSEField;


        [EditorBrowsable(EditorBrowsableState.Never)]
        private XtnsnData XtnsnDELField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MsgIdData MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public InvstmtAcctSelctnData InvstmtAcctSelctn
        {
            get
            {
                return this.InvstmtAcctSelctnField;
            }
            set
            {
                this.InvstmtAcctSelctnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public ModfdAcctPtiesData ModfdAcctPties
        {
            get
            {
                return this.ModfdAcctPtiesField;
            }
            set
            {
                this.ModfdAcctPtiesField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Xtnsn", Order = 3)]
        public XtnsnData XtnsnINSE
        {
            get
            {
                return this.XtnsnINSEField;
            }
            set
            {
                this.XtnsnINSEField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Xtnsn", Order = 4)]
        public XtnsnData XtnsnDEL
        {
            get
            {
                return this.XtnsnDELField;
            }
            set
            {
                this.XtnsnDELField = value;
            }
        }
    }

    #region MsgId
    public partial class MsgIdData : EntityBase<MsgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }

    #endregion

    #region InvstmtAcctSelctn
    public partial class InvstmtAcctSelctnData : EntityBase<InvstmtAcctSelctnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AcctIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrAcctSelctnData OthrAcctSelctnDataField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OthrAcctSelctnData OthrAcctSelctnData
        {
            get
            {
                return this.OthrAcctSelctnDataField;
            }
            set
            {
                this.OthrAcctSelctnDataField = value;
            }
        }
    }
    public partial class OthrAcctSelctnData : EntityBase<OthrAcctSelctnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtls SctyDtlsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctSvcr AcctSvcrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtls SctyDtls
        {
            get
            {
                return this.SctyDtlsField;
            }
            set
            {
                this.SctyDtlsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AcctSvcr AcctSvcr
        {
            get
            {
                return this.AcctSvcrField;
            }
            set
            {
                this.AcctSvcrField = value;
            }
        }
    }
    public partial class SctyDtls : EntityBase<SctyDtls>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtlsId IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtlsId Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class SctyDtlsId : EntityBase<SctyDtlsId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrPrtryId OthrPrtryIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrPrtryId OthrPrtryId
        {
            get
            {
                return this.OthrPrtryIdField;
            }
            set
            {
                this.OthrPrtryIdField = value;
            }
        }
    }
    public partial class OthrPrtryId : EntityBase<OthrPrtryId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private IdSrc IdSrcField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public IdSrc IdSrc
        {
            get
            {
                return this.IdSrcField;
            }
            set
            {
                this.IdSrcField = value;
            }
        }
    }
    public partial class IdSrc : EntityBase<IdSrc>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }

    public partial class AcctSvcr : EntityBase<AcctSvcr>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PrtryId PrtryIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PrtryId PrtryId
        {
            get
            {
                return this.PrtryIdField;
            }
            set
            {
                this.PrtryIdField = value;
            }
        }
    }

    public partial class PrtryId : EntityBase<PrtryId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }

    #endregion

    #region ModfdAcctPties
    public partial class ModfdAcctPtiesData : EntityBase<ModfdAcctPtiesData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string ModScpIndctnField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string ModScpIndctn
        {
            get
            {
                return this.ModScpIndctnField;
            }
            set
            {
                this.ModScpIndctnField = value;
            }
        }
    }
    #endregion

    #region Xtnsn
    public partial class XtnsnData : EntityBase<XtnsnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PlcAndNmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string TxtField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string PlcAndNm
        {
            get
            {
                return this.PlcAndNmField;
            }
            set
            {
                this.PlcAndNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Txt
        {
            get
            {
                return this.TxtField;
            }
            set
            {
                this.TxtField = value;
            }
        }

    }
    #endregion

    #endregion

}

namespace OrionGate.ISO20022.AccountModificationInstruction_AddProxy_id_existing_account_id
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessageBody2 : EntityBase<BusinessMessageBody2>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessage BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BusinessMessage BusinessMessage
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.003.001.07", Order = 1)]

        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountModificationV02 AcctModInstrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountModificationV02 AcctModInstr
        {
            get
            {
                return this.AcctModInstrField;
            }
            set
            {
                this.AcctModInstrField = value;
            }
        }
    }
    public partial class AccountModificationV02 : EntityBase<AccountModificationV02>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MsgIdData MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private InvstmtAcctSelctnData InvstmtAcctSelctnField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ModfdAcctPtiesData ModfdAcctPtiesField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private XtnsnData XtnsnINSEField;



        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MsgIdData MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public InvstmtAcctSelctnData InvstmtAcctSelctn
        {
            get
            {
                return this.InvstmtAcctSelctnField;
            }
            set
            {
                this.InvstmtAcctSelctnField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public ModfdAcctPtiesData ModfdAcctPties
        {
            get
            {
                return this.ModfdAcctPtiesField;
            }
            set
            {
                this.ModfdAcctPtiesField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Xtnsn", Order = 3)]
        public XtnsnData XtnsnINSE
        {
            get
            {
                return this.XtnsnINSEField;
            }
            set
            {
                this.XtnsnINSEField = value;
            }
        }

    }

    #region MsgId
    public partial class MsgIdData : EntityBase<MsgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }

    #endregion

    #region InvstmtAcctSelctn
    public partial class InvstmtAcctSelctnData : EntityBase<InvstmtAcctSelctnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AcctIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrAcctSelctnData OthrAcctSelctnDataField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OthrAcctSelctnData OthrAcctSelctnData
        {
            get
            {
                return this.OthrAcctSelctnDataField;
            }
            set
            {
                this.OthrAcctSelctnDataField = value;
            }
        }
    }
    public partial class OthrAcctSelctnData : EntityBase<OthrAcctSelctnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtls SctyDtlsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctSvcr AcctSvcrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtls SctyDtls
        {
            get
            {
                return this.SctyDtlsField;
            }
            set
            {
                this.SctyDtlsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AcctSvcr AcctSvcr
        {
            get
            {
                return this.AcctSvcrField;
            }
            set
            {
                this.AcctSvcrField = value;
            }
        }
    }
    public partial class SctyDtls : EntityBase<SctyDtls>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private SctyDtlsId IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public SctyDtlsId Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class SctyDtlsId : EntityBase<SctyDtlsId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrPrtryId OthrPrtryIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrPrtryId OthrPrtryId
        {
            get
            {
                return this.OthrPrtryIdField;
            }
            set
            {
                this.OthrPrtryIdField = value;
            }
        }
    }
    public partial class OthrPrtryId : EntityBase<OthrPrtryId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private IdSrc IdSrcField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public IdSrc IdSrc
        {
            get
            {
                return this.IdSrcField;
            }
            set
            {
                this.IdSrcField = value;
            }
        }
    }
    public partial class IdSrc : EntityBase<IdSrc>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }

    public partial class AcctSvcr : EntityBase<AcctSvcr>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PrtryId PrtryIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PrtryId PrtryId
        {
            get
            {
                return this.PrtryIdField;
            }
            set
            {
                this.PrtryIdField = value;
            }
        }
    }

    public partial class PrtryId : EntityBase<PrtryId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }

    #endregion

    #region ModfdAcctPties
    public partial class ModfdAcctPtiesData : EntityBase<ModfdAcctPtiesData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string ModScpIndctnField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string ModScpIndctn
        {
            get
            {
                return this.ModScpIndctnField;
            }
            set
            {
                this.ModScpIndctnField = value;
            }
        }
    }
    #endregion

    #region Xtnsn
    public partial class XtnsnData : EntityBase<XtnsnData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string PlcAndNmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string TxtField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string PlcAndNm
        {
            get
            {
                return this.PlcAndNmField;
            }
            set
            {
                this.PlcAndNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Txt
        {
            get
            {
                return this.TxtField;
            }
            set
            {
                this.TxtField = value;
            }
        }

    }
    #endregion

    #endregion

}

namespace OrionGate.ISO20022.AccountClosingRequest//acmt.019.001.03: AccountClosingRequest
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessageBody2 : EntityBase<BusinessMessageBody2>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessage BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BusinessMessage BusinessMessage
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.019.001.03", Order = 1)]

        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountClosingV02 AcctClsgReqField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountClosingV02 AcctClsgReq
        {
            get
            {
                return this.AcctClsgReqField;
            }
            set
            {
                this.AcctClsgReqField = value;
            }
        }
    }
    public partial class AccountClosingV02 : EntityBase<AccountClosingV02>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private RefsData RefsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private FrData FrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctIdData AcctIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctSvcrIdData AcctSvcrIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrgIdData OrgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private CtrctDtsData CtrctDtsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BalTrfAcctData BalTrfAcctField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private TrfAcctSvcrIdData TrfAcctSvcrIdField;


        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public RefsData Refs
        {
            get
            {
                return this.RefsField;
            }
            set
            {
                this.RefsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public FrData Fr
        {
            get
            {
                return this.FrField;
            }
            set
            {
                this.FrField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public AcctIdData AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public AcctSvcrIdData AcctSvcrId
        {
            get
            {
                return this.AcctSvcrIdField;
            }
            set
            {
                this.AcctSvcrIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public OrgIdData OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public CtrctDtsData CtrctDts
        {
            get
            {
                return this.CtrctDtsField;
            }
            set
            {
                this.CtrctDtsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 6)]
        public BalTrfAcctData BalTrfAcct
        {
            get
            {
                return this.BalTrfAcctField;
            }
            set
            {
                this.BalTrfAcctField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 7)]
        public TrfAcctSvcrIdData TrfAcctSvcrId
        {
            get
            {
                return this.TrfAcctSvcrIdField;
            }
            set
            {
                this.TrfAcctSvcrIdField = value;
            }
        }
    }

    #region Refs
    public partial class RefsData : EntityBase<RefsData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private MsgIdData MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MsgIdData PrcIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string AttchdDocNmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MsgIdData MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public MsgIdData PrcId
        {
            get
            {
                return this.PrcIdField;
            }
            set
            {
                this.PrcIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string AttchdDocNm
        {
            get
            {
                return this.AttchdDocNmField;
            }
            set
            {
                this.AttchdDocNmField = value;
            }
        }
    }
    public partial class MsgIdData : EntityBase<MsgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }

    #endregion

    #region Fr
    public partial class FrData : EntityBase<FrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrData OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrData Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class OthrData : EntityBase<OthrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    #endregion

    #region AcctId
    public partial class AcctIdData : EntityBase<AcctIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrAcctIdIdData IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CcyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrAcctIdIdData Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string Ccy
        {
            get
            {
                return this.CcyField;
            }
            set
            {
                this.CcyField = value;
            }
        }
    }

    public partial class OthrAcctIdIdData : EntityBase<OthrAcctIdIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OthrAcctIdData OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OthrAcctIdData Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class OthrAcctIdData : EntityBase<OthrAcctIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    #endregion

    #region AcctSvcrId
    public partial class AcctSvcrIdData : EntityBase<AcctSvcrIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FinInstnIdData FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FinInstnIdData FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }

    }
    public partial class FinInstnIdData : EntityBase<FinInstnIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FinInstnIdOthrData OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FinInstnIdOthrData Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }
    public partial class FinInstnIdOthrData : EntityBase<FinInstnIdOthrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

    }
    #endregion

    #region OrgId
    public partial class OrgIdData : EntityBase<OrgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrgIdOrgIdData OrgIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OrgIdOrgIdData OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }

    }
    public partial class OrgIdOrgIdData : EntityBase<OrgIdOrgIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrgIdOthrData OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OrgIdOthrData Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class OrgIdOthrData : EntityBase<OrgIdOthrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrgIdOthrSchmeNmData SchmeNmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IssrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OrgIdOthrSchmeNmData SchmeNm
        {
            get
            {
                return this.SchmeNmField;
            }
            set
            {
                this.SchmeNmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string Issr
        {
            get
            {
                return this.IssrField;
            }
            set
            {
                this.IssrField = value;
            }
        }

    }
    public partial class OrgIdOthrSchmeNmData : EntityBase<OrgIdOthrSchmeNmData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }

    }
    #endregion

    #region CtrctDts
    public partial class CtrctDtsData : EntityBase<CtrctDtsData>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime TrgtClsgDtField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private bool UrgcyFlgField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private bool RmvlIndField;

        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 0)]
        public DateTime TrgtClsgDt
        {
            get
            {
                return this.TrgtClsgDtField;
            }
            set
            {
                this.TrgtClsgDtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public bool UrgcyFlg
        {
            get
            {
                return this.UrgcyFlgField;
            }
            set
            {
                this.UrgcyFlgField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public bool RmvlInd
        {
            get
            {
                return this.RmvlIndField;
            }
            set
            {
                this.RmvlIndField = value;
            }
        }
    }
    #endregion

    #region BalTrfAcct
    public partial class BalTrfAcctData : EntityBase<BalTrfAcctData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BalTrfAcctIdData IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CcyField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BalTrfAcctIdData Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Ccy
        {
            get
            {
                return this.CcyField;
            }
            set
            {
                this.CcyField = value;
            }
        }

    }
    public partial class BalTrfAcctIdData : EntityBase<BalTrfAcctIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BalTrfAcctOthrData OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BalTrfAcctOthrData Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }
    public partial class BalTrfAcctOthrData : EntityBase<BalTrfAcctOthrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

    }
    #endregion

    #region TrfAcctSvcrId
    public partial class TrfAcctSvcrIdData : EntityBase<TrfAcctSvcrIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FinInstnIdData FinInstnIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BrnchIdData BrnchIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FinInstnIdData FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public BrnchIdData BrnchId
        {
            get
            {
                return this.BrnchIdField;
            }
            set
            {
                this.BrnchIdField = value;
            }
        }

    }
    public partial class BrnchIdData : EntityBase<BrnchIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }

    }
    #endregion


    #endregion

}

namespace OrionGate.ISO20022.GetAccountByAccountNo //camt.003.001.07
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {
    }
    public partial class AppHdrSignature : EntityBase<AppHdrSignature>
    {
    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GetAccountV07 GetAcctField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GetAccountV07 GetAcct
        {
            get
            {
                return this.GetAcctField;
            }
            set
            {
                this.GetAcctField = value;
            }
        }
    }
    public partial class GetAccountV07 : EntityBase<GetAccountV07>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MessageHeader9 MsgHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountQuery3 AcctQryDefField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MessageHeader9 MsgHdr
        {
            get
            {
                return this.MsgHdrField;
            }
            set
            {
                this.MsgHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AccountQuery3 AcctQryDef
        {
            get
            {
                return this.AcctQryDefField;
            }
            set
            {
                this.AcctQryDefField = value;
            }
        }
    }
    public partial class MessageHeader9 : EntityBase<MessageHeader9>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private RequestType4Choice ReqTpField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }

        //[System.Xml.Serialization.XmlElementAttribute(Order =2)]
        //public RequestType4Choice ReqTp
        //{
        //    get
        //    {
        //        return this.ReqTpField;
        //    }
        //    set
        //    {
        //        this.ReqTpField = value;
        //    }
        //}
    }
    public partial class RequestType4Choice : EntityBase<RequestType4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentification1 PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentification1 Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }
    public partial class GenericOther : EntityBase<GenericOther>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentification1 OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class GenericIdentification1 : EntityBase<GenericIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class AccountQuery3 : EntityBase<AccountQuery3>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountCriteria3Choice AcctCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountCriteria3Choice AcctCrit
        {
            get
            {
                return this.AcctCritField;
            }
            set
            {
                this.AcctCritField = value;
            }
        }
    }
    public partial class AccountCriteria3Choice : EntityBase<AccountCriteria3Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountNewCriteria NewCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountNewCriteria NewCrit
        {
            get
            {
                return this.NewCritField;
            }
            set
            {
                this.NewCritField = value;
            }
        }
    }
    public partial class AccountNewCriteria : EntityBase<AccountNewCriteria>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CashAccountSearchCriteria7 SchCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public CashAccountSearchCriteria7 SchCrit
        {
            get
            {
                return this.SchCritField;
            }
            set
            {
                this.SchCritField = value;
            }
        }
    }
    public partial class CashAccountSearchCriteria7 : EntityBase<CashAccountSearchCriteria7>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctIdData AcctIdField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private AcctOwnrData AcctOwnrField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private BranchAndFinancialInstitutionIdentification5 AcctSvcrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AcctIdData AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        //[System.Xml.Serialization.XmlElementAttribute(Order =1)]
        //public AcctOwnrData AcctOwnr
        //{
        //    get
        //    {
        //        return this.AcctOwnrField;
        //    }
        //    set
        //    {
        //        this.AcctOwnrField = value;
        //    }
        //}
        //[System.Xml.Serialization.XmlElementAttribute(Order =2)]
        //public BranchAndFinancialInstitutionIdentification5 AcctSvcr
        //{
        //    get
        //    {
        //        return this.AcctSvcrField;
        //    }
        //    set
        //    {
        //        this.AcctSvcrField = value;
        //    }
        //}
    }

    public partial class AcctIdData : EntityBase<AcctIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericOther EQField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericOther EQ
        {
            get
            {
                return this.EQField;
            }
            set
            {
                this.EQField = value;
            }
        }
    }

    public partial class AcctOwnrData : EntityBase<AcctOwnrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private Contact4 CtctDtlsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public Contact4 CtctDtls
        {
            get
            {
                return this.CtctDtlsField;
            }
            set
            {
                this.CtctDtlsField = value;
            }
        }
    }
    //Contact4
    public partial class Contact4 : EntityBase<Contact4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MobNbField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MobNb
        {
            get
            {
                return this.MobNbField;
            }
            set
            {
                this.MobNbField = value;
            }
        }
    }

    public partial class BranchAndFinancialInstitutionIdentification5 : EntityBase<BranchAndFinancialInstitutionIdentification5>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericOther FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericOther FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }

    }

    #endregion

}

namespace OrionGate.ISO20022.GetAccountByMSISDN //camt.003.001.07
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.003.001.07", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {
    }
    public partial class AppHdrSignature : EntityBase<AppHdrSignature>
    {
    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GetAccountV07 GetAcctField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GetAccountV07 GetAcct
        {
            get
            {
                return this.GetAcctField;
            }
            set
            {
                this.GetAcctField = value;
            }
        }
    }
    public partial class GetAccountV07 : EntityBase<GetAccountV07>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MessageHeader9 MsgHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountQuery3 AcctQryDefField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MessageHeader9 MsgHdr
        {
            get
            {
                return this.MsgHdrField;
            }
            set
            {
                this.MsgHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AccountQuery3 AcctQryDef
        {
            get
            {
                return this.AcctQryDefField;
            }
            set
            {
                this.AcctQryDefField = value;
            }
        }
    }
    public partial class MessageHeader9 : EntityBase<MessageHeader9>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private RequestType4Choice ReqTpField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }

    }
    public partial class RequestType4Choice : EntityBase<RequestType4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentification1 PrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentification1 Prtry
        {
            get
            {
                return this.PrtryField;
            }
            set
            {
                this.PrtryField = value;
            }
        }
    }
    public partial class GenericOther : EntityBase<GenericOther>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentification1 OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class GenericIdentification1 : EntityBase<GenericIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class AccountQuery3 : EntityBase<AccountQuery3>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountCriteria3Choice AcctCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountCriteria3Choice AcctCrit
        {
            get
            {
                return this.AcctCritField;
            }
            set
            {
                this.AcctCritField = value;
            }
        }
    }
    public partial class AccountCriteria3Choice : EntityBase<AccountCriteria3Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountNewCriteria NewCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountNewCriteria NewCrit
        {
            get
            {
                return this.NewCritField;
            }
            set
            {
                this.NewCritField = value;
            }
        }
    }
    public partial class AccountNewCriteria : EntityBase<AccountNewCriteria>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CashAccountSearchCriteria7 SchCritField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public CashAccountSearchCriteria7 SchCrit
        {
            get
            {
                return this.SchCritField;
            }
            set
            {
                this.SchCritField = value;
            }
        }
    }
    public partial class CashAccountSearchCriteria7 : EntityBase<CashAccountSearchCriteria7>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AcctIdData AcctIdField;

        //[EditorBrowsable(EditorBrowsableState.Never)]
        //private AcctOwnrData AcctOwnrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AcctIdData AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        //[System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        //public AcctOwnrData AcctOwnr
        //{
        //    get
        //    {
        //        return this.AcctOwnrField;
        //    }
        //    set
        //    {
        //        this.AcctOwnrField = value;
        //    }
        //}


    }
    public partial class AcctIdData : EntityBase<AcctIdData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericOther EQField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericOther EQ
        {
            get
            {
                return this.EQField;
            }
            set
            {
                this.EQField = value;
            }
        }
    }
    public partial class AcctOwnrData : EntityBase<AcctOwnrData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private Contact4 CtctDtlsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public Contact4 CtctDtls
        {
            get
            {
                return this.CtctDtlsField;
            }
            set
            {
                this.CtctDtlsField = value;
            }
        }
    }
    //Contact4
    public partial class Contact4 : EntityBase<Contact4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MobNbField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MobNb
        {
            get
            {
                return this.MobNbField;
            }
            set
            {
                this.MobNbField = value;
            }
        }
    }



    #endregion
}

namespace OrionGate.ISO20022.ReturnAccount//camt.004.001.08
{

    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessageBody BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute("BusinessMessage", Order = 0)]
        public BusinessMessageBody BusinessMessageBody
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessageBody : EntityBase<BusinessMessageBody>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.004.001.08", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdrSignature signatureField;
        [System.Xml.Serialization.XmlElementAttribute("ds:Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#", Order = 0)]
        public AppHdrSignature Signature
        {
            get
            {
                return this.signatureField;
            }
            set
            {
                this.signatureField = value;
            }
        }
    }
    public partial class AppHdrSignature : EntityBase<AppHdrSignature>
    {
    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ReturnAccountV08 RtrAcctField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public ReturnAccountV08 RtrAcct
        {
            get
            {
                return this.RtrAcctField;
            }
            set
            {
                this.RtrAcctField = value;
            }
        }
    }
    public partial class ReturnAccountV08 : EntityBase<ReturnAccountV08>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private MessageHeader7 MsgHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountOrOperationalError4Choice RptOrErrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MessageHeader7 MsgHdr
        {
            get
            {
                return this.MsgHdrField;
            }
            set
            {
                this.MsgHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AccountOrOperationalError4Choice RptOrErr
        {
            get
            {
                return this.RptOrErrField;
            }
            set
            {
                this.RptOrErrField = value;
            }
        }
    }
    public partial class MessageHeader7 : EntityBase<MessageHeader7>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }
    }
    public partial class AccountOrOperationalError4Choice : EntityBase<AccountOrOperationalError4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountReport24 AcctRptField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountReport24 AcctRpt
        {
            get
            {
                return this.AcctRptField;
            }
            set
            {
                this.AcctRptField = value;
            }
        }
    }
    public partial class AccountReport24 : EntityBase<AccountReport24>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountIdentification4Choice AcctIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountOrBusinessError4Choice AcctOrErrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountIdentification4Choice AcctId
        {
            get
            {
                return this.AcctIdField;
            }
            set
            {
                this.AcctIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public AccountOrBusinessError4Choice AcctOrErr
        {
            get
            {
                return this.AcctOrErrField;
            }
            set
            {
                this.AcctOrErrField = value;
            }
        }
    }
    public partial class AccountIdentification4Choice : EntityBase<AccountIdentification4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GeneraticIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GeneraticIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }

    public partial class AccountOrBusinessError4Choice : EntityBase<AccountOrBusinessError4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CashAccount37 AcctField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public CashAccount37 Acct
        {
            get
            {
                return this.AcctField;
            }
            set
            {
                this.AcctField = value;
            }
        }
    }
    public partial class CashAccount37 : EntityBase<CashAccount37>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyCode CcyField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135 OwnrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private RequestedAcctSvcr SvcrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public ActiveCurrencyCode Ccy
        {
            get
            {
                return this.CcyField;
            }
            set
            {
                this.CcyField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PartyIdentification135 Ownr
        {
            get
            {
                return this.OwnrField;
            }
            set
            {
                this.OwnrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public RequestedAcctSvcr Svcr
        {
            get
            {
                return this.SvcrField;
            }
            set
            {
                this.SvcrField = value;
            }
        }
    }
    public partial class PartyIdentification135 : EntityBase<PartyIdentification135>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PostalAddress24 PstlAdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Contact4 CtctDtlsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PostalAddress24 PstlAdr
        {
            get
            {
                return this.PstlAdrField;
            }
            set
            {
                this.PstlAdrField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public Contact4 CtctDtls
        {
            get
            {
                return this.CtctDtlsField;
            }
            set
            {
                this.CtctDtlsField = value;
            }
        }

    }
    public partial class PostalAddress24 : EntityBase<PostalAddress24>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AddressType2Code AdrTpField;
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public AddressType2Code AdrTp
        {
            get
            {
                return this.AdrTpField;
            }
            set
            {
                this.AdrTpField = value;
            }
        }
    }
    public partial class Contact4 : EntityBase<Contact4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MobNbField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MobNb
        {
            get
            {
                return this.MobNbField;
            }
            set
            {
                this.MobNbField = value;
            }
        }
    }
    public partial class RequestedAcctSvcr : EntityBase<RequestedAcctSvcr>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BranchAndFinancialInstitutionIdentification6 FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentification6 : EntityBase<BranchAndFinancialInstitutionIdentification6>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GeneraticIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GeneraticIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }
    public partial class GeneraticIdentify : EntityBase<GeneraticIdentify>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }

    public enum ActiveCurrencyCode
    {

        /// <remarks/>
        RWF,

        /// <remarks/>
        USD,

        /// <remarks/>
        EUR,

        /// <remarks/>
        GBP,

        /// <remarks/>
        JPY,

        /// <remarks/>
        KES,

        /// <remarks/>
        UGX,

        /// <remarks/>
        TSH,
    }
    public enum AddressType2Code
    {
        /// <remarks/>
        ADDR,

        /// <remarks/>
        PBOX,

        /// <remarks/>
        HOME,

        /// <remarks/>
        BIZZ,

        /// <remarks/>
        MLTO,

        /// <remarks/>
        DLVY
    }
    #endregion

}

namespace OrionGate.ISO20022.CreditTransfer//pacs.008.001.08
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.08", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }

    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FIToFICustomerCreditTransferV09 FIToFICstmrCdtTrfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FIToFICustomerCreditTransferV09 FIToFICstmrCdtTrf
        {
            get
            {
                return this.FIToFICstmrCdtTrfField;
            }
            set
            {
                this.FIToFICstmrCdtTrfField = value;
            }
        }
    }
    public partial class FIToFICustomerCreditTransferV09 : EntityBase<FIToFICustomerCreditTransferV09>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GroupHeader93 GrpHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private CreditTransferTransaction43 CdtTrfTxInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GroupHeader93 GrpHdr
        {
            get
            {
                return this.GrpHdrField;
            }
            set
            {
                this.GrpHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public CreditTransferTransaction43 CdtTrfTxInf
        {
            get
            {
                return this.CdtTrfTxInfField;
            }
            set
            {
                this.CdtTrfTxInfField = value;
            }
        }
    }
    public partial class GroupHeader93 : EntityBase<GroupHeader93>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private int NbOfTxsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private SettlementInstruction7 SttlmInfField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 InstgAgtField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 InstdAgtField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public int NbOfTxs
        {
            get
            {
                return this.NbOfTxsField;
            }
            set
            {
                this.NbOfTxsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public SettlementInstruction7 SttlmInf
        {
            get
            {
                return this.SttlmInfField;
            }
            set
            {
                this.SttlmInfField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public BranchAndFinancialInstitutionIdentification6 InstgAgt
        {
            get
            {
                return this.InstgAgtField;
            }
            set
            {
                this.InstgAgtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public BranchAndFinancialInstitutionIdentification6 InstdAgt
        {
            get
            {
                return this.InstdAgtField;
            }
            set
            {
                this.InstdAgtField = value;
            }
        }
    }
    public partial class SettlementInstruction7 : EntityBase<SettlementInstruction7>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string SttlmMtdField;
        public string SttlmMtd
        {
            get
            {
                return this.SttlmMtdField;
            }
            set
            {
                this.SttlmMtdField = value;
            }
        }
    }
    public enum SettlementMethod1Code
    {

        /// </summary>
        INDA,
        /// </summary>
        INGA,
        /// </summary>
        COVE,
        /// </summary>
        CLRG,
    }
    public partial class CreditTransferTransaction43 : EntityBase<CreditTransferTransaction43>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentIdentification13 PmtIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentTypeInformation28 PmtTpInfField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyAndAmount IntrBkSttlmAmtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime IntrBkSttlmDtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string ChrgBrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentificationInitgPty InitgPtyField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135Name DbtrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135Id DbtrAcctField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 DbtrAgtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 CdtrAgtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135Name CdtrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135Id CdtrAcctField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Purpose2Choice PurpField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private RemittanceInformation16 RmtInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PaymentIdentification13 PmtId
        {
            get
            {
                return this.PmtIdField;
            }
            set
            {
                this.PmtIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PaymentTypeInformation28 PmtTpInf
        {
            get
            {
                return this.PmtTpInfField;
            }
            set
            {
                this.PmtTpInfField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public ActiveCurrencyAndAmount IntrBkSttlmAmt
        {
            get
            {
                return this.IntrBkSttlmAmtField;
            }
            set
            {
                this.IntrBkSttlmAmtField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 3)]
        public DateTime IntrBkSttlmDt
        {
            get
            {
                return this.IntrBkSttlmDtField;
            }
            set
            {
                this.IntrBkSttlmDtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public string ChrgBr
        {
            get
            {
                return this.ChrgBrField;
            }
            set
            {
                this.ChrgBrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public PartyIdentificationInitgPty InitgPty
        {
            get
            {
                return this.InitgPtyField;
            }
            set
            {
                this.InitgPtyField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 6)]
        public PartyIdentification135Name Dbtr
        {
            get
            {
                return this.DbtrField;
            }
            set
            {
                this.DbtrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 7)]
        public PartyIdentification135Id DbtrAcct
        {
            get
            {
                return this.DbtrAcctField;
            }
            set
            {
                this.DbtrAcctField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 8)]
        public BranchAndFinancialInstitutionIdentification6 DbtrAgt
        {
            get
            {
                return this.DbtrAgtField;
            }
            set
            {
                this.DbtrAgtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 9)]
        public BranchAndFinancialInstitutionIdentification6 CdtrAgt
        {
            get
            {
                return this.CdtrAgtField;
            }
            set
            {
                this.CdtrAgtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 10)]
        public PartyIdentification135Name Cdtr
        {
            get
            {
                return this.CdtrField;
            }
            set
            {
                this.CdtrField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 11)]
        public PartyIdentification135Id CdtrAcct
        {
            get
            {
                return this.CdtrAcctField;
            }
            set
            {
                this.CdtrAcctField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 12)]
        public Purpose2Choice Purp
        {
            get
            {
                return this.PurpField;
            }
            set
            {
                this.PurpField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 13)]
        public RemittanceInformation16 RmtInf
        {
            get
            {
                return this.RmtInfField;
            }
            set
            {
                this.RmtInfField = value;
            }
        }

    }
    public partial class RemittanceInformation16 : EntityBase<RemittanceInformation16>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string UstrdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private StructuredRemittanceInformation16 StrdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Ustrd
        {
            get
            {
                return this.UstrdField;
            }
            set
            {
                this.UstrdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public StructuredRemittanceInformation16 Strd
        {
            get
            {
                return this.StrdField;
            }
            set
            {
                this.StrdField = value;
            }
        }
    }
    public partial class StructuredRemittanceInformation16 : EntityBase<StructuredRemittanceInformation16>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ReferredDocumentInformation7 RfrdDocInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public ReferredDocumentInformation7 RfrdDocInf
        {
            get
            {
                return this.RfrdDocInfField;
            }
            set
            {
                this.RfrdDocInfField = value;
            }
        }
    }
    public partial class ReferredDocumentInformation7 : EntityBase<ReferredDocumentInformation7>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ReferredDocumentType4 TpField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NbField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime RltdDtField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public ReferredDocumentType4 Tp
        {
            get
            {
                return this.TpField;
            }
            set
            {
                this.TpField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string Nb
        {
            get
            {
                return this.NbField;
            }
            set
            {
                this.NbField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 2)]
        public DateTime RltdDt
        {
            get
            {
                return this.RltdDtField;
            }
            set
            {
                this.RltdDtField = value;
            }
        }
    }
    public partial class ReferredDocumentType4 : EntityBase<ReferredDocumentType4>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CreditorReferenceType1Choice CdOrPrtryField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public CreditorReferenceType1Choice CdOrPrtry
        {
            get
            {
                return this.CdOrPrtryField;
            }
            set
            {
                this.CdOrPrtryField = value;
            }
        }
    }
    public partial class CreditorReferenceType1Choice : EntityBase<CreditorReferenceType1Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public enum DocumentType3Code
    {
        /// </Remarks>
        RADM,
        /// </Remarks>
        RPIN,
        /// </Remarks>
        FXDR,
        /// </Remarks>
        DISP,
        /// </Remarks>
        PUOR,
        /// </Remarks>
        SCOR,

        CINV,
    }
    public partial class Purpose2Choice : EntityBase<Purpose2Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public partial class CashAccount38 : EntityBase<CashAccount38>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericAccountIdentification1 IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericAccountIdentification1 Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class GenericAccountIdentification1 : EntityBase<GenericAccountIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class PartyIdentification135Name : EntityBase<PartyIdentification135Name>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }

    }
    public partial class PartyIdentification135Id : EntityBase<PartyIdentification135Id>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135IdChoice IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PartyIdentification135IdChoice Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class PartyIdentification135IdChoice : EntityBase<PartyIdentification135IdChoice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class Party38Choice : EntityBase<Party38Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationIdentification29 OrgIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public OrganisationIdentification29 OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }
    }
    public partial class OrganisationIdentification29 : EntityBase<OrganisationIdentification29>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericOrganisationIdentification1 OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericOrganisationIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class GenericOrganisationIdentification1 : EntityBase<GenericOrganisationIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationIdentificationSchemeName1Choice SchmeNmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OrganisationIdentificationSchemeName1Choice SchmeNm
        {
            get
            {
                return this.SchmeNmField;
            }
            set
            {
                this.SchmeNmField = value;
            }
        }
    }
    public partial class OrganisationIdentificationSchemeName1Choice : EntityBase<OrganisationIdentificationSchemeName1Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public partial class PaymentIdentification13 : EntityBase<PaymentIdentification13>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string InstrIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string EndToEndIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string TxIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string InstrId
        {
            get
            {
                return this.InstrIdField;
            }
            set
            {
                this.InstrIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string EndToEndId
        {
            get
            {
                return this.EndToEndIdField;
            }
            set
            {
                this.EndToEndIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string TxId
        {
            get
            {
                return this.TxIdField;
            }
            set
            {
                this.TxIdField = value;
            }
        }
    }
    public partial class PaymentTypeInformation28 : EntityBase<PaymentTypeInformation28>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CategoryPurpose1Choice CtgyPurpField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public CategoryPurpose1Choice CtgyPurp
        {
            get
            {
                return this.CtgyPurpField;
            }
            set
            {
                this.CtgyPurpField = value;
            }
        }

    }
    public partial class CategoryPurpose1Choice : EntityBase<CategoryPurpose1Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }

    }
    public partial class PartyIdentificationInitgPty : EntityBase<PartyIdentificationInitgPty>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentificationInitgPtyOrgId IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PartyIdentificationInitgPtyOrgId Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

    }
    public partial class PartyIdentificationInitgPtyOrgId : EntityBase<PartyIdentificationInitgPtyOrgId>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentificationInitgPtyOrgOther OrgIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PartyIdentificationInitgPtyOrgOther OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }
    }
    public partial class PartyIdentificationInitgPtyOrgOther : EntityBase<PartyIdentificationInitgPtyOrgOther>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentificationInitgPtyOrgOtherDetails OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PartyIdentificationInitgPtyOrgOtherDetails Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }

    public partial class PartyIdentificationInitgPtyOrgOtherDetails : EntityBase<PartyIdentificationInitgPtyOrgOtherDetails>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentificationInitgPtyOrgOtherDetailsSchema SchmeNmField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PartyIdentificationInitgPtyOrgOtherDetailsSchema SchmeNm
        {
            get
            {
                return this.SchmeNmField;
            }
            set
            {
                this.SchmeNmField = value;
            }
        }
    }
    public partial class PartyIdentificationInitgPtyOrgOtherDetailsSchema : EntityBase<PartyIdentificationInitgPtyOrgOtherDetailsSchema>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentification6 : EntityBase<BranchAndFinancialInstitutionIdentification6>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentificationGeneric FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BranchAndFinancialInstitutionIdentificationGeneric FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentificationGeneric : EntityBase<BranchAndFinancialInstitutionIdentificationGeneric>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }
    public partial class GenericIdentify : EntityBase<GenericIdentify>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class ActiveCurrencyAndAmount : EntityBase<ActiveCurrencyAndAmount>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyCode ccyField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string valueField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ActiveCurrencyCode Ccy
        {
            get
            {
                return this.ccyField;
            }
            set
            {
                this.ccyField = value;
            }
        }

        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }
    public enum ActiveCurrencyCode
    {

        /// <remarks/>
        RWF,

        /// <remarks/>
        USD,

        /// <remarks/>
        EUR,

        /// <remarks/>
        GBP,

        /// <remarks/>
        JPY,

        /// <remarks/>
        KES,

        /// <remarks/>
        UGX,

        /// <remarks/>
        TSH,
    }
    public enum ChargeBearerType1Code
    {
        DEBT,

        CRED,

        SHAR,

        SLEV
    }
    public enum AddressType2Code
    {
        /// <remarks/>
        ADDR,

        /// <remarks/>
        PBOX,

        /// <remarks/>
        HOME,

        /// <remarks/>
        BIZZ,

        /// <remarks/>
        MLTO,

        /// <remarks/>
        DLVY
    }
    #endregion

}

namespace OrionGate.ISO20022.CreditPaymentFeedBack_PNGACCPT//pacs.002.001.10
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.10", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }

    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FIToFIPaymentStatusReportV09 FIToFIPmtStsRptField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FIToFIPaymentStatusReportV09 FIToFIPmtStsRpt
        {
            get
            {
                return this.FIToFIPmtStsRptField;
            }
            set
            {
                this.FIToFIPmtStsRptField = value;
            }
        }
    }
    public partial class FIToFIPaymentStatusReportV09 : EntityBase<FIToFIPaymentStatusReportV09>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GroupHeader93 GrpHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentStatusReportData TxInfAndStsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GroupHeader93 GrpHdr
        {
            get
            {
                return this.GrpHdrField;
            }
            set
            {
                this.GrpHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PaymentStatusReportData TxInfAndSts
        {
            get
            {
                return this.TxInfAndStsField;
            }
            set
            {
                this.TxInfAndStsField = value;
            }
        }
    }
    public partial class GroupHeader93 : EntityBase<GroupHeader93>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }
    public partial class PaymentStatusReportData : EntityBase<PaymentStatusReportData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlInstrIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlEndToEndIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlTxIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string TxStsField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string OrgnlInstrId
        {
            get
            {
                return this.OrgnlInstrIdField;
            }
            set
            {
                this.OrgnlInstrIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string OrgnlEndToEndId
        {
            get
            {
                return this.OrgnlEndToEndIdField;
            }
            set
            {
                this.OrgnlEndToEndIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string OrgnlTxId
        {
            get
            {
                return this.OrgnlTxIdField;
            }
            set
            {
                this.OrgnlTxIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public string TxSts
        {
            get
            {
                return this.TxStsField;
            }
            set
            {
                this.TxStsField = value;
            }
        }
    }
    #endregion
}

namespace OrionGate.ISO20022.CreditPaymentFeedBack_REJECTED//pacs.002.001.10
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.10", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }

    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FIToFIPaymentStatusReportV09 FIToFIPmtStsRptField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FIToFIPaymentStatusReportV09 FIToFIPmtStsRpt
        {
            get
            {
                return this.FIToFIPmtStsRptField;
            }
            set
            {
                this.FIToFIPmtStsRptField = value;
            }
        }
    }
    public partial class FIToFIPaymentStatusReportV09 : EntityBase<FIToFIPaymentStatusReportV09>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GroupHeader93 GrpHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentStatusReportData TxInfAndStsField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GroupHeader93 GrpHdr
        {
            get
            {
                return this.GrpHdrField;
            }
            set
            {
                this.GrpHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PaymentStatusReportData TxInfAndSts
        {
            get
            {
                return this.TxInfAndStsField;
            }
            set
            {
                this.TxInfAndStsField = value;
            }
        }
    }
    public partial class GroupHeader93 : EntityBase<GroupHeader93>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }
    public partial class PaymentStatusReportData : EntityBase<PaymentStatusReportData>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string StsIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlEndToEndIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlTxIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string StsId
        {
            get
            {
                return this.StsIdField;
            }
            set
            {
                this.StsIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string OrgnlEndToEndId
        {
            get
            {
                return this.OrgnlEndToEndIdField;
            }
            set
            {
                this.OrgnlEndToEndIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string OrgnlTxId
        {
            get
            {
                return this.OrgnlTxIdField;
            }
            set
            {
                this.OrgnlTxIdField = value;
            }
        }

    }
    #endregion
}

namespace OrionGate.ISO20022.CreditPaymentreversal//Pacs.007.001.09: 
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BusinessMessageBody BusinessMessageBodyField;

        [System.Xml.Serialization.XmlElementAttribute("BusinessMessage", Order = 0)]
        public BusinessMessageBody BusinessMessageBody
        {
            get
            {
                return this.BusinessMessageBodyField;
            }
            set
            {
                this.BusinessMessageBodyField = value;
            }
        }
    }

    public partial class BusinessMessageBody : EntityBase<BusinessMessageBody>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.007.001.09", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdrSignature signatureField;
        [System.Xml.Serialization.XmlElementAttribute("ds:Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#", Order = 0)]
        public AppHdrSignature Signature
        {
            get
            {
                return this.signatureField;
            }
            set
            {
                this.signatureField = value;
            }
        }
    }
    public partial class AppHdrSignature : EntityBase<AppHdrSignature>
    {
    }
    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FIToFIPaymentReversalV10 FIToFIPmtRvslField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FIToFIPaymentReversalV10 FIToFIPmtRvsl
        {
            get
            {
                return this.FIToFIPmtRvslField;
            }
            set
            {
                this.FIToFIPmtRvslField = value;
            }
        }
    }
    public partial class FIToFIPaymentReversalV10 : EntityBase<FIToFIPaymentReversalV10>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GroupHeader89 GrpHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OriginalGroupHeader16 OrgnlGrpInfField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentTransaction119 TxInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GroupHeader89 GrpHdr
        {
            get
            {
                return this.GrpHdrField;
            }
            set
            {
                this.GrpHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OriginalGroupHeader16 OrgnlGrpInf
        {
            get
            {
                return this.OrgnlGrpInfField;
            }
            set
            {
                this.OrgnlGrpInfField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public PaymentTransaction119 TxInf
        {
            get
            {
                return this.TxInfField;
            }
            set
            {
                this.TxInfField = value;
            }
        }
    }
    public partial class GroupHeader89 : EntityBase<GroupHeader89>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private int NbOfTxsField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime IntrBkSttlmDtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private SettlementInstruction7 SttlmInfField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 InstgAgtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 InstdAgtField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public int NbOfTxs
        {
            get
            {
                return this.NbOfTxsField;
            }
            set
            {
                this.NbOfTxsField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date", Order = 3)]
        public DateTime IntrBkSttlmDt
        {
            get
            {
                return this.IntrBkSttlmDtField;
            }
            set
            {
                this.IntrBkSttlmDtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public SettlementInstruction7 SttlmInf
        {
            get
            {
                return this.SttlmInfField;
            }
            set
            {
                this.SttlmInfField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public BranchAndFinancialInstitutionIdentification6 InstgAgt
        {
            get
            {
                return this.InstgAgtField;
            }
            set
            {
                this.InstgAgtField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 6)]
        public BranchAndFinancialInstitutionIdentification6 InstdAgt
        {
            get
            {
                return this.InstdAgtField;
            }
            set
            {
                this.InstdAgtField = value;
            }
        }

    }
    public partial class SettlementInstruction7 : EntityBase<SettlementInstruction7>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private SettlementMethod1Code SttlmMtdField;
        public SettlementMethod1Code SttlmMtd
        {
            get
            {
                return this.SttlmMtdField;
            }
            set
            {
                this.SttlmMtdField = value;
            }
        }
    }
    public partial class OriginalGroupHeader16 : EntityBase<OriginalGroupHeader16>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlMsgIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlMsgNmIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime OrgnlCreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string OrgnlMsgId
        {
            get
            {
                return this.OrgnlMsgIdField;
            }
            set
            {
                this.OrgnlMsgIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string OrgnlMsgNmId
        {
            get
            {
                return this.OrgnlMsgNmIdField;
            }
            set
            {
                this.OrgnlMsgNmIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public DateTime OrgnlCreDtTm
        {
            get
            {
                return this.OrgnlCreDtTmField;
            }
            set
            {
                this.OrgnlCreDtTmField = value;
            }
        }
    }
    public enum SettlementMethod1Code
    {

        /// </summary>
        INDA,
        /// </summary>
        INGA,
        /// </summary>
        COVE,
        /// </summary>
        CLRG,
    }
    public partial class PaymentTransaction119 : EntityBase<PaymentTransaction119>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string RvslIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlEndToEndIdField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlTxIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyAndAmount RvsdIntrBkSttlmAmtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyAndAmount RvsdInstdAmtField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentReversalReason9 RvslRsnInfField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private OriginalTransactionReference31 OrgnlTxRefField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string RvslId
        {
            get
            {
                return this.RvslIdField;
            }
            set
            {
                this.RvslIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public string OrgnlEndToEndId
        {
            get
            {
                return this.OrgnlEndToEndIdField;
            }
            set
            {
                this.OrgnlEndToEndIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public string OrgnlTxId
        {
            get
            {
                return this.OrgnlTxIdField;
            }
            set
            {
                this.OrgnlTxIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 3)]
        public ActiveCurrencyAndAmount RvsdIntrBkSttlmAmt
        {
            get
            {
                return this.RvsdIntrBkSttlmAmtField;
            }
            set
            {
                this.RvsdIntrBkSttlmAmtField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 4)]
        public ActiveCurrencyAndAmount RvsdInstdAmt
        {
            get
            {
                return this.RvsdInstdAmtField;
            }
            set
            {
                this.RvsdInstdAmtField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 5)]
        public PaymentReversalReason9 RvslRsnInf
        {
            get
            {
                return this.RvslRsnInfField;
            }
            set
            {
                this.RvslRsnInfField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 6)]
        public OriginalTransactionReference31 OrgnlTxRef
        {
            get
            {
                return this.OrgnlTxRefField;
            }
            set
            {
                this.OrgnlTxRefField = value;
            }
        }

    }
    public partial class PaymentReversalReason9 : EntityBase<PaymentReversalReason9>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private PartyIdentification135 OrgtrField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ReversalReason4Choice RsnField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public PartyIdentification135 Orgtr
        {
            get
            {
                return this.OrgtrField;
            }
            set
            {
                this.OrgtrField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public ReversalReason4Choice Rsn
        {
            get
            {
                return this.RsnField;
            }
            set
            {
                this.RsnField = value;
            }
        }
    }
    public partial class PartyIdentification135 : EntityBase<PartyIdentification135>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string NmField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private Party38Choice IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Nm
        {
            get
            {
                return this.NmField;
            }
            set
            {
                this.NmField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public Party38Choice Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class Party38Choice : EntityBase<Party38Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private OrganisationIdentification29 OrgIdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public OrganisationIdentification29 OrgId
        {
            get
            {
                return this.OrgIdField;
            }
            set
            {
                this.OrgIdField = value;
            }
        }
    }
    public partial class OrganisationIdentification29 : EntityBase<OrganisationIdentification29>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }

    public partial class ReversalReason4Choice : EntityBase<ReversalReason4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string CdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Cd
        {
            get
            {
                return this.CdField;
            }
            set
            {
                this.CdField = value;
            }
        }


    }
    public partial class PaymentReversalReason9b : EntityBase<PaymentReversalReason9b>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private MandateRelatedData1Choice MndtRltdInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MandateRelatedData1Choice MndtRltdInf
        {
            get
            {
                return this.MndtRltdInfField;
            }
            set
            {
                this.MndtRltdInfField = value;
            }
        }
    }

    public partial class OriginalTransactionReference31 : EntityBase<OriginalTransactionReference31>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private MandateRelatedData1Choice MndtRltdInfField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private CashAccount38 DbtrAcctField;
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 DbtrAgtField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public MandateRelatedData1Choice MndtRltdInf
        {
            get
            {
                return this.MndtRltdInfField;
            }
            set
            {
                this.MndtRltdInfField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public CashAccount38 DbtrAcct
        {
            get
            {
                return this.DbtrAcctField;
            }
            set
            {
                this.DbtrAcctField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 2)]
        public BranchAndFinancialInstitutionIdentification6 DbtrAgt
        {
            get
            {
                return this.DbtrAgtField;
            }
            set
            {
                this.DbtrAgtField = value;
            }
        }
    }
    public partial class CashAccount38 : EntityBase<CashAccount38>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AccountIdentification4Choice IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public AccountIdentification4Choice Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class AccountIdentification4Choice : EntityBase<AccountIdentification4Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class MandateRelatedData1Choice : EntityBase<MandateRelatedData1Choice>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MndtIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MndtId
        {
            get
            {
                return this.MndtIdField;
            }
            set
            {
                this.MndtIdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentification6 : EntityBase<BranchAndFinancialInstitutionIdentification6>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentificationGeneric FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BranchAndFinancialInstitutionIdentificationGeneric FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentificationGeneric : EntityBase<BranchAndFinancialInstitutionIdentificationGeneric>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentify OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentify Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }

    }
    public partial class GenericIdentify : EntityBase<GenericIdentify>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }
    public partial class ActiveCurrencyAndAmount : EntityBase<ActiveCurrencyAndAmount>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private ActiveCurrencyCode ccyField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private string valueField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ActiveCurrencyCode Ccy
        {
            get
            {
                return this.ccyField;
            }
            set
            {
                this.ccyField = value;
            }
        }

        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }
    public enum ActiveCurrencyCode
    {

        /// <remarks/>
        RWF,

        /// <remarks/>
        USD,

        /// <remarks/>
        EUR,

        /// <remarks/>
        GBP,

        /// <remarks/>
        JPY,

        /// <remarks/>
        KES,

        /// <remarks/>
        UGX,

        /// <remarks/>
        TSH,
    }
    #endregion
}

namespace OrionGate.ISO20022.CreditCheckPaymentStatusRequest//pacs.028.001.03
{
    #region Base entity class
    public partial class EntityBase<T>
    {
        private static System.Xml.Serialization.XmlSerializer serializer;
        private static System.Xml.Serialization.XmlSerializer Serializer
        {
            get
            {
                if ((serializer == null))
                {
                    serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                }
                return serializer;
            }
        }
        #region Serialize/Deserialize
        /// <summary>
        /// Serializes current EntityBase object into an XML document
        /// </summary>
        /// <returns>string XML value</returns>
        public virtual string Serialize()
        {
            System.IO.StreamReader streamReader = null;
            System.IO.MemoryStream memoryStream = null;
            try
            {
                memoryStream = new System.IO.MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                streamReader = new System.IO.StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                if ((streamReader != null))
                {
                    streamReader.Dispose();
                }
                if ((memoryStream != null))
                {
                    memoryStream.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes workflow markup into an EntityBase object
        /// </summary>
        /// <param name="xml">string workflow markup to deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool Deserialize(string xml, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool Deserialize(string xml, out T obj)
        {
            System.Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static T Deserialize(string xml)
        {
            System.IO.StringReader stringReader = null;
            try
            {
                stringReader = new System.IO.StringReader(xml);

                return ((T)(Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader))));
            }
            finally
            {
                if ((stringReader != null))
                {
                    stringReader.Dispose();
                }
            }
        }

        /// <summary>
        /// Serializes current EntityBase object into file
        /// </summary>
        /// <param name="fileName">full path of outupt xml file</param>
        /// <param name="exception">output Exception value if failed</param>
        /// <returns>true if can serialize and save into file; otherwise, false</returns>
        public virtual bool SaveToFile(string fileName, out System.Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (System.Exception e)
            {
                exception = e;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            System.IO.StreamWriter streamWriter = null;
            try
            {
                string xmlString = Serialize();
                System.IO.FileInfo xmlFile = new System.IO.FileInfo(fileName);
                streamWriter = xmlFile.CreateText();
                streamWriter.WriteLine(xmlString);
                streamWriter.Close();
            }
            finally
            {
                if ((streamWriter != null))
                {
                    streamWriter.Dispose();
                }
            }
        }

        /// <summary>
        /// Deserializes xml markup from file into an EntityBase object
        /// </summary>
        /// <param name="fileName">string xml file to load and deserialize</param>
        /// <param name="obj">Output EntityBase object</param>
        /// <param name="exception">output Exception value if deserialize failed</param>
        /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
        public static bool LoadFromFile(string fileName, out T obj, out System.Exception exception)
        {
            exception = null;
            obj = default(T);
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (System.Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out T obj)
        {
            System.Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static T LoadFromFile(string fileName)
        {
            System.IO.FileStream file = null;
            System.IO.StreamReader sr = null;
            try
            {
                file = new System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new System.IO.StreamReader(file);
                string xmlString = sr.ReadToEnd();
                sr.Close();
                file.Close();
                return Deserialize(xmlString);
            }
            finally
            {
                if ((file != null))
                {
                    file.Dispose();
                }
                if ((sr != null))
                {
                    sr.Dispose();
                }
            }
        }
        #endregion

        #region Clone method
        /// <summary>
        /// Create a clone of this T object
        /// </summary>
        public virtual T Clone()
        {
            return ((T)(this.MemberwiseClone()));
        }
        #endregion
    }
    #endregion

    #region Business Message

    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Xml", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class BusinessMessage : EntityBase<BusinessMessage>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private AppHdr BodyAppHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private Document BodyDocumentField;

        [System.Xml.Serialization.XmlElementAttribute("AppHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:head.001.001.01", Order = 0)]
        public AppHdr BodyAppHdr
        {
            get
            {
                return this.BodyAppHdrField;
            }
            set
            {
                this.BodyAppHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.028.001.03", Order = 1)]
        public Document BodyDocument
        {
            get
            {
                return this.BodyDocumentField;
            }
            set
            {
                this.BodyDocumentField = value;
            }
        }

    }
    #endregion

    #region AppHdr
    public partial class AppHdr : EntityBase<AppHdr>
    {

    }

    #endregion

    #region Document 
    public partial class Document : EntityBase<Document>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private FIToFIPaymentStatusRequestV04 FIToFIPmtStsReqField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public FIToFIPaymentStatusRequestV04 FIToFIPmtStsReq
        {
            get
            {
                return this.FIToFIPmtStsReqField;
            }
            set
            {
                this.FIToFIPmtStsReqField = value;
            }
        }
    }
    public partial class FIToFIPaymentStatusRequestV04 : EntityBase<FIToFIPaymentStatusRequestV04>
    {

        [EditorBrowsable(EditorBrowsableState.Never)]
        private GroupHeader91 GrpHdrField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private PaymentTransaction121 TxInfField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GroupHeader91 GrpHdr
        {
            get
            {
                return this.GrpHdrField;
            }
            set
            {
                this.GrpHdrField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public PaymentTransaction121 TxInf
        {
            get
            {
                return this.TxInfField;
            }
            set
            {
                this.TxInfField = value;
            }
        }
    }
    public partial class GroupHeader91 : EntityBase<GroupHeader91>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string MsgIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private DateTime CreDtTmField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string MsgId
        {
            get
            {
                return this.MsgIdField;
            }
            set
            {
                this.MsgIdField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public DateTime CreDtTm
        {
            get
            {
                return this.CreDtTmField;
            }
            set
            {
                this.CreDtTmField = value;
            }
        }
    }
    public partial class PaymentTransaction121 : EntityBase<PaymentTransaction121>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string OrgnlEndToEndIdField;

        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentification6 InstgAgtField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string OrgnlEndToEndId
        {
            get
            {
                return this.OrgnlEndToEndIdField;
            }
            set
            {
                this.OrgnlEndToEndIdField = value;
            }
        }
        [System.Xml.Serialization.XmlElementAttribute(Order = 1)]
        public BranchAndFinancialInstitutionIdentification6 InstgAgt
        {
            get
            {
                return this.InstgAgtField;
            }
            set
            {
                this.InstgAgtField = value;
            }
        }

    }
    public partial class BranchAndFinancialInstitutionIdentification6 : EntityBase<BranchAndFinancialInstitutionIdentification6>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private BranchAndFinancialInstitutionIdentificationGeneric FinInstnIdField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public BranchAndFinancialInstitutionIdentificationGeneric FinInstnId
        {
            get
            {
                return this.FinInstnIdField;
            }
            set
            {
                this.FinInstnIdField = value;
            }
        }
    }
    public partial class BranchAndFinancialInstitutionIdentificationGeneric : EntityBase<BranchAndFinancialInstitutionIdentificationGeneric>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private GenericIdentification1 OthrField;

        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public GenericIdentification1 Othr
        {
            get
            {
                return this.OthrField;
            }
            set
            {
                this.OthrField = value;
            }
        }
    }
    public partial class GenericIdentification1 : EntityBase<GenericIdentification1>
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        private string IdField;
        [System.Xml.Serialization.XmlElementAttribute(Order = 0)]
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }
    }

    #endregion
}
