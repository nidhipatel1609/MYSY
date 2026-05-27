Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class Frm_sahay_verification_sheet
    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet
    Dim message As String
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim lock As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'Session("DesignationID") = 1532
            '1H115B225166'
            'Session("DesignationID") = 2061

            '-----01/Sep/2014-----'
            rbl_hrd.SelectedValue = "2"
            pnl_barcode.Visible = True
            txt_stid.Focus()
            '----01/Sep/2014----'

            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
        

        End If
        'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        'mnu.Visible = False

    End Sub
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_N_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            txt_stid.Focus()
        End If
    End Sub

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click




        If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
            End If
            strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Session("strid") = strid
            bind()
        Else
            '---Added 18/Jun/2014  - Standard added---'

            '---Added 18/Jun/2014  - Standard added---'



            'txt_stid.Focus()
            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                strid = txt_stid.Text
                Session("strid") = strid
                bind()

            End If


        End If

    End Sub
    Public Sub bind()
        'Dim StudentId As String
        '  StudentId = Session("strid")
        '  'Try
        '  ReportViewer1.ShowParameterPrompts = False
        '  ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        '  ReportViewer1.SizeToReportContent = True
        '  ReportViewer1.ShowRefreshButton = True
        '  ReportViewer1.ShowToolBar = True
        '  ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

        '  Dim obj As New DBmanager
        '  ' Dim ds As New DataSet
        '  Dim sqlparam As SqlParameter

        '  sqlparam = New SqlParameter("@StudentId", StudentId)
        '  ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_RPT_Sahay_Appln_Verification_Sheet_A", sqlparam)

        '  '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
        '  Dim _Massembly As Assembly
        '  _Massembly = Assembly.GetExecutingAssembly()
        '  Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Appln_Sahay_Verification_sheet.rdlc"))
        '  ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        '  Dim objreportdata As New ReportDataSource("DS_Appln_Verification", ds.Tables(0))
        '  ReportViewer1.LocalReport.DataSources.Add(objreportdata)

        '  '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

        '  Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
        '  Dim streamids As String() = Nothing
        '  Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
        '  Dim format As String = "PDF"

        '  deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
        '  Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
        '  Response.Clear()

        '  If format = "PDF" Then
        '      Response.ContentType = "application/pdf"
        '      Response.AddHeader("Content-disposition", "filename=Report1.pdf")
        '      'ElseIf format = "Excel" Then
        '      '    Response.ContentType = "application/excel"
        '      '    Response.AddHeader("Content-disposition", "filename=Report.xls")
        '  End If

        '  Response.OutputStream.Write(bytes, 0, bytes.Length)
        '  Response.OutputStream.Flush()
        '  Response.OutputStream.Close()
        '  Response.Flush()
        '  Response.Close()

        '  ReportViewer1.LocalReport.Refresh()
        '  ' Catch ex As Exception
        '  ' Throw ex

        Dim StudentId As String
        StudentId = Session("strid")
        'Try
        Dim sqlparam As SqlParameter
        Dim obj As New DBmanager
        sqlparam = New SqlParameter("@StudentId", StudentId)
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_RPT_Sahay_Appln_Verification_Sheet_A", sqlparam)

        If ds.Tables(0).Rows.Count > 0 Then
            lock = ds.Tables(0).Rows(0)("DocVerfyLocked").ToString()
            If lock = "Y" Then

                'Dim url As String = "Frm_print_sahay_verification.aspx"
                'Dim s As String = "window.open('" & url + "', 'width=800,height=800,left=100,top=100,resizable=yes');"
                'ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
                ScriptManager.RegisterStartupScript(Page, GetType(Page), "OpenWindow", "window.open('Frm_print_sahay_verification.aspx');", True)
                'Response.Redirect("~\Frm_print_sahay_verification.aspx")


            Else
                objdl.VBShowMess("Verification is not locked!!")
            End If


        End If
    End Sub

    '--------------- 20-AUG-2015 - Below one is original Code - Working -------------------'
    'Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
    '    Dim dsBarcode = New DataSet
    '    dsBarcode.Tables.Add("Barcode")
    '    dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
    '    dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
    '    Dim drEntryPage As DataRow
    '    drEntryPage = dsBarcode.Tables("Barcode").NewRow()
    '    Dim temp As String

    '    temp = Barcode

    '    Dim sImage As System.Drawing.Image

    '    sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
    '    Dim ms = New System.IO.MemoryStream()
    '    sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
    '    drEntryPage("Barcode") = ms.ToArray()
    '    drEntryPage("ApplicationNo") = "Student ID : " & temp
    '    dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
    '    Return dsBarcode
    'End Function
    '--------------- 20-AUG-2015 - Above one is original Code - Working -------------------'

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
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(strid).Tables("Barcode")))
    End Sub

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False

            bind_board(ddl_board)
            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================
        ElseIf rbl_std.SelectedValue = "H" Then
            td_s1.Visible = True
            td_s2.Visible = True
            rbl_stream.SelectedValue = 1

            '===================04 oct 2015===================
            bind_board(ddl_board)


            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================

        ElseIf rbl_std.SelectedValue = "D" Then

            td_s1.Visible = False
            td_s2.Visible = False

            ' rbl_stream.SelectedValue = 1
            Dim item As New ListItem("(DtoD)", 3)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 3
            '===================04 oct 2015===================

            bind_dboard(ddl_board)

            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            '=================== diploma  15-3-2016 ===========================
        End If
    End Sub
End Class