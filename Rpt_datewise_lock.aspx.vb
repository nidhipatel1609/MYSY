Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient

Public Class Rpt_datewise_lock
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim SqlStr As String

    Private Sub Rpt_datewise_lock(sender As Object, e As System.EventArgs) Handles Me.Init

        '-----14/OCT/2015----------'
        'Session("Designation") = "Help Desk Controller"
        'Session("userid") = 20
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"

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
        '-----14/OCT/2015----------'

    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then

            district()
            bind_reportyear(DDL_year)
        End If
    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)
        ddl.Items.Insert(0, New ListItem("All", 0))
    End Sub

    Protected Sub btn_Show_Click(sender As Object, e As EventArgs) Handles btn_Show.Click
        'If ddl_app_type.SelectedValue = "0" Then
        '    objdl.VBShowMess("No Record founds for the date.")
        '    Exit Sub
        'End If

        bind()
    End Sub

    Public Sub district()
        SqlStr = "Y_Bind_district_sp"
        objdl.DDLFill(SqlStr, "District_Name", "dcode", ddlCDistrict)
        ddlCDistrict.Items.Insert(0, New ListItem("--All--", 0))
        'shifting
        'objdl.DDLFill(SqlStr, "District_Name", "dcode", ddl_Schdis)
        'ddl_Schdis.Items.Insert(0, New ListItem("--Select District--", 0))
        'shifting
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
        Dim sqlparam(4) As SqlParameter

        Session("schyear") = DDL_year.SelectedValue
        sqlparam(0) = New SqlParameter("@sdt", txt_sdate.Text)
        sqlparam(1) = New SqlParameter("@edt", txt_edate.Text)
        sqlparam(2) = New SqlParameter("@app", ddl_app_type.SelectedValue)
        sqlparam(3) = New SqlParameter("@dist", ddlCDistrict.SelectedValue)
        sqlparam(4) = New SqlParameter("@sch_year", DDL_year.SelectedValue)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_datewise_lock", sqlparam)

        If ds_record.Tables(0).Rows.Count > 0 Or ds_record.Tables(1).Rows.Count > 0 Then
            Pnl_data.Visible = True
            ReportViewer1.LocalReport.ReportPath = "Rpt_datewise_lockrdlc.rdlc"
            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds", ds_record.Tables(0))
            Dim reportDSDetail2 As ReportDataSource
            reportDSDetail2 = New ReportDataSource("ds2", ds_record.Tables(1))


            Session("sdt") = txt_sdate.Text
            Session("edt") = txt_edate.Text


            Dim reportparametr1 As New ReportParameter("DATE1", txt_sdate.Text)
            ReportViewer1.LocalReport.SetParameters(reportparametr1)
            Dim reportparametr2 As New ReportParameter("DATE2", txt_edate.Text)
            ReportViewer1.LocalReport.SetParameters(reportparametr2)
            Dim reportparametr3 As New ReportParameter("APP", ddl_app_type.SelectedValue)
            ReportViewer1.LocalReport.SetParameters(reportparametr3)
            Dim reportparametr4 As New ReportParameter("schyear", ddl_app_type.SelectedValue)
            ReportViewer1.LocalReport.SetParameters(reportparametr4)


            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail2)



            'Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
            'Dim streamids As String() = Nothing
            'Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
            'Dim format As String = "PDF"

            'deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
            'Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
            'Response.Clear()

            'If format = "PDF" Then
            '    Response.ContentType = "application/pdf"
            '    Response.AddHeader("Content-disposition", "filename=Report1.pdf")

            'End If

            'Response.OutputStream.Write(bytes, 0, bytes.Length)
            'Response.OutputStream.Flush()
            'Response.OutputStream.Close()
            'Response.Flush()
            'Response.Close()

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
        Dim schyr As String
        schyr = Session("schyear")

        Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
        'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


        'For Each d As ReportParameterInfo In DrillThroughValues
        '    str = d.Values(0).ToString().Trim()




        'Next
        'If DrillThroughValues.Count = "4" Then


        'objr = e.Report.GetParameters()
        objr = localReport.GetParameters()
        Dim Sqlparam(6) As SqlParameter
        Sqlparam(0) = New SqlParameter("@sdt", txt_sdate.Text)
        Sqlparam(1) = New SqlParameter("@edt", txt_edate.Text)
        Sqlparam(2) = New SqlParameter("@app", ddl_app_type.SelectedValue)
        Sqlparam(3) = New SqlParameter("@dist", ddlCDistrict.SelectedValue)
        Sqlparam(4) = New SqlParameter("@sch_year", DDL_year.SelectedValue)
        Sqlparam(5) = New SqlParameter("@rdate", objr.Item(0).Values(0))
        Sqlparam(6) = New SqlParameter("@rtype", objr.Item(1).Values(0))
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_datewise_lock_sub", Sqlparam)
        reportDSDetail = New ReportDataSource("DS", ds.Tables(0))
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



    Protected Sub ddlCDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCDistrict.SelectedIndexChanged

    End Sub
End Class