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

Public Class OpenDoc
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim studentId As String = Request.QueryString("stu")
        Dim renid As String = Request.QueryString("renid")
        Dim appType As String = If(Session("apptype"), "").ToString()

        Dim ds As DataSet = Nothing
        If appType.ToLower() = "fresh" Then
            ds = objdl.getStudentDocs(studentId)
        Else
            ds = objdl.getStudentDocsRen(studentId, renid)
        End If

        ' Validate dataset
        If ds Is Nothing OrElse ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
            docsContainer.InnerHtml &= "<p>No documents found.</p>"
            Exit Sub
        End If

        ' Loop through documents
        For Each row As DataRow In ds.Tables(0).Rows
            Dim couchid As String = row("CouchDB_Id").ToString()
            Dim fileName As String = row("file_name").ToString()
            Dim fileExt As String = row("doc_ext").ToString().ToLower()

            ' Call handler page (OpenFile.aspx) so auth + streaming is handled
            Dim openUrl As String = $"OpenFile.aspx?id={couchid}&file={fileName}"

            ' Render viewer
            If fileExt = ".pdf" Then
                docsContainer.InnerHtml &= $"<iframe src='{openUrl}' width='100%' height='600px' style='border:1px solid #ccc;'></iframe><hr/>"
            ElseIf fileExt = ".jpg" OrElse fileExt = ".jpeg" OrElse fileExt = ".png" Then
                docsContainer.InnerHtml &= $"<img src='{openUrl}' style='max-width:100%;height:auto;border:1px solid #ccc;' /><hr/>"
            Else
                docsContainer.InnerHtml &= $"<p>Unsupported file type: {fileExt}</p>"
            End If
        Next


        'Dim studentId As String = Request.QueryString("stu")
        'Dim renid As String = Request.QueryString("renid")
        'Dim appType As String = If(Session("apptype"), "").ToString()

        '' Debug: print out what values we received
        'docsContainer.InnerHtml &= $"<p><b>Debug:</b> appType={appType}, stu={studentId}, renid={renid}</p>"

        'Dim ds As DataSet = Nothing
        'If appType.ToLower() = "fresh" Then
        '    ds = objdl.getStudentDocs(studentId)
        '    docsContainer.InnerHtml &= "<p>Debug: Called getStudentDocs()</p>"
        'Else
        '    ds = objdl.getStudentDocsRen(studentId, renid)
        '    docsContainer.InnerHtml &= "<p>Debug: Called getStudentDocsRen()</p>"
        'End If

        '' Validate dataset
        'If ds Is Nothing OrElse ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
        '    docsContainer.InnerHtml &= "<p>No documents found.</p>"
        '    Exit Sub
        'End If

        '' Loop through documents
        'For Each row As DataRow In ds.Tables(0).Rows
        '    Dim couchid As String = row("CouchDB_Id").ToString()
        '    Dim fileName As String = row("file_name").ToString()
        '    Dim fileExt As String = row("doc_ext").ToString().ToLower()

        '    ' Call handler page (OpenFile.aspx) so auth + streaming is handled
        '    Dim openUrl As String = $"OpenFile.aspx?id={couchid}&file={fileName}"

        '    ' Debug Print values for each document
        '    docsContainer.InnerHtml &= $"<p><b>Debug Row:</b> CouchId={couchid}, File={fileName}, Ext={fileExt}, URL={openUrl}</p>"

        '    ' Render viewer
        '    If fileExt = ".pdf" Then
        '        docsContainer.InnerHtml &= $"<iframe src='{openUrl}' width='100%' height='600px' style='border:1px solid #ccc;'></iframe><hr/>"
        '    ElseIf fileExt = ".jpg" OrElse fileExt = ".jpeg" OrElse fileExt = ".png" Then
        '        docsContainer.InnerHtml &= $"<img src='{openUrl}' style='max-width:100%;height:auto;border:1px solid #ccc;' /><hr/>"
        '    Else
        '        docsContainer.InnerHtml &= $"<p>Unsupported file type: {fileExt}</p>"
        '    End If
        'Next




    End Sub

End Class