using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using System.Configuration;

namespace eManavSampada
{
    public class RestAuthorizationManager : ServiceAuthorizationManager
    {
        protected static string GetCustomSetting(string Section, string Setting)
        {
            var config = ConfigurationManager.GetSection(Section);

            if (config != null)
                return ((ClientSettingsSection)config).Settings.Get(Setting).Value.ValueXml.InnerText;

            return string.Empty;
        }

        protected override bool CheckAccessCore(OperationContext operationContext)
        {
            var authHeader = WebOperationContext.Current.IncomingRequest.Headers["Authorization"];

            if ((authHeader != null) && (authHeader != string.Empty))
            {
                //RoRSecurity ObjDec = new RoRSecurity();
                //var dec = ObjDec.OpenSSLDecrypt(authHeader.Substring(6), "avsdcdmaueohgmphi");
                //ObjDec = null;

                var dec = authHeader.Substring(6);

                var svcCredentials = System.Text.ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(dec)).Split(':');

                var user = new
                {
                    Name = svcCredentials[0],
                    Password = svcCredentials[1]
                };
                if ((user.Name == Convert.ToString(GetCustomSetting("applicationSettings/eManavSampada.Properties.Settings", "UserName"))
                    && user.Password == Convert.ToString(GetCustomSetting("applicationSettings/eManavSampada.Properties.Settings", "WSAccessCode"))))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                WebOperationContext.Current.OutgoingResponse.Headers.Add("WWW-Authenticate: Basic realm=\"MyWCFService\"");
                throw new WebFaultException(HttpStatusCode.Unauthorized);
            }
        }
    }
}