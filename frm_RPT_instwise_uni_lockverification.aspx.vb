Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class frm_RPT_instwise_uni_lockverification
    Inherits System.Web.UI.Page
    Dim objdl As Registration_DB

    Private Sub frm_RPT_InstWise_Report_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        ElseIf Session("Designation") <> "Help Desk Controller" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            bind()
        End If


    End Sub

    Public Sub bind()
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As New DataSet
        'Dim sqlparam(0) As SqlParameter

        'ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_Instwise_Eligible_StudentDetails")
        'If ds_record.Tables(0).Rows.Count > 0 Then

        '    ReportViewer1.LocalReport.ReportPath = "Rpt_StudentDetails_InstWise_PercentileWise.rdlc"

        '    Dim reportDSDetail As ReportDataSource
        '    reportDSDetail = New ReportDataSource("DS_Report_InstWise", ds_record.Tables(0))

        '    ReportViewer1.LocalReport.DataSources.Clear()
        '    ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
        '    ReportViewer1.LocalReport.Refresh()
        'Else
        '    objdl.VBShowMess("No Record found")

        'End If

    End Sub


End Class