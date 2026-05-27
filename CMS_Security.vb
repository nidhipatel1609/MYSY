Imports System.Data
Imports System.Data.SqlClient
Imports System.Web
Imports System.Net
Imports System.Net.ServicePointManager
Imports System.Net.Security
Imports System.Text
Imports System.Security.Cryptography.X509Certificates
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication

Public Class CMS_Security
    Dim Sql As String
    Dim Str, tempid As String
    Dim DB As New DBmanager
    Dim iRetVal As Long
    Dim RetDS As New DataSet


    Public Function GenerateOTP() As String
        Dim chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789"
        Dim stringChars = New Char(4) {}
        Dim random = New Random()

        For i As Integer = 0 To stringChars.Length - 1
            stringChars(i) = chars(random.Next(chars.Length))
        Next

        Return New String(stringChars)

    End Function

    Private _random As New Random()

    Public Function GenerateOTP2(Optional length As Integer = 8) As String
        ' Validate the length
        If length < 8 OrElse length > 16 Then
            Throw New ArgumentException("Length must be between 8 and 16.")
        End If

        ' Define character sets
        Dim upperCase As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim lowerCase As String = "abcdefghijklmnopqrstuvwxyz"
        Dim digits As String = "0123456789"
        Dim specialChars As String = "@#$&"

        ' Initialize a StringBuilder to build the OTP
        Dim otpBuilder As New StringBuilder()

        ' Add one character from each required set
        otpBuilder.Append(upperCase(_random.Next(upperCase.Length)))
        otpBuilder.Append(lowerCase(_random.Next(lowerCase.Length)))

        ' Add 5 digits
        For i As Integer = 1 To 5
            otpBuilder.Append(digits(_random.Next(digits.Length)))
        Next

        ' Add one special character
        otpBuilder.Append(specialChars(_random.Next(specialChars.Length)))

        ' Calculate the number of remaining characters to add
        Dim remainingLength As Integer = length - 8
        Dim allChars As String = upperCase & lowerCase & digits & specialChars

        ' Add remaining characters from all character sets
        For i As Integer = 1 To remainingLength
            otpBuilder.Append(allChars(_random.Next(allChars.Length)))
        Next

        ' Shuffle the characters to ensure randomness
        Dim otpArray As Char() = otpBuilder.ToString().ToCharArray()
        For i As Integer = 0 To otpArray.Length - 1
            Dim rndIndex As Integer = _random.Next(otpArray.Length)
            Dim temp As Char = otpArray(i)
            otpArray(i) = otpArray(rndIndex)
            otpArray(rndIndex) = temp
        Next

        ' Return the OTP as a string
        Return New String(otpArray)
    End Function
    Public Function insert_Resetpwd(ByVal c As CMSecutiry) As Integer
        Dim para(4) As SqlParameter
        Sql = "Y_ResetPwd_Insert"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@UserName", c.UserName)
        para(2) = New SqlParameter("@Designation", c.Designation)
        para(3) = New SqlParameter("@FullName", c.FullName)
        para(4) = New SqlParameter("@New_Pwd", c.New_Pwd)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function RetriveMobile(ByVal stid As String) As String


        Dim para(0) As SqlParameter
        Sql = "Y_StudentLogin_Select"
        para(0) = New SqlParameter("@StudentId", stid)
        Str = DB.ExecuteString_mobile(CommandType.StoredProcedure, Sql, para)
        Return Str

    End Function
    Private Shared Function CertificateValidationCallBack( _
           ByVal sender As Object, _
           ByVal certificate As X509Certificate, _
           ByVal chain As X509Chain, _
           ByVal sslPolicyErrors As SslPolicyErrors) As Boolean

        Return True
    End Function

    Public Function smslog(ByVal mobno As String, ByVal ipadd As String, ByVal smsresponse As String, ByVal smsstring As String, ByVal templateid As String, ByVal pagename As String) As Integer

        Dim st As Int32
        Dim para(5) As SqlParameter
        Sql = "Insert_Smslog"
        para(0) = New SqlParameter("@Mobile", mobno)



        para(1) = New SqlParameter("@Ipadd", ipadd)
        para(2) = New SqlParameter("@sms_response", smsresponse)
        para(3) = New SqlParameter("@sms_string", smsstring)
        para(4) = New SqlParameter("@templateid", templateid)
        para(5) = New SqlParameter("@pagename", pagename)
        Str = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return st

    End Function


    Sub sendersms_id(ByVal mob_no As String, ByVal msg As String, ByVal tempid As String, ByVal ipadd As String, ByVal pagename As String)
        'Try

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
        Try





            ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)

            Dim uriString As New StringBuilder
            Dim uriString1 As New StringBuilder

            ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
            'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("http://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
            ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
            'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)



            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&dlt_entity_id=1401614280000018032&dlt_template_id=" & tempid & "&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)

            Dim httpresponse As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)





            Dim dataStream As Stream = httpresponse.GetResponseStream()
            Dim reader As StreamReader = New StreamReader(dataStream)
            Dim serverres As String = ""

            serverres = reader.ReadToEnd()
            reader.Close()
            httpresponse.Close()
            Dim s As Int16
            s = smslog(mob_no, ipadd, serverres, msg, tempid, pagename)

            request = Nothing
            httpresponse.Close()

        Catch ex As Exception
            ex = Nothing
        End Try

    End Sub
    Sub sendersms(ByVal mob_no As String, ByVal msg As String, ByVal ipadd As String, ByVal pagename As String)
        'Try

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
        Try





            ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)

            Dim uriString As New StringBuilder
            Dim uriString1 As New StringBuilder

            ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
            'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("http://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
            ' 03-MARCH-2015  -  Gateway now migrated to HTTPS So below link has been commented and HTTP modified to HTTPS
            'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)



            'Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&dlt_entity_id=1401614280000018032&dlt_template_id=" & tempid & "&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&dlt_entity_id=1401614280000018032&dlt_template_id=&message=" & msg & "&mnumber=" & mob_no & "&signature=GUJEDU" & ""), HttpWebRequest)
            Dim httpresponse As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)





            Dim dataStream As Stream = httpresponse.GetResponseStream()
            Dim reader As StreamReader = New StreamReader(dataStream)
            Dim serverres As String = ""

            serverres = reader.ReadToEnd()
            reader.Close()
            httpresponse.Close()
            Dim s As Int16
            s = smslog(mob_no, ipadd, serverres, msg, tempid, pagename)

            request = Nothing
            httpresponse.Close()

        Catch ex As Exception
            ex = Nothing
        End Try

    End Sub
End Class
