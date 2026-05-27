Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.Cryptography
Imports System.Data.DataSet
Imports System.Globalization

Imports System.Net.NetworkInformation

Public Class Frm_Del_Reg
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objent As New Registration
    Dim retVal, retVal2, retVal3 As Long
    Dim ds As New DataSet
    Dim Msg As String
    Dim SqlStr As String
    Dim studentid As String
    Dim flag As Int16 = 0
    Dim loss As String = "N"

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("name") = "Aashish"
        'Session("std") = "H"
        'Session("Martyr") = "N"
        'Session("ph") = "N"
        'Session("Cast") = "N"
        'Session("StudentId") = "1H114B700079"
        'Session("MobNo") = "N"
        'Session("Pr_Sci") = "N"
        'Session("HF") = "N"
        'Session("std") = "H"
        'Session("adm_year") = 2017

        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("Frm_Del_notice.aspx")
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
        If IsPostBack = False Then
            txt_ifsc.Attributes.Add("onmousedown", "return noCopyMouse(event);")
            txt_ifsc.Attributes.Add("onkeydown", "return noCopyKey(event);")

            txt_ifsc_conf.Attributes.Add("onmousedown", "return noCopyMouse(event);")
            txt_ifsc_conf.Attributes.Add("onkeydown", "return noCopyKey(event);")

            TxtBankAC.Attributes.Add("onmousedown", "return noCopyMouse(event);")
            TxtBankAC.Attributes.Add("onkeydown", "return noCopyKey(event);")

            TxtBankAC_conf.Attributes.Add("onmousedown", "return noCopyMouse(event);")
            TxtBankAC_conf.Attributes.Add("onkeydown", "return noCopyKey(event);")

            ViewState("checkstu") = Session("StudentId")
            '---- 20/JUL/2015 ------'

            ' Lbl_spec_remarks.Text = (Session("special_rem").ToString).ToString

            '---- 20/JUL/2015 ------'
            ' Session("Pr_Sci") = Nothing


            'ddlCategory.Items.Clear()



            '  TabContainer1.ActiveTabIndex = 0
            district()
            '=================== diploma  15-3-2016 ===========================
            If Session("std").ToString() = "D" Then
                'TabContainer1.Tabs(1).HeaderText = "Diploma Information"
                '  lbltp.Text = "Diploma Information"
                bind_dboard(ddl_board)
            Else
                bind_board(ddl_board)

            End If


            '=================== diploma  15-3-2016 ===========================
            bind_Disability(ddl_disabty)
            'shifting
            'Month()
            'shifting

            post()
            'bind_year(ddlPYear)
            Bind_BankAC()

            'If Session("std") = "S" Then
            '    rbl_std.SelectedValue = "S"
            'Else
            '    rbl_std.SelectedValue = "H"
            'End If

            If Session("Martyr") = "Y" Then
                pnl_fatherhd_marytyr.Visible = True
                chk_fservice.Checked = True
                chk_fservice.Enabled = False
            Else
                pnl_fatherhd_marytyr.Visible = False
                chk_fservice.Checked = False


            End If
            If Session("ph") = "Y" Then
                rbl_disability.SelectedValue = "Y"
                rbl_disability.Enabled = False
                pnl_disable.Visible = True
            Else
                rbl_disability.SelectedValue = "N"
                pnl_disable.Visible = False
                rbl_disability.Enabled = True
            End If
            If Session("Cast") = "Y" Then
                ddlCategory.Items.Remove("General")

            End If

            txt_mobile.Enabled = False
            'Added 03/MARCH/2015 -12.30 PM
            'btn_save.Enabled = False
            'Added 03/MARCH/2015 -12.30 PM

            fetch_studentdata(Session("StudentId"))
            lbl_name.Text = "Welcome: " + Session("name").ToString()
            lbl_seatno.Text = "(Seat No.: " + txt_stno.Text + ")"
            check_Application_loak(Session("StudentId"))


        End If

        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='Frm_Del_notice.aspx';", True)
            Exit Sub
        End If

        If Me.txt_ifsc.Text.Trim().Length > 0 Then
            Me.txt_ifsc.Attributes.Add("value", Me.txt_ifsc.Text)
        End If

        If Me.TxtBankAC.Text.Trim().Length > 0 Then
            Me.TxtBankAC.Attributes.Add("value", Me.TxtBankAC.Text)
        End If

        'If lbl_name.Text <> "Welcome: " + Session("name").ToString() Then
        '    Response.Redirect("Frm_Del_Home.aspx")
        'End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try


    End Sub


    Public Sub check_Application_loak(ByVal stid As String)
        'Try
        Dim lock As String
        Dim ds As New DataSet
        ds = objdl.Check_application_lock(stid)
        lock = ""
        If ds.Tables(0).Rows.Count > 0 Then
            lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
            If lock = "N" Then
                lbl_lock_status.Text = "your Application is in Edit Mode"
                student_editmode(stid)
                img_unlock.Visible = True
                ing_lock.Visible = False
                btn_save.Visible = True
                btn_save.Text = "Update"

            ElseIf lock = "Y" Then
                lbl_lock_status.Text = "your Application is Locked"
                student_editmode(stid)
                ing_lock.Visible = True
                img_unlock.Visible = False
                btn_save.Visible = True
                btn_save.Text = "Update"
                DisableInputs(Page.Controls)
                objdl.VBShowMess("your Application is locked so you can not update your data.")
                btn_cancel.Enabled = True

            End If
        Else
            lbl_lock_status.Text = "your Application is in Fresh Mode"
            img_unlock.Visible = True
        End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub
    Private Sub DisableInputs(ByVal ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Enabled = False
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).Enabled = False

            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = False
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = False
            End If

            DisableInputs(ctrl.Controls)
        Next
    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try
            SqlStr = "A_Bind_diploma_Board_sp"
            objdl.DDLFill(SqlStr, "Fullname", "id", ddl)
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

    Public Sub bind_board(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_Bind_Board_sp"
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
    Public Sub bind_Disability(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_Bind_Disability_sp"
            objdl.DDLFill(SqlStr, "Disability", "id", ddl)
            ddl.Items.Insert(0, New ListItem("--Select Disability--", 0))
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
    Public Sub bind_Course(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_Bind_Course_sp"
            objdl.DDLFill(SqlStr, "Course_Name", "CourseID", ddl)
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
    Public Sub fetch_studentdata(ByVal stid As String)
        'Try
        Dim ds As New DataSet


        ds = objdl.student_data(stid)
        If ds.Tables(0).Rows.Count > 0 Then

            '=========================== Aashish 04 th oct 2015================================

            If ds.Tables(0).Rows(0)("Std").ToString() = "12" Then
                rbl_std.SelectedValue = "H"
                r_stream.Visible = True
                r_group.Visible = True
                pnl_gujno.Visible = True


                Rbtn_strm.SelectedValue = ds.Tables(0).Rows(0)("Stream").ToString()
                If Rbtn_strm.SelectedValue = "1" Then
                    pnl_gujno.Visible = True
                    ddl_group.Enabled = True
                Else
                    pnl_gujno.Visible = False
                    ddl_group.Enabled = False
                End If
                'shifting
                'l1.InnerText = "-: Std:12th (HSC) School Information:-"
                'l2.InnerText = "-: Details of Class 12th Examination :-"
                'shifting
            ElseIf ds.Tables(0).Rows(0)("Std").ToString() = "10" Then
                rbl_std.SelectedValue = "S"
                r_stream.Visible = False
                r_group.Visible = False
                pnl_gujno.Visible = False
                'shifting
                'l1.InnerText = "-: Std:10th (SSC) School Information:-"
                'l2.InnerText = "-: Details of Class 10th Examination :-"
                'shifting
                '=================== diploma  15-3-2016 ===========================

            ElseIf ds.Tables(0).Rows(0)("Std").ToString() = "13" Then
                rbl_std.SelectedValue = "D"
                r_stream.Visible = False
                r_group.Visible = False
                pnl_gujno.Visible = False
                'shifting
                'Label17.Text = "ઉમેદવારે ડિપ્લોમા અભ્યાસક્રમ પાસ કર્યાની માહિતી નીચે આપવી."

                'lbl_perc.Text = "Aggregate Percentage"
                'lbl_pertile.Text = "Merit Percentage"

                'Label14.Text = "ઉપર જણાવેલ 'Eligible percentage' ની માહિતી ACPC ધ્વારા પ્રવેશ ના નિયમો મુજબ આપવામા આવેલ છે."
                'l1.InnerText = "-: Diploma Information:-"
                'l2.InnerText = "-: Details of Diploma Examination :-"
                'lbl_schol.Text = "Institute Name"
                'lbl_ScAdd.Text = "Institute Address"
                'rw_Diptype.Visible = True
                'shifting

                Rbtn_strm.SelectedValue = ds.Tables(0).Rows(0)("Stream").ToString()
                If Rbtn_strm.SelectedValue = "1" Then
                    pnl_gujno.Visible = True
                    ddl_group.Enabled = True
                Else
                    pnl_gujno.Visible = False
                    ddl_group.Enabled = False
                End If



            End If

            '=================== diploma  15-3-2016 ===========================




            '=========================== Aashish 04 th oct 2015================================
            'Rbtn_strm.SelectedValue = ds.Tables(0).Rows(0)("Stream").ToString()
            'If Rbtn_strm.SelectedValue = "1" Then
            '    pnl_gujno.Visible = True
            '    ddl_group.Enabled = True
            'Else
            '    pnl_gujno.Visible = False
            '    ddl_group.Enabled = False
            'End If




            ddl_board.SelectedValue = ds.Tables(0).Rows(0)("Board").ToString()
            txt_stno.Text = ds.Tables(0).Rows(0)("seatNo").ToString()
            txtNameofstudnt.Text = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
            '  Dim d As Date = (ds.Tables(0).Rows(0)("DateOfBirth").ToString())
            txtDOB.Text = ds.Tables(0).Rows(0)("DateOfBirth").ToString()

            Session("corona_eli") = ds.Tables(0).Rows(0)("corona_eli").ToString()

            'Format("dd/MM/yyyy", d)
            'If ds.Tables(0).Rows(0)("Gender").ToString() = "Female" Then
            'If (ds.Tables(0).Rows(0)("Gender").ToString() = "Female" Or ds.Tables(0).Rows(0)("Gender").ToString() = "FEMALE" Or ds.Tables(0).Rows(0)("Gender").ToString() = "FEMALE " Or ds.Tables(0).Rows(0)("Gender").ToString() = "Female ") Then
            '    rbGender.SelectedIndex = 1
            'End If
            'If (ds.Tables(0).Rows(0)("Gender").ToString() = "MALE" Or ds.Tables(0).Rows(0)("Gender").ToString() = "Male" Or ds.Tables(0).Rows(0)("Gender").ToString() = "Male " Or ds.Tables(0).Rows(0)("Gender").ToString() = "MALE ") Then
            '    rbGender.SelectedIndex = 0
            'End If
            If ds.Tables(0).Rows(0)("Category").ToString().Trim = "" Then

                '  ddlCategory.Items.Insert(0, New ListItem("--Select--", 0))
                ddlCategory.SelectedValue = "--Select--"

            Else

                ddlCategory.SelectedValue = ds.Tables(0).Rows(0)("Category").ToString().Trim
            End If
            txt_mobile.Text = Session("MobNo")      'ds.Tables(0).Rows(0)("MobileNo").ToString()
            txtCEmailID.Text = ds.Tables(0).Rows(0)("EmailID").ToString()
            txtCAdd1.Text = ds.Tables(0).Rows(0)("CAdd1").ToString()


            'shifting 
            'If ds.Tables(0).Rows(0)("Percentage").ToString() <> Nothing Then
            '    txt_perc.Text = ds.Tables(0).Rows(0)("Percentage").ToString()
            'Else
            '    txt_perc.Text = ""
            'End If

            'txt_perctile.Text = ds.Tables(0).Rows(0)("Percentile").ToString()

            'If txt_perc.Text = "" Then
            '    txt_perc.Enabled = True
            'End If
            'If txt_perctile.Text = "" Then
            '    txt_perctile.Enabled = True
            '    '=================== diploma  15-3-2016 ===========================
            '    rw_per.Visible = False
            '    '=================== diploma  15-3-2016 ===========================
            'End If

            'txt_Schname.Text = ds.Tables(0).Rows(0)("School_Name").ToString()
            'txt_Sadd.Text = ds.Tables(0).Rows(0)("School_address").ToString()
            'lbl_pyear.Text = ds.Tables(0).Rows(0)("passing_year").ToString()
            'shifting 


            Session("Pr_Sci") = ds.Tables(0).Rows(0)("Pr_Sci").ToString()




            'txt_Schname.Text = ds.Tables(0).Rows(0)("School_Name").ToString()
            'txt_Sadd.Text = ds.Tables(0).Rows(0)("School_address").ToString()
            ' ddlPYear.SelectedValue = ds.Tables(0).Rows(0)("passing_year").ToString()


        End If


        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub
    Public Sub student_editmode(ByVal stid As String)
        'Try
        Dim ds_edit As New DataSet
        Dim hfstr As String
        ds_edit = objdl.Student_Editdata(stid)
        If ds_edit.Tables(0).Rows.Count > 0 Then


            'hfstr = ds_edit.Tables(0).Rows(0)("Req_Document").ToString()

            'If hfstr.Contains("HF") Then
            '    Session("HF") = "Y"
            'Else
            '    Session("HF") = "N"
            'End If


            ddl_board.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCBoardId").ToString()
            Rbtn_strm.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCStreamId").ToString()
            If Rbtn_strm.SelectedValue = "1" Then
                pnl_gujno.Visible = True
                txt_jee.Text = ds_edit.Tables(0).Rows(0)("Gujcet_JEE").ToString()
                ddl_group.Enabled = True
            Else
                pnl_gujno.Visible = False
                ddl_group.Enabled = False
            End If
            txtNameofstudnt.Text = ds_edit.Tables(0).Rows(0)("Student").ToString()
            ' Dim d As Date = (ds_edit.Tables(0).Rows(0)("DOB").ToString())
            txtDOB.Text = (ds_edit.Tables(0).Rows(0)("DOB").ToString())
            'Format("dd/MM/yyyy", d)
            If ds_edit.Tables(0).Rows(0)("Gender").ToString() = "Female" Then
                rbGender.SelectedIndex = 1
            Else
                rbGender.SelectedIndex = 0
            End If

            ddlCategory.SelectedValue = ds_edit.Tables(0).Rows(0)("Category").ToString().Trim
            ddl_group.SelectedValue = ds_edit.Tables(0).Rows(0)("groups").ToString().Trim
            txt_mobile.Text = Session("MobNo")       'ds_edit.Tables(0).Rows(0)("MobileNo").ToString()
            txtCStdCode.Text = ds_edit.Tables(0).Rows(0)("STDCode").ToString()
            txtCLLNo.Text = ds_edit.Tables(0).Rows(0)("PhoneNo").ToString()
            txtCEmailID.Text = ds_edit.Tables(0).Rows(0)("EmailID").ToString()
            txtCAdd1.Text = ds_edit.Tables(0).Rows(0)("CAdd1").ToString()
            DDLState.SelectedValue = ds_edit.Tables(0).Rows(0)("STATE_CD").ToString()

            'DDLDistrict.Items.Clear()
            'DDLDistrict.Items.RemoveAt(0)
            BindDistrict(DDLState.SelectedValue)


            DDLDistrict.SelectedValue = ds_edit.Tables(0).Rows(0)("Bank_district").ToString()
            'BindBank()
            'DDLBank.SelectedValue = ds_edit.Tables(0).Rows(0)("BANK_CD").ToString()
            'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
            'DDLBranch.SelectedValue = ds_edit.Tables(0).Rows(0)("Bank_ID").ToString()
            'txt_ifsc_conf.TextMode = TextBoxMode.SingleLine
            'TxtBankAC_conf.TextMode = TextBoxMode.SingleLine

            TxtBankAC.Text = ds_edit.Tables(0).Rows(0)("Bank_AC").ToString()
            Txt_bank.Text = ds_edit.Tables(0).Rows(0)("Bank_name").ToString()
            txt_branch.Text = ds_edit.Tables(0).Rows(0)("Branch_name").ToString()
            txt_ifsc.Text = ds_edit.Tables(0).Rows(0)("Bank_ifsc_code").ToString()
            TxtBankAC_conf.Text = ds_edit.Tables(0).Rows(0)("Bank_AC").ToString()


            txt_ifsc_conf.Text = ds_edit.Tables(0).Rows(0)("Bank_ifsc_code").ToString()

            'txt_maadh.Text = ds_edit.Tables(0).Rows(0)("aadh_mother").ToString()
            'txt_faadh.Text = ds_edit.Tables(0).Rows(0)("aadh_father").ToString()

            ifsc.Visible = True
            Dim ifscdta As DataSet
            'ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
            'lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()

            ddlCDistrict.SelectedValue = ds_edit.Tables(0).Rows(0)("CDistID").ToString()
            Taluka(ddlCDistrict.SelectedValue)
            ddlCTaluka.SelectedValue = ds_edit.Tables(0).Rows(0)("CTalukaID").ToString()
            Village(ddlCTaluka.SelectedValue)
            ddlVillage.SelectedValue = ds_edit.Tables(0).Rows(0)("CCity").ToString()
            txtCPincode.Text = ds_edit.Tables(0).Rows(0)("CPinCode").ToString()
            txt_fathername.Text = ds_edit.Tables(0).Rows(0)("Father").ToString()

            loss = ds_edit.Tables(0).Rows(0)("LossAs").ToString() 'Session("Martyr")
            If loss = "Y" Then
                chk_fservice.Checked = True
                pnl_fatherhd_marytyr.Visible = True
                rbl_fathersta.SelectedValue = ds_edit.Tables(0).Rows(0)("Martyr_PH").ToString()
                ddl_fservice.SelectedValue = ds_edit.Tables(0).Rows(0)("ServiceIn").ToString()
                If ddl_fservice.SelectedValue = 5 Then
                    txt_fservice.Visible = True
                    txt_fservice.Text = ds_edit.Tables(0).Rows(0)("Father_ServiceIn").ToString()
                End If

            Else
                chk_fservice.Checked = False
                pnl_fatherhd_marytyr.Visible = False
            End If

            rbCitizen.SelectedValue = ds_edit.Tables(0).Rows(0)("ISCitizen").ToString()
            txt_mname.Text = ds_edit.Tables(0).Rows(0)("NameOfMother").ToString()

            ' --Added 05/OCT/2015--
            txt_PANM.Text = ds_edit.Tables(0).Rows(0)("PAN_Mother").ToString()
            txt_PANF.Text = ds_edit.Tables(0).Rows(0)("PAN_Father").ToString()
            '  --Added 05/OCT/2015--

            txt_fathermob.Text = ds_edit.Tables(0).Rows(0)("mob_Father").ToString()

            Txt_FIncome.Text = ds_edit.Tables(0).Rows(0)("Father_Income").ToString()
            Txt_MIncome.Text = ds_edit.Tables(0).Rows(0)("Mother_Income").ToString()
            Txt_OIncome.Text = ds_edit.Tables(0).Rows(0)("Other_Income").ToString()
            txt_income.Text = ds_edit.Tables(0).Rows(0)("Total_Income").ToString()
            occ_f.Text = ds_edit.Tables(0).Rows(0)("Father_proffession_othr").ToString()
            occ_m.Text = ds_edit.Tables(0).Rows(0)("Mother_proffession_othr").ToString()

            'shifting=====================

            'ddl_Schdis.SelectedValue = ds_edit.Tables(0).Rows(0)("SDistID").ToString()
            'STaluka(ddl_Schdis.SelectedValue)
            'ddl_Schtaluka.SelectedValue = ds_edit.Tables(0).Rows(0)("STalukaID").ToString()
            'school_Village(ddl_Schtaluka.SelectedValue)
            'ddl_Svillage.SelectedValue = ds_edit.Tables(0).Rows(0)("SVIllage").ToString()

            'txt_Schname.Text = ds_edit.Tables(0).Rows(0)("School_Name").ToString()
            'txt_Sadd.Text = ds_edit.Tables(0).Rows(0)("School_Address").ToString()

            ''ddlPYear.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCYear").ToString()
            'lbl_pyear.Text = ds_edit.Tables(0).Rows(0)("HSCYear").ToString()

            'Month()
            'ddlPMonth.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCMonth").ToString()

            'txt_perc.Text = ds_edit.Tables(0).Rows(0)("Percentage").ToString()
            'txt_perctile.Text = ds_edit.Tables(0).Rows(0)("Percentile").ToString()
            ' txt_depdet.Text = ds_edit.Tables(0).Rows(0)("diploma_type").ToString()
            'shifting=====================

            TxtBankAC.Text = ds_edit.Tables(0).Rows(0)("Bank_AC").ToString()

            'Dim dsbank As DataSet
            'dsbank = objdl.GetBankById(Integer.Parse(ds_edit.Tables(0).Rows(0)("Bank_ID").ToString()))
            'DDLState.SelectedValue = dsbank.Tables(0).Rows(0)("State_CD").ToString()
            'DDLDistrict.SelectedValue = dsbank.Tables(0).Rows(0)("District_CD").ToString()
            'DDLBank.SelectedValue = dsbank.Tables(0).Rows(0)("Bank_CD").ToString()
            'DDLBranch.SelectedValue = ds_edit.Tables(0).Rows(0)("Bank_ID").ToString()

            If ds_edit.Tables(0).Rows(0)("PH").ToString() = "Y" Then
                rbl_disability.SelectedIndex = 0
                pnl_disable.Visible = True
            Else
                rbl_disability.SelectedIndex = 1
            End If
            ddl_disabty.SelectedValue = ds_edit.Tables(0).Rows(0)("Disability").ToString()
            txt_disability.Text = ds_edit.Tables(0).Rows(0)("Percentage_disability").ToString()
            rbl_bpl.SelectedValue = ds_edit.Tables(0).Rows(0)("bpl").ToString()

            If ds_edit.Tables(0).Rows(0)("Martyr_PH").ToString() = "M" Then
                rblMartyr.SelectedValue = "Y"
            End If


            If rbl_bpl.SelectedValue = "Y" Then
                pnl_Bpl.Visible = True
                txt_bpl_cardNo.Text = ds_edit.Tables(0).Rows(0)("bpl_cardNo").ToString()
                txt_bpl_score.Text = ds_edit.Tables(0).Rows(0)("bpl_score").ToString()
            Else
                pnl_Bpl.Visible = False
            End If


            '--- 22/JUL/2015 - AADHAR NO,RATION-CARD NO,BPL_SCORE,EWARD_NO ADDED--------

            txtAadhar.Text = ds_edit.Tables(0).Rows(0)("aadhar_no").ToString()
            cb_aadh.Checked = True
            If Not IsDBNull(ds_edit.Tables(0).Rows(0)("ration_card_no")) Then
                txtRation.Text = ds_edit.Tables(0).Rows(0)("ration_card_no").ToString()
            End If
            If Not IsDBNull(ds_edit.Tables(0).Rows(0)("ration_memberID")) Then
                txt_rationmember.Text = ds_edit.Tables(0).Rows(0)("ration_memberID").ToString()
            End If

            txtEWard.Text = ds_edit.Tables(0).Rows(0)("EWardno").ToString()



            '--- 22/JUL/2015 - AADHAR NO,RATION-CARD NO,BPL_SCORE,EWARD_NO ADDED--------

            '--- 11/April/2016 diploma type ADDED--------



            '--- 11/April/2016 diploma type ADDED--------



        End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            'SqlStr = "Y_Get_N_CalculateYear"
            SqlStr = "Y_Get_N_Controlyear"
            objdl.GetYear(SqlStr, "year1", "id", ddl)

            '  ddl.SelectedValue = Year(Now())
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
    Public Sub bind_year_SSC(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_Get_N_CalculateYear_SSC"
            objdl.GetYear(SqlStr, "year1", "id", ddl)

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
    Public Sub Education(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_bind_Education"
            objdl.DDLFill(SqlStr, "Education", "Education_Id", ddl)
            ddl.Items.Insert(0, New ListItem("--Select Education--", 0))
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
    Public Sub Fproffession(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_bind_FProffession"
            objdl.DDLFill(SqlStr, "Profession", "Profession_Id", ddl)
            ddl.Items.Insert(0, New ListItem("--Select Profession--", 0))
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
    Public Sub Mproffession(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_bind_MProffession"
            objdl.DDLFill(SqlStr, "Profession", "Profession_Id", ddl)
            ddl.Items.Insert(0, New ListItem("--Select Profession--", 0))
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
    Public Sub district()
        Try
            SqlStr = "Y_Bind_district_sp"
            objdl.DDLFill(SqlStr, "District_Name", "dcode", ddlCDistrict)
            ddlCDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
            'shifting
            'objdl.DDLFill(SqlStr, "District_Name", "dcode", ddl_Schdis)
            'ddl_Schdis.Items.Insert(0, New ListItem("--Select District--", 0))
            'shifting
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
    Public Sub post()
        Try
            ddl_fservice.Items.Clear()
            ddl_fservice.DataSource = objdl.Getpost()
            ddl_fservice.DataTextField = "Father_GOV_Design"
            ddl_fservice.DataValueField = "id"
            ddl_fservice.DataBind()
            ddl_fservice.Items.Insert(0, New ListItem("--Select Service--", 0))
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

    Public Sub Taluka(ByVal ddlD As Int16)
        Try
            SqlStr = "Y_Bind_Taluka_sp"
            objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddlCTaluka, ddlD)
            ddlCTaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
            ddlCTaluka.SelectedValue = 0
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

    'shifting=====================
    'Public Sub school_Village(ByVal ddlT As Int16)
    '    Try
    '        ddl_Svillage.Items.Clear()
    '        ddl_Svillage.DataSource = objdl.GetVillage(ddlT)
    '        ddl_Svillage.DataTextField = "Village"
    '        ddl_Svillage.DataValueField = "Vcode"
    '        ddl_Svillage.DataBind()
    '        ddl_Svillage.Items.Insert(0, New ListItem("--Select Village--", 0))
    '    Catch ex As Exception
    '        ex.Message.ToString()
    '    End Try
    'End Sub
    'Public Sub Month()
    '    Try
    '        ddlPMonth.Items.Clear()
    '        ddlPMonth.DataSource = objdl.GetMonth()
    '        ddlPMonth.DataTextField = "Month_name"
    '        ddlPMonth.DataValueField = "MId"
    '        ddlPMonth.DataBind()
    '        ddlPMonth.Items.Insert(0, New ListItem("--Select Month--", 0))
    '    Catch ex As Exception
    '        ex.Message.ToString()
    '    End Try
    'End Sub

    'Public Sub STaluka(ByVal ddlD As Int16)

    '    SqlStr = "Y_Bind_Taluka_sp"
    '    objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddl_Schtaluka, ddlD)
    '    ddl_Schtaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
    '    ddl_Schtaluka.SelectedValue = 0
    'End Sub
    'shifting=====================
    Public Shared Function DecryptStringAES(ByVal cipherText As String) As String
        cipherText = cipherText.Replace(" ", "+")
        cipherText = cal4(cipherText)
        Dim keybytes = Encoding.UTF8.GetBytes("8080808080808080")
        Dim iv = Encoding.UTF8.GetBytes("8080808080808080")
        ' Dim encrypted = Convert.FromBase64String(cipherText)
        Dim encrypted = Convert.FromBase64String(cipherText)
        Dim decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv)
        Return String.Format(decriptedFromJavascript)
    End Function

    Public Shared Function cal4(ByVal cipherText As String) As String
        Dim c As Integer
        c = cipherText.Length / 4
        If ((c) <> 0) Then

            cipherText = cipherText.PadRight((cipherText.Length + (4 - c)), "=")

        End If
        Return cipherText
    End Function

    Private Shared Function DecryptStringFromBytes(ByVal cipherText As Byte(), ByVal key As Byte(), ByVal iv As Byte()) As String

        If cipherText Is Nothing OrElse cipherText.Length <= 0 Then
            Throw New ArgumentNullException("cipherText")
        End If

        If key Is Nothing OrElse key.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If

        If iv Is Nothing OrElse iv.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If

        Dim plaintext As String = Nothing
        Using rijAlg = New RijndaelManaged()
            rijAlg.Mode = CipherMode.CBC
            rijAlg.Padding = PaddingMode.PKCS7
            rijAlg.FeedbackSize = 128
            rijAlg.Key = key
            rijAlg.IV = iv
            Dim decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV)
            Try
                Using msDecrypt = New MemoryStream(cipherText)
                    Using csDecrypt = New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)
                        Using srDecrypt = New StreamReader(csDecrypt)
                            plaintext = srDecrypt.ReadToEnd()
                        End Using
                    End Using
                End Using
            Catch
                plaintext = "keyError"
            End Try
        End Using

        Return plaintext
    End Function

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        'Try
        If go_enc.Value = "Yes" Then
            If hdn_txt.Value = "Yes" Then
                Dim compdoc As String = objdl.RetriveCompDoc()
                objent.comp_req = compdoc
                Dim Rec_doc As String = ""

                txtAadhar.Text = DecryptStringAES(txtAadhar.Text)
                'txt_maadh.Text = DecryptStringAES(txt_maadh.Text)
                'txt_faadh.Text = DecryptStringAES(txt_faadh.Text)




                chkFservice()
                validation()
                If flag = 1 Then
                    Exit Sub
                End If
                objent.StudentId = Session("StudentId")
                objent.HSCBoardId = ddl_board.SelectedValue

                '======================== Aashish 04 oct 2015=============================================
                If rbl_std.SelectedValue = "H" And Rbtn_strm.SelectedValue = "1" Then
                    objent.HSCStreamId = Rbtn_strm.SelectedValue
                    objent.Gujcet_JEE = txt_jee.Text
                    objent.Groups = ddl_group.SelectedValue

                ElseIf rbl_std.SelectedValue = "H" And Rbtn_strm.SelectedValue = "2" Then
                    objent.HSCStreamId = Rbtn_strm.SelectedValue
                    objent.Gujcet_JEE = ""
                    objent.Groups = "G"
                    '=================== diploma  15-3-2016 ===========================


                ElseIf rbl_std.SelectedValue = "D" Then
                    objent.HSCStreamId = 3
                    objent.Gujcet_JEE = ""
                    objent.Groups = "D"

                    '=================== diploma  15-3-2016 ===========================

                Else
                    objent.HSCStreamId = 0
                    objent.Gujcet_JEE = ""
                    objent.Groups = "S"

                End If



                '======================== Aashish 04 oct 2015=============================================

                'objent.HSCStreamId = Rbtn_strm.SelectedValue
                ' objent.HSCYear = ddlPYear.SelectedValue

                objent.HSCSeatNo = txt_stno.Text

                ' objent.Gujcet_JEE = txt_jee.Text
                objent.Student = txtNameofstudnt.Text
                Dim str As String = txtDOB.Text.ToString()
                objent.DOB = Convert.ToDateTime(str)
                objent.Gender = rbGender.SelectedItem.Text
                objent.Category = ddlCategory.SelectedItem.Text


                '-----------ADDED - 20/JUL/2015-------------'



                If (txtAadhar.Text <> "") Then
                    objent.aadhar_no = txtAadhar.Text
                Else
                    objent.aadhar_no = 0
                End If

                If (txtRation.Text <> "") Then
                    objent.ration_card_no = 0
                Else
                    objent.ration_card_no = 0
                End If




                '--- ADDED - 05/AUG/2015---'
                If rbl_bpl.SelectedValue = "Y" Then
                    If (txt_bpl_cardNo.Text = "") Or (txt_bpl_cardNo.Text = "0") Then
                        objdl.VBShowMess("Please Enter Correct BPL Card No")
                        txt_bpl_cardNo.Focus()
                        Exit Sub
                    Else
                        objent.bpl_cardNo = txt_bpl_cardNo.Text
                    End If

                    If (txt_bpl_score.Text = "") Or (txt_bpl_score.Text = "0") Then
                        objdl.VBShowMess("You are from BPL family So it is compulsory to enter BPL Score No.")
                        txt_bpl_score.Focus()
                        Exit Sub
                    Else
                        objent.bpl_score = txt_bpl_score.Text
                    End If


                Else
                    objent.bpl_cardNo = 0
                    objent.bpl_score = 0
                End If



                '--------------------- ADDED - 03/AUG/2015 -----------------------'

                'If rbl_bpl.SelectedValue = "Y" Then
                '    If (txt_bpl_cardNo.Text = "") Or (txt_bpl_cardNo.Text = "0") Then
                '        objdl.VBShowMess("Please Enter Correct BPL Card No")
                '        txt_bpl_cardNo.Focus()
                '        Exit Sub
                '    Else
                '        objent.bpl_cardNo = txt_bpl_cardNo.Text
                '    End If
                'End If

                '--------------------- ADDED - 03/AUG/2015 -----------------------'


                'If rbl_bpl.SelectedValue = "Y" Then
                '    If txt_bpl_score.Text = "" Then
                '        objdl.VBShowMess("Please Enter BPL Score")
                '        txt_bpl_score.Focus()
                '        Exit Sub
                '    Else
                '        objent.bpl_score = txt_bpl_score.Text
                '    End If

                'End If

                '--- ADDED - 05/AUG/2015---'


                '---------------------- BPL Score - 05/AUG/2015 ----------------------------'

                'If Not (txt_bpl_cardNo.Text = "") Then

                '    If txt_bpl_cardNo.Text = "0" Then
                '        objdl.VBShowMess("Kindly Enter Proper BPL Card No.")
                '        txt_bpl_cardNo.Focus()
                '    Else

                '        If (txt_bpl_score.Text = "") Or (txt_bpl_score.Text = "0") Then
                '            objdl.VBShowMess("You are from BPL family So it is compulsory to enter BPL Score No.")
                '            txt_bpl_score.Focus()
                '        Else
                '            objent.bpl_score = txt_bpl_score.Text
                '        End If
                '    End If

                'Else

                '    objent.bpl_score = 0
                'End If
                '    '---------------------- BPL Score - 05/AUG/2015 ----------------------------'


                If Not (txtEWard.Text = "") Then
                    objent.EWardno = txtEWard.Text
                Else
                    objent.EWardno = 0
                End If

                '-----------ADDED - 20/JUL/2015-------------'


                'If Rbtn_strm.SelectedValue = 1 Then
                '    objent.Groups = ddl_group.SelectedValue
                'Else
                '    objent.Groups = "G"
                'End If

                'txt_mobile.Text = "9925548955"
                objent.MobileNo = txt_mobile.Text
                objent.STDCode = txtCStdCode.Text
                objent.PhoneNo = txtCLLNo.Text
                objent.EmailID = txtCEmailID.Text
                objent.CAdd1 = txtCAdd1.Text
                objent.CCity = ddlVillage.SelectedValue
                objent.CDistID = ddlCDistrict.SelectedValue
                objent.CTalukaID = ddlCTaluka.SelectedValue
                objent.CPinCode = txtCPincode.Text

                'objent.Bank_ID = DDLBranch.SelectedValue
                objent.Bank_name = Txt_bank.Text
                objent.Branch_name = txt_branch.Text
                objent.Bank_ifsc_code = txt_ifsc_conf.Text
                objent.Bank_district = DDLDistrict.SelectedItem.Text

                objent.STATE_CD = DDLState.SelectedValue
                objent.Bank_AC = TxtBankAC_conf.Text
                objent.Father = txt_fathername.Text
                objent.LossAs = loss

                objent.Mother_proffession_othr = occ_m.Text
                objent.Father_proffession_othr = occ_f.Text

                If rblMartyr.SelectedValue = "Y" Then
                    objent.Martyr_PH = "M"
                Else
                    objent.Martyr_PH = ""
                End If


                objent.ServiceIn = ddl_fservice.SelectedValue
                If ddl_fservice.SelectedValue = 5 Then
                    objent.Father_ServiceIn = txt_fservice.Text
                Else
                    objent.Father_ServiceIn = ""
                End If



                objent.ISCitizen = rbCitizen.SelectedItem.Text
                objent.NameOfMother = txt_mname.Text

                '--Added 05/OCT/2015--
                'objent.PAN_Mother = txt_PANM.Text
                'objent.PAN_Father = txt_PANF.Text

                If txt_PANF.Text.Trim <> "" Then
                    objent.PAN_Father = txt_PANF.Text.Trim
                    Rec_doc = Rec_doc + ",PF"
                Else
                    objent.PAN_Father = ""
                    Rec_doc = Rec_doc.Replace(",PF", "")
                End If

                If txt_PANM.Text.Trim <> "" Then
                    objent.PAN_Mother = txt_PANM.Text.Trim
                    Rec_doc = Rec_doc + ",PM"
                Else
                    objent.PAN_Mother = ""
                    Rec_doc = Rec_doc.Replace(",PM", "")
                End If



                '--Added 05/OCT/2015--

                objent.Father_Income = IIf(IsDBNull(Txt_FIncome.Text) Or Txt_FIncome.Text = "", 0, Txt_FIncome.Text)
                objent.Mother_Income = IIf(IsDBNull(Txt_MIncome.Text) Or Txt_MIncome.Text = "", 0, Txt_MIncome.Text)
                objent.Other_Income = IIf(IsDBNull(Txt_OIncome.Text) Or Txt_OIncome.Text = "", 0, Txt_OIncome.Text)

                objent.Total_Income = Val(objent.Father_Income) + Val(objent.Mother_Income) + Val(objent.Other_Income)
                'objent.Aadhaar_Mother = txt_maadh.Text

                'objent.Aadhaar_Father = txt_faadh.Text


                'shifting
                'objent.HSCYear = lbl_pyear.Text
                'objent.HSCMonth = ddlPMonth.SelectedValue
                'objent.SDistID = ddl_Schdis.SelectedValue
                'objent.STalukaID = ddl_Schtaluka.SelectedValue
                'objent.SVIllage = ddl_Svillage.SelectedValue 'txt_Schvillage.Text
                'objent.School_Name = txt_Schname.Text
                'objent.school_address = txt_Sadd.Text

                'objent.School_LL_PhoneNo = 0 'txt_SchPhno.Text

                'objent.Percentage = txt_perc.Text
                ''=================== diploma  15-3-2016 ===========================
                'If txt_perctile.Text = "" Then

                '    objent.Percentile = 0.0
                'Else

                '    objent.Percentile = txt_perctile.Text

                'End If
                ''=================== diploma  15-3-2016 ===========================


                'objent.Diploma_type = txt_depdet.Text
                'shifting



                If Session("Pr_Sci") = "" Then
                    objent.Pr_Sci = Nothing
                Else
                    objent.Pr_Sci = Convert.ToDecimal(Session("Pr_Sci").ToString())
                End If



                '=================== diploma  15-3-2016 ===========================
                If Session("std") = "S" Then
                    objent.std = 10
                ElseIf Session("std") = "H" Then
                    objent.std = 12
                ElseIf Session("std") = "D" Then
                    objent.std = 13
                End If
                '=================== diploma  15-3-2016 ===========================
                objent.PH = rbl_disability.SelectedValue
                objent.Disability = ddl_disabty.SelectedValue
                objent.Percentage_disability = txt_disability.Text
                objent.bpl = rbl_bpl.SelectedValue
                objent.ration_card_no = txtRation.Text
                objent.ration_memberid = txt_rationmember.Text

                ' objent.bpl_score = txt_bpl_score.Text
                If txtEWard.Text = "" Then
                    objent.EWardno = 0
                Else
                    objent.EWardno = txtEWard.Text
                End If

                '============================= 07/10/2015=========================================
                '=================== diploma  15-3-2016 ===========================
                If Session("std") = "S" Then
                    Rec_doc = Rec_doc + ",SM"
                    Rec_doc = Rec_doc.Replace(",HM", "")
                    Rec_doc = Rec_doc.Replace(",DM", "")
                ElseIf Session("std") = "D" Then
                    Rec_doc = Rec_doc + ",DM"
                    Rec_doc = Rec_doc.Replace(",HM", "")
                    Rec_doc = Rec_doc.Replace(",SM", "")
                Else
                    Rec_doc = Rec_doc + ",HM"
                    Rec_doc = Rec_doc.Replace(",SM", "")
                    Rec_doc = Rec_doc.Replace(",DM", "")
                End If
                '=================== diploma  15-3-2016 ===========================
                'If ddlCategory.SelectedValue = "ST" Or ddlCategory.SelectedValue = "SC" Then
                '    Rec_doc = Rec_doc + ",CC"
                'End If
                'If ddlCategory.SelectedValue = "SEBC" Then
                '    Rec_doc = Rec_doc + ",CC"
                'End If




                '===================05 oct 2015===========================
                'If rbl_disability.SelectedValue = "Y" Then
                '    Rec_doc = Rec_doc + ",PH"
                'End If
                'If chk_fservice.Checked = True Then
                '    Rec_doc = Rec_doc + ",MC,DC"
                'End If
                'If rbl_bpl.SelectedValue = "Y" Then
                '    Rec_doc = Rec_doc + ",BP"
                'Else
                '    Rec_doc = Rec_doc + ",IC"
                'End If




                '-----Added - 22/JUL/2015 - Condition for Document of AADHAR Card and Ration Card-------'
                '---- Modified - 03/AUG/2015 - Condition Added : txtAadhar.Text > 0----'

                'If ((txtAadhar.Text <> Nothing) And (txtAadhar.Text <> "0")) Then
                '    'Or ((txtAadhar.Text <> "") And (txtAadhar.Text > 0)) Then
                '    'Then
                '    Rec_doc = Rec_doc + ",AD"
                'End If

                'If txtRation.Text.Count > 1 Then
                '    ' If Not (txt_ration.Text = "" And txt_ration.Text = "0") Then

                '    Rec_doc = Rec_doc + ",RC"
                'Else

                '    Rec_doc = Rec_doc.Replace(",RC", "")
                'End If


                'If (Convert.ToInt32(txt_income.Text) > 250000) Then
                '    Rec_doc = Rec_doc + ",IA"
                'Else
                '    Rec_doc = Rec_doc.Replace(",IA", "")
                'End If

                '===================05 oct 2015===========================

                '-----Added - 22/JUL/2015 - Condition for Document of AADHAR Card and Ration Card-------'
                '---- Modified - 03/AUG/2015 - Condition Added : txtAadhar.Text > 0----'
                '============================= 07/10/2015=========================================

                'If Session("HF") = "Y" Then
                '    Rec_doc = Rec_doc + ",HF"

                'End If

                objent.Father_mob = txt_fathermob.Text

                objent.Req_Doc = ""
                objent.RemainDoc = ""
                objent.reg_req = Rec_doc
                objent.sch_year = Convert.ToInt32(Session("adm_year"))

                'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has  been successfully Updated.');window.location='Frm_home_renew.aspx';", True)



                If btn_save.Text = "Save" Then



                    ds = objdl.checkemail(txtCEmailID.Text.Trim(), txtAadhar.Text, Session("StudentId"))

                    If ds.Tables(0).Rows(0)("emcoun").ToString <> "0" Then
                        objdl.VBShowMess("This email address is already registered. Please enter another email address")
                        txtCEmailID.Focus()

                        Exit Sub
                    End If
                    If ds.Tables(1).Rows(0)("aadhcoun").ToString <> "0" Then
                        objdl.VBShowMess("This aadhaar card is already registered for this year. Please enter another aadhaar card number")
                        txtCEmailID.Focus()

                        Exit Sub
                    End If

                    retVal = objdl.insert_Registration_delayed(objent, "I")
                    If retVal <> 0 Then
                        'Msg = "Your application has been successfully registered."
                        'objdl.VBShowMess(Msg)
                        'Response.Redirect("Frm_Del_Home.aspx")
                        'ClearInputs(Page.Controls)
                        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully registered.');window.location='Frm_Del_Home.aspx';", True)



                        'ElseIf retVal = 2627 Then
                        '    objdl.VBShowMess("you have already apply for scolarship in current year.")
                    Else
                        Msg = "Your application has not been registered.Please try again later.."
                        objdl.VBShowMess(Msg)
                    End If
                Else

                    If hdn_txt.Value = "Yes" Then
                        ds = objdl.checkemail(txtCEmailID.Text.Trim(), txtAadhar.Text, Session("StudentId").ToString)

                        If ds.Tables(0).Rows(0)("emcoun").ToString <> "0" Then
                            objdl.VBShowMess("This email address is already registered. Please enter another email address")
                            txtCEmailID.Focus()

                            Exit Sub
                        End If
                        If ds.Tables(1).Rows(0)("aadhcoun").ToString <> "0" Then
                            objdl.VBShowMess("This aadhaar card is already registered for this year. Please enter another aadhaar card number")
                            txtCEmailID.Focus()

                            Exit Sub
                        End If

                        retVal = objdl.insert_Registration_delayed(objent, "U")
                        If retVal <> 0 Then
                            'Msg = "Your application has been successfully Updated."
                            'objdl.VBShowMess(Msg)
                            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully Updated.');window.location='Frm_Del_Home.aspx';", True)
                        Else
                            objdl.VBShowMess("Your application has not been Updated.Please try again later..")
                        End If
                    End If
                End If
            End If
        ElseIf go_enc.Value = "sa" Then
            objdl.VBShowMess("Please enter valid Aadhaar No.")
            txtAadhar.Focus()
            'ElseIf go_enc.Value = "ma" Then
            '    objdl.VBShowMess("Please enter valid Mother Aadhaar No.")
            '    txt_maadh.Focus()
            'ElseIf go_enc.Value = "fa" Then
            '    objdl.VBShowMess("Please enter valid Father Aadhaar No.")
            '    txt_faadh.Focus()
        End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub
    Private Sub ClearInputs(ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Text = String.Empty
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).ClearSelection()

            ElseIf TypeOf ctrl Is CheckBoxList Then


                For Each li As ListItem In DirectCast(ctrl, CheckBoxList).Items

                    li.Selected = False

                Next

            End If

            ClearInputs(ctrl.Controls)
        Next
    End Sub


    Public Sub validation()
        Try
            If txtCStdCode.Text = "" Then
                txtCStdCode.Text = 0
            End If
            If txtCLLNo.Text = "" Then
                txtCLLNo.Text = 0
            End If



            If rbl_std.SelectedValue = "H" Then
                If Rbtn_strm.SelectedValue = 1 And (ddl_group.SelectedValue = "S") Then
                    objdl.VBShowMess("Please Select Group.")
                    ddl_group.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If

            'Dim strFoo As String = "19-7-2014"        ' d-MM-yyyy
            'Dim strBar As String = "19-07-2014"       ' dd-MM-yyyy
            'Dim strJuly4 As String = "4-7-2014"       ' d-M-yyyy
            Dim strFoo As String = txtDOB.Text
            ' several possible format styles
            'Dim formats() As String = {"d-MM-yyyy", "dd-MM-yyyy",
            '     "dd-M-yyyy", "d-M-yyyy"}
            Dim formats() As String = {"dd/MM/yyyy"}
            Dim thisDt As DateTime

            ' this should work with all 3 strings above
            If DateTime.TryParseExact(strFoo, formats,
                                      Globalization.CultureInfo.InvariantCulture,
                                      DateTimeStyles.None, thisDt) Then
            Else
                objdl.VBShowMess("Please Select Date of birth in 'dd/MM/yyyy' format..")
                rbGender.Focus()
                flag = 1
                Exit Sub

            End If

            If rbGender.SelectedValue = "" Then
                objdl.VBShowMess("Please Select Gender..")
                rbGender.Focus()
                flag = 1
                Exit Sub
            End If

            If ddlCategory.SelectedValue = "0" Or ddlCategory.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Category.")
                ddlCategory.Focus()
                flag = 1
                Exit Sub

            End If


            If txtAadhar.Text.Length <> 12 Then

                objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
                txtAadhar.Focus()
                flag = 1
                Exit Sub

            End If

            If cb_aadh.Checked = False Then

                objdl.VBShowMess("Please tick the Aadhaar permission")

                cb_aadh.Focus()
                flag = 1
                Exit Sub

            End If

            If txtAadhar.Text.StartsWith("0") Or txtAadhar.Text.StartsWith("1") Then

                objdl.VBShowMess("Please enter valid Aadhaar Number.")
                txtAadhar.Focus()
                flag = 1
                Exit Sub
            End If
            If IsNumeric(txtAadhar.Text) <> True Then

                objdl.VBShowMess("Please enter numeric Aadhaar Card Number")
                txtAadhar.Focus()
                flag = 1
                Exit Sub
            End If



            'End If
            'If txtRation.Text <> "" Then
            '    'If txtRation.Text.Length <> 15 Then

            '    '    objdl.VBShowMess("Please enter correct 15 digit Ration Card Number")
            '    '    txtRation.Focus()
            '    '    flag = 1
            '    '    Exit Sub
            '    'End If
            '    If IsNumeric(txtRation.Text) <> True Then

            '        objdl.VBShowMess("Please enter numeric Ration Card Number")
            '        txtRation.Focus()
            '        flag = 1
            '        Exit Sub
            '    End If
            'End If

            '--- Validation added - 03/Aug/2015 Aashish---'


            If rbl_disability.SelectedValue = "Y" Then

                If ddl_disabty.SelectedValue = 0 Then
                    objdl.VBShowMess("Please Select Type of Disability.")
                    ddl_disabty.Focus()
                    flag = 1
                    Exit Sub
                End If
                If txt_disability.Text = "" Then
                    objdl.VBShowMess("Please Enter % of Disability.")
                    txt_disability.Focus()
                    flag = 1
                    Exit Sub
                End If

            End If
            If txtCAdd1.Text = "" Then
                objdl.VBShowMess("Please Enter Address.")
                txtCAdd1.Focus()
                flag = 1
                Exit Sub
            End If
            'If DDLBranch.Items.Count = 0 Then
            '    objdl.VBShowMess("Please select Proper Branch Of the bank...")
            '    DDLBranch.Focus()
            '    flag = 1
            '    Exit Sub
            'End If

            If ddlCDistrict.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select district.")
                ddlCDistrict.Focus()
                flag = 1
                Exit Sub
            End If
            If ddlCTaluka.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select taluka.")
                ddlCTaluka.Focus()
                flag = 1
                Exit Sub
            End If
            If ddlVillage.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select city/village..")
                ddlVillage.Focus()
                flag = 1
                Exit Sub
            End If

            If txtCPincode.Text = "" Then
                objdl.VBShowMess("Please Enter pincode.")
                txtCPincode.Focus()
                flag = 1
                Exit Sub
            End If

            If txtCPincode.Text.Length < 6 Then
                objdl.VBShowMess("Please Enter 6 Digit pincode.")
                txtCPincode.Focus()
                flag = 1
                Exit Sub
            End If
            If IsNumeric(txtCStdCode.Text) <> True Then

                objdl.VBShowMess("Please enter numeric Land Line No.")
                txtCStdCode.Focus()
                flag = 1
                Exit Sub
            End If

            If IsNumeric(txtCLLNo.Text) <> True Then

                objdl.VBShowMess("Please enter numeric Land Line No.")
                txtCLLNo.Focus()
                flag = 1
                Exit Sub
            End If


            If txtCEmailID.Text = "" Then
                objdl.VBShowMess("Please Enter Email Address.")
                txtCEmailID.Focus()
                flag = 1
                Exit Sub
            End If
            Dim objValidate As New validations




            If txtCEmailID.Text.Trim <> "" Then
                If Not objValidate.IsValidValue(8, txtCEmailID.Text, "Email ID is Invalid", 0, 0, Me) Then
                    txtCEmailID.Focus()
                    flag = 1
                    Exit Sub
                End If

            End If





            If txt_mname.Text = "" Then
                objdl.VBShowMess("Please Enter Mother name of Parents Information tab..")
                txt_mname.Focus()
                flag = 1
                Exit Sub
            End If
            If occ_m.Text = "" Then

                objdl.VBShowMess("Please enter occupation of Mother")
                occ_m.Focus()
                flag = 1
                Exit Sub
            End If
            If txt_fathername.Text = "" Then
                objdl.VBShowMess("Please Enter Father name of Parents Informaion tab..")
                txt_fathername.Focus()
                flag = 1
                Exit Sub
            End If

            If (Txt_FIncome.Text = "") Then
                objdl.VBShowMess("Please Enter income of Father..")
                Txt_FIncome.Focus()
                flag = 1
                Exit Sub
            End If

            If occ_f.Text = "" Then

                objdl.VBShowMess("Please enter occupation of Father")
                occ_f.Focus()
                flag = 1
                Exit Sub
            End If

            If Not Len(Trim(txt_fathermob.Text)) = 10 Then
                objdl.VBShowMess("Please Enter Valid Mobile no of 10 digits of father or mother")
                txt_fathermob.Focus()
                flag = 1
                Exit Sub
            End If



            'And (Txt_MIncome.Text = "0" Or Txt_MIncome.Text = "") And (Txt_OIncome.Text = "0" Or Txt_OIncome.Text = "")
            If (Txt_MIncome.Text = "") Then
                objdl.VBShowMess("Please Enter income of Mother..")
                Txt_MIncome.Focus()
                flag = 1
                Exit Sub
            End If



            Dim regex As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1}$")
            Dim match As Match = regex.Match(txt_PANF.Text)

            If Convert.ToInt32(Txt_FIncome.Text) > 250000 Then
                span_f.Visible = True
                'If txt_PANF.Text.Trim.Length > 0 Then

                If txt_PANF.Enabled <> False Then
                    If match.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Father Pan Card Number")
                        txt_PANF.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If

                'End If
            Else
                span_f.Visible = False


            End If
            If txt_PANF.Text.Trim.Length > 0 Then

                If txt_PANF.Enabled <> False Then
                    If match.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Father Pan Card Number")
                        txt_PANF.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If

            End If


            Dim match2 As Match = regex.Match(txt_PANM.Text)

            If Convert.ToInt32(Txt_MIncome.Text) > 250000 Then
                span_m.Visible = True
                'If txt_PANM.Text.Trim.Length > 0 Then
                If txt_PANM.Enabled <> False Then
                    If match2.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Mother Pan Card Number")
                        txt_PANM.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
                'End If
            Else
                span_m.Visible = False
            End If

            If txt_PANM.Text.Trim.Length > 0 Then
                If txt_PANM.Enabled <> False Then
                    If match2.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Mother Pan Card Number")
                        txt_PANM.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
            End If

            'If IsNumeric(txt_maadh.Text) <> True Then

            '    objdl.VBShowMess("Please enter numeric Aadhaar Card Number")
            '    txt_maadh.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            'If (txt_maadh.Text.StartsWith("0") Or txt_maadh.Text.StartsWith("1")) Then

            '    objdl.VBShowMess("Please enter valid Aadhaar Number.")
            '    txt_maadh.Focus()
            '    flag = 1
            '    Exit Sub
            'End If

            'If txt_maadh.Text.Length <> 12 Then

            '    objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
            '    txt_maadh.Focus()
            '    flag = 1
            '    Exit Sub

            'End If



            'If txt_faadh.Text.Trim.Length <> 12 Then


            '    objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
            '    txt_faadh.Focus()
            '    flag = 1
            '    Exit Sub

            'End If

            'If (txt_faadh.Text.StartsWith("0") Or txt_faadh.Text.StartsWith("1")) Then

            '    objdl.VBShowMess("Please enter valid Aadhaar Number.")
            '    txt_faadh.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            'If IsNumeric(txt_maadh.Text) <> True Then

            '    objdl.VBShowMess("Please enter numeric Aadhaar Card Number")
            '    txt_maadh.Focus()
            '    flag = 1
            '    Exit Sub
            'End If


            'If txt_maadh.Text = txtAadhar.Text Then
            '    objdl.VBShowMess("Your Aadhaar Number and Mother Aadhaar number should not be same.")
            '    txt_maadh.Focus()
            '    flag = 1
            '    Exit Sub

            'End If

            'If txt_faadh.Text = txtAadhar.Text Then
            '    objdl.VBShowMess("Your Aadhaar Number and Father Aadhaar number should not be same.")
            '    txt_faadh.Focus()
            '    flag = 1
            '    Exit Sub

            'End If


            'If txt_faadh.Text = txt_maadh.Text Then
            '    objdl.VBShowMess("Your Father Aadhaar Number and Mother Aadhaar number should not be same.")

            '    flag = 1
            '    Exit Sub

            'End If




            '======================= 05 oct 2015==============================

            If (Txt_OIncome.Text = "") Then
                objdl.VBShowMess("Please Enter Other income..")
                Txt_OIncome.Focus()
                flag = 1
                Exit Sub
            End If
            If Session("corona_eli") <> Nothing Then
                If Session("corona_eli") = "Y" Then
                Else
                    If (Convert.ToInt32(txt_income.Text) > 600000) Then
                        objdl.VBShowMess("You are not eligible for MYSY as your family total amount income is more than Rs 6 Lakhs.")
                        txt_income.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
            End If


            'If (Convert.ToInt32(txt_income.Text) > 600000) Then
            '    objdl.VBShowMess("You are not eligible for MYSY as your family total amount income is more than Rs 6 Lakhs.")
            '    txt_income.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            '======================= 05 oct 2015==============================

            If rbl_bpl.SelectedValue = "" Then
                objdl.VBShowMess("Please Select You have Bpl Card?..")
                rbl_bpl.Focus()
                flag = 1
                Exit Sub
            End If
            If rbl_bpl.SelectedValue = "Y" Then
                If txt_bpl_cardNo.Text = "" Or txt_bpl_cardNo.Text = "0" Then
                    objdl.VBShowMess("Please Enter BPL Card No.")
                    txt_bpl_cardNo.Focus()
                    flag = 1
                    Exit Sub
                End If
                If txt_bpl_score.Text = "" Or txt_bpl_score.Text = "0" Then
                    objdl.VBShowMess("Please Enter Score.")
                    txt_bpl_score.Focus()
                    flag = 1
                    Exit Sub
                End If


            End If
            If chk_fservice.Checked = True Then
                If rbl_fathersta.SelectedValue = "" Then
                    objdl.VBShowMess("Please Select Martyr/Physically Disable detail In Parents Informaion tab..")
                    chk_fservice.Focus()
                    flag = 1
                    Exit Sub
                End If
                If ddl_fservice.SelectedItem.Text = "--Select Service--" Then
                    objdl.VBShowMess("Please Enter Father Service of Parents Informaion tab..")
                    ddl_fservice.Focus()
                    flag = 1
                    Exit Sub
                End If

            End If




            If DDLState.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Bank State..")
                DDLState.Focus()
                flag = 1
                Exit Sub
            End If

            If DDLDistrict.SelectedItem.Text = "--Select District--" Then
                objdl.VBShowMess("Please Select Bank District..")
                DDLDistrict.Focus()
                flag = 1
                Exit Sub
            End If

            If Txt_bank.Text = "" Then

                objdl.VBShowMess("Please enter bank name")
                Txt_bank.Focus()
                flag = 1
                Exit Sub
            End If

            If txt_branch.Text = "" Then

                objdl.VBShowMess("Please enter branch name")
                txt_branch.Focus()
                flag = 1
                Exit Sub
            End If
            If txtRation.Text = "" Then
                objdl.VBShowMess("Please enter  Ration Card Number")
                txtRation.Focus()
                flag = 1
                Exit Sub
            End If

            If txt_rationmember.Text = "" Then
                objdl.VBShowMess("Please enter  Ration MemberID Number")
                txt_rationmember.Focus()
                flag = 1
                Exit Sub
            End If
            If txtRation.Text <> "" Then
                If txtRation.Text.Length <> 15 Then

                    objdl.VBShowMess("Please enter correct 15 digit Ration Card Number")
                    txtRation.Focus()
                    flag = 1
                    Exit Sub
                End If
                If IsNumeric(txtRation.Text) <> True Then

                    objdl.VBShowMess("Please enter numeric Ration Card Number")
                    txtRation.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If


            If txt_rationmember.Text <> "" Then
                If txt_rationmember.Text.Length <> 18 Then

                    objdl.VBShowMess("Please enter correct 18 digit Ration MemberID Number")
                    txt_rationmember.Focus()
                    flag = 1
                    Exit Sub
                End If
                If IsNumeric(txt_rationmember.Text) <> True Then

                    objdl.VBShowMess("Please enter numeric RationMemberID Number")
                    txt_rationmember.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If

            If txt_ifsc.Text = "" Then

                objdl.VBShowMess("Please enter bank IFS code")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If

            '=============================================================== Aashish 09/04/2015=================
            If DDLState.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Bank State..")
                DDLState.Focus()
                flag = 1
                Exit Sub
            End If
            If DDLDistrict.SelectedItem.Text = "--Select District--" Then
                objdl.VBShowMess("Please Select Bank District..")
                DDLDistrict.Focus()
                flag = 1
                Exit Sub
            End If

            If Txt_bank.Text = "" Then

                objdl.VBShowMess("Please enter bank name")
                Txt_bank.Focus()
                flag = 1
                Exit Sub
            End If

            If txt_branch.Text = "" Then

                objdl.VBShowMess("Please enter branch name")
                txt_branch.Focus()
                flag = 1
                Exit Sub
            End If

            Dim ifsc As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[A-Za-z]{4}0[A-Z0-9a-z]{6}$")
            Dim match3 As Match = ifsc.Match(txt_ifsc.Text)

            If match3.Success Then

            Else
                objdl.VBShowMess("Please enter proper 11 digit Bank IFS code")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If


            If txt_ifsc.Text = "" Then

                objdl.VBShowMess("Please enter bank IFS code")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If
            If Len(Trim(TxtBankAC.Text)) < 4 Then
                objdl.VBShowMess("Please Enter Proper Bank Account Number ")
                TxtBankAC.Focus()
                flag = 1

                Exit Sub
            End If
            If txt_ifsc.Text.Trim <> txt_ifsc_conf.Text.Trim Then
                objdl.VBShowMess("Entered IFS code does not match with confirmed IFS code.")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If

            If TxtBankAC.Text.Trim <> TxtBankAC_conf.Text.Trim Then
                objdl.VBShowMess("Entered Bank account no does not match with confirmed Bank account no.")
                TxtBankAC.Focus()
                flag = 1
                Exit Sub
            End If

            'If DDLBank.SelectedItem.Text = "--Select Bank--" Then
            '    objdl.VBShowMess("Please Select Bank..")
            '    DDLBank.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            'If DDLBranch.SelectedItem.Text = "--Select Branch--" Then
            '    objdl.VBShowMess("Please Select Bank Branch..")
            '    DDLBranch.Focus()
            '    flag = 1
            '    Exit Sub
            'End If


            'DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--"

            '=============================================================== Aashish 09/04/2015=================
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


    Public Sub Village(ByVal ddlT As Int16)
        Try
            ddlVillage.Items.Clear()
            ddlVillage.DataSource = objdl.GetVillage(ddlT)
            ddlVillage.DataTextField = "Village"
            ddlVillage.DataValueField = "Vcode"
            ddlVillage.DataBind()
            ddlVillage.Items.Insert(0, New ListItem("--Select Village--", 0))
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

    Protected Sub ddlCDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCDistrict.SelectedIndexChanged
        Try
            Taluka(ddlCDistrict.SelectedValue)
            ddlCTaluka.Focus()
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





    Protected Sub Rbtn_strm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Rbtn_strm.SelectedIndexChanged
        If Rbtn_strm.SelectedValue = 1 Then
            pnl_gujno.Visible = True
        Else
            pnl_gujno.Visible = False
        End If

    End Sub

    Protected Sub chk_fservice_CheckedChanged(sender As Object, e As EventArgs) Handles chk_fservice.CheckedChanged
        'chkFservice()

    End Sub
    Public Sub chkFservice()
        If chk_fservice.Checked = True Then
            pnl_fatherhd_marytyr.Visible = True
            loss = "Y"
            If ddl_fservice.SelectedItem.Text = "Other" Then
                txt_fservice.Visible = True
            Else
                txt_fservice.Visible = False
            End If

        Else
            pnl_fatherhd_marytyr.Visible = False
            loss = "N"
            ddl_fservice.SelectedValue = 0
            rbl_fathersta.SelectedValue = Nothing

        End If
    End Sub
    Protected Sub ddl_fservice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_fservice.SelectedIndexChanged
        If ddl_fservice.SelectedItem.Text = "Other" Then
            txt_fservice.Visible = True
        Else
            txt_fservice.Visible = False
        End If
    End Sub
    Private Sub Bind_BankAC()
        Try
            BindState()
            BindDistrict(DDLState.SelectedValue)
            DDLDistrict.Items.Insert(0, New ListItem("--Select District--", 0))


            'DDLBank.Items.Clear()
            'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBank.SelectedValue = 0

            'DDLBranch.Items.Clear()
            'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBranch.SelectedValue = 0
            '================================= Aashish 03/09/2014============================================================

            'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBank.SelectedValue = 0

            'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBranch.SelectedValue = 0
            '================================= Aashish 03/09/2014============================================================


            'BindDistrict(DDLState.SelectedValue)
            'BindBank()
            'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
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
    Private Sub BindState()
        Try
            DDLState.Items.Clear()
            DDLState.DataSource = objdl.GET_State()
            DDLState.DataTextField = "State"
            DDLState.DataValueField = "Code"
            DDLState.DataBind()

            DDLState.SelectedValue = 24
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
    Private Sub BindDistrict(ByVal StateId As Int16)
        Try
            DDLDistrict.Items.Clear()
            DDLDistrict.DataSource = objdl.get_District(StateId)
            DDLDistrict.DataTextField = "DIST_NM"
            DDLDistrict.DataValueField = "DIST_NM"

            DDLDistrict.DataBind()

            '================================= Aashish 03/09/2014============================================================

            'DDLDistrict.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLDistrict.SelectedValue = 0



            '================================= Aashish 03/09/2014============================================================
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

    'Private Sub BindBank()


    '    DDLBank.Items.Clear()
    '    DDLBank.DataSource = objdl.get_Bank()
    '    DDLBank.DataTextField = "Bank_NM"
    '    DDLBank.DataValueField = "Bank_CD"
    '    DDLBank.DataBind()
    '    '================================= Aashish 03/09/2014============================================================

    '    'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
    '    'DDLBank.SelectedValue = 0

    '    '================================= Aashish 03/09/2014============================================================




    'End Sub
    'Private Sub bindbranch(ByVal Dist As Int16, ByVal Bank As String)


    '    DDLBranch.Items.Clear()
    '    Dim dsbr As DataSet = objdl.Get_Branch(Dist, Bank)


    '    DDLBranch.DataSource = dsbr
    '    DDLBranch.DataTextField = "Bank_NM"
    '    DDLBranch.DataValueField = "ID"
    '    DDLBranch.DataBind()
    '    Dim branch As String
    '    For i As Integer = 0 To dsbr.Tables(0).Rows.Count - 1
    '        branch = dsbr.Tables(0).Rows(i)("Bank_NM").ToString()

    '        If branch = "" Then
    '            Exit For
    '        End If

    '    Next

    '    If branch = "" Then
    '        objdl.VBShowMess("Branch of selected bank is not available in this district.")
    '        'ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Branch of selected bank is not available in selected district.')</script>")
    '        'btnSave.Enabled = False
    '    End If
    '    '================================= Aashish 03/09/2014============================================================

    '    'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
    '    'DDLBranch.SelectedValue = 0

    '    '================================= Aashish 03/09/2014============================================================





    'End Sub





    Protected Sub DDLState_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLState.SelectedIndexChanged
        Try
            'commented for testing porpose for testing and change in requirement
            '  bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
            '================================= Aashish 03/09/2014============================================================
            DDLDistrict.Items.Clear()
            BindDistrict(DDLState.SelectedValue)
            DDLDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
            DDLDistrict.SelectedValue = 0

            'DDLBank.Items.Clear()
            'DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
            'DDLBank.SelectedValue = 0

            'DDLBranch.Items.Clear()
            'DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
            'DDLBranch.SelectedValue = 0


            'If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
            'Else
            '    ifsc.Visible = False
            'End If
            ' ================================= Aashish 03/09/2014============================================================
            DDLDistrict.Focus()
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

    Protected Sub DDLDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLDistrict.SelectedIndexChanged
        'commented for testing porpose for testing and change in requirement
        ' bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
        '================================= Aashish 03/09/2014============================================================
        'DDLBank.Items.Clear()
        'BindBank()


        'DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
        'DDLBank.SelectedValue = 0

        'DDLBranch.Items.Clear()
        'DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
        'DDLBranch.SelectedValue = 0

        'If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
        'Else
        '    ifsc.Visible = False
        'End If

        'DDLBank.Focus()
        '================================= Aashish 03/09/2014============================================================
    End Sub

    'Protected Sub DDLBank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBank.SelectedIndexChanged
    '    'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    '    '================================= Aashish 03/09/2014============================================================
    '    DDLBranch.Items.Clear()
    '    bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)

    '    DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
    '    DDLBranch.SelectedValue = 0
    '    If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
    '    Else
    '        ifsc.Visible = False
    '    End If
    '    '================================= Aashish 03/09/2014============================================================

    '    DDLBranch.Focus()

    'End Sub

    'Protected Sub btn_next_Click(sender As Object, e As EventArgs) Handles btn_next.Click
    '    validation_tabl1()




    '    If flag = 1 Then
    '        Exit Sub
    '    Else
    '        '   TabContainer1.ActiveTab = TabContainer1.Tabs(1)
    '    End If




    'End Sub
    'Protected Sub btn_next2_Click(sender As Object, e As EventArgs) Handles btn_next2.Click
    '    validation_tabl2()
    '    If flag = 1 Then
    '        Exit Sub

    '    Else
    '        ' TabContainer1.ActiveTab = TabContainer1.Tabs(2)
    '        btn_save.Visible = True
    '    End If
    'End Sub

    Protected Sub rbl_disability_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_disability.SelectedIndexChanged
        If rbl_disability.SelectedValue = "N" Then
            ddl_disabty.ClearSelection()
            txt_disability.Text = 0
            pnl_disable.Visible = False
        Else
            pnl_disable.Visible = True

        End If
    End Sub

    Private Sub rbl_bpl_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles rbl_bpl.SelectedIndexChanged
        If rbl_bpl.SelectedValue = "Y" Then
            pnl_Bpl.Visible = True
        Else
            txt_bpl_cardNo.Text = ""
            txt_bpl_score.Text = ""
            pnl_Bpl.Visible = False

        End If
    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_Del_Home.aspx")
    End Sub

    Protected Sub ddlCTaluka_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCTaluka.SelectedIndexChanged
        Try
            Village(ddlCTaluka.SelectedValue)
            ddlVillage.Focus()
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



    'Protected Sub DDLBranch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBranch.SelectedIndexChanged

    '    If (DDLBank.SelectedItem.Text <> "--Select--" And DDLDistrict.SelectedItem.Text <> "--Select--" And DDLBranch.SelectedItem.Text <> "--Select--") Then
    '        ifsc.Visible = True
    '        Dim ifscdta As DataSet
    '        ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
    '        lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
    '    Else
    '        ifsc.Visible = False

    '    End If

    '    TxtBankAC.Focus()

    'End Sub

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            r_stream.Visible = False
            r_group.Visible = False
            pnl_gujno.Visible = False


        Else
            r_stream.Visible = True
            r_group.Visible = True
            pnl_gujno.Visible = True


        End If

    End Sub

    Protected Sub ddlVillage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVillage.SelectedIndexChanged
        txtEWard.Focus()
    End Sub

    'Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
    '    Dim ifscdta As DataSet
    '    ifscdta = objdl.get_Bank_by_ifsc(txt_ifs.Text)
    '    If ifscdta.Tables(0).Rows.Count > 0 Then


    '        DDLState.SelectedValue = ifscdta.Tables(0).Rows(0)("STATE_CD").ToString()
    '        DDLState.ForeColor = Drawing.Color.Red
    '        BindDistrict(DDLState.SelectedValue)
    '        DDLDistrict.ForeColor = Drawing.Color.Red
    '        DDLDistrict.SelectedValue = ifscdta.Tables(0).Rows(0)("DISTRICT_CD").ToString()
    '        BindBank()
    '        DDLBank.ForeColor = Drawing.Color.Red
    '        DDLBank.SelectedValue = ifscdta.Tables(0).Rows(0)("BANK_CD").ToString()
    '        bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    '        DDLBranch.ForeColor = Drawing.Color.Red
    '        DDLBranch.SelectedValue = ifscdta.Tables(0).Rows(0)("ID").ToString()
    '        ' Session("branch_id") = DDLBranch.SelectedValue

    '        lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
    '        lbl_ifsc.ForeColor = Drawing.Color.Red

    '    Else
    '        SqlStr = "No branch data having IFS Code =" + txt_ifs.Text + " !!!"
    '        objdl.VBShowMess(SqlStr)




    '    End If
    'End Sub



    'Protected Sub rbl_parents_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_parents.SelectedIndexChanged

    '    If rbl_parents.SelectedValue = "N" Then
    '        txt_maadh.Enabled = True
    '        txt_faadh.Enabled = True
    '    End If
    '    If rbl_parents.SelectedValue = "B" Then
    '        txt_maadh.Enabled = False
    '        txt_faadh.Enabled = False
    '        txt_maadh.Text = ""
    '        txt_faadh.Text = ""
    '    End If
    '    If rbl_parents.SelectedValue = "F" Then
    '        txt_maadh.Enabled = True
    '        txt_faadh.Enabled = False
    '        txt_faadh.Text = ""
    '    End If
    '    If rbl_parents.SelectedValue = "M" Then
    '        txt_maadh.Enabled = False
    '        txt_faadh.Enabled = True
    '        txt_maadh.Text = ""
    '    End If

    'End Sub


End Class
