Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO

Public Class District_commi_sahay_taluka
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String


    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 236
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        ''Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        ''Session("UserID") = 72
        ''Session("FullName") = "A J Desai"
        ''Session("UserName") = "aj"
        ''Session("Schyr") = 2017
        'Session("UserName") = "Aashish"
        'Session("Rolestr") = "236"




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

        Dim sqlparam(2) As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam(0) = New SqlParameter("@sch_year", schyr)

        ' Dim sqlparam(1) As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam(1) = New SqlParameter("@gender", ddlgender.SelectedValue)
        sqlparam(2) = New SqlParameter("@category", ddlcate.SelectedValue)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_dist_commi_sahay_taluka", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\Rpt_dist_commi_sahay_taluka.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_dist_commi_sahay_taluka", ds_record.Tables(0))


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

    End Sub

    Protected Sub ddlgender_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlgender.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub ddlcate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlcate.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        ReportViewer1.LocalReport.Refresh()
    End Sub
End Class