Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Public Class Frm_UserWise_App_locked

    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"

        'Session("Designation") = "Help Desk Controller"
        'Session("DesignationID") = 1582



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
            bind_reportyear(ddl_schyear)
            bind_district(ddl_dist)
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)

            bind()
        End If

    End Sub

    Public Sub bind_district(ByVal ddl As DropDownList)



        SqlStr = "A_Get_office_district"

        objdl.GetYear(SqlStr, "district", "value", ddl)
        ddl.Items.Insert(0, New ListItem("--ALL--", "--ALL--"))
    End Sub


    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub
    Public Sub bind()

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        Dim ds, ds_group As DataSet
        Dim sqlparam(1) As SqlParameter

        ' schyr = Convert.ToInt32(Session("Sch_year"))

        sqlparam(0) = New SqlParameter("@sch_year", schyr)
        sqlparam(1) = New SqlParameter("@districtname", ddl_dist.SelectedValue)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_UserWise_App_Lock", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            ReportViewer1.LocalReport.ReportPath = "User_Wise_App_Lock.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("DataSet1", ds_record.Tables(0))

         

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds for the date.")
        End If

    End Sub

    Protected Sub ReportViewer1_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles ReportViewer1.Drillthrough
        Dim obj As DBmanager = New DBmanager
        Dim localReport As LocalReport = DirectCast(e.Report, LocalReport)
        Dim objr As ReportParameterInfoCollection
        Dim ds As New DataSet()
        Dim reportDSDetail As ReportDataSource
        'Dim str As String



        Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
        'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


        'For Each d As ReportParameterInfo In DrillThroughValues
        '    str = d.Values(0).ToString().Trim()




        'Next
        'If DrillThroughValues.Count = "4" Then


        'objr = e.Report.GetParameters()
        objr = localReport.GetParameters()
        Dim Sqlparam(1) As SqlParameter
        Sqlparam(0) = New SqlParameter("@uid", objr.Item(0).Values(0).ToString())
        Sqlparam(1) = New SqlParameter("@sch_year", objr.Item(1).Values(0).ToString())
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_UserWise_App_Lock", Sqlparam)
        reportDSDetail = New ReportDataSource("DataSet1", ds.Tables(0))
        localReport.DataSources.Add(reportDSDetail)

    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind()
    End Sub

    Protected Sub ddl_dist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_dist.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind()
    End Sub
End Class