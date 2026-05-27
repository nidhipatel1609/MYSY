Imports System.Data.SqlClient
Imports System.Data
Imports System.Net.NetworkInformation
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class frm_aadh_verify
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim da As New SqlDataAdapter
    'Dim irtn As Integer
    Dim irtn As Long
    Dim objent As New Registration
    Private verify As AadharVerifySJED
    Dim ds, ds1, dss As New DataSet
    Dim strupr As Integer
    Dim lock As String
    Dim cms_sec As New CMS_Security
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
    Dim IPAddress, filename As String
    Private Sub Frm_Doc_Verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 231
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2019
        Try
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
                '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
            End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()
                '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            IPAddress = Request.UserHostAddress.ToString()
            If Not IsPostBack Then
                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())

                divDocVerification.Visible = False
                divAadhdata.Visible = False
                divStudentDetails.Visible = False
                div_btn.Visible = False
                pnl_barcode.Visible = True

                strupr = Convert.ToInt32(Session("DesignationID"))
                '**************************************code for disavle menu**********************************
                'Session("UserName") = "Aashish"
                'Session("UserID") = 20
                'Session("Designation") = "Senior Technical Director"
                'If Session("Designation") = "Senior Technical Director" Then
                '    ' Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
                '    '    mnu.Items(2).ChildItems(0).Enabled = False
                '    '**************or ***************

                '    ' TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(2)
                '    For Each item__1 As MenuItem In TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items
                '        If item__1.Text.Contains("Action") Then
                '            Dim str As String = item__1.ChildItems(1).Text
                '            item__1.ChildItems.RemoveAt(1)

                '        End If
                '    Next
                'End If
            End If
            'If stu_hdn.Value Is Nothing Then
            'Else
            '    If stu_hdn.Value <> Session("strid") Then

            '        message = "Please login again"
            '        objdl.VBShowMess(message)
            '        Response.Redirect("Frm_Doc_Verification.aspx")
            '    End If
            'End If

            IPAddress = Request.UserHostAddress.ToString()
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

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try
            If rbl_hrd.SelectedValue = 1 Then

                If txt_seatno.Text = "" Then
                    message = "Enter the SeatNo First"
                    objdl.VBShowMess(message)
                    txt_seatno.Focus()
                    Exit Sub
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
                Session("strid") = strid
                Session("strid") = strid
                Dim ds As DataSet




                bind()
            Else
                '---Added 18/Jun/2014  - Standard added---'

                '---Added 18/Jun/2014  - Standard added---'



                If txt_stid.Text = "" Then
                    message = "Kindly use the barcode reader device to get Student details"
                    objdl.VBShowMess(message)
                    Exit Sub
                Else
                    strid = txt_stid.Text
                    Session("strid") = strid
                    Session("strid") = strid
                    Dim ds As DataSet
                    strupr = Convert.ToInt32(Session("DesignationID"))




                    bind()
                End If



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
    Public Sub bind()
        Try
            Dim ds As New DataSet
            Dim ds3 As New DataSet
            Dim mstr As String

            stu_hdn.Value = Session("strid")



            strupr = Convert.ToInt32(Session("DesignationID"))
            'If Session("Rolestr").ToString.Contains("236") Or strupr = 1582 Then

            'Else
            ds = objdl.Check_schyear(Session("strid"), "F", 0)



            If ds.Tables(0).Rows(0)("valid").ToString = "E" Then
                objdl.VBShowMess("You are not eligible.")
                Exit Sub
            End If

            'If ds.Tables(0).Rows(0)("applockstat").ToString.ToUpper <> "Y" Then
            '    objdl.VBShowMess("Student has not locked the application.Please lock the application")
            '    Exit Sub
            'End If


            'If ds.Tables(0).Rows(0)("valid").ToString = "N" Then
            '    objdl.VBShowMess("Last date of submission of document for year " + ds.Tables(0).Rows(0)("syear").ToString + " is over.")
            '    Exit Sub
            'End If

            'ds = objdl.checkschlogin(Session("strid"), "fresh")
            'If ds.Tables(0).Rows(0)("stat") = "N" Then

            '    'ScriptManager.RegisterStartupScript(TryCast(sender, Control), Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not allowed to login for this year's scholarship.');window.location='frm_stu_notice.aspx';", True)
            '    If ds.Tables(0).Rows(0)("eliyear").ToString = "" Then

            '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('This student is not allowed to login for this year scholarship..');window.location='Frm_Doc_Verification.aspx';", True)
            '        Exit Sub
            '    Else

            '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('This student is not allowed to login for this year scholarship..');window.location='Frm_Doc_Verification.aspx';", True)
            '        Exit Sub


            '    End If





            'End If




            ' End If


            '-------To check Whether StudentID exists in Student Registeration Table or Not----'
            ds3 = objdl.Check_StuID(strid)
            'If ds3.Tables(0).Rows(0)("StudentId") > 0 Then

            '=================================================================================10feb2016

            If ds3.Tables(2).Rows.Count > 0 Then
                mstr = "This student is blocked due to this reason: " + ds3.Tables(2).Rows(0)("Block_reason").ToString

                objdl.VBShowMess(mstr)
                Exit Sub


            End If
            '===================================================================================10feb2016
            If ds3.Tables(0).Rows.Count > 0 Then



                Pnl_login.Visible = False
                Session("strid") = strid
                ds = objdl.Doc_Verification(strid)
                GVDocument.DataSource = ds
                GVDocument.DataBind()


                divDocVerification.Visible = True
                lbl_print.Text = ds3.Tables(0).Rows(0)("print_id").ToString
                lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
                txt_aadhname.Text = ds3.Tables(0).Rows(0)("Student").ToString


                lbl_gender.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                Session("MobileNo") = ds3.Tables(0).Rows(0)("MobileNo").ToString

                If ds3.Tables(0).Rows(0)("AadhVerfyLock").ToString.ToUpper = "Y" Then



                    txt_aadhname.Text = ds3.Tables(0).Rows(0)("AadhVerfyName").ToString
                    lbl_status.Text = "Yes, Aadhaar Data is correct"
                    lbl_status.ForeColor = Drawing.Color.Green
                    Session("AadhVerfyLock") = "Y"
                    lbn_Aadhar.Visible = False
                Else

                    txt_aadhname.Text = ""
                    lbl_status.Text = "Pending"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"
                    lbn_Aadhar.Visible = True


                End If

                lbl_Aadhnum.Text = ds3.Tables(0).Rows(0)("aadhar_no").ToString

                divAadhdata.Visible = True
                divStudentDetails.Visible = True
                divStudentDetails.Disabled = True
                div_btn.Visible = True







            Else

                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please try again');window.location='frm_aadh_verify.aspx';", True)
            End If

            '------------------------------------------------------------------------------------------------'
            Session("seatno") = txt_seatno.Text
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





    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        'Dim str As String = "Installation_Note"
        download(id)
    End Sub
    Public Sub download(id1 As String)
        Try
            Dim id As String = id1
            Dim stid As String
            Dim f_name As String
            Dim contentType As String
            stid = Session("strid")
            Dim file As DataTable = objdl.Download_Doc(stid, id)

            If (file.Rows.Count > 0) Then

                Dim row As DataRow = file.Rows(0)


                'If (id = "PP" Or id = "SS") Then
                '    f_name = "File_" + id + ".jpeg"
                '    contentType = ".jpeg"
                'Else

                '    f_name = "File_" + id + ".pdf"
                '    contentType = ".pdf"
                'End If
                f_name = "File_" + id + file.Rows(0)("doc_ext").ToString()
                contentType = "." + file.Rows(0)("doc_ext").ToString()
                If IsDBNull(row("Document_data")) Then
                    objdl.VBShowMess("File is not Uploaded Correctly")
                    Exit Sub
                End If
                Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())
                Session("Doc_Ext") = file.Rows(0)("doc_ext").ToString()
                Session("Doc") = data
                Session("img_enc") = data
                Dim queryString As String = "ViewDocument.aspx"
                Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

                Dim bol As Boolean

                Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)

                ' Send the file to the browser

                'Response.AddHeader("Content-type", contentType)
                ''to download file
                'Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
                ''to download file
                '' Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)

                'Response.BinaryWrite(data)
                'Response.Flush()
                'Response.[End]()
            Else
                objdl.VBShowMess("Student has not Uploaded this Document")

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

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        'Pnl_login.Visible = True
        'txt_seatno.Text = ""
        'txt_stid.Text = ""
        'txt_stid.Focus()
        'divStudentDetails.Visible = False
        'divDocVerification.Visible = False
        'divAadhdata.Visible = False
        'div_btn.Visible = False
        'lbl_status.Text = "Pending"
        'lbl_status.ForeColor = Drawing.Color.Black

        Response.Redirect("frm_aadh_verify.aspx")

    End Sub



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




    Protected Sub lbn_Aadhar_Click(sender As Object, e As EventArgs) Handles lbn_Aadhar.Click
        Try
            Dim aadhvery As String


            If txt_aadhname.Text = "" Then
                objdl.VBShowMess("Please enter Name as Aadhaar.")
                txt_aadhname.Focus()
                Exit Sub
            End If

            Dim ret_string As String
            verify = New AadharVerifySJED
            ret_string = verify.verifyAadhar(lbl_Aadhnum.Text.Trim, txt_aadhname.Text, lbl_gender.Text.ToString.Substring(0, 1).ToUpper)
            Dim myDelims As String() = New String() {"~!~"}
            Dim parts As String() = ret_string.Split(myDelims, StringSplitOptions.None)
            If parts(1).ToString.ToUpper = "Y" Then
                lbl_status.Text = "Yes, Aadhaar Data is correct"
                lbl_status.ForeColor = Drawing.Color.Green
                aadhvery = "Y"
                Session("AadhVerfyLock") = "Y"
            Else
                If parts(2).ToString = "100" Then
                    lbl_status.Text = "No, Aadhaar Data is incorrect"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                ElseIf parts(2).ToString = "998" Then
                    lbl_status.Text = "Invalid Aadhaar Number"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                Else
                    lbl_status.Text = "Please try again Aadhar error code:" + parts(2).ToString
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                End If
            End If
            Session("Part") = parts(2)

            tcase = (StrConv(txt_aadhname.Text, VbStrConv.ProperCase))


            Dim aadh As String = Convert.ToString(lbl_Aadhnum.Text)

            Dim conf As DataSet
            conf = objdl.insert_Aadh_name(Session("strid"), tcase, aadh, parts, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))




            If conf.Tables(0).Rows(0)("confirm").ToString = "Y" Then

            Else
                lbl_status.Text = "Aadhaar number already exists for this year."
                lbl_status.ForeColor = Drawing.Color.Red
                Session("AadhVerfyLock") = "N"
                Exit Sub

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

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Session("strid") = Session("strid")
        Session("appln") = "Fresh"
        Response.Redirect("~/frm_stu_docs.aspx")


    End Sub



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





    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
    End Sub

    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("ren_year_id") = ddl_ren.SelectedValue
    End Sub
End Class