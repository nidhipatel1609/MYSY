Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class WebForm1
    Inherits System.Web.UI.Page
    Dim webref As New Cmpr_data.WebService
    Dim obj As New Registration_DB
    Dim db As New DBmanager
    Dim ds As New DataSet
    Dim rtval As Integer

    Private Sub WebForm1_Init(sender As Object, e As System.EventArgs) Handles Me.Init

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ds = webref.fetch_studentid()
        'Dim i As Integer = 0
        'For i = 0 To ds.Tables(0).Rows.Count - 1

        '    rtval = obj.webservice_insert_seatno("SCC", ds.Tables(0).Rows(i)(0).ToString())

        'Next (i)
        rtval = obj.truncate_table()
        If rtval < 0 Then
            obj.webservice_insert_seatno1(ds.Tables(0))
        Else
            obj.VBShowMess("Error plz try again!!")
        End If


    End Sub



    Protected Sub Rbl_record_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Rbl_record.SelectedIndexChanged
        If Rbl_record.SelectedValue = "1" Then
            bind("Match_record_both_Scholarship")
        Else
            bind("NotMatch_record_both_Scholarship")
        End If
    End Sub
    Public Sub bind(ByVal sp As String)

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local


        ds = db.ExecuteDataSet(CommandType.StoredProcedure, sp)
        If ds.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            ReportViewer1.LocalReport.ReportPath = "rpt_Match_record.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("Ds_match_record", ds.Tables(0))


            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)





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
            obj.VBShowMess("No Record founds.")
        End If
    End Sub

End Class