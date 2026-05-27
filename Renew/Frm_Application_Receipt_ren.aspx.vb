Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports System.Net.NetworkInformation

Public Class Frm_Application_Receipt_ren
    Inherits System.Web.UI.Page
    Dim ds, ds1, ds3, ds2, ds5, ds4 As New DataSet
    Dim message As String
    Dim retdiff As Integer
    Dim yeardata, ssoadd As String
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim lock As String

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 119094
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'Session("StudentId") = "1H114B700639"
        'Session("Office_Eng") = "Dharamsinh Desai University"
        'Session("FullName") = "Aashish Desai"
        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            path = path.Replace("/Renew", "")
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
                pnl_barcode.Visible = True


            End If
            'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
            'mnu.Visible = False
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
    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Get_N_ControlyearN"
            objdl.GetYear(sqlstr, "year1", "id", ddl)
            ddl.SelectedValue = Year(Now())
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


        Try

            If rbl_hrd.SelectedValue = 1 Then

                If txt_seatno.Text = "" Then
                    message = "Enter the SeatNo First"
                    objdl.VBShowMess(message)
                    txt_seatno.Focus()
                End If


                Dim dsstuid As DataSet
                dsstuid = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                If dsstuid.Tables(0).Rows.Count <> 0 Then
                    strid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                Else
                    objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                    Exit Sub
                End If

                ' strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)


                '   bind()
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
                    'strid = UCase(strid)
                    'Dim s1 As String = strid
                    'Dim words As String() = s1.Split(New Char() {"H"c})
                    'If words(0).Length > 1 Then
                    '    strid = strid.Substring(1)
                    'End If



                    'bind()

                End If


            End If

            Session("StudentId") = strid
            'Try
            ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")

            If ds4.Tables(0).Rows.Count = 0 Then
                objdl.VBShowMess("Please insert valid student information..")
                Exit Sub

            End If
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            ds = objdl.Verify_password_ren(Session("StudentId"), retdiff)

            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("DocVerfyLocked").ToString()
                If lock = "Y" Then
                    'Dim url As String = "~/Renew/Frm_Application_Recipt_ren_print.aspx"
                    'Dim s As String = "window.open('" & url + "', 'width=800,height=800,left=100,top=100,resizable=yes');"
                    'ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

                    Response.Redirect("~/Renew/Frm_Application_Recipt_ren_print.aspx")

                Else
                    objdl.VBShowMess("Please verify all documents to take a print out!!..")
                    Exit Sub
                End If
                ' Page.ClientScript.RegisterStartupScript(Me.GetType(), "open", "window.open(~/Reports/Frm_PrintForm.aspx?StudentId=' + '" + CStr(Session("StudentId")) + "',blank", "left=20,top=20,width=1000,height=1140,toolbar=0,resizable=1") ');", True)
            Else

                objdl.VBShowMess("Please insert valid student information..")

            End If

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


    End Sub



    'Public Sub bind()
    '    'Dim StudentId As String

    '    'StudentId = Session("StudentId")

    '    'Try

    '    ' Session("Office_Guj") = "Nirma University"


    '    Session("StudentId") = strid ' "1H114B700079"
    '    ssoadd = Session("Office_Guj")

    '    ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")

    '    yeardata = "for " + ds4.Tables(0).Rows(0)("byear").ToString() + " (Year-" + ds4.Tables(0).Rows(0)("ID").ToString() + ")"


    '    'Try
    '    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

    '    Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()


    '    ReportViewer1.ShowParameterPrompts = False
    '    ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
    '    ReportViewer1.SizeToReportContent = True
    '    ReportViewer1.ShowRefreshButton = True
    '    ReportViewer1.ShowToolBar = True
    '    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

    '    Dim obj As New DBmanager
    '    ' Dim ds As New DataSet
    '    Dim sqlparam As SqlParameter
    '    Dim sqlparam1(1) As SqlParameter
    '    Dim sso_uname As String
    '    Dim sso_oname As String
    '    If Session("FullName") = Nothing Then
    '        sso_oname = "office"
    '        sso_uname = "name"
    '    Else
    '        sso_oname = Session("Office_Eng")
    '        sso_uname = Session("FullName")
    '    End If


    '    sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
    '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)
    '    ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
    '    '  ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
    '    ' ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
    '    ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)
    '    'ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
    '    If ds2.Tables(0).Rows.Count > 0 Then
    '        lock = ds2.Tables(0).Rows(0)("DocVerfyLocked").ToString()
    '        If lock = "Y" Then
    '            Dim _Massembly As Assembly
    '            _Massembly = Assembly.GetExecutingAssembly()
    '            Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt_renew.rdlc"))
    '            ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
    '            Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))
    '            '    Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
    '            Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
    '            Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
    '            ' Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
    '            '  ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
    '            Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre)
    '            Dim reportparametre2 As New ReportParameter("ReportParameter2", ssoadd)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre2)
    '            Dim reportparametre3 As New ReportParameter("ReportParameter3", sso_uname)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre3)
    '            Dim _Sassembly1 As Assembly
    '            _Sassembly1 = Assembly.GetExecutingAssembly()
    '            Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
    '            ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
    '            AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
    '            Session("AttachmentDS") = "SP_Barcode"

    '            '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

    '            Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
    '            Dim streamids As String() = Nothing
    '            Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
    '            Dim format As String = "PDF"

    '            deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
    '            Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
    '            Response.Clear()

    '            If format = "PDF" Then
    '                Response.ContentType = "application/pdf"
    '                Response.AddHeader("Content-disposition", "filename=Report1.pdf")
    '                'ElseIf format = "Excel" Then
    '                '    Response.ContentType = "application/excel"
    '                '    Response.AddHeader("Content-disposition", "filename=Report.xls")
    '            End If

    '            Response.OutputStream.Write(bytes, 0, bytes.Length)
    '            Response.OutputStream.Flush()
    '            Response.OutputStream.Close()
    '            Response.Flush()
    '            Response.Close()

    '            ReportViewer1.LocalReport.Refresh()
    '            ' Catch ex As Exception
    '            ' Throw ex

    '            '  Finally
    '            'con.Close()

    '            ' End Try
    '        Else
    '            objdl.VBShowMess("Verification is not locked!!")
    '        End If


    '    End If
    '    'Below one line code is working'
    '    'ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

    '    'Dim reportDSDetail As ReportDataSource
    '    'reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
    '    '' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

    '    'ReportViewer1.LocalReport.DataSources.Clear()
    '    'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

    '    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'


    'End Sub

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

    'Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
    '    e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(Session("StudentId1")).Tables("Barcode")))
    'End Sub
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
    End Sub
    '=================== diploma  15-3-2016 ===========================


    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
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