Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Public Class frm_Print_verification
    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet


    '--- Added 03/AUG/2015 -----
    Private Sub frm_Print_verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("strid") = Nothing Or Session("strid") = "" Then
            Response.Redirect("Frm_Stu_Login.aspx")
        End If
    End Sub
    '--- Added 03/AUG/2015 -----

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        bind()
    End Sub
    Public Sub bind()
        Dim StudentId As String
        StudentId = Session("strid")
        'Try
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

        Dim obj As New DBmanager
        ' Dim ds As New DataSet
        Dim sqlparam As SqlParameter

        sqlparam = New SqlParameter("@StudentId", StudentId)
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_Appln_Verification_Sheet_A", sqlparam)

        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
        Dim _Massembly As Assembly
        _Massembly = Assembly.GetExecutingAssembly()
        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Appln_Verification_Sheet.rdlc"))
        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        Dim objreportdata As New ReportDataSource("DS_Appln_Verification", ds.Tables(0))
        ReportViewer1.LocalReport.DataSources.Add(objreportdata)

        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

        Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
        Dim streamids As String() = Nothing
        Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
        Dim format As String = "PDF"

        deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
        Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
        Response.Clear()

        If format = "PDF" Then
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-disposition", "filename=Report1.pdf")
            'ElseIf format = "Excel" Then
            '    Response.ContentType = "application/excel"
            '    Response.AddHeader("Content-disposition", "filename=Report.xls")
        End If

        Response.OutputStream.Write(bytes, 0, bytes.Length)
        Response.OutputStream.Flush()
        Response.OutputStream.Close()
        Response.Flush()
        Response.Close()

        ReportViewer1.LocalReport.Refresh()
        ' Catch ex As Exception
        ' Throw ex

        '  Finally
        'con.Close()

        ' End Try
        '--------------------31/May/2014--------------------------'
    End Sub
End Class