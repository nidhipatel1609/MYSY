Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Net.NetworkInformation
Imports System.Drawing.Text
Imports System.Text
Imports System.Data

Imports System.Web
Imports System.Net
Imports System.Net.ServicePointManager
Imports System.Net.Security

Imports System.Security.Cryptography.X509Certificates

Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication
Public Class OpenFile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim couchid As String = Request.QueryString("id")
        Dim fileName As String = Request.QueryString("file")

        If String.IsNullOrEmpty(couchid) OrElse String.IsNullOrEmpty(fileName) Then
            'Response.Write("Invalid request.")
            'Response.End()
            Exit Sub
        End If

        'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
        'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
        'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")









        Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
        Dim username As String = "admin"
        Dim password As String = "Couch@KCG675423"

        Dim url As String = couchDbUrl & "/" & couchid & "/" & couchid

        Try
            Using client As New Net.WebClient()
                Dim auth As String = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(username & ":" & password))
                client.Headers(HttpRequestHeader.Authorization) = "Basic " & auth

                Dim data As Byte() = client.DownloadData(url)

                ' detect file type
                Dim fileExt As String = Path.GetExtension(fileName).ToLower()
                Dim contentType As String = "application/octet-stream"
                If fileExt = ".jpg" OrElse fileExt = ".jpeg" Then
                    contentType = "image/jpeg"
                ElseIf fileExt = ".png" Then
                    contentType = "image/png"
                ElseIf fileExt = ".pdf" Then
                    contentType = "application/pdf"
                End If

                Response.Clear()
                Response.ContentType = contentType
                Response.AddHeader("Content-Disposition", "inline; filename=" & fileName)
                Response.BinaryWrite(data)
                Response.Flush()
                Response.End()
            End Using
        Catch ex As Exception
            Response.Write("Error opening document: " & ex.Message)
        End Try
    End Sub

End Class