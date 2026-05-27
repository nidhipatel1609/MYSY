
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports System.Net.NetworkInformation

Public Class Frm_printform_renewal
    Inherits System.Web.UI.Page
    Dim ds, ds1, ds2, ds3, ds4, ds5 As New DataSet
    Dim retdiff As Integer
    Dim yeardata As String
    Dim objdl As New Registration_DB

    Public Function RemoveInvalidUnicode(input As String) As String
        If String.IsNullOrEmpty(input) Then Return input
        Return New String(input.Where(Function(c) Not Char.IsSurrogate(c)).ToArray())
    End Function
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
     
        If Session("StudentId") = Nothing Or Session("StudentId") = "" Then
            Response.Redirect("~/frm_stu_notice.aspx")
        End If
    End Sub



    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Try
        '--------------------31/May/2014--------------------------'


        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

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



        If (Session("rensta") = 1) Then
            ds4 = objdl.Loadyrrenstats(Session("StudentId"), retdiff, "A_Get_Rmain_Yr_renstatus")
            yeardata = ds4.Tables(0).Rows(0)("ID").ToString() + " (" + ds4.Tables(0).Rows(0)("byear").ToString() + ")"
        Else
            ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")
            yeardata = ds4.Tables(0).Rows(0)("ID").ToString() + " (" + ds4.Tables(0).Rows(0)("byear").ToString() + ")"

        End If
        'Try

        If (Session("rensta") = 1) Then
            retdiff = retdiff
        Else
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

        End If


        'Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local


        Dim obj As New DBmanager
        ' Dim ds As New DataSet
        Dim sqlparam As SqlParameter
        Dim sqlparam1(1) As SqlParameter

        sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
        sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
        sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)
        '  ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
        '   ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
        ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
        ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)


        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
        Dim _Massembly As Assembly
        _Massembly = Assembly.GetExecutingAssembly()
        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.printform_renew.rdlc"))
        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        Dim objreportdata As New ReportDataSource("DS_PrintReport", ds.Tables(0))
        Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
        Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
        ' Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
        '  Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
        ReportViewer1.LocalReport.DataSources.Add(objreportdata)
        ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
        ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
        ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
        ' ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
        'Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
        'ReportViewer1.LocalReport.SetParameters(reportparametre)

        ' ReportViewer1.LocalReport.SetParameters(RptParameters)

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

    End Sub

    'Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
    '    Dim dsBarcode = New DataSet
    '    dsBarcode.Tables.Add("Barcode")
    '    dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
    '    dsBarcode.Tables("Barcode").Columns.Add("StudentId", System.Type.GetType("System.String"))
    '    Dim drEntryPage As DataRow
    '    drEntryPage = dsBarcode.Tables("Barcode").NewRow()
    '    Dim temp As String

    '    temp = Barcode
    '    Dim sImage As System.Drawing.Image

    '    sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
    '    Dim ms = New System.IO.MemoryStream()
    '    sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
    '    drEntryPage("Barcode") = ms.ToArray()
    '    drEntryPage("StudentId") = "StudentId: " & temp
    '    dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
    '    Return dsBarcode
    'End Function

    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
    Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
        Try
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
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Function
    Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)

        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(Session("StudentId")).Tables("Barcode")))
    End Sub
    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

End Class