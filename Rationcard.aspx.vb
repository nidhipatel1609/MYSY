Public Class Rationcard
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Public Async Function RationCard(rationid As String) As Task(Of IActionResult)
        Try
            ' 🔹 Read from appsettings
            Dim apiUrl As String = _configuration("RationCard:API_URL")
            Dim subKey As String = _configuration("RationCard:Subscriber_Key")
            Dim subKeyresponse As String = _configuration("RationCard:Subscriber_KeyRes")
            Dim schemeCode As String = _configuration("RationCard:Scheme_Code")
            Dim subToken As String = _configuration("RationCard:Subscriber_Token") ' fixed 16-char

            ' 🔹 Generate dynamic token
            Dim dateTimePart As String = DateTime.Now.ToString("ddMMyyyyHHmmss") ' 14 chars
            Dim tokenString As String = subToken & dateTimePart ' 30 chars
            Dim finalToken As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(tokenString))

            ' 🔹 Consent text (Base64, max 100 chars)
            Dim consentText As String = "Student gives consent to access ration card details for verification."
            If consentText.Length > 100 Then
                consentText = consentText.Substring(0, 100)
            End If
            Dim consentBase64 As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(consentText))

            ' 🔹 Prepare request payload
            Dim requestObj = New With {
            .subKey = subKey,
            .schCd = schemeCode,
            .memId = rationid,
            .Uid = String.Empty,
            .Consent = consentBase64,
            .Token = finalToken
        }

            ViewBag.RequestPayload = JsonConvert.SerializeObject(requestObj, Formatting.Indented)

            Dim jsonBody As String = JsonConvert.SerializeObject(requestObj)
            Dim content As New StringContent(jsonBody, Encoding.UTF8, "application/json")

            Using client As New HttpClient()
                client.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))

                ' 🔹 Call API
                Dim response = Await client.PostAsync(apiUrl, content)

                If Not response.IsSuccessStatusCode Then
                    ViewBag.Error = "API call failed: " & response.StatusCode.ToString()
                    Return View()
                End If

                Dim json As String = Await response.Content.ReadAsStringAsync()
                ViewBag.RawResponse = json

                Dim data = JsonConvert.DeserializeObject(Of Object)(json)
                ViewBag.ApiResponse = data

                ' 🔹 Decrypt only if val = 1
                If data.val = 1 AndAlso data.response IsNot Nothing Then
                    Try
                        Dim decrypted As String = Decrypt(data.response.ToString(), subKeyresponse)
                        ViewBag.DecryptedResponse = decrypted
                    Catch dex As Exception
                        ViewBag.DecryptedResponse = "Decryption failed: " & dex.Message
                    End Try
                Else
                    ViewBag.DecryptedResponse = "No data / " & data.msg.ToString()
                End If
            End Using

            Return View()

        Catch ex As Exception
            ViewBag.Error = ex.Message
            Return View()
        End Try
    End Function
    End Sub
End Class