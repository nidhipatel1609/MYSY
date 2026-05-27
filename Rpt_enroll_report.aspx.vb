Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Public Class Rpt_enroll_report
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String

    Private Sub Rpt_dist_adh_docverfy_sum(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"

        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            bind_reportyear(ddl_schyear)
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
            bind(schyr)
        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
    End Sub

    Public Sub bind(ByVal schyr As Integer)
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet

        Dim sqlparam As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam = New SqlParameter("@sch_year", schyr)

        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_get_enrol", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\rpt_enroll_report.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_get_enrol", ds_record.Tables(0))
            'Dim reportDSDetail1 As ReportDataSource
            'reportDSDetail1 = New ReportDataSource("Ds_sum_fresh", ds_record.Tables(1))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)

            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds.")
        End If
    End Sub
    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub

End Class