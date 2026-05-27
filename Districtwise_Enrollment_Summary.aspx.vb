Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO



Public Class Districtwise_Enrollment_Summary
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim SqlStr As String
    Dim schyr As Integer

    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init


        'Session("Designation") = "ha"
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

   
    Public Sub bind_reportyear(ByVal ddl As DropDownList)

        SqlStr = "A_Get_Schyr_report"
        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            AddHandler ReportViewer1.Drillthrough, AddressOf ReportViewer1_Drillthrough
            bind_reportyear(ddl_schyear)
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
            Session("schyear") = schyr
            bind(schyr)

        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        Session("schyear") = schyr

        ReportViewer1.LocalReport.Refresh()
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

        Dim sqlparam(4) As SqlParameter


        sqlparam(0) = New SqlParameter("@UniCode", -1)
        sqlparam(1) = New SqlParameter("@InstCode", -1)
        sqlparam(2) = New SqlParameter("@course", -1)
        sqlparam(3) = New SqlParameter("@sch_year", schyr)
        sqlparam(4) = New SqlParameter("@apptype", -1)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Uni_Inst_Course_Summary", sqlparam)
        'ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_CategoryWise_Total")
        'ds_group = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count")
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\Districtwise_Enrollment_Summary.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_Uni_Inst_Course", ds_record.Tables(0))
            'reportDSDetail1 = New ReportDataSource("DS_Applcation_summary", ds.Tables(0))
            'reportDSDetail_grp = New ReportDataSource("DS_GroupSummary", ds_group.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)
            'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail_grp)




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
            ReportViewer1.Reset()

            objdl.VBShowMess("No Record founds.")
        End If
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
        Dim Sqlparam(6) As SqlParameter
        Sqlparam(0) = New SqlParameter("@comm", -1)
        Sqlparam(1) = New SqlParameter("@UniCode ", objr.Item(1).Values(0).ToString())
        Sqlparam(2) = New SqlParameter("@InstCode", objr.Item(2).Values(0).ToString())
        Sqlparam(3) = New SqlParameter("@course", objr.Item(3).Values(0).ToString())
        Sqlparam(4) = New SqlParameter("@index", Convert.ToInt32(objr.Item(4).Values(0)))
        Sqlparam(5) = New SqlParameter("@sch_year", schyr)
        Sqlparam(6) = New SqlParameter("@apptype", Convert.ToInt32(objr.Item(5).Values(0)))

        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_get_stu_com_Uni_Inst_Course_Summary", Sqlparam)
        reportDSDetail = New ReportDataSource("ds_stu", ds.Tables(0))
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



    'Protected Sub ReportViewer1_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles ReportViewer1.Drillthrough
    '    Dim obj As DBmanager = New DBmanager
    '    Dim localReport As LocalReport = DirectCast(e.Report, LocalReport)
    '    Dim objr As ReportParameterInfoCollection
    '    Dim ds As New DataSet()
    '    Dim reportDSDetail As ReportDataSource
    '    'Dim str As String


    '    Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
    '    'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


    '    'For Each d As ReportParameterInfo In DrillThroughValues
    '    '    str = d.Values(0).ToString().Trim()

    '    'Next
    '    If DrillThroughValues.Count = "3" Then


    '        'objr = e.Report.GetParameters()
    '        objr = localReport.GetParameters()
    '        Dim Sqlparam(2) As SqlParameter
    '        Sqlparam(0) = New SqlParameter("@board", objr.Item(0).Values(0).ToString())
    '        Sqlparam(1) = New SqlParameter("@stream ", objr.Item(1).Values(0).ToString())
    '        Sqlparam(2) = New SqlParameter("@category", objr.Item(2).Values(0).ToString())


    '        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_CategoryWise_Total_sub", Sqlparam)
    '        reportDSDetail = New ReportDataSource("ds_total_App_Sub", ds.Tables(0))
    '        localReport.DataSources.Add(reportDSDetail)
    '    Else
    '        objr = localReport.GetParameters()
    '        Dim Sqlparam(1) As SqlParameter
    '        Try

    '            Sqlparam(0) = New SqlParameter("@Title", objr.Item(0).Values(0).ToString())
    '            Sqlparam(1) = New SqlParameter("@group ", objr.Item(1).Values(0).ToString())
    '            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count_sub", Sqlparam)
    '            reportDSDetail = New ReportDataSource("DataSet1", ds.Tables(0))
    '            localReport.DataSources.Add(reportDSDetail)
    '        Catch ex As Exception
    '            objdl.VBShowMess("NullReferenceException: " & ex.Message)

    '        End Try









    '        ' Pnl_data.Visible = True


    '    End If
    'End Sub

    'Protected Sub ddl_apptype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_apptype.SelectedIndexChanged
    '    schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
    '    bind(schyr)
    '    Session("schyear") = schyr

    '    ReportViewer1.LocalReport.Refresh()
    'End Sub
End Class