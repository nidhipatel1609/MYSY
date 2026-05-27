Imports System.Text
Imports System.Net.Http
Imports System.Web.Script.Serialization
Imports System.Net
Imports System.IO


Public Class servicetest
    Inherits System.Web.UI.Page
    Protected Sub Submit(sender As Object, e As EventArgs)
        Dim serviceUrl As String = "http://10.154.2.107/yuva/Service2.svc"
        Dim input As Object = New With { _
                        .name = txtName.Text.Trim(), _
                        .age = txtAge.Text.Trim() _
        }
        Dim inputJson As String = (New JavaScriptSerializer()).Serialize(input)
        'Dim client As New HttpClient()
        'Dim inputContent As HttpContent = New StringContent(inputJson, Encoding.UTF8, "application/json")
        'Dim response As HttpResponseMessage = client.PostAsync(serviceUrl & "/GetData", inputContent).Result
        'If response.IsSuccessStatusCode Then
        '    lblOutput.Text = response.Content.ReadAsStringAsync().Result
        'End If
        ''---------------------------------------------------------------------

        Dim httpWReq As HttpWebRequest = CType(WebRequest.Create("http://10.154.2.107/yuva/Service2.svc"), HttpWebRequest)
        Dim encoding As Encoding = New UTF8Encoding()
        '  Dim postData As String = "{""data"":{""message"":""" & message & """,""title"":""" + Title & """},""consolidationKey"":""Some Key"",""expiresAfter"":86400}"
        Dim data As Byte() = encoding.GetBytes(inputJson)
        httpWReq.ProtocolVersion = HttpVersion.Version11
        httpWReq.Method = "POST"
        httpWReq.ContentType = "application/json"
        httpWReq.KeepAlive = True
        '   httpWReq.Headers.Add("X-Amzn-Type-Version", "com.amazon.device.messaging.ADMMessage@1.0")
        '    httpWReq.Headers.Add("X-Amzn-Accept-Type", "com.amazon.device.messaging.ADMSendResult@1.0")
        '     httpWReq.Headers.Add(HttpRequestHeader.Authorization, "Bearer " & accessToken)
        httpWReq.ContentLength = data.Length
        Dim stream As Stream = httpWReq.GetRequestStream()
        stream.Write(data, 0, data.Length)
        stream.Close()
        Dim response As HttpWebResponse = CType(httpWReq.GetResponse(), HttpWebResponse)
        Dim s As String = response.ToString()
        Dim reader As StreamReader = New StreamReader(response.GetResponseStream())
        Dim jsonresponse As String = ""
        Dim temp As String = Nothing

        While reader.ReadLine() IsNot Nothing
            jsonresponse += temp
        End While


    End Sub
End Class