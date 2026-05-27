Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO

Public Class Rpt_pend_days
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String

    Private Sub Rpt_dist_adh_docverfy_sum(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("Schyr") = 2017
        'Session("UserName") = "aaaa"

        If Session("Rolestr") = Nothing Then
            Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            Response.End()

        End If
        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim host As String = HttpContext.Current.Request.Url.Host
        '  path = path.Replace("", "")
        Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
        If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        Else
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            AddHandler ReportViewer1.Drillthrough, AddressOf ReportViewer1_Drillthrough
            'ddl_ren.Items.Insert(0, New ListItem("All", 0))
            'ddl_ren.Items.Insert(1, New ListItem("1", 1))
            'ddl_ren.Items.Insert(2, New ListItem("2", 2))
            'ddl_ren.Items.Insert(3, New ListItem("3", 3))
            'ddl_ren.Items.Insert(4, New ListItem("4", 4))
            'ddl_ren.Items.Insert(5, New ListItem("5", 5))
            'bind_reportyear(ddl_schyear)

            'schyr = Session("schyear")
            bind(ddl_schyear.SelectedValue)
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

        Dim sqlparam(0) As SqlParameter

        '' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam(0) = New SqlParameter("@sch_year", ddl_schyear.SelectedValue)
        'sqlparam(1) = New SqlParameter("@renid", ddl_ren.SelectedValue)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_pending_days_summary", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Or ds_record.Tables(1).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\Rpt_pend_days.rdlc  "

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_pend_days", ds_record.Tables(0))
            Dim reportDSDetail1 As ReportDataSource
            reportDSDetail1 = New ReportDataSource("ds_pend_days_ren", ds_record.Tables(1))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)

            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds.")
        End If
    End Sub
    'Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
    '    schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
    '    bind(schyr)
    '    ReportViewer1.LocalReport.Refresh()
    'End Sub

    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub
    Protected Sub ReportViewer1_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles ReportViewer1.Drillthrough
        Dim obj As DBmanager = New DBmanager
        Dim localReport As LocalReport = DirectCast(e.Report, LocalReport)
        Dim objr As ReportParameterInfoCollection
        Dim ds As New DataSet()
        Dim reportDSDetail As ReportDataSource
        'Dim str As String

        schyr = Session("schyear")
        Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
        'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


        'For Each d As ReportParameterInfo In DrillThroughValues
        '    str = d.Values(0).ToString().Trim()




        'Next
        'If DrillThroughValues.Count = "4" Then


        'objr = e.Report.GetParameters()
        objr = localReport.GetParameters()
        Dim Sqlparam(3) As SqlParameter
        Sqlparam(0) = New SqlParameter("@ct_dt", objr.Item(0).Values(0).ToString())
        Sqlparam(1) = New SqlParameter("@day", objr.Item(1).Values(0).ToString())
        Sqlparam(2) = New SqlParameter("@app", objr.Item(2).Values(0).ToString())
        Sqlparam(3) = New SqlParameter("@sch_year", ddl_schyear.SelectedValue)
      
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_pending_days_summary_sub", Sqlparam)
        reportDSDetail = New ReportDataSource("ds_detail", ds.Tables(0))
        localReport.DataSources.Add(reportDSDetail)
        'Else
        'objr = localReport.GetParameters()
        'Dim Sqlparam(1) As SqlParameter
        'Try

        '    Sqlparam(0) = New SqlParameter("@Title", objr.Item(0).Values(0).ToString())
        '    Sqlparam(1) = New SqlParameter("@group ", objr.Item(1).Values(0).ToString())
        '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count_sub", Sqlparam)
        '    reportDSDetail = New ReportDataSource("DataSet1", ds.Tables(0))
        '    localReport.DataSources.Add(reportDSDetail)
        'Catch ex As Exception
        '    objdl.VBShowMess("NullReferenceException: " & ex.Message)

        'End Try









        '' Pnl_data.Visible = True


        'End If
    End Sub

    'Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
    '    schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
    '    bind(schyr)
    'End Sub

    'Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged

    '    schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
    '    bind(schyr)
    '    ReportViewer1.LocalReport.Refresh()

    'End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        bind(ddl_schyear.SelectedValue)
    End Sub
End Class



