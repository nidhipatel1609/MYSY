
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports System.Net.NetworkInformation

Public Class PFMS_Print_Batch_Generated_data
    Inherits System.Web.UI.Page
    Dim ds, ds1, ds2, ds3, ds4, ds5 As New DataSet
    Dim retdiff As Integer
    Dim yeardata As String
    Dim objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       

        If Not IsPostBack Then


            'Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()

            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
            ReportViewer1.SizeToReportContent = True
            ReportViewer1.ShowRefreshButton = True
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local


            Dim obj As New DBmanager
            ' Dim ds As New DataSet
            ' Dim sqlparam As SqlParameter
            Dim sqlparam1(1) As SqlParameter

            'sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
            sqlparam1(0) = New SqlParameter("@batch_id", Session("batchid"))
            sqlparam1(1) = New SqlParameter("@phaseid", Session("phaseidbatch"))
            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "PFMS_Batch_createddata", sqlparam1)
            '  ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
            '   ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
            'ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
            'ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)

            '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
            Dim _Massembly As Assembly
            _Massembly = Assembly.GetExecutingAssembly()
            Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.PFMS_Print_Batch_Generated_data.rdlc"))
            ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
            Dim objreportdata As New ReportDataSource("DS_PrintReport", ds.Tables(0))
            'Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
            'Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
            ' Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
            '  Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
            ReportViewer1.LocalReport.DataSources.Add(objreportdata)
            'ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
            'ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
            Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
            ReportViewer1.LocalReport.SetParameters(reportparametre)

            ' ReportViewer1.LocalReport.SetParameters(RptParameters)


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
            'Response.Flush()
            'Response.Close()

            ReportViewer1.LocalReport.Refresh()
        End If
    End Sub

End Class