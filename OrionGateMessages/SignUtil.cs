//using java.io;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;


namespace OrionGate.ISO20022.Messages
{

    public class SignUtil
    {
        //public static string msgType = "";         
        public static void SignXmlDoc(XmlDocument doc, string messageType, string certFile, string certPass)
        {
            X509Certificate2 cert = ReadCertFile(certFile, certPass);
            if (cert == null)
                throw new Exception("Certificate File Not Found!");
            //msgType = messageType;
            string keyInfoId = Guid.NewGuid().ToString();// 38c9b91d - 5101 - 467a - b45c - 334f1164eb7d
            string headerId = "header-001";//not change
            string docId = messageType;//not change
            var ns = new XmlNamespaceManager(doc.NameTable);

            SignedXmlWithId signedXml = new SignedXmlWithId(doc);
            if (cert.PrivateKey == null)
                throw new Exception("Invalid certificate!");

            // 3. Setup signature
            signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;

            //signedXml.SigningKey = cert.PrivateKey;

            // the lines below only required for RSA-SHA256 signatures, 
            // for RSA-SHA1 comment them and instead uncomment the line above
            //--------------------------------------------------------
            //CspParameters cspParams = new CspParameters();
            //RSACryptoServiceProvider key = new RSACryptoServiceProvider(cspParams);
            //CspParameters cspParams = new CspParameters();            
            RSACryptoServiceProvider key = new RSACryptoServiceProvider();
            key.FromXmlString(cert.PrivateKey.ToXmlString(true));
            //For Linux 
            //using (RSA key = RSA.Create())
            //{
            //    signedXml.SigningKey = key;

            // Continue with the rest of your signing logic...


            //-------------------------------------------------------
            //RSACryptoServiceProvider key = KeyUtil.OpenKeyFile(certFile, certKey);
            //-------------------------------------------------------
            signedXml.SigningKey = key;

            // 4. Prepare KeyInfo
            var keyS = (RSA)cert.PublicKey.Key;
            KeyInfo keyInfo = new KeyInfo();
            RSAKeyValue keyInfoData2 = new RSAKeyValue();
            keyInfoData2.Key = keyS;// (RSA)cert.PrivateKey;
            keyInfo.AddClause(keyInfoData2);
            keyInfo.AddClause(new KeyInfoX509Data(cert));
            keyInfo.Id = keyInfoId;
            signedXml.KeyInfo = keyInfo;

            //----- ================ Add References ========================
            var refDigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
            XmlDsigExcC14NTransform env = new XmlDsigExcC14NTransform();

            //---- Add REF 1 (KEY)
            Reference ref1 = new Reference();
            ref1.Uri = "#" + keyInfoId;
            ref1.AddTransform(env);
            ref1.DigestMethod = refDigestMethod;
            signedXml.AddReference(ref1);

            //---- Add REF 2 (BAH)
            Reference ref2 = new Reference();
            ref2.Uri = "#" + headerId;
            ref2.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            ref2.AddTransform(env);
            ref2.DigestMethod = refDigestMethod;
            signedXml.AddReference(ref2);

            //---- Add REF 3 (DOC)
            Reference ref3 = new Reference();
            ref3.Uri = "#" + docId;
            ref3.AddTransform(env);
            ref3.DigestMethod = refDigestMethod;
            signedXml.AddReference(ref3);

            signedXml.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";
            signedXml.ComputeSignature();

            XmlElement signature = signedXml.GetXml();

            //============================================================
            SetPrefix("ds", signature, true);
            signedXml.LoadXml(signature);
            signedXml.SignedInfo.References.Clear();
            signedXml.ComputeSignature();
            string recomputedSignature = Convert.ToBase64String(signedXml.SignatureValue);
            ReplaceSignature(signature, recomputedSignature);
            //============================================================

            foreach (XmlNode node in signature.SelectNodes("descendant-or-self::*[namespace-uri()='http://www.w3.org/2000/09/xmldsig#']"))
            {
                node.Prefix = "ds";
                //--- Split long data to 76 characters
                string[] splitNodes = new string[] { "ds:SignatureValue", "ds:Modulus", "ds:X509Certificate" };
                if (splitNodes.Contains(node.Name))
                {
                    var oldValue = node.InnerText;

                    if (oldValue.Length > 76)
                    {
                        var sb = new StringBuilder();

                        var indx = 0;
                        bool split = true;
                        while (split)
                        {
                            if ((indx + 76) >= oldValue.Length)
                            {
                                split = false;
                                sb.Append(oldValue.Substring(indx));
                            }
                            else
                            {
                                sb.AppendLine(oldValue.Substring(indx, 76));
                                indx += 76;
                            }
                        }

                        node.InnerText = sb.ToString();
                    }
                }

                var attr = node.Attributes["URI"];
                if (attr != null)
                {
                    if (attr.Value == "#header-001")//Ref 2
                    {
                        attr.Value = "";
                    }
                    else if (attr.Value == "#" + messageType)//Ref3
                    {
                        node.Attributes.Remove(attr);
                    }
                }
            }

            //----============= Append signature ================

            ns.AddNamespace("ns", "urn:iso:std:iso:20022:tech:xsd:head.001.001.01");
            var myHeader = doc.SelectSingleNode("/BusinessMessage/ns:AppHdr", ns);
            if (myHeader == null)
                throw new Exception("Invalid xml document!");

            myHeader.AppendChild(doc.ImportNode(signature, true));

        }

        public static XmlElement CreateDataContent(XmlDocument doc, string id)
        {
            string sPrefix = "xades";
            string sNamespace = "http://uri.etsi.org/01903/v1.3.2#";
            XmlElement dataContent = doc.CreateElement(sPrefix, "root", sNamespace);
            XmlElement qProp = doc.CreateElement(sPrefix, "QualifyingProperties", sNamespace);
            XmlElement signedProp = doc.CreateElement(sPrefix, "SignedProperties", sNamespace);
            signedProp.SetAttribute("Id", id);
            XmlElement signProp = doc.CreateElement(sPrefix, "SignedSignatureProperties", sNamespace);

            XmlElement signingTime = doc.CreateElement(sPrefix, "SigningTime", sNamespace);
            signingTime.InnerText = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:sszz");

            signProp.AppendChild(signingTime);
            signedProp.AppendChild(signProp);
            qProp.AppendChild(signedProp);
            dataContent.AppendChild(qProp);

            return dataContent;
        }

        public static X509Certificate2 ReadCertFileOriginal(string certFile, string certPass)
        {
            CryptoConfig.AddAlgorithm(typeof(RsaPkCs1Sha256SignatureDescription), @"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256");


            X509Certificate2 x509 = new X509Certificate2(certFile, certPass, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

            var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadOnly);

            return x509;
        }
        public static X509Certificate2 ReadCertFile(string certFile, string certPass)
        {
            //CryptoConfig.AddAlgorithm(typeof(RsaPkCs1Sha256SignatureDescription), @"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256");           


            //X509Certificate2 x509 = new X509Certificate2(certFile, certPass, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

            //var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            //store.Open(OpenFlags.ReadOnly);
            CryptoConfig.AddAlgorithm(typeof(RsaPkCs1Sha256SignatureDescription), @"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256");

            X509Certificate2 x509 = new X509Certificate2(certFile, certPass, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

            return x509;
        }
        public static X509Certificate2 ReadCertFile(string certFile)
        {
            //------ Read .cer file
            X509Certificate2 x509 = new X509Certificate2(X509Certificate.CreateFromCertFile(certFile));

            return x509;
        }



        private static void SetPrefix(string prefix, XmlNode node, bool removeUri = false)
        {
            node.Prefix = prefix;
            foreach (XmlNode n in node.ChildNodes)
            {
                SetPrefix(prefix, n, removeUri);

                if (removeUri)
                {
                    var attr = node.Attributes["URI"];
                    if (attr != null)
                    {
                        if (attr.Value == "#header-001")
                        {
                            attr.Value = "";
                        }
                        else if (attr.Value != "" && attr.Value.Length < 30)//== "#" + msgType --Only GUID can go beyond 30 characters --Added by Jean Claude on 03-01-2022: Since this method is called in multithreading, we need to avoid using msgType variable as the value is being changed by another thread
                        {
                            node.Attributes.Remove(attr);
                        }
                    }
                }
            }
        }

        private static void ReplaceSignature(XmlElement signature, string newValue)
        {
            if (signature == null) throw new ArgumentNullException(nameof(signature));
            if (signature.OwnerDocument == null) throw new ArgumentException("No owner document", nameof(signature));

            XmlNamespaceManager nsm = new XmlNamespaceManager(signature.OwnerDocument.NameTable);
            nsm.AddNamespace("ds", SignedXml.XmlDsigNamespaceUrl);

            XmlNode signatureValue = signature.SelectSingleNode("ds:SignatureValue", nsm);
            if (signatureValue == null)
                throw new Exception("Signature does not contain 'ds:SignatureValue'");

            signatureValue.InnerXml = newValue;
        }

        public static void VerifyXml(XmlDocument Doc)
        {

            XmlNodeList nodeList = Doc.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#");

            if (nodeList.Count <= 0)
            {
                throw new CryptographicException("Verification failed: No Signature was found in the document.");
            }

            var i = 0;
            foreach (XmlElement element in nodeList)
            {
                i++;
                SignedXml signedXml = new SignedXml(Doc);
                signedXml.LoadXml(element);


                Console.WriteLine("Checking signature for" + element.ParentNode.Name + ". Is Valid: " + signedXml.CheckSignature());
            }
        }

    }


    public class SignedXmlWithId : SignedXml
    {
        public SignedXmlWithId(XmlDocument xml) : base(xml)
        {
        }

        public SignedXmlWithId(XmlElement xmlElement) : base(xmlElement) { }

        public override XmlElement GetIdElement(XmlDocument doc, string id)
        {
            if (id.EndsWith("signedprops"))
            {
                return SignUtil.CreateDataContent(doc, id);
            }
            else if (id == "header-001")
            {
                var ns = new XmlNamespaceManager(doc.NameTable);
                ns.AddNamespace("ns", "urn:iso:std:iso:20022:tech:xsd:head.001.001.01");
                var element = doc.SelectSingleNode("/BusinessMessage/ns:AppHdr", ns) as XmlElement;

                return element;
            }
            else if (id == "acmt.007.001.02" || id == "pacs.008.001.08" || id == "pacs.002.001.10" || id == "pacs.028.001.03" || id == "camt.003.001.07" || id == "acmt.003.001.07" || id == "acmt.019.001.03")
            {
                var ns = new XmlNamespaceManager(doc.NameTable);
                string nameSpace = "urn:iso:std:iso:20022:tech:xsd:" + id;
                ns.AddNamespace("ns", nameSpace);
                var element = doc.SelectSingleNode("/BusinessMessage/ns:Document", ns) as XmlElement;

                return element;
            }
            else
            {
                if (string.Compare(id, this.KeyInfo.Id, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    var keyXml = this.KeyInfo.GetXml();
                    SetElementPrefix(keyXml, "ds");
                    foreach (XmlNode node in keyXml.SelectNodes("descendant-or-self::*[namespace-uri()='http://www.w3.org/2000/09/xmldsig#']"))
                    {
                        //node.Prefix = "ds";
                        //--- Split long data to 76 characters
                        string[] splitNodes = new string[] { "ds:Modulus", "ds:X509Certificate" };
                        if (splitNodes.Contains(node.Name))
                        {
                            var oldValue = node.InnerText;

                            if (oldValue.Length > 76)
                            {
                                var sb = new StringBuilder();

                                var indx = 0;
                                bool split = true;
                                while (split)
                                {
                                    if ((indx + 76) >= oldValue.Length)
                                    {
                                        split = false;
                                        sb.Append(oldValue.Substring(indx));
                                    }
                                    else
                                    {
                                        sb.AppendLine(oldValue.Substring(indx, 76));
                                        indx += 76;
                                    }
                                }

                                node.InnerText = sb.ToString();
                            }
                        }
                    }

                    return keyXml;
                }
                else
                    return base.GetIdElement(doc, id);
            }
        }

        private void SetElementPrefix(XmlElement element, string prefix)
        {
            element.Prefix = prefix;

            foreach (var child in element.ChildNodes)
            {
                if (child is XmlElement)
                    SetElementPrefix(child as XmlElement, prefix);
            }
        }

    }

    public class RsaPkCs1Sha256SignatureDescription : SignatureDescription
    {
        public RsaPkCs1Sha256SignatureDescription()
        {
            KeyAlgorithm = "System.Security.Cryptography.RSACryptoServiceProvider";
            DigestAlgorithm = "System.Security.Cryptography.SHA256Managed";
            FormatterAlgorithm = "System.Security.Cryptography.RSAPKCS1SignatureFormatter";
            DeformatterAlgorithm = "System.Security.Cryptography.RSAPKCS1SignatureDeformatter";
        }

        public override AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
        {
            var asymmetricSignatureDeformatter = (AsymmetricSignatureDeformatter)CryptoConfig.CreateFromName(DeformatterAlgorithm);
            asymmetricSignatureDeformatter.SetKey(key);
            asymmetricSignatureDeformatter.SetHashAlgorithm("SHA256");
            return asymmetricSignatureDeformatter;
        }
    }

}

