Imports System.Data
Imports System.Data.SqlClient
Imports System.Web
Imports System.Net
Imports System.Net.ServicePointManager
Imports System.Net.Security
Imports System.Text
Imports System.Security.Cryptography.X509Certificates

Public Class smstest
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Try
        Dim mob_no As String
        Dim msg As String
        mob_no = "9624087172"
        msg = "HI"
        '    ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)

        '    Dim uriString As New StringBuilder
        '    Dim uriString1 As New StringBuilder

        '    ' uriString.Append(SMS_URL.ToString)
        '    uriString.Append(mob_no.ToString().Trim())
        '    uriString.Append("&msg=")
        '    uriString.Append(msg.ToString().Trim())

        '    ' uriString1.Append(SMS_URL1.ToString)
        '    uriString1.Append(mob_no.ToString().Trim())
        '    uriString1.Append("&msg=")
        '    uriString1.Append(msg.ToString().Trim())

        '    Dim request As HttpWebRequest = DirectCast(WebRequest.Create(uriString.ToString()), HttpWebRequest)
        '    Dim httpResponse As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)

        '    Dim request1 As HttpWebRequest = DirectCast(WebRequest.Create(uriString1.ToString()), HttpWebRequest)
        '    Dim httpResponse1 As HttpWebResponse = DirectCast(request1.GetResponse(), HttpWebResponse)
        'Catch ex As Exception
        '    ex = Nothing
        'End Try
        'Try

        ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)

        Dim uriString As New StringBuilder
        Dim uriString1 As New StringBuilder

        ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
        'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("http://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
        ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
        Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
        Dim httpresponse As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)
        request = Nothing
        httpresponse.Close()
        'Catch ex As Exception
        '    ex = Nothing
        'End Try
    End Sub

    Private Shared Function CertificateValidationCallBack( _
       ByVal sender As Object, _
       ByVal certificate As X509Certificate, _
       ByVal chain As X509Chain, _
       ByVal sslPolicyErrors As SslPolicyErrors) As Boolean

        Return True
    End Function
End Class