using SharedLayer.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace RepositoryLayer.Services
{
    // Client for the MOI Emirates ID service (نظام الهوية) — SOAP operation GetEmiratesIdDataNew.
    // Same call as SecuritySystem's MoiService. Credentials come only from Web.config appSettings:
    //   MOI:Url, MOI:Username, MOI:Password, MOI:Channel
    public class MoiService
    {
        private readonly string _url;
        private readonly string _username;
        private readonly string _password;
        private readonly string _channel;

        public MoiService()
        {
            _url = ConfigurationManager.AppSettings["MOI:Url"];
            _username = ConfigurationManager.AppSettings["MOI:Username"];
            _password = ConfigurationManager.AppSettings["MOI:Password"];
            _channel = ConfigurationManager.AppSettings["MOI:Channel"];
        }

        public async Task<MoiPersonDTO> GetEmiratesIdDataAsync(string emiratesId)
        {
            if (string.IsNullOrWhiteSpace(emiratesId))
                throw new ArgumentException("Emirates ID is required.", nameof(emiratesId));

            if (string.IsNullOrWhiteSpace(_url) || string.IsNullOrWhiteSpace(_username) ||
                string.IsNullOrWhiteSpace(_password) || string.IsNullOrWhiteSpace(_channel))
                throw new InvalidOperationException("MOI service is not configured (MOI:Url / MOI:Username / MOI:Password / MOI:Channel).");

            var responseXml = await SendSoapRequestAsync(BuildSoapEnvelope(emiratesId));
            return ParseResponse(responseXml);
        }

        private string BuildSoapEnvelope(string emiratesId)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:moi=""http://moi.gov.ae"">
  <soapenv:Header>
    <moi:MOISecurityHeader>
      <username>{SecurityElement.Escape(_username)}</username>
      <password>{SecurityElement.Escape(_password)}</password>
      <channel>{SecurityElement.Escape(_channel)}</channel>
    </moi:MOISecurityHeader>
  </soapenv:Header>
  <soapenv:Body>
    <moi:GetEmiratesIdDataNew>
      <emirateId>{SecurityElement.Escape(emiratesId)}</emirateId>
    </moi:GetEmiratesIdDataNew>
  </soapenv:Body>
</soapenv:Envelope>";
        }

        private async Task<string> SendSoapRequestAsync(string soapEnvelope)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            var request = (HttpWebRequest)WebRequest.Create(_url);
            request.Method = "POST";
            request.ContentType = "text/xml; charset=utf-8";
            request.Headers.Add("SOAPAction", "\"\"");
            request.Timeout = 30000;

            var bytes = Encoding.UTF8.GetBytes(soapEnvelope);
            request.ContentLength = bytes.Length;

            using (var stream = await request.GetRequestStreamAsync())
            {
                await stream.WriteAsync(bytes, 0, bytes.Length);
            }

            try
            {
                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return await reader.ReadToEndAsync();
                }
            }
            catch (WebException wex) when (wex.Response != null)
            {
                using (var reader = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                {
                    throw new Exception("MOI service error: " + await reader.ReadToEndAsync(), wex);
                }
            }
        }

        private MoiPersonDTO ParseResponse(string xml)
        {
            var doc = new XmlDocument();
            doc.LoadXml(xml);

            var nsMgr = new XmlNamespaceManager(doc.NameTable);
            nsMgr.AddNamespace("ns2", "http://moi.gov.ae");

            var errorNode = doc.SelectSingleNode("//ns2:MOIErrorHeader", nsMgr);
            if (errorNode != null && !string.IsNullOrWhiteSpace(errorNode.InnerText))
                throw new Exception("MOI returned error: " + errorNode.InnerText);

            var userNode = doc.SelectSingleNode("//User");
            if (userNode == null)
                return null;   // no record for this ID

            DateTime? dob = DateTime.TryParse(GetValue(userNode, "dateOfBirth"), out var d) ? d : (DateTime?)null;
            DateTime? expiry = DateTime.TryParse(GetValue(userNode, "emiratesExpiryDate"), out var e) ? e : (DateTime?)null;

            return new MoiPersonDTO
            {
                EmirateId = GetValue(userNode, "emirateId"),
                UnifiedId = GetValue(userNode, "unifiedId"),
                NameAr = GetValue(userNode, "nameAr"),
                NameEn = GetValue(userNode, "nameEn"),
                CountryCode = GetValue(userNode, "countryCode"),
                NationalityAr = MapNationality(GetValue(userNode, "countryCode")),
                DateOfBirth = dob,
                IsInsideCountry = GetValue(userNode, "isInsideCountry") == "1",
                EmiratesExpiryDate = expiry,
                Mobiles = new List<string>
                {
                    GetValue(userNode, "udbMobileNo1"), GetValue(userNode, "udbMobileNo2"), GetValue(userNode, "udbMobileNo3"),
                    GetValue(userNode, "udbMobileNo4"), GetValue(userNode, "udbMobileNo5")
                }.Where(m => !string.IsNullOrWhiteSpace(m)).ToList()
            };
        }

        // MOI nationality codes → Arabic name used in this system. Unknown codes return null (entered manually).
        private static readonly Dictionary<string, string> NationalityByCode = new Dictionary<string, string>
        {
            { "101", "الامارات" }
        };

        private static string MapNationality(string code)
        {
            return !string.IsNullOrWhiteSpace(code) && NationalityByCode.TryGetValue(code.Trim(), out var name) ? name : null;
        }

        private static string GetValue(XmlNode parent, string name)
        {
            return parent.SelectSingleNode(name)?.InnerText?.Trim();
        }
    }
}
