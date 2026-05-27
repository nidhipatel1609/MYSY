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



Public Class ViewScanDocumnet


    Inherits System.Web.UI.Page
    Dim scan_mark As Byte()
    Dim flag As Int16 = 1
    Dim retval As Integer
    Dim extensionsave As String = ""
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim ds As New DataSet
    Dim objupdl As New UploadDocument
    Dim commandtext As String
    Dim v As String
    Dim Msg As String
    Dim lock As String
    Dim Process As Int16 = 0


    Private downloaddoc As New Frm_Scan_document()



    Public Sub DownloadDocument(context As HttpContext, stid As String, id As String, renid As String)
        Dim f_name As String
        Dim contentType As String

        ' Get file metadata from SQL
        Dim file As DataTable = GetAFile_Dnld_stock(stid, id, renid)
        Dim row As DataRow = file.Rows(0)

        ' Check for CouchDB ID
        Dim couchDbId As String = row("CouchDb_Id").ToString()
        Dim data As Byte()

        If String.IsNullOrEmpty(couchDbId) Then
            ' Download from SQL
            data = DirectCast(row("Document_data"), Byte())
        Else
            ' Download from CouchDB
            data = DownloadFromCouchDB(couchDbId)
        End If

        ' File extension and content type
        Dim fileExt As String = row("doc_ext").ToString().ToLower()
        f_name = "File_" & id & fileExt


        Session("Doc_Ext") = fileExt
        Session("Doc") = data
        Session("img_enc") = data




        If fileExt = ".jpg" OrElse fileExt = ".jpeg" Then
            contentType = "image/jpeg"
        ElseIf fileExt = ".pdf" Then
            contentType = "application/pdf"
        Else
            contentType = "application/octet-stream"
        End If

        ' Output file to response
        With context.Response
            .Clear()
            .ContentType = contentType
            .AddHeader("Content-Disposition", "inline; filename=" & f_name)
            '.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
            .BinaryWrite(data)
            .Flush()
            .End()
        End With
    End Sub

    Private Function GetAFile_Dnld_stock(stid As String, docId As String, renid As String) As DataTable
        If (Session("downloadfrom") = "fresh") Then


            Return objupds.Download_Doc(stid, docId, Session("downloadfrom"))

        Else
            Return objupds.Download_Doc_ren(stid, docId, renid)
        End If
    End Function

    Private Function DownloadFromCouchDB(couchId As String) As Byte()
        Dim client As New WebClient()
        'Using httpClient As New HttpClient(handler) With {.Timeout = TimeSpan.FromMinutes(5)}

        '    httpClient.DefaultRequestHeaders.ExpectContinue = False

        'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
        'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
        'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")

        Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
        Dim username As String = "admin"
        Dim password As String = "Couch@KCG675423"


        Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
        client.Headers(HttpRequestHeader.Authorization) = "Basic " & credentials


        Dim url As String = couchDbUrl & "/" & couchId & "/" & couchId
        ' Dim url As String = "http//localhost:5984/scandoc" & "/" & couchId

        ' If CouchDB requires credentials
        ' client.Credentials = New NetworkCredential("username", "password")

        Try
            Return client.DownloadData(url)
        Catch ex As Exception
            Throw New Exception("Failed to download from CouchDB: " & ex.Message)
        End Try
    End Function
End Class









