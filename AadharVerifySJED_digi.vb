Imports System.Net
Imports System.IO
Imports System.Xml
Imports System.Security.Cryptography.X509Certificates
Imports System.Net.Security
Imports System.Collections
Imports System.Globalization

Public Class AadharVerifySJED
    Private root As XmlElement
    Private verify As AadharVerifySJED
    Private encript As cAesManaged
    Public Function Aadharverify(ByRef xml As String)
        Dim byt As Byte() = (New System.Text.ASCIIEncoding()).GetBytes(xml)

        Dim httprespons As WebResponse
        Dim httprequest As WebRequest

        httprequest = HttpWebRequest.Create("https://auatest.gujarat.gov.in/AUAVER2/aua/rest/authreqv2")
        'httprequest = HttpWebRequest.Create("http://localhost:1382/TestEncryption.aspx")
        httprequest.Method = "Post"
        'httprequest.Timeout = System.Threading.Timeout.Infinite
        httprequest.ContentType = "application/xml"
        httprequest.ContentLength = byt.Length
        ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)
        httprequest.GetRequestStream.Write(byt, 0, byt.Length)


        httprespons = httprequest.GetResponse()
        Using sr As New StreamReader(httprespons.GetResponseStream())
            xml = sr.ReadToEnd()
            sr.Close()
        End Using

        Dim xmldoc As New XmlDocument()
        xmldoc.PreserveWhitespace = False
        xmldoc.LoadXml(xml)
        root = xmldoc.DocumentElement
        'xml = root.GetElementsByTagName("Ret")(0).InnerText

        If root.GetElementsByTagName("Ret").Count > 0 Then
            xml = root.GetElementsByTagName("Ret")(0).InnerText
        End If


        If root.GetElementsByTagName("ResponseCode").Count > 0 Then
            xml = root.GetElementsByTagName("ResponseCode")(0).InnerText.ToString

        End If
        If xml = "n" Then
            xml = root.GetElementsByTagName("ResponseCode")(0).InnerText.ToString
        Else

        End If


        Return xml
    End Function
    Public Function verifyAadhar(ByVal Uid As String, ByVal Fullname As String, ByVal Gender As String)
        Dim xml As String
        Dim data As String
        verify = New AadharVerifySJED
        encript = New cAesManaged
        Dim Transactionid As String = String.Empty
        Dim ObjRandam As New Random
        '  ByVal Dob As String

        Dim culture As IFormatProvider = New CultureInfo("en-US", True)
        ' Dim dateVal As Date = CType(Dob, Date)

        'DateTime.ParseExact(Dob, "yyyy-MM-dd", culture)

        'Dob = dateVal.ToString("yyyy-MM-dd")
        'Dim TodayDateTime As String = Convert.ToString(DateTime.Today.ToString("ddMMyy"))
        Dim TodayDateTime As String = Convert.ToString(DateTime.Today.ToString("yyyyMMdd"))
        Dim RandamNumber As Integer = ObjRandam.Next(99999999, 999999999)
        Transactionid = "AuthDemoClient:" + TodayDateTime + Convert.ToString(RandamNumber)
        TodayDateTime = Convert.ToString(DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"))
        '       data = "<Pid ts=""" & TodayDateTime & """ ver=""1.0"">" &
        '                  "<Demo>" &
        '                      "<Pi ms=""E"" mv=""100"" name=""" & txtFirstname.Text & """ lname="""" lmv="""" gender=""M"" dob="""" dobt="""" age="""" phone="""" email=""""/>" &
        '                  "</Demo>" &
        '       "  <Bios>" &
        '"<Bio type="""" posh=""""></Bio>" & "</Bios>" & "<Pv otp=""n"" pin=""n""/></Pid>"
        Dim ms As String ' = My.Settings.AadharMatchType.ToString
        Dim mv As String '= My.Settings.AadharMatchPer
        ms = "P"
        mv = "100"
        If ms = "E" Then
            mv = "100"
        End If

        data = "<Pid ts=""" & TodayDateTime & """ ver=""1.0"">" &
                          "<Demo>" &
                              "<Pi ms=""" & ms & """ mv=""" & mv & """ name=""" & Fullname & """ lname="""" lmv="""" gender=""" & Gender & """ dob="""" dobt="""" age="""" phone="""" email=""""/>" &
                          "</Demo></Pid>"



        'Dim byt As Byte() = System.Text.Encoding.UTF8.GetBytes(data)
        Dim byt As Byte() = UTF8Encoding.UTF8.GetBytes(data)
        Dim bytSession As Byte() = cAesManaged.GeneratedSessionKey()
        Dim datestr As String


        datestr = DateTime.Today.ToString("yyyy-MM-ddThh:mm:ss")
        Dim bytEncData As Byte() = cAesManaged.encryptUsingSessionKey(bytSession, byt, datestr)
        Dim hash As Byte() = cAesManaged.SHA256(byt)
        hash = cAesManaged.encryptUsingSessionKey_HMAC(bytSession, hash, datestr)
        bytSession = cAesManaged.EncryptUsingPublicKey(bytSession, HttpContext.Current.Server.MapPath("uidai_auth_encrypt_preprod.cer"))
        Dim DeviceId As String = My.Settings.AadharDeviceId
        Dim SubAUACode As String = My.Settings.AadharSubAUACode
        Dim test As String = encript.GetCertificateExpiaryDate(HttpContext.Current.Server.MapPath("uidai_auth_encrypt_preprod.cer"))
        Dim oDate As DateTime = Convert.ToDateTime(test)
        Dim ExpiryDate As String = oDate.Year & oDate.Month & oDate.Day
        DeviceId = "PrivateEDU02"
        SubAUACode = "AT104102"

        'xml = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Auth xmlns=""http://aua.gujarat.gov.in/auth/gog-auth-request"">" &
        '    "<Txn>" & Transactionid & "</Txn> <Ver>1.1</Ver><SubAUACode>" & SubAUACode & "</SubAUACode><ReqType>auth</ReqType> <DeviceId>" & DeviceId & "</DeviceId>" &
        '    "<UID>" & Uid & "</UID>" &
        '    "<Uses pi=""y"" pa=""n"" pfa=""n"" bio=""n"" bt="""" pin=""n"" otp=""n""/><Meta udc=""PubTST01"" fdc=""NC"" idc=""NA"" pip=""NA"" lot=""P"" lov=""380018""/>" &
        '          "<Skey ci=""" & ExpiryDate & """>" & Convert.ToBase64String(bytSession) & "</Skey>" &
        '          "<Data type=""X"">" & Convert.ToBase64String(bytEncData) & "</Data>" &
        '          "<Hmac>" & Convert.ToBase64String(hash) & "</Hmac>" &
        '      "</Auth>"
        xml = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
"<Auth xmlns=""http://aua.gujarat.gov.in/auth/gog-auth-request"">" &
"<Txn>" & Transactionid & "</Txn>" &
"<Ver>2.0</Ver>" &
"<SubAUACode>" & SubAUACode & "</SubAUACode>" &
"<ReqType>demo</ReqType>" &
"<DeviceId>" & DeviceId & "</DeviceId>" &
"<UID>" & Uid & "</UID>" &
"<Uses pi=""y"" pa=""n"" pfa=""n"" bio=""n"" pin=""n"" otp=""n""/>" &
"<Meta udc=""PrivateEDU02"" rdsId="""" rdsVer="""" dc="""" dpId="""" mi="""" mc=""""/>" &
"<Skey ci=""20171105"">" & Convert.ToBase64String(bytSession) & "</Skey>" &
"<Data type=""X"">" & Convert.ToBase64String(bytEncData) &
"</Data>" &
"<Hmac>" & Convert.ToBase64String(hash) &
"</Hmac>" &
"<Rc>Y</Rc>" &
"</Auth>"

        'xml = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Auth xmlns=""http://aua.gujarat.gov.in/auth/gog-auth-request""><Txn>A20160809202753970</Txn> <Ver>1.1</Ver><SubAUACode>TSTAUA0001</SubAUACode><ReqType>auth</ReqType> <DeviceId>PubTST01</DeviceId><UID>268444214004</UID><Uses pi=""y"" pa=""n"" pfa=""n"" bio=""n"" bt="""" pin=""n"" otp=""n""/><Meta udc=""PubTST01"" fdc=""NC"" idc=""NA"" pip=""NA"" lot=""P"" lov=""380018""/><Skey ci=""20150508"">CDlvfblEiyqEMrrQvXFApHoJEVJvY2UjjC0oNwyjZJIh0yFMlQuFe56D0igDIpUQ5mX8BCiCm0/Ye0zQ+Jg5tL3N0oyoTY5aPuLSGKhjftBIXYHIBoB+vT7hXH11XoovJYRTbRwUbLmpk1hRX/AL8RTdER5YXZWlRDZb4LcZE26hX5ObeJBdM1QB7ac9yqyoDE5z+YwNne2wvOw3FBUSqD79Qoj/YRftorX/PNE+MXWDCo2BL0jm8/0qXyJ5zKGlqMMhsNeWVyIm7e3DS6jEL9cRR4QZuh5Vqw3IKCEwrMdxEhUsu8vTkf+VNILHsiBlj6IVqB6cZP5wM9qkPd7pGw==</Skey><Data type=""X"">p+Xi/HAFH5YU4GsHX7Ah4dovXdW2X8QMpr41a4oiICrCTUgTTVXfpIyoh9B310NGggY5WLHkvM5zqihE4F7Xkix1iH//sTzdT+cmoc1NVT4jxPNcNONVjuANpdWwZ6YuB/h47b2XwKM/K54dQC0j4guJvrdmVTHVjbhekzTMAC0OSHZyyp4IwPtKWDQAGnaH4U7eWlmvROa9wGE9SEL9BR/M6Iz+Xk+rcOKO+xPIZ0okC6RC120Q6w48lFIhpBjEd/T4QGqURE0VRtVnStPDvclRKJD6pUYcn3LdiHi+TfbakmLAp7NZZRMcDfWmFw+Rs7xcqQj3o/WeptcRtRJTHe7cA+C1/0VkYd6PUXh+qJ+uibWgLBNfGhdtPSzpS4iZibSYQBPUpmb85ztm4YDFz9aVTMJOBvzdOetIDvS6i3qk1F3xcAI25nsap2VTbhZQL4BAYSHvfQe/UioU1EJ68oKwckx9WmTyRGspMKhCUrm7mBcpvEbaqjB04XPQFwDN6XZbnunvRJG4NJeXHWLMCMIfXmXkEv0vECq/bMZRyf7QCjAwwIU50N14u0B3x+coXB5HVrzGiJrhn8mB4PLg9Wdlr4ornv4d2m4fQG5oHbW/KX6rImYlW0Sr61eQIxiHGrZaIQt/2oeV8s4a0d33MuAZ8T5qGYqixjz7dTritvK6iuENvHD95q8MQm1GF4oHBTzegZRUiftDwS//fFU5bsKjZcEJnoDP2r8uy1Mvuhs=</Data><Hmac>pr4Mh88slsvfCxovJCioeZAts6K9ooCBGCfGErnQ7bTeTZ7ptMoQmfsnNDi0BirL</Hmac></Auth>"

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
