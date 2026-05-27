Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports System.Net.NetworkInformation

Public Class Frm_Application_Receipt
    Inherits System.Web.UI.Page
    Dim ds, ds1, dss As New DataSet
    Dim message As String
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim lock As String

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

    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            path = path.Replace("/Reports", "")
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
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = "ABC"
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
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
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
                '1H115B225166'


            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = "Abc"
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
        'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        'mnu.Visible = False

    End Sub
    Public Sub bind_board(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Bind_Board_sp"
            objdl.DDLFill(sqlstr, "Name", "id", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = "Abc"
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
    End Sub
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try
            Dim SqlStr As String
            SqlStr = "A_Bind_diploma_Board_sp"
            objdl.DDLFill(SqlStr, "Name", "id", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = "Abc"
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
    End Sub
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Get_N_Controlyear"
            objdl.GetYear(sqlstr, "year1", "id", ddl)
            ddl.SelectedValue = Year(Now())
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = "Abc"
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

            Session("strid") = strid

            'txt_stid.Focus()
            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                Session("strid") = strid
                strid = txt_stid.Text
                bind()

            End If


        End If

    End Sub
    Public Sub bind()
        Try
            ' Alert 1: Method start
            'ClientScript.RegisterStartupScript(Me.GetType(), "alert_start", "alert('1. Method started');", True)

            Dim obj As New DBmanager
            Dim sqlparam As New SqlParameter("@StudentId", Session("strid"))

            Dim ds As DataSet = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)

            ' Alert 2: Dataset loaded
            'ClientScript.RegisterStartupScript(Me.GetType(), "alert_ds_loaded", $"alert('2. Dataset loaded. Tables: {ds.Tables.Count}');", True)

            If ds.Tables.Count > 1 AndAlso ds.Tables(1).Rows.Count > 0 Then


                'Dim alertText As New System.Text.StringBuilder()
                'alertText.Append("DataSet Values:\n")

                '' Limit to 3 rows to avoid long alerts
                'For i As Integer = 0 To Math.Min(2, ds.Tables(0).Rows.Count - 1)
                '    alertText.Append("Row " & (i + 1).ToString() & ": ")

                '    For Each col As DataColumn In ds.Tables(0).Columns
                '        alertText.Append(col.ColumnName & "=" & ds.Tables(0).Rows(i)(col).ToString() & ", ")
                '    Next

                '    alertText.Append("\n")
                'Next


                Dim lock As String = ds.Tables(1).Rows(0)("DocVerfyLocked").ToString()

                '' Alert 3: Lock status
                'ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock", $"alert('3. Lock status: {lock}');", True)

                If lock = "Y" Then
                    ' Alert 4: Proceed to report
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock_yes", "alert('4. Verification is locked. Proceeding to generate report...');", True)

                    ' Load Main Report
                    Dim _Massembly As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly()
                    Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt.rdlc"))
                    ReportViewer1.LocalReport.LoadReportDefinition(mainReport)

                    ' Alert 5: Main report loaded
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_report_loaded", "alert('5. Main RDLC report loaded');", True)

                    ' Load data for report
                    Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))

                    ' Load SSO Data
                    Dim dss As DataSet = objdl.get_ssodata_for_print(Session("strid"))
                    Dim sso_uname As String = dss.Tables(0).Rows(0)("Full_name").ToString()
                    Dim sso_oname As String = dss.Tables(0).Rows(0)("Office_Name").ToString()

                    Dim objuserinfo As New ReportDataSource("DataSet1", dss.Tables(0))

                    '' Alert 6: Parameter values one-by-one
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param1", $"alert('6. Parameter 1 (Full Name): {sso_uname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param2", $"alert('7. Parameter 2 (Office Name): {sso_oname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param3", $"alert('8. Parameter 3 (Full Name): {sso_uname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param4", $"alert('9. Parameter 4 (Office Name): {sso_oname}');", True)

                    '' Set Report Parameters
                    'Dim ReportParameter1 As New ReportParameter("ReportParameter1", sso_uname)
                    'Dim ReportParameter2 As New ReportParameter("ReportParameter2", sso_oname)
                    'Dim ReportParameter3 As New ReportParameter("ReportParameter3", sso_uname)
                    'Dim ReportParameter4 As New ReportParameter("ReportParameter4", sso_oname)

                    'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {
                    '    ReportParameter1, ReportParameter2, ReportParameter3, ReportParameter4
                    '})

                    '' Alert 10: Parameters set
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_params_set", "alert('10. Report parameters have been set');", True)

                    ' Add Data Source
                    ReportViewer1.LocalReport.DataSources.Add(objreportdata)
                    ReportViewer1.LocalReport.DataSources.Add(objuserinfo)

                    ' Load Subreport
                    Dim subReport1 As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
                    ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)

                    AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
                    Session("AttachmentDS") = "SP_Barcode"

                    ' Alert 11: Before rendering PDF
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_render_start", "alert('11. Rendering PDF report...');", True)

                    ' Render PDF
                    Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
                    Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
                    Dim streamids As String() = Nothing
                    Dim format As String = "PDF"

                    deviceInfo = "<DeviceInfo><SimplePageHeaders>True</SimplePageHeaders></DeviceInfo>"

                    Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)

                    ' Alert 12: PDF rendered
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_pdf_done", $"alert('12. PDF generated. Size: {bytes.Length} bytes');", True)

                    ' Send PDF to browser
                    Response.Clear()
                    Response.ContentType = "application/pdf"
                    Response.AddHeader("Content-disposition", "filename=Report1.pdf")
                    Response.BinaryWrite(bytes)
                    Response.Flush()
                    Response.End()
                Else
                    ' Alert: Lock not enabled
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock_no", "alert('Verification is not locked!');", True)
                End If
            Else
                ' Alert: Dataset not valid
                ClientScript.RegisterStartupScript(Me.GetType(), "alert_nodata", "alert('No data found or missing verification status');", True)
            End If

        Catch ex As Exception
            ' Error alert
            Dim errMsg As String = ex.Message.Replace("'", "").Replace(vbCrLf, " ")
            ClientScript.RegisterStartupScript(Me.GetType(), "alert_error", $"alert('Error: {errMsg}');", True)
        End Try

        'Try
        '    ' Alert 1: Method start


        '    Dim obj As New DBmanager
        '    Dim sqlparam As SqlParameter = New SqlParameter("@StudentId", Session("strid"))
        '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)

        '    ' Alert 2: DataSet loaded


        '    If ds.Tables.Count > 1 AndAlso ds.Tables(1).Rows.Count > 0 Then
        '        Dim lock As String = ds.Tables(1).Rows(0)("DocVerfyLocked").ToString()

        '        ' Alert 3: Lock status value


        '        If lock = "Y" Then
        '            ' Alert 4: Lock confirmed, before loading report


        '            Dim _Massembly As Assembly = Assembly.GetExecutingAssembly()
        '            Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt.rdlc"))
        '            ReportViewer1.LocalReport.LoadReportDefinition(mainReport)

        '            ' Alert 5: Main report loaded


        '            Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))

        '            dss = objdl.get_ssodata_for_print(Session("strid"))
        '            Dim sso_uname As String = dss.Tables(0).Rows(0)("Full_name").ToString()
        '            Dim sso_oname As String = dss.Tables(0).Rows(0)("Office_Name").ToString()

        '            Dim ReportParameter1 As New ReportParameter("ReportParameter1", sso_uname)
        '            Dim ReportParameter2 As New ReportParameter("ReportParameter2", sso_oname)
        '            Dim ReportParameter3 As New ReportParameter("ReportParameter3", sso_uname)
        '            Dim ReportParameter4 As New ReportParameter("ReportParameter4", sso_oname)
        '            ReportViewer1.LocalReport.SetParameters(ReportParameter1)
        '            ReportViewer1.LocalReport.SetParameters(ReportParameter2)
        '            ReportViewer1.LocalReport.SetParameters(ReportParameter3)
        '            ReportViewer1.LocalReport.SetParameters(ReportParameter4)



        '            ReportViewer1.LocalReport.DataSources.Add(objreportdata)

        '            Dim subReport1 As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
        '            ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)



        '            AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
        '            Session("AttachmentDS") = "SP_Barcode"

        '            ' Alert 8: Before rendering PDF


        '            Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
        '            Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
        '            Dim streamids As String() = Nothing
        '            Dim format As String = "PDF"

        '            deviceInfo = "<DeviceInfo><SimplePageHeaders>True</SimplePageHeaders></DeviceInfo>"
        '            Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)

        '            ' Now send PDF, no more alerts will work beyond this point
        '            Response.Clear()
        '            Response.ContentType = "application/pdf"
        '            Response.AddHeader("Content-disposition", "filename=Report1.pdf")
        '            Response.BinaryWrite(bytes)
        '            Response.Flush()
        '            Response.End()
        '        Else
        '            ClientScript.RegisterStartupScript(Me.GetType(), "alert_unlock", "alert('Verification is not locked!');", True)
        '        End If
        '    Else
        '        ClientScript.RegisterStartupScript(Me.GetType(), "alert_nodata", "alert('No data or missing verification status');", True)
        '    End If

        'Catch ex As Exception
        '    Dim errMsg As String = ex.Message.Replace("'", "").Replace(vbCrLf, " ")
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert_error", $"alert('Error: {errMsg}');", True)
        'End Try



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
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(strid).Tables("Barcode")))
    End Sub

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged

        'If rbl_std.SelectedValue = "S" Then
        '    td_s1.Visible = False
        '    td_s2.Visible = False

        '    '===================04 oct 2015===================
        '    '   rbl_stream.SelectedValue = 2
        '    Dim item As New ListItem("(ssc)", 0)
        '    Me.rbl_stream.Items.Add(item)
        '    rbl_stream.SelectedValue = 0

        '    '===================04 oct 2015===================
        'Else
        '    td_s1.Visible = True
        '    td_s2.Visible = True
        '    rbl_stream.SelectedValue = 1

        '    '===================04 oct 2015===================



        '    Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
        '    rbl_stream.Items.Remove(item_to_remove)

        '    '===================04 oct 2015===================

        'End If
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False

            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            bind_board(ddl_board)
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
            '=================== diploma  15-3-2016 ===========================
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