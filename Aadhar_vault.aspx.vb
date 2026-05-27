Imports System.Text
Imports System.IO
Imports System.Net
Imports System.Xml
Imports System.Security.Cryptography
Imports System.Web

Public Class Aadhar_vault
    Inherits System.Web.UI.Page

    Dim AES_KEY As String = "CD@C&2O24D!L%G$T"
    Dim apiUrl As String = "https://auatest.gujarat.gov.in/DataVault/vault/cdac/service"
    Dim originUrl As String = "https://staging5.gujarat.gov.in/MYSY" ' Whitelisted Origin
    Dim portalId As String = "9615be20-7550-4102-8b79-6c959661890b" ' Your actual Portal ID (unencrypted)
    Dim SubAUACode As String = "SEDGO18035"
    Dim AppCode As String = "EDUMYSYA01"
    Dim SchemeCode As String = "EDUMYSYS01"

    Protected Sub btnEncrypt_Click(sender As Object, e As EventArgs)
        Dim aadhaar = txtAadhaar.Text.Trim()
        lblEncrypted.Text = "Encrypted: " & EncryptData_AES(aadhaar, AES_KEY)
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim encAadhaar = EncryptData_AES(txtAadhaar.Text.Trim(), AES_KEY)
        Dim xml = CreateXml("STRUID", encAadhaar, "")
        lblResult.Text = PostXml(xml)
    End Sub

    Protected Sub btnGet_Click(sender As Object, e As EventArgs)
        Dim refNum = txtRefNum.Text.Trim()
        Dim xml = CreateXml("GETUID", "", refNum)
        lblResult.Text = PostXml(xml)
    End Sub

    Protected Sub btnRef_Click(sender As Object, e As EventArgs)
        Dim encAadhaar = EncryptData_AES(txtAadhaar.Text.Trim(), AES_KEY)
        Dim xml = CreateXml("GETREFNUM", encAadhaar, "")
        lblResult.Text = PostXml(xml)
    End Sub

    ' Encrypt Portal ID or Aadhaar using AES/ECB/PKCS7
    Private Function EncryptData_AES(data As String, key As String) As String
        Dim aes As Aes = Aes.Create()
        aes.Key = Encoding.UTF8.GetBytes(key)
        aes.Mode = CipherMode.ECB
        aes.Padding = PaddingMode.PKCS7

        Using ms As New MemoryStream()
            Using cs As New CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write)
                Dim inputBytes = Encoding.UTF8.GetBytes(data)
                cs.Write(inputBytes, 0, inputBytes.Length)
                cs.FlushFinalBlock()
                Return Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
    End Function

    ' Generate JWT token dynamically
    Public Function GetJWTToken() As String
        Dim encryptedPortalId = HttpUtility.UrlEncode(EncryptData_AES(portalId, AES_KEY))
        Dim jwtUrl As String = "https://auatest.gujarat.gov.in/DataVault/vault/auth/token?EncryptPortalId=" & encryptedPortalId
        Dim request As HttpWebRequest = CType(WebRequest.Create(jwtUrl), HttpWebRequest)
        request.Method = "GET"
        request.Headers.Add("Origin", originUrl)

        Try
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Return reader.ReadToEnd()
                End Using
            End Using
        Catch ex As Exception
            Return "Error: " & ex.Message
        End Try
    End Function

    ' Create XML for API Request
    Private Function CreateXml(reqType As String, uid As String, refNum As String) As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
        sb.AppendLine("<ReqVault>")
        sb.AppendLine($"<SubAUACode>{SubAUACode}</SubAUACode>")
        sb.AppendLine($"<AppCode>{AppCode}</AppCode>")
        sb.AppendLine($"<SchemeCode>{SchemeCode}</SchemeCode>")
        sb.AppendLine("<ver>1.0</ver>")
        sb.AppendLine($"<ReqType>{reqType}</ReqType>")

        If reqType = "STRUID" Or reqType = "GETREFNUM" Then
            sb.AppendLine($"<uid>{uid}</uid>")
        ElseIf reqType = "GETUID" Then
            sb.AppendLine($"<RefNum>{refNum}</RefNum>")
        End If

        sb.AppendLine("</ReqVault>")
        Return sb.ToString()






    End Function

    ' Send XML request to CDAC API
    Private Function PostXml(xmlData As String) As String
        Dim request = CType(WebRequest.Create(apiUrl), HttpWebRequest)
        request.Method = "POST"
        request.ContentType = "application/xml"
        request.Headers.Add("Authorization", GetJWTToken())
        request.Headers.Add("Origin", originUrl)

        Using streamWriter As New StreamWriter(request.GetRequestStream())
            streamWriter.Write(xmlData)
            streamWriter.Flush()
        End Using

        Using response = CType(request.GetResponse(), HttpWebResponse)
            Using streamReader As New StreamReader(response.GetResponseStream())
                Return Server.HtmlEncode(streamReader.ReadToEnd())
            End Using
        End Using
    End Function
End Class
