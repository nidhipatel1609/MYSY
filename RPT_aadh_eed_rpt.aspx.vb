Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO



Public Class RPT_aadh_eed_rpt
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim schyr As Integer
    Dim SqlStr As String
    Dim flag As Integer = 0

    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("Designation") = "ha"
        'Session("DesignationID") = 1582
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

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged

        ReportViewer1.LocalReport.Refresh()
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        'ReportViewer1.LocalReport.Dispose()
        bind(schyr)
        'ReportViewer1.LocalReport.Refresh()


    End Sub

    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub


    Public Sub bind(ByVal schyr As Integer)

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record, ds, ds_group As DataSet
        Dim sqlparam(0) As SqlParameter


        sqlparam(0) = New SqlParameter("@sch_year", schyr)

        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_Aadhar_seed_info", sqlparam)


        'ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_CategoryWise_Total")
        'ds_group = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count")
        If ds_record.Tables(0).Rows.Count > 0 Then

            'Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\Rpt_Aadhar_seed.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds", ds_record.Tables(0))

            Dim reportDSDetail1 As ReportDataSource
            reportDSDetail1 = New ReportDataSource("ds1", ds_record.Tables(1))
            'reportDSDetail1 = New ReportDataSource("DS_Applcation_summary", ds.Tables(0))
            'reportDSDetail_grp = New ReportDataSource("DataSet1", ds_group.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)

            If Session("flag") = "0" Then
                Dim reportparametre1 As New ReportParameter("ReportParameter1", ddl_schyear.SelectedValue)
                ReportViewer1.LocalReport.SetParameters(reportparametre1)
            End If
          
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
            ' Session("flag") = "0"
            ReportViewer1.LocalReport.Refresh()
        Else
            'Pnl_data.Visible = False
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


        Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
        'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


        'For Each d As ReportParameterInfo In DrillThroughValues
        '    str = d.Values(0).ToString().Trim()

        'Next


            'objr = e.Report.GetParameters()
            objr = localReport.GetParameters()
            Dim Sqlparam(2) As SqlParameter
            Sqlparam(0) = New SqlParameter("@apptype", objr.Item(0).Values(0).ToString())
            Sqlparam(1) = New SqlParameter("@index", objr.Item(1).Values(0).ToString())
            Sqlparam(2) = New SqlParameter("@sch_year", ddl_schyear.SelectedValue)


            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_Aadhar_seed_info_sub", Sqlparam)
            reportDSDetail = New ReportDataSource("DS", ds.Tables(0))
            localReport.DataSources.Add(reportDSDetail)
        Session("flag") = "1"
    End Sub
End Class