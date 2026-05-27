Imports System.Globalization
Imports CMScholarship.Encryption64
Imports System.Security.Cryptography
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.IO

Public Class frm_openforgot
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objent As New Registration
    Dim SqlStr As String
    Dim Msg As String = ""
    Dim retVal As Long
    Dim cms_sec As New CMS_Security
    Dim flag As Int16 = 1
    Dim stid As String
    Dim marty As String
    Dim tribal As String
    Dim ph As String
    Dim sc_st_cast As String
    Dim eligible As String
    Dim iretvalsms, adm_year As Integer
    Dim Percentile As Decimal
    Dim percentage As Decimal
    Dim gender, p As String
    Dim otp As String
    Dim cast As String
    Dim ds, ds2 As New DataSet




    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init



        'btn_login.Attributes.Add("OnClick", "return validateform()")
        BtnNewPass.Attributes.Add("OnClick", "return validateChngPasswd()")

        'btn_login.Attributes.Add("OnClick", "return validateform()")
        'BtnNewPass.Attributes.Add("OnClick", "return validateChngPasswd()")



        'Session.Clear()
        'Session.Abandon()
        'Session.RemoveAll()
        ' btn_save.Attributes.Add("OnClick", "return StudentRegisteredPasswd()")
        'std_login.Visible = True
        'std_reg.Visible = True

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
            If IsPostBack = False Then
                ' bind_board(ddl_board)
                'bind_year(ddl_yr)
                'rbl_stream.SelectedValue = 1
                bind_board(ddl_Fboard)
                bind_year(ddl_Fyr)

                '  CalendarExtender2.SelectedDate = Convert.ToDateTime("01/01/1997")

                ' bind_twelveyear(ddl_adm_year)

                '   rbl_std1.SelectedValue = "H"
                '   ddl_yr.SelectedValue = Year(Now())
                '  ddl_Ryr.SelectedValue = Year(Now())
                ClearInputs(Page.Controls)
                '   Pnl_ChgPass.Visible = False
                'lnk_newregi.Enabled = False
                '    std_login.Visible = True
                '     std_reg.Visible = True
                '---15/JUL/2015 - JUST ADDED FOR TESTING----'
                '  lnk_newregi.Enabled = True
                '---15/JUL/2015 - JUST ADDED FOR TESTING----'
                'CalendarExtender1.SelectedDate = Convert.ToDateTime("01/01/2000")
            Else
                'If Not (txt_brth.Text = "") Then
                '    'CalendarExtender1.SelectedDate = Convert.ToDateTime(txt_brth.Text)

                '    'Dim str As String = Date.Parse(txt_brth.Text).ToString("dd/MM/yyyy")
                '    CalendarExtender1.SelectedDate = DateTime.ParseExact(txt_brth.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                'End If
                'If Not (txt_brth_forgt.Text = "") Then
                '    'CalendarExtender1.SelectedDate = Convert.ToDateTime(txt_brth.Text)

                '    'Dim str As String = Date.Parse(txt_brth.Text).ToString("dd/MM/yyyy")
                '    CalendarExtender2.SelectedDate = DateTime.ParseExact(txt_brth_forgt.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                'End If


            End If


            'If IsPostBack = False Then
            '    bind_board(ddl_board)
            '    bind_year(ddl_yr)
            '    rbl_stream.SelectedValue = 1
            '    rbl_std1.SelectedValue = "H"
            '    ddl_yr.SelectedValue = Year(Now())
            '    ddl_Ryr.SelectedValue = Year(Now())
            '    ClearInputs(Page.Controls)
            '    Pnl_ChgPass.Visible = False
            '    'lnk_newregi.Enabled = False

            '    '---15/JUL/2015 - JUST ADDED FOR TESTING----'
            '    lnk_newregi.Enabled = True
            '    '---15/JUL/2015 - JUST ADDED FOR TESTING----'
            '    CalendarExtender1.SelectedDate = Convert.ToDateTime("01/01/2000")


            '    CalendarExtender1.SelectedDate = Convert.ToDateTime(txt_brth.Text)
            'End If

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


    Public Sub bind_tenyear(ByVal ddl As DropDownList)
        Try
            SqlStr = "A_Get_Schyr_stdtenYr"
            objdl.GetYear(SqlStr, "year1", "id", ddl)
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
    Public Sub bind_twelveyear(ByVal ddl As DropDownList)
        Try
            SqlStr = "A_Get_Schyr_stdtwelveYr"
            objdl.GetYear(SqlStr, "year1", "id", ddl)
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
    Public Sub bind_diplomayear(ByVal ddl As DropDownList)
        Try
            SqlStr = "A_Get_Schyr_dipolmaYr"
            objdl.GetYear(SqlStr, "year1", "id", ddl)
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
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
            'SqlStr = "Y_Get_N_Controlyear"

            SqlStr = "Y_Get_N_Controlyear"
            ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
            objdl.GetYear(SqlStr, "year1", "id", ddl)
            'ddl.SelectedValue = Year(Now()) - 1

            '-- Added 21/JUL/2015
            '  ddl_yr.SelectedValue = Year(Now()) - 1
            '-- Added 21/JUL/2015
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
    Public Sub bind_year2(ByVal ddl As DropDownList)
        Try
            ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
            'SqlStr = "Y_Get_N_Controlyear"

            SqlStr = "Y_Get_N_ControlyearN"
            ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
            objdl.GetYear(SqlStr, "year1", "id", ddl)
            'ddl.SelectedValue = Year(Now()) - 1

            '-- Added 21/JUL/2015
            '  ddl_yr.SelectedValue = Year(Now()) - 1
            '-- Added 21/JUL/2015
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







    'Public Sub save()
    '    If ds.Tables(0).Rows(0)("DateOfBirth").ToString() <> "" Then

    '        '   Dim str As String = Date.Parse(ds.Tables(0).Rows(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
    '        If ds.Tables(1).Rows(0)("mobcount").ToString() <> "0" Then
    '            objdl.VBShowMess("This mobile number is already registered in MYSY portal for this year, Please enter other mobile number")
    '            Exit Sub
    '        End If
    '        Dim str As String = ds.Tables(0).Rows(0)("DateOfBirth").ToString()
    '        If txt_brth.Text = str Then

    '        Else
    '            objdl.VBShowMess("Please check Your Birth Date")
    '            Exit Sub
    '        End If
    '        Session("StudentId") = ds.Tables(0).Rows(0)("StudentId").ToString()

    '        Dim IPAddress As String = Request.UserHostAddress.ToString()
    '        Session("TestOTP") = cms_sec.GenerateOTP()                         'GenerateOTP()
    '        retVal = objdl.setOTPGenerated(txt_mob.Text, Session("StudentId"), Session("TestOTP"), IPAddress)

    '        If retVal > 0 Then
    '            If Session("TestOTP") Is Nothing Or Session("TestOTP") = "" Then
    '                Msg = "No OTP has been generated"
    '                objdl.VBShowMess(Msg)
    '                Exit Sub
    '            Else

    '                password_Save()
    '                'code for send sms......................
    '                Msg = "You have Successfully registered.PASSWORD will be sent on your Mobile; Once you receive, please login."
    '                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
    '                Dim msgString As New StringBuilder
    '                msgString.Append("Your seat No is successfully registered in Mukhya Mantri Yuva Swavalamban Yojana. Your seat No is " + Trim(txt_Rseatno.Text) + " and Password is : " + Session("TestOTP") + ". Please login and apply.Education Dept.")
    '                cms_sec.sendersms(txt_mob.Text, msgString.ToString())
    '                'end code for send sms
    '            End If

    '        Else
    '            Msg = "There is some error, Please try again"
    '            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
    '        End If
    '    Else
    '        objdl.VBShowMess("Your Birthdate is mismatched, Please click on the link INSTRUCTION FOR CBSC STUDENT on Notice Board ")
    '    End If

    'End Sub




    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    'Public Sub password_Save()





    '    Dim pwd As String
    '    pwd = HashPasswordForStoringInConfigFile(Session("TestOTP"), "SHA1")


    '    '============================ 04th oct 2015============================
    '    'If chk_fservice.Checked = True Then
    '    '    marty = "Y"
    '    'Else
    '    marty = "N"
    '    'End If
    '    'If chk_tribal.Checked = True Then
    '    '    tribal = "Y"
    '    'Else
    '    tribal = "N"
    '    'End If
    '    'If chk_cast.Checked = True Then
    '    '    sc_st_cast = "Y"
    '    'Else
    '    sc_st_cast = "N"
    '    'End If
    '    'If chk_PH.Checked = True Then
    '    '    ph = "Y"
    '    'Else
    '    ph = "N"
    '    'End If
    '    '============================ 04th oct 2015============================
    '    'adm_year = Convert.ToInt32(ddl_adm_year.SelectedValue)


    '    iretvalsms = objdl.insert_login(Session("StudentId"), pwd, txt_mob.Text, marty, ph, sc_st_cast, tribal, adm_year)
    '    '   pnlNewregi.Visible = False
    '    '  Pnl_login.Visible = True
    'End Sub


    Private Sub ClearInputs(ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Text = String.Empty
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).ClearSelection()
            ElseIf TypeOf ctrl Is CheckBox Then
                DirectCast(ctrl, CheckBox).Checked = False
            End If

            ClearInputs(ctrl.Controls)
        Next
    End Sub
    Public Function Get_Passwd(ByVal usernm As String, ByVal PwdSalt As String, ByVal EncStr As String) As String
        Try
            Dim msg As String
            Try
                Dim ret_PWD As String


                ret_PWD = objdl.RetrivePassword(usernm)

                If ret_PWD = "-999" Then
                    msg = "User Does Not Exist "
                Else
                    Dim Encryption64 As New Encryption64
                    Encryption64 = Nothing
                    ret_PWD = Enc(ret_PWD.ToLower, PwdSalt)
                    If EncStr = ret_PWD Then
                        msg = "T"
                    Else
                        msg = "Invalid USERNAME or PASSWORD ! "
                    End If
                End If

            Catch ex As Exception
                Throw ex
            Finally
            End Try

            Return msg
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

    Public Function Get_OldPasswd(ByVal usernm As String, ByVal PwdSalt As String, ByVal EncStr As String) As String
        Dim msg As String
        Dim combinepwdsalt As String

        Try
            Dim ret_PWD As String


            If (EncStr = "") Then
                msg = "Invalid USERNAME or PASSWORD ! "


            Else
              

                Dim retpwdsalt As String
                ret_PWD = objdl.RetrivePassword(usernm)



                If ret_PWD = "-999" Then
                    msg = "User Does Not Exist "
                Else
                    Dim Encryption64 As New Encryption64
                    Encryption64 = Nothing

                    retpwdsalt = ret_PWD + PwdSalt
                    combinepwdsalt = EncStr + PwdSalt
                    retpwdsalt = retpwdsalt
                    If Enc(combinepwdsalt, PwdSalt) = Enc(retpwdsalt, PwdSalt) Then
                        msg = "T"
                    Else
                        msg = "Invalid USERNAME or PASSWORD ! "
                    End If
                End If
                'End If







            End If
      Catch ex As Exception
            Throw ex
        Finally
        End Try

        Return msg
    End Function




    Public Function Enc(ByVal s As String, ByVal salt As String) As String
        Try
            Dim str As String = ""
            Dim I As Int16
            Dim TmpS As String
            Try
                TmpS = salt
                If s.Length <= TmpS.Length Then
                    For I = 0 To s.Length - 1
                        str = str + s.Chars(I) + TmpS.Chars(I)
                    Next
                Else
                    For I = 0 To TmpS.Length - 1
                        str = str + s.Chars(I) + TmpS.Chars(I)
                    Next
                End If
                str = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(str, "sha1")

            Catch ex As Exception
                Throw ex
            Finally
            End Try

            Return str.ToLower()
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















    Protected Sub btn_forgot_pwd_Click(sender As Object, e As EventArgs) Handles btn_forgot_pwd.Click
        Try


            Dim userCaptcha1 As String
            userCaptcha1 = captchafirst.Text
            Dim actualCaptcha As String = HiddenField1first.Value



            If String.IsNullOrEmpty(userCaptcha1) OrElse String.IsNullOrEmpty(actualCaptcha) Then
                validationcaptcahfisrt.Visible = True
                Exit Sub
            Else


                If userCaptcha1 = actualCaptcha Then
                    validationcaptcahfisrt.Visible = False



                    Dim ds As New DataSet
                    If txt_Fstno.Text = "" Then
                        objdl.VBShowMess("Please, Enter the Seat No")
                        Exit Sub
                    Else
                        If Not Len(Trim(txt_Fmob.Text)) = 10 Then
                            objdl.VBShowMess("Please Enter Valid Mobile no of 10 digits")
                            Exit Sub
                        End If
                        If (ddl_Fboard.SelectedValue = "" Or rbl_fstd.SelectedValue = "" Or rbl_Fstream.SelectedValue = "" Or ddl_Fyr.SelectedItem.Text = "" Or txt_Fstno.Text = "") Then
                            objdl.VBShowMess("Please Select All Details..")
                            Exit Sub
                        Else


                            Dim dsstuid As DataSet
                            dsstuid = objdl.getstuid(ddl_Fboard.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)

                            If dsstuid.Tables(0).Rows.Count <> 0 Then
                                stid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                            Else
                                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                                Exit Sub
                            End If


                            ' stid = objdl.StudentId(ddl_Fboard.SelectedValue, rbl_fstd.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)


                            ds = objdl.Forgotdata(stid)
                            If ds.Tables(0).Rows.Count > 0 Then

                                ' Dim brthdt As String = Date.Parse(ds.Tables(0).Rows(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
                                'Dim brthdt As String = ds.Tables(0).Rows(0)("DateOfBirth").ToString()
                                'If txt_brth_forgt.Text = brthdt Then

                                'Else
                                '    objdl.VBShowMess("Please check Your birthdate.")
                                '    Exit Sub
                                'End If
                                Dim str As String = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
                                Dim name As String
                                name = txt_namef.Text
                                name = Replace(name, " ", "")
                                name = Replace(name, "'", "")
                                str = Replace(str, "'", "")
                                If name.ToUpper = str.ToUpper Then

                                Else
                                    objdl.VBShowMess("Please insert your name exactly as per your last Board/University Marksheet")
                                    Exit Sub
                                End If

                                Session("StudentId") = ds.Tables(0).Rows(0)("StudentId").ToString()
                                Dim IPAddress As String = Request.UserHostAddress.ToString()
                                Session("TestOTP") = cms_sec.GenerateOTP()                         'GenerateOTP()
                                retVal = objdl.setOTPGenerated(txt_Fmob.Text, Session("StudentId"), Session("TestOTP"), IPAddress)

                                If retVal > 0 Then
                                    If Session("TestOTP") Is Nothing Or Session("TestOTP") = "" Then
                                        Msg = "No OTP has been generated"
                                        objdl.VBShowMess(Msg)
                                        Exit Sub
                                    Else

                                        password_Reset()
                                        'code for send sms......................
                                        Msg = "Your USER-ID and PASSWORD will be sent on your mobile; Once you receive, your Password has been Reset, please Change Your Password."
                                        'ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                                        'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your USER-ID and PASSWORD will be sent on your mobile; Once you receive, your Password has been Reset, please Change Your Password..')", True)
                                        Dim msgString As New StringBuilder
                                        msgString.Append("Your user-id is " + Trim(txt_Fstno.Text) + " in Mukhya Mantri Yuva Swavalamban Yojana. To reset your password, please enter OTP: " + Session("TestOTP") + " and generate new password.")
                                        '   Dim IPAddress As String
                                        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                        IPAddress = Request.UserHostAddress.ToString()
                                        Pnl_ChgPass.Visible = True
                                        btn_forgot_pwd.Visible = False
                                        btn_forgot_cancel.Visible = False
                                        cms_sec.sendersms_id(txt_Fmob.Text, msgString.ToString(), "1407173926580400440", IPAddress, path)

                                        'end code for send sms
                                    End If

                                Else
                                    Msg = "There is some error, Please try again"
                                    ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                                End If
                            Else
                                objdl.VBShowMess("Incorrect infomration !!!")
                            End If
                        End If
                    End If
                Else
                    validationcaptcahfisrt.Visible = True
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
    Public Sub password_Reset()
        Try
            Dim pwd As String
            pwd = HashPasswordForStoringInConfigFile(Session("TestOTP"), "SHA1")

            iretvalsms = objdl.Passwrd_reset(Session("StudentId"), Session("TestOTP"), txt_Fmob.Text)
            '     pnlNewregi.Visible = False
            pnl_forgot.Visible = True
            '     Pnl_login.Visible = True
            '   Pnl_login.Enabled = True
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



    Protected Sub btn_forgot_cancel_Click(sender As Object, e As EventArgs) Handles btn_forgot_cancel.Click
        'pnl_forgot.Visible = False
        'Pnl_login.Visible = True
        'Pnl_login.Enabled = True
        Response.Redirect("Frm_open_stat.aspx")
    End Sub

    'Protected Sub txt_Fstno_TextChanged(sender As Object, e As EventArgs) Handles txt_Fstno.TextChanged
    '    stid = objdl.StudentId(ddl_Fboard.SelectedValue, rbl_fstd.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)
    '    ds = objdl.Fetch_mobile(stid)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        txt_Fmob.Text = ds.Tables(0).Rows(0)("MobileNo").ToString()
    '        txt_Fmob.Enabled = False
    '    End If
    'End Sub








    Protected Sub rbl_fstd_SelectedIndexChanged1(sender As Object, e As EventArgs) Handles rbl_fstd.SelectedIndexChanged
        Try
            If rbl_fstd.SelectedValue = "S" Then
                tr1.Visible = False
                '===================04 oct 2015===================
                '   rbl_stream.SelectedValue = 2
                Dim item As New ListItem("(ssc)", 0)
                Me.rbl_Fstream.Items.Add(item)
                rbl_Fstream.SelectedValue = 0
                bind_board(ddl_Fboard)

                Dim item_to_remove2 As ListItem = rbl_Fstream.Items.FindByValue("3")
                rbl_Fstream.Items.Remove(item_to_remove2)

                '===================04 oct 2015===================
            ElseIf rbl_fstd.SelectedValue = "H" Then
                tr1.Visible = True
                rbl_Fstream.SelectedValue = 1
                '===================04 oct 2015===================

                bind_board(ddl_Fboard)

                Dim item_to_remove As ListItem = rbl_Fstream.Items.FindByValue("0")
                rbl_Fstream.Items.Remove(item_to_remove)
                Dim item_to_remove2 As ListItem = rbl_Fstream.Items.FindByValue("3")
                rbl_Fstream.Items.Remove(item_to_remove2)
                '===================04 oct 2015===================
                '=================== diploma  15-3-2016 ===========================
            ElseIf rbl_fstd.SelectedValue = "D" Then

                tr1.Visible = False
                ' rbl_Fstream.SelectedValue = 1
                Dim item As New ListItem("(DtoD)", 3)
                Me.rbl_Fstream.Items.Add(item)
                rbl_Fstream.SelectedValue = 3


                bind_dboard(ddl_Fboard)

                Dim item_to_remove As ListItem = rbl_Fstream.Items.FindByValue("0")
                rbl_Fstream.Items.Remove(item_to_remove)
                '=================== diploma  15-3-2016 ===========================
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


    Function Decrypt(cipherText As String, secretKey As String) As String
        Dim key As Byte() = Encoding.UTF8.GetBytes(secretKey) ' 16-byte key
        Dim iv As Byte() = Encoding.UTF8.GetBytes("1234567890123456") ' 16-byte IV

        Using aesAlg As Aes = Aes.Create()
            aesAlg.Key = key
            aesAlg.IV = iv
            aesAlg.Mode = CipherMode.CBC
            aesAlg.Padding = PaddingMode.PKCS7

            Using decryptor As ICryptoTransform = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV)
                Using ms As New IO.MemoryStream(Convert.FromBase64String(cipherText))
                    Using cs As New CryptoStream(ms, decryptor, CryptoStreamMode.Read)
                        Using sr As New IO.StreamReader(cs)
                            Return sr.ReadToEnd()
                        End Using
                    End Using
                End Using
            End Using
        End Using
    End Function



    Protected Sub BtnNewPass_Click(sender As Object, e As EventArgs) Handles BtnNewPass.Click





        Dim Hiddentxt_passwrdssschnage As String = Hiddentxt_passwrdschange.Value
        Dim saltvaluechange As String = st.Value

        Dim secretKey As String = "1234567890123456"

        Dim decryptpass As String = Decrypt(Hiddentxt_passwrdssschnage, secretKey)




        '   Dim encryptedPassword As String = HiddenField1.Value














        Dim ds As New DataSet
        If txt_Fstno.Text = "" Then
            objdl.VBShowMess("Please, Enter the Seat No")
            Exit Sub
        Else
            If Not Len(Trim(txt_Fmob.Text)) = 10 Then
                objdl.VBShowMess("Please Enter Valid Mobile no of 10 digits")
                Exit Sub
            End If
            If (ddl_Fboard.SelectedValue = "" Or rbl_fstd.SelectedValue = "" Or rbl_Fstream.SelectedValue = "" Or ddl_Fyr.SelectedItem.Text = "" Or txt_Fstno.Text = "") Then
                objdl.VBShowMess("Please Select All Details..")
                Exit Sub
            Else








                Dim dsstuid As DataSet
                dsstuid = objdl.getstuid(ddl_Fboard.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)
                Dim txtUNAME1 As String
                If dsstuid.Tables(0).Rows.Count <> 0 Then
                    txtUNAME1 = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                Else
                    objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                    Exit Sub
                End If









                'txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
                'objdl.CheckInteger(txtUNAME1.Value)
                If Not (TxtNewPass1.Text = TxtNewPass2.Text) Then
                    LblMsgChg.Text = "New Password Does not Match, Enter Again "
                    TxtNewPass1.Focus()
                    Exit Sub
                End If
                LblMsgChg.Text = ""
                Dim Encryption64 As New Encryption64

                Dim str = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
                Dim exist As Integer = 0
                Dim pass As String = ""

                Dim pwdString As String = Get_OldPasswd(txtUNAME1, saltvaluechange, TxtOldPass.Text.Trim)

                If pwdString = "T" Then
                Else

                    objdl.VBShowMess(pwdString)
                    Exit Sub
                End If

                Dim IPAddress As String = Request.UserHostAddress.ToString()

                LblMsgChg.Text = ""

                retVal = objdl.ChangePassword(txtUNAME1, TxtNewPass1.Text, IPAddress)

                ' objdl.VBShowMess("Password Has Been Changed.")
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Password Has Been Changed..');window.location='Frm_open_stat.aspx';", True)
                ' Pnl_login.Enabled = True
                Pnl_ChgPass.Visible = False
                'txt_passwrd.Enabled = True
                ' btn_login.Visible = True
                '        Else
                'lblInvalidMsg.Visible = True
            End If


         

        End If


    End Sub

    Protected Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Response.Redirect("Frm_open_stat.aspx")
    End Sub
End Class