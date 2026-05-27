Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class Frm_PrintForm
    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet
    Public Function RemoveInvalidUnicode(input As String) As String
        If String.IsNullOrEmpty(input) Then Return input
        Return New String(input.Where(Function(c) Not Char.IsSurrogate(c)).ToArray())
    End Function
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("StudentId") = "Rpt_PrintForm.rdlc"
        'Session("name") = "AS"

        If Session("StudentId") = Nothing Or Session("StudentId") = "" Then
            Response.Redirect("~/frm_stu_notice.aspx")
        End If


    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '--------------------31/May/2014--------------------------'
        Dim StudentId As String
        StudentId = Session("StudentId")
        'Try

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

        Dim obj As New DBmanager
        ' Dim ds As New DataSet
        Dim sqlparam As SqlParameter
        For Each table As DataTable In ds.Tables
            For Each row As DataRow In table.Rows
                For i As Integer = 0 To table.Columns.Count - 1
                    If table.Columns(i).DataType Is GetType(String) Then
                        If Not IsDBNull(row(i)) Then
                            row(i) = RemoveInvalidUnicode(row(i).ToString())
                        End If
                    End If
                Next
            Next
        Next
        For Each table As DataTable In ds1.Tables
            For Each row As DataRow In table.Rows
                For i As Integer = 0 To table.Columns.Count - 1
                    If table.Columns(i).DataType Is GetType(String) Then
                        If Not IsDBNull(row(i)) Then
                            row(i) = RemoveInvalidUnicode(row(i).ToString())
                        End If
                    End If
                Next
            Next
        Next
        sqlparam = New SqlParameter("@StudentId", StudentId)
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)
        ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
        'Below one line code is working'
        'ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

        'Dim reportDSDetail As ReportDataSource
        'reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
        '' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

        'ReportViewer1.LocalReport.DataSources.Clear()
        'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
        Dim _Massembly As Assembly
        _Massembly = Assembly.GetExecutingAssembly()
        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_PrintForm.rdlc"))
        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        Dim objreportdata As New ReportDataSource("DS_PrintReport", ds.Tables(0))
        Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
        ReportViewer1.LocalReport.DataSources.Add(objreportdata)
        ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
        ' ReportViewer1.LocalReport.SetParameters(RptParameters)


        'Dim ReportParameter1 As New ReportParameter("ReportParameter1", yeardata)
        'ReportViewer1.LocalReport.SetParameters(ReportParameter1)
        'Dim ReportParameter2 As New ReportParameter("ReportParameter2", yeardata)
        'ReportViewer1.LocalReport.SetParameters(ReportParameter2)

        Dim _Sassembly1 As Assembly
        _Sassembly1 = Assembly.GetExecutingAssembly()
        Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
        ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
        Session("AttachmentDS") = "SP_Barcode"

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
        ' Catch ex As Exception
        ' Throw ex

        '  Finally
        'con.Close()

        ' End Try
        '--------------------31/May/2014--------------------------'

    End Sub



    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
    Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
        Dim dsBarcode = New DataSet
        dsBarcode.Tables.Add("Barcode")
        dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
        dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
        Dim drEntryPage As DataRow
        drEntryPage = dsBarcode.Tables("Barcode").NewRow()
        Dim temp As String

        temp = Barcode
        Dim sImage As System.Drawing.Image

        sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
        Dim ms = New System.IO.MemoryStream()
        sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
        drEntryPage("Barcode") = ms.ToArray()
        drEntryPage("ApplicationNo") = "Student ID : " & temp
        dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
        Return dsBarcode
    End Function
    Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(Session("StudentId")).Tables("Barcode")))
    End Sub
    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
   
End Class