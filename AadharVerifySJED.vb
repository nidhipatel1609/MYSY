Imports System.Net
Imports System.IO
Imports System.Xml
Imports System.Security.Cryptography.X509Certificates
Imports System.Net.Security
Imports System.Collections
Imports System.Globalization





Public Class AadharVerifySJED
    Inherits System.Web.UI.Page
    Private root As XmlElement
    Private verify As AadharVerifySJED
    Private encript As cAesManaged
    Dim auanum As String
    Dim aadhres As String
  

    Public Function Aadharverify(ByRef xml As String)
        Dim byt As Byte() = (New System.Text.ASCIIEncoding()).GetBytes(xml)

        Dim httprespons As WebResponse
        Dim httprequest As WebRequest
        Dim httpaadhurl As String = ConfigurationManager.AppSettings("httpaadhurl").ToString
        httprequest = HttpWebRequest.Create(httpaadhurl.ToString)
        Console.WriteLine("request aadhar verify")
        httprequest.Method = "Post"
        ' httprequest.Timeout = System.Threading.Timeout.Infinite
        httprequest.Timeout = 90000
        httprequest.ContentType = "application/xml"
        httprequest.ContentLength = byt.Length
        ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)
        httprequest.GetRequestStream.Write(byt, 0, byt.Length)



        httprespons = httprequest.GetResponse()
        Console.WriteLine("Response aadharverify")


        Using sr As New StreamReader(httprespons.GetResponseStream())
            xml = sr.ReadToEnd()
            sr.Close()
        End Using

        Dim xmldoc As New XmlDocument()
        xmldoc.PreserveWhitespace = False
        xmldoc.LoadXml(xml)
        '  xmldoc.DocumentElement.WriteTo(aadhres)

        root = xmldoc.DocumentElement
        Dim SubAUAtransId As String
        Dim Ret As String
        Dim ResponseCode As String
        Dim ResponseTs As String

        SubAUAtransId = root.GetElementsByTagName("SubAUAtransId")(0).InnerText
        Ret = root.GetElementsByTagName("Ret")(0).InnerText.ToString.ToUpper
        If Ret = "Y" Then
            ResponseCode = ""
        Else
            ResponseCode = root.GetElementsByTagName("ResponseCode")(0).InnerText
        End If
        Dim matches = root.GetElementsByTagName("ResponseTs")
        If matches.Count > 0 Then

            ResponseTs = root.GetElementsByTagName("ResponseTs")(0).InnerText
        Else

            ResponseTs = ""
        End If



        'If xml = "n" Then
        '    xml = root.GetElementsByTagName("ResponseCode")(0).InnerText.ToString
        'Else

        'End If


        Return SubAUAtransId + "~!~" + Ret + "~!~" + ResponseCode + "~!~" + ResponseTs
    End Function
    'Public Function verifyAadhar(ByVal Uid As String, ByVal Fullname As String, ByVal Gender As String)
    '    Dim xml As String
    '    Dim data As String
    '    verify = New AadharVerifySJED
    '    encript = New cAesManaged
    '    Dim Transactionid As String = String.Empty
    '    Dim ObjRandam As New Random
    '    Uid = Uid.Trim


    '    Console.WriteLine(Uid)
    '    Dim byt2 As Byte() = System.Text.Encoding.UTF8.GetBytes(Uid)
    '    Uid = Convert.ToBase64String(byt2)

    '    Dim culture As IFormatProvider = New CultureInfo("en-US", True)

    '    Dim TodayDateTime As String = Convert.ToString(DateTime.Today.ToString("yyyyMMdd"))
    '    Dim RandamNumber As Integer = ObjRandam.Next(99999999, 999999999)
    '    Transactionid = "AuthDemoClient:" + TodayDateTime + Convert.ToString(RandamNumber)
    '    TodayDateTime = Convert.ToString(DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))

    '    Dim ms As String '= My.Settings.AadharMatchType.ToString
    '    Dim mv As String '= My.Settings.AadharMatchPer
    '    ms = "E"
    '    mv = "100"
    '    If ms = "E" Then
    '        mv = "100"
    '    End If

    '    data = "<Pid ts=""" & TodayDateTime & """ ver=""2.0"" >" &
    '                              "<Demo>" &
    '                                  "<Pi ms=""" & ms & """ mv=""" & mv & """ name=""" & Fullname.Trim & """  gender=""" & Gender & """ />" &
    '                              "</Demo>" &
    '                              "</Pid>"


    '    Dim byt As Byte() = UTF8Encoding.UTF8.GetBytes(data)
    '    Dim bytSession As Byte() = cAesManaged.GeneratedSessionKey()
    '    Dim bytEncData As Byte() = cAesManaged.encryptUsingSessionKey(bytSession, byt, DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))
    '    Dim hash As Byte() = cAesManaged.SHA256(byt)
    '    hash = cAesManaged.encryptUsingSessionKey_HMAC(bytSession, hash, DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))

    '    Dim certtype As String
    '    certtype = ConfigurationManager.AppSettings("certtype").ToString
    '    If certtype = "production" Then
    '        bytSession = cAesManaged.EncryptUsingPublicKey(bytSession, HttpContext.Current.Server.MapPath("uidai_auth_prod.cer"))
    '    Else
    '        bytSession = cAesManaged.EncryptUsingPublicKey(bytSession, HttpContext.Current.Server.MapPath("uidai_auth_encrypt_preprod.cer"))
    '    End If



    '    Dim DeviceId As String = My.Settings.AadharDeviceId
    '    Dim SubAUACode As String = My.Settings.AadharSubAUACode

    '    Dim test As String

    '    If certtype = "production" Then
    '        test = cAesManaged.GetCertificateExpiaryDate(HttpContext.Current.Server.MapPath("uidai_auth_prod.cer"))
    '    Else
    '        test = cAesManaged.GetCertificateExpiaryDate(HttpContext.Current.Server.MapPath("uidai_auth_encrypt_preprod.cer"))
    '    End If



    '    Dim oDate As DateTime = Convert.ToDateTime(test)
    '    Dim ExpiryDate As String = oDate.Year & oDate.Month & oDate.Day

    '    DeviceId = ConfigurationManager.AppSettings("DeviceId").ToString
    '    SubAUACode = ConfigurationManager.AppSettings("SubAUACode").ToString




    '    xml = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
    '    "<Auth xmlns=""" + ConfigurationManager.AppSettings("aadhurl").ToString + """>" &
    '    "<Txn>" & Transactionid & "</Txn>" &
    '    "<Ver>2.0</Ver>" &
    '    "<SubAUACode>" & SubAUACode & "</SubAUACode>" &
    '    "<ReqType>demo</ReqType>" &
    '    "<DeviceId>" & DeviceId & "</DeviceId>" &
    '    "<UID>" & Uid & "</UID>" &
    '    "<Uses pi=""y"" pa=""n"" pfa=""n"" bio=""n"" pin=""n"" otp=""n""/>" &
    '    "<Meta udc=""PrivateEDU02"" rdsId="""" rdsVer="""" dc="""" dpId="""" mi="""" mc=""""/>" &
    '    "<Skey ci=""" & ExpiryDate & """>" & Convert.ToBase64String(bytSession) & "</Skey>" &
    '    "<Data type=""X"">" & Convert.ToBase64String(bytEncData) &
    '    "</Data>" &
    '    "<Hmac>" & Convert.ToBase64String(hash) &
    '    "</Hmac>" &
    '    "<Rc>Y</Rc>" &
    '    "</Auth>"

    '    Console.WriteLine("xml : " + xml)
    '    Return Aadharverify(xml)

    'End Function





    Public Function verifyAadhar(ByVal Uid As String, ByVal Fullname As String, ByVal Gender As String)
        Dim xml As String
        Dim data As String
        verify = New AadharVerifySJED
        encript = New cAesManaged
        Dim Transactionid As String = String.Empty
        Dim ObjRandam As New Random
        Uid = Uid.Trim



        Dim byt2 As Byte() = System.Text.Encoding.UTF8.GetBytes(Uid)
        Uid = Convert.ToBase64String(byt2)

        Dim culture As IFormatProvider = New CultureInfo("en-US", True)

        Dim TodayDateTime As String = Convert.ToString(DateTime.Today.ToString("yyyyMMdd"))
        Dim RandamNumber As Integer = ObjRandam.Next(99999999, 999999999)
        Transactionid = "AuthDemoClient:" + TodayDateTime + Convert.ToString(RandamNumber)
        TodayDateTime = Convert.ToString(DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))

        Dim ms As String '= My.Settings.AadharMatchType.ToString
        Dim mv As String '= My.Settings.AadharMatchPer
        ms = "E"
        mv = "100"
        If ms = "E" Then
            mv = "100"
        End If

        data = "<Pid ts=""" & TodayDateTime & """ ver=""2.0""  wadh= """">" &
                                  "<Demo lang="""">" &
                                      "<Pi ms=""" & ms & """ mv=""" & mv & """ name=""" & Fullname.Trim & """  gender=""" & Gender & """ />" &
                                  "</Demo>" &
                                  "</Pid>"






        Dim byt As Byte() = UTF8Encoding.UTF8.GetBytes(data)
        Dim bytSession As Byte() = cAesManaged.GeneratedSessionKey()
        Dim bytEncData As Byte() = cAesManaged.encryptUsingSessionKey(bytSession, byt, DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))
        Dim hash As Byte() = cAesManaged.SHA256(byt)
        hash = cAesManaged.encryptUsingSessionKey_HMAC(bytSession, hash, DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))
        Dim hash1 As String = Convert.ToBase64String(hash)

        bytSession = cAesManaged.EncryptUsingPublicKey(bytSession, HttpContext.Current.Server.MapPath("uidai_auth_prod.cer"))

        Dim DeviceId As String = My.Settings.AadharDeviceId
        Dim SubAUACode As String = My.Settings.AadharSubAUACode



        Dim test As String = cAesManaged.GetCertificateExpiaryDate(HttpContext.Current.Server.MapPath("uidai_auth_prod.cer"))


        Dim oDate As DateTime = test
        'Dim ExpiryDate As String = oDate.Year & oDate.Month & oDate.Day
        Dim ExpiryDate As String = "20250923"

        DeviceId = "PrivateEDU02"
        SubAUACode = "PEDGO18035"  ' production 

        xml = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<Auth>" &
        "<Txn>" & Transactionid & "</Txn>" &
        "<Ver>2.5</Ver>" &
        "<SubAUACode>" & SubAUACode & "</SubAUACode>" &
        "<ReqType>demo</ReqType>" &
      "<UID>" & Uid & "</UID>" &
      "<Type>A</Type>" &
      "<Ts>" & DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss") & "</Ts>" &
        "<Rc>Y</Rc>" &
       "<Uses pi=""y"" pa=""n"" pfa=""n"" bio=""n"" pin=""n"" otp=""n""/>" &
        "<Meta  rdsId="""" rdsVer="""" dc="""" dpId="""" mi="""" mc=""""/>" &
        "<Skey ci=""" & ExpiryDate & """>" & Convert.ToBase64String(bytSession) & "</Skey>" &
        "<Data type=""X"">" & Convert.ToBase64String(bytEncData) &
        "</Data>" &
        "<Hmac>" & hash1 &
        "</Hmac>" &
        "<Info rdsrno="""" appCode=""EDUMYSYA01"" schemeCode=""EDUMYSYS01"" />" &
        "</Auth>"




        Return Aadharverify(xml)
    End Function

    Private Shared Function CertificateValidationCallBack( _
ByVal sender As Object, _
ByVal certificate As X509Certificate, _
ByVal chain As X509Chain, _
ByVal sslPolicyErrors As SslPolicyErrors) As Boolean

        Return True
    End Function




End Class
