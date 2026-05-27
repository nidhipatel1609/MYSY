Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO

Public Class category_gender_sahay
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String


    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "aj"
        'Session("Schyr") = 2017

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

        Dim sqlparam(3) As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam(0) = New SqlParameter("@sch_year", schyr)
        sqlparam(1) = New SqlParameter("@app_type", ddl_app_type.SelectedValue)
        sqlparam(2) = New SqlParameter("@cat_type", DDl_cat.SelectedValue)
        sqlparam(3) = New SqlParameter("@gen_type", DDl_gen.SelectedValue)

        ' Dim sqlparam(1) As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))



        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_cat_gen_count", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\Rpt_category_gender_sahay.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_dist_commi_sahay", ds_record.Tables(0))


            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)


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
        '  ddl.Items.Insert(0, New ListItem("All", 0))
    End Sub


    Protected Sub ddl_app_type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_app_type.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub DDl_cat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDl_cat.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub DDl_gen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDl_gen.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub
End Class