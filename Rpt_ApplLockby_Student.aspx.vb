Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Public Class Rpt_ApplLockby_Student
    Inherits System.Web.UI.Page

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
        Dim objdl As New Registration_DB

        'Dim ds_record, ds As DataSet
        Dim ds As DataSet


        'ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_Total_Appication")
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Rpt_StuLockList_A")
        If ds.Tables(0).Rows.Count > 0 Then

            Pnl_Student_Lock_Data.Visible = True

            ReportViewer1.LocalReport.ReportPath = "Rpt_StudentLockedAppl.rdlc"

            Dim reportDSDetail1 As ReportDataSource
            ' reportDSDetail = New ReportDataSource("Total_Application", ds_record.Tables(0))
            reportDSDetail1 = New ReportDataSource("DS_StudentLock_List", ds.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)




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
            Pnl_Student_Lock_Data.Visible = False
            objdl.VBShowMess("No Record founds.")
        End If
    End Sub
End Class