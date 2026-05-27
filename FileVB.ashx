<%@ WebHandler Language="VB" Class="FileVB" %>
Imports System
Imports System.Web
Imports System.IO
Imports System.Net
Imports System.Web.SessionState
Imports Newtonsoft.Json.Linq





Public Class FileVB : Implements IHttpHandler, IRequiresSessionState

    Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest
        Try
            ' Parse QueryString
            Dim id As String = context.Request.QueryString("Id")
            If String.IsNullOrEmpty(id) Then
                context.Response.Write("Missing Id")
                Return
            End If

            Dim parts() As String = id.Split(New String() {"$$"}, StringSplitOptions.None)
            If parts.Length < 5 Then
                context.Response.Write("Invalid Id format")
                Return
            End If

            ' Extract values
            Dim docId As String = parts(0)                  ' Not used here
            Dim couchid As String = parts(1)                ' Actual CouchDB document ID
            Dim studentId As String = parts(2)              ' Not used here
            Dim ren As String = parts(3)                    ' Not used here
            Dim fileIndex As Integer = Convert.ToInt32(parts(4))

            'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
            'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
            'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")
            Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
            Dim username As String = "admin"
            Dim password As String = "Couch@KCG675423"

            Dim authInfo As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))

            ' Build document metadata URL
            Dim docMetaUrl As String = couchDbUrl & couchid & couchid
            Dim metaReq As HttpWebRequest = CType(WebRequest.Create(docMetaUrl), HttpWebRequest)
            metaReq.Method = "GET"
            metaReq.Headers("Authorization") = "Basic " & authInfo

            Dim attachmentName As String = ""
            Using metaRes As HttpWebResponse = CType(metaReq.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(metaRes.GetResponseStream())
                    Dim json As String = reader.ReadToEnd()
                    Dim jObj As JObject = JObject.Parse(json)
                    Dim attachments = jObj.SelectToken("_attachments")
                    If attachments Is Nothing Then
                        context.Response.Write("No attachments found.")
                        Return
                    End If

                    Dim attachList = attachments.Children().ToList()
                    If fileIndex >= attachList.Count Then
                        context.Response.Write("Invalid file index.")
                        Return
                    End If

                    attachmentName = CType(attachList(fileIndex), JProperty).Name
                End Using
            End Using

            ' Download the actual attachment
            Dim fullUrl As String = couchDbUrl & couchid & couchid & "/" & attachmentName
            Dim fileReq As HttpWebRequest = CType(WebRequest.Create(fullUrl), HttpWebRequest)
            fileReq.Method = "GET"
            fileReq.Headers("Authorization") = "Basic " & authInfo

            Using fileRes As HttpWebResponse = CType(fileReq.GetResponse(), HttpWebResponse)
                Dim contentType As String = fileRes.ContentType
                Dim fileData As Byte()
                Using resStream As Stream = fileRes.GetResponseStream()
                    Using ms As New MemoryStream()
                        resStream.CopyTo(ms)
                        fileData = ms.ToArray()
                    End Using
                End Using

                ' Return the file to browser
                context.Response.Clear()
                context.Response.Buffer = True
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache)
                context.Response.ContentType = contentType
                context.Response.AppendHeader("Content-Disposition", "attachment; filename=" & attachmentName)
                context.Response.BinaryWrite(fileData)
                context.Response.Flush()
                context.Response.End()
            End Using
        Catch webEx As WebException
            If webEx.Response IsNot Nothing Then
                Using resp As HttpWebResponse = CType(webEx.Response, HttpWebResponse)
                    context.Response.Write("HTTP Error: " & resp.StatusCode.ToString() & " - " & resp.StatusDescription)
                End Using
            Else
                context.Response.Write("Web Request Error: " & webEx.Message)
            End If
        Catch ex As Exception
            context.Response.Write("Error: " & ex.Message)
        End Try
    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class

''Public Class FileVB : Implements IHttpHandler, System.Web.SessionState.IRequiresSessionState
''    Dim ext As String
''    Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest
''        Dim id As String = context.Request.QueryString("Id")

''        Dim studentid As String
''        Dim docId As String
''        Dim ren As String
''        Dim str As String
''        Dim i As Integer

''        Dim count As Integer
''        str = id

''        Dim strArr() As String = str.Split(New String() {"$$"}, StringSplitOptions.None)
''        docId = strArr(0).ToString
''        studentid = strArr(1).ToString
''        ren = strArr(2).ToString
''        i = Convert.ToInt32 (strArr(3).ToString)
''        Dim bytes As Byte()
''        Dim fileName As String, contentType As String

''        Dim DSa As New DataSet

''        DSa = CType(context.Session("docds"), DataSet)
''        bytes = DirectCast(DSa.Tables(0).Rows(i)("Document_data"), Byte())
''        contentType = DSa.Tables(0).Rows(i)("doc_ext").ToString()

''        ext = DSa.Tables(0).Rows(i)("doc_ext").ToString()

''        fileName = DSa.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper


''        context.Response.Buffer = True
''        context.Response.Charset = ""

''        context.Response.Cache.SetCacheability(HttpCacheability.NoCache)

''        If ext = ".pdf" Then
''            context.Response.ContentType = "application/pdf"
''        Else
''            context.Response.ContentType = "image/jpeg"
''        End If

''        '   
''        context.Response.BinaryWrite(bytes)
''        context.Response.Flush()
''        context.Response.[End]()
''    End Sub

''    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
''        Get
''            Return False
''        End Get
''    End Property
''End Class