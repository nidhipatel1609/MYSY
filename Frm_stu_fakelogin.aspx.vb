Imports System.Globalization
Imports CMScholarship.Encryption64
Imports System.Security.Cryptography
Imports System.Web.Security.FormsAuthentication


Public Class Frm_stu_fakelogin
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
    Dim ds As New DataSet

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        btn_login.Attributes.Add("OnClick", "return validateform()")
        BtnNewPass.Attributes.Add("OnClick", "return validateChngPasswd()")
        'Session.Clear()
        'Session.Abandon()
        'Session.RemoveAll()
        ' btn_save.Attributes.Add("OnClick", "return StudentRegisteredPasswd()")
        'std_login.Visible = True
        'std_reg.Visible = True

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        If IsPostBack = False Then
            bind_board(ddl_board)
            ' bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            p = Request.QueryString("p")

            If p = "1" Then
                rbl_app_type.SelectedValue = 1
                bind_year(ddl_yr)
                lnk_newregi.Visible = True
            ElseIf p = "2" Then
                rbl_app_type.SelectedValue = 2
                bind_year2(ddl_yr)
                lnk_newregi.Visible = False
            Else


            End If

            rbl_std1.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            ddl_Ryr.SelectedValue = Year(Now())
            ClearInputs(Page.Controls)
            Pnl_ChgPass.Visible = False
            'lnk_newregi.Enabled = False
            std_login.Visible = True
            std_reg.Visible = True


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




    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Fullname", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================

    Public Sub bind_board(ByVal ddl As DropDownList)
        SqlStr = "Y_Bind_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)

        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        'SqlStr = "Y_Get_N_Controlyear"

        SqlStr = "Y_Get_N_Controlyear"
        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        objdl.GetYear(SqlStr, "year1", "id", ddl)
        'ddl.SelectedValue = Year(Now()) - 1

        '-- Added 21/JUL/2015
        '  ddl_yr.SelectedValue = Year(Now()) - 1
        '-- Added 21/JUL/2015
    End Sub
    Public Sub bind_year2(ByVal ddl As DropDownList)

        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        'SqlStr = "Y_Get_N_Controlyear"

        SqlStr = "Y_Get_N_ControlyearN"
        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        objdl.GetYear(SqlStr, "year1", "id", ddl)
        'ddl.SelectedValue = Year(Now()) - 1

        '-- Added 21/JUL/2015
        '  ddl_yr.SelectedValue = Year(Now()) - 1
        '-- Added 21/JUL/2015
    End Sub


    Protected Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        If (ddl_board.SelectedValue = "" Or rbl_std1.SelectedValue = "" Or rbl_stream.SelectedValue = "" Or ddl_yr.SelectedItem.Text = "" Or txt_seatno.Text = "") Then
            objdl.VBShowMess("Please Select All Details..")
            Exit Sub
        Else
            'If CaptchaControl1.IsValid Then
            lblInvalidMsg.Visible = False
            txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Dim str = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
            Dim exist As Integer = 0
            Dim pass As String = ""

            Dim pwdString As String = Get_Passwd(txtUNAME1.Value.Trim, st.Value, txt_passwrd.Text.Trim)

            If pwdString = "T" Then
                Dim ds As New DataSet
                stid = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
                Session("Std") = rbl_std1.SelectedValue
                ds = objdl.Verify_password(stid)
                If ds.Tables(0).Rows.Count > 0 Then
                    objdl.VBShowMess("you are successfully login...")
                    Session("StudentId") = stid
                    Session("std") = rbl_std1.SelectedValue
                    Session("seatNo") = ds.Tables(0).Rows(0)("seatNo").ToString()
                    Session("name") = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
                    Session("LastLogin") = ds.Tables(0).Rows(0)("Last_LoginDt").ToString()
                    Session("Martyr") = ds.Tables(0).Rows(0)("Martyr_tag").ToString()
                    Session("ph") = ds.Tables(0).Rows(0)("ph").ToString()
                    Session("MobNo") = ds.Tables(0).Rows(0)("MobNo").ToString
                    Session("Cast") = ds.Tables(0).Rows(0)("cast_Sc_St").ToString
                    Session("lock") = ds.Tables(0).Rows(0)("AppLocked").ToString
                    Session("adm_year") = ds.Tables(0).Rows(0)("adm_year").ToString
                    ClearInputs(Page.Controls)

                    '================================================= Aashish 12/08/2015 ==================================================
                    If rbl_app_type.SelectedValue = 1 Then
                        Response.Redirect("Frm_home.aspx")
                    Else
                        Response.Redirect("Frm_home_renew.aspx")
                    End If
                    '================================================= Aashish ==================================================

                Else
                    objdl.VBShowMess("You have not registered. Plz do the registration")
                End If
            Else
                objdl.VBShowMess(pwdString)
                Exit Sub
            End If
            'Else
            '    lblInvalidMsg.Visible = True
            'End If

        End If
    End Sub

    Protected Sub lnk_newregi_Click(sender As Object, e As EventArgs) Handles lnk_newregi.Click
        ClearInputs(Page.Controls)
        pnlNewregi.Visible = True

        Pnl_login.Visible = False
        bind_board(ddl_Rboard)
        bind_year(ddl_Ryr)
        rbl_Rstream.SelectedValue = 1
        rbl_std.SelectedValue = "H"

        ' hdn_otp.Value = ViewState("TestOTP")
        CalendarExtender1.SelectedDate = Convert.ToDateTime("01/01/1997")
    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click

        'Dim ds As New DataSet
        If txt_Rseatno.Text = "" Then
            objdl.VBShowMess("Please, Enter the Seat No")
            Exit Sub
        Else
            If Not Len(Trim(txt_mob.Text)) = 10 Then
                objdl.VBShowMess("Please Enter Valid Mobile no of 10 digits")
                Exit Sub
            End If
            If (ddl_Rboard.SelectedValue = "" Or rbl_std.SelectedValue = "" Or rbl_Rstream.SelectedValue = "" Or ddl_Ryr.SelectedItem.Text = "" Or txt_Rseatno.Text = "") Then
                objdl.VBShowMess("Please Select All Details..")
                Exit Sub
            Else

                stid = objdl.StudentId(ddl_Rboard.SelectedValue, rbl_std.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)
                ds = objdl.logindata(stid)
            End If
        End If
        check_registred()
        If flag = 0 Then
            Exit Sub
        End If
        If ds.Tables(0).Rows.Count > 0 Then
            eligible = Trim(ds.Tables(0).Rows(0)("Eligible").ToString())

            '=================== diploma  15-3-2016 ===========================

            percentage = ds.Tables(0).Rows(0)("Percentage").ToString()
            Percentile = ds.Tables(0).Rows(0)("Percentile").ToString()

            '=================== diploma  15-3-2016 ===========================


            ' Percentile = ds.Tables(0).Rows(0)("Percentile").ToString()
            ' pr_sci = ds.Tables(0).Rows(0)("pr_sci").ToString()
            gender = ds.Tables(0).Rows(0)("gender").ToString().Trim()
            'Or (chk_cast.Checked = True And Percentile >= 95 And rbl_Rstream.SelectedValue = 2)
            '(chk_fservice.Checked = False And LCase(eligible) = LCase("y")) Or chk_fservice.Checked = True Or (chk_tribal.Checked = True) Or (Percentile >= 75 And rbl_Rstream.SelectedValue = 1) Then
            ' 
            If (LCase(eligible) = LCase("y")) And (rbl_Rstream.SelectedValue = 2) Then
                'Or (chk_fservice.Checked = True And percentage >= 75) Or (chk_tribal.Checked = True And LCase(gender) = "female" And percentage >= 75)
                save()

                '============================ 04th oct 2015============================

                'ElseIf (LCase(eligible) = LCase("y")) Or ((chk_cast.Checked = True Or chk_PH.Checked = True) And (Percentile >= 94 And rbl_Rstream.SelectedValue = 2)) Or ((chk_cast.Checked = True Or chk_PH.Checked = True) And (Percentile >= 91 And rbl_Rstream.SelectedValue = 1)) Then

                '    save()
            ElseIf (LCase(eligible) = LCase("y")) And (rbl_Rstream.SelectedValue = 1) Then

                save()

            ElseIf (LCase(eligible) = LCase("y")) And ((Percentile >= 80 And rbl_Rstream.SelectedValue = 0)) Then

                save()

                '============================ 04th oct 2015============================
                '=================== diploma  15-3-2016 ===========================
            ElseIf (LCase(eligible) = LCase("y")) And (((percentage >= 65 Or Percentile >= 65) And rbl_Rstream.SelectedValue = 3)) Then

                save()
                '=================== diploma  15-3-2016 ===========================
            Else
                objdl.VBShowMess("You are not eligible for Mukhyamantri Yuva Swavalamban Yojana, Incase of any query, Please send the scan copy of last marksheet, birthdate proof and admission order on mysytechnical@gmail.com")
            End If
        Else
            objdl.VBShowMess("Incorrect information or you are not eligible for Mukhyamantri Yuva Swavalamban Yojana, Incase of any query, Please send the scan copy of last marksheet, birthdate proof and admission order on mysytechnical@gmail.com")
        End If



    End Sub
    Public Sub save()
        If ds.Tables(0).Rows(0)("DateOfBirth").ToString() <> "" Then

            '   Dim str As String = Date.Parse(ds.Tables(0).Rows(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
            Dim str As String = ds.Tables(0).Rows(0)("DateOfBirth").ToString()
            If txt_brth.Text = str Then

            Else
                objdl.VBShowMess("Please check Your Birth Date")
                Exit Sub
            End If
            ViewState("StudentId") = ds.Tables(0).Rows(0)("StudentId").ToString()

            Dim IPAddress As String = Request.UserHostAddress.ToString()
            ViewState("TestOTP") = cms_sec.GenerateOTP()                         'GenerateOTP()
            retVal = objdl.setOTPGenerated(txt_mob.Text, ViewState("StudentId"), ViewState("TestOTP"), IPAddress)

            If retVal > 0 Then
                If ViewState("TestOTP") Is Nothing Or ViewState("TestOTP") = "" Then
                    Msg = "No OTP has been generated"
                    objdl.VBShowMess(Msg)
                    Exit Sub
                Else

                    password_Save()
                    'code for send sms......................
                    Msg = "You have Successfully registered.PASSWORD will be sent on your Mobile; Once you receive, please login."
                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                    Dim msgString As New StringBuilder
                    msgString.Append("Your seat No is successfully registered in Mukhya Mantri Yuva Swavalamban Yojana. Your seat No is " + Trim(txt_Rseatno.Text) + " and Password is : " + ViewState("TestOTP") + ". Please login and apply." + vbCrLf + "Education Dept.")
                    cms_sec.sendersms(txt_mob.Text, msgString.ToString())
                    'end code for send sms
                End If

            Else
                Msg = "There is some error, Please try again"
                ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
            End If
        Else
            objdl.VBShowMess("Your Birthdate is mismatched, Please click on the link INSTRUCTION FOR CBSC STUDENT on Notice Board ")
        End If

    End Sub


    Public Sub clear()
        txt_Rseatno.Text = ""
        ddl_Ryr.ClearSelection()
        txt_mob.Text = ""
        txt_brth.Text = ""
        txt_passwrd.Text = ""
        txt_seatno.Text = ""
        ddl_yr.ClearSelection()

    End Sub
    Public Sub check_registred()
        Dim ds As New DataSet
        stid = objdl.StudentId(ddl_Rboard.SelectedValue, rbl_std.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)
        ds = objdl.check_registed(stid)
        If ds.Tables(0).Rows.Count > 0 Then

            objdl.VBShowMess("You are already registerd..Please login with your username and password..")
            Pnl_login.Visible = True
            pnlNewregi.Visible = False
            flag = 0
        End If

    End Sub
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Public Sub password_Save()





        Dim pwd As String
        pwd = HashPasswordForStoringInConfigFile(ViewState("TestOTP"), "SHA1")


        '============================ 04th oct 2015============================
        'If chk_fservice.Checked = True Then
        '    marty = "Y"
        'Else
        marty = "N"
        'End If
        'If chk_tribal.Checked = True Then
        '    tribal = "Y"
        'Else
        tribal = "N"
        'End If
        'If chk_cast.Checked = True Then
        '    sc_st_cast = "Y"
        'Else
        sc_st_cast = "N"
        'End If
        'If chk_PH.Checked = True Then
        '    ph = "Y"
        'Else
        ph = "N"
        'End If
        '============================ 04th oct 2015============================
        adm_year = Convert.ToInt32(ddl_adm_year.SelectedValue)


        iretvalsms = objdl.insert_login(ViewState("StudentId"), pwd, txt_mob.Text, marty, ph, sc_st_cast, tribal, adm_year)
        pnlNewregi.Visible = False
        Pnl_login.Visible = True
    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Pnl_login.Visible = True
        pnlNewregi.Visible = False

        ClearInputs(Page.Controls)
    End Sub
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
    End Function

    Public Function Get_OldPasswd(ByVal usernm As String, ByVal EncStr As String) As String
        Dim msg As String
        Try
            Dim ret_PWD As String


            ret_PWD = objdl.RetrivePassword(usernm).ToLower()

            If ret_PWD = "-999" Then
                msg = "User Does Not Exist "
            Else
                If EncStr = ret_PWD.ToLower() Then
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
    End Function




    Public Function Enc(ByVal s As String, ByVal salt As String) As String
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
    End Function

    Protected Sub BtnNewPass_Click(sender As Object, e As EventArgs) Handles BtnNewPass.Click
        txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
        objdl.CheckInteger(txtUNAME1.Value)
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

        Dim pwdString As String = Get_OldPasswd(txtUNAME1.Value.Trim, TxtOldPass.Text.Trim)

        If pwdString = "T" Then
        Else

            objdl.VBShowMess(pwdString)
            Exit Sub
        End If


        LblMsgChg.Text = ""

        retVal = objdl.ChangePassword(txtUNAME1.Value, TxtNewPass1.Text)

        objdl.VBShowMess("Password Has Been Changed.")
        Pnl_login.Enabled = True
        Pnl_ChgPass.Visible = False
        txt_passwrd.Enabled = True
        btn_login.Visible = True

    End Sub

    Protected Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Pnl_login.Enabled = True
        Pnl_ChgPass.Visible = False
        txt_passwrd.Focus()
    End Sub

    Protected Sub Lnk_ChangPass_Click(sender As Object, e As EventArgs) Handles Lnk_ChangPass.Click
        If txt_seatno.Text = "" Then
            objdl.VBShowMess("first select Board,Stream,Year,Seatno then click change password.")
            Exit Sub
        End If
        Pnl_login.Enabled = False
        Pnl_ChgPass.Visible = True
        TxtOldPass.Focus()
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub



    Protected Sub rbl_std1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std1.SelectedIndexChanged
        If rbl_std1.SelectedValue = "S" Then
            trhide.Visible = False

            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            bind_board(ddl_board)
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)


            '===================04 oct 2015===================
        ElseIf rbl_std1.SelectedValue = "H" Then
            trhide.Visible = True
            rbl_stream.SelectedValue = 1

            '===================04 oct 2015===================

            bind_board(ddl_board)

            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '=================== diploma  15-3-2016 ===========================



        ElseIf rbl_std1.SelectedValue = "D" Then

            trhide.Visible = False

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

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            tr_Rsrem.Visible = False
            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_Rstream.Items.Add(item)
            rbl_Rstream.SelectedValue = 0
            bind_board(ddl_Rboard)
            Dim item_to_remove2 As ListItem = rbl_Rstream.Items.FindByValue("3")
            rbl_Rstream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================



            '=================== admission   01-08-2016 ===========================
            ddl_adm_year.Items.Clear()
            ddl_adm_year.Items.Add(New ListItem("2016", "2016"))
            '=================== admission   01-08-2016 ===========================

        ElseIf rbl_std.SelectedValue = "H" Then
            tr_Rsrem.Visible = True
            rbl_Rstream.SelectedValue = 1

            '===================04 oct 2015===================

            bind_board(ddl_Rboard)

            Dim item_to_remove As ListItem = rbl_Rstream.Items.FindByValue("0")
            rbl_Rstream.Items.Remove(item_to_remove)
            Dim item_to_remove2 As ListItem = rbl_Rstream.Items.FindByValue("3")
            rbl_Rstream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================



            '=================== admission   01-08-2016 ===========================
            ddl_adm_year.Items.Clear()
            ddl_adm_year.Items.Add(New ListItem("2016", "2016"))
            '=================== admission   01-08-2016 ===========================

            '=================== diploma  15-3-2016 ===========================




        ElseIf rbl_std.SelectedValue = "D" Then

            tr_Rsrem.Visible = False

            ' rbl_Rstream.SelectedValue = 1
            Dim item As New ListItem("(DtoD)", 3)
            Me.rbl_Rstream.Items.Add(item)
            rbl_Rstream.SelectedValue = 3


            bind_dboard(ddl_Rboard)

            Dim item_to_remove As ListItem = rbl_Rstream.Items.FindByValue("0")
            rbl_Rstream.Items.Remove(item_to_remove)
            '=================== diploma  15-3-2016 ===========================


            '=================== admission   01-08-2016 ===========================
            ddl_adm_year.Items.Clear()
            ddl_adm_year.Items.Add(New ListItem("2015", "2015"))
            '=================== admission   01-08-2016 ===========================

        End If

    End Sub



    Protected Sub btn_forgot_pwd_Click(sender As Object, e As EventArgs) Handles btn_forgot_pwd.Click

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

                stid = objdl.StudentId(ddl_Fboard.SelectedValue, rbl_fstd.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)


                ds = objdl.Forgotdata(stid)
                If ds.Tables(0).Rows.Count > 0 Then

                    ' Dim brthdt As String = Date.Parse(ds.Tables(0).Rows(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
                    Dim brthdt As String = ds.Tables(0).Rows(0)("DateOfBirth").ToString()
                    If txt_brth_forgt.Text = brthdt Then

                    Else
                        objdl.VBShowMess("Please check Your birthdate.")
                        Exit Sub
                    End If

                    ViewState("StudentId") = ds.Tables(0).Rows(0)("StudentId").ToString()
                    Dim IPAddress As String = Request.UserHostAddress.ToString()
                    ViewState("TestOTP") = cms_sec.GenerateOTP()                         'GenerateOTP()
                    retVal = objdl.setOTPGenerated(txt_Fmob.Text, ViewState("StudentId"), ViewState("TestOTP"), IPAddress)

                    If retVal > 0 Then
                        If ViewState("TestOTP") Is Nothing Or ViewState("TestOTP") = "" Then
                            Msg = "No OTP has been generated"
                            objdl.VBShowMess(Msg)
                            Exit Sub
                        Else

                            password_Reset()
                            'code for send sms......................
                            Msg = "Your USER-ID and PASSWORD will be sent on your mobile; Once you receive, your Password has been Reset, please login with new password."
                            ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                            Dim msgString As New StringBuilder
                            msgString.Append("Your Password has been successfully Reset in Mukhya Mantri Yuva Swavalamban Yojana. Your user-id is " + Trim(txt_Fstno.Text) + " and Password is : " + ViewState("TestOTP") + ". Please login and apply." + vbCrLf + "Education Dept.")
                            cms_sec.sendersms(txt_Fmob.Text, msgString.ToString())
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

    End Sub
    Public Sub password_Reset()
        Dim pwd As String
        pwd = HashPasswordForStoringInConfigFile(ViewState("TestOTP"), "SHA1")

        iretvalsms = objdl.Passwrd_reset(ViewState("StudentId"), pwd, txt_Fmob.Text)
        pnlNewregi.Visible = False
        pnl_forgot.Visible = False
        Pnl_login.Visible = True
        Pnl_login.Enabled = True
    End Sub

    Protected Sub lnk_forgot_Click(sender As Object, e As EventArgs) Handles lnk_forgot.Click
        bind_board(ddl_Fboard)
        bind_year(ddl_Fyr)
        pnl_forgot.Visible = True
        Pnl_login.Visible = False
        CalendarExtender2.SelectedDate = Convert.ToDateTime("01/01/1997")
    End Sub

    Protected Sub btn_forgot_cancel_Click(sender As Object, e As EventArgs) Handles btn_forgot_cancel.Click
        pnl_forgot.Visible = False
        Pnl_login.Visible = True
        Pnl_login.Enabled = True
    End Sub

    'Protected Sub txt_Fstno_TextChanged(sender As Object, e As EventArgs) Handles txt_Fstno.TextChanged
    '    stid = objdl.StudentId(ddl_Fboard.SelectedValue, rbl_fstd.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)
    '    ds = objdl.Fetch_mobile(stid)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        txt_Fmob.Text = ds.Tables(0).Rows(0)("MobileNo").ToString()
    '        txt_Fmob.Enabled = False
    '    End If
    'End Sub


    Protected Sub rbl_app_type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app_type.SelectedIndexChanged

        If rbl_app_type.SelectedValue = 1 Then

            bind_year(ddl_yr)
            lnk_newregi.Visible = True
        Else
            bind_year2(ddl_yr)
            lnk_newregi.Visible = False

        End If


    End Sub





    Protected Sub rbl_fstd_SelectedIndexChanged1(sender As Object, e As EventArgs) Handles rbl_fstd.SelectedIndexChanged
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

    End Sub


    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("frm_stu_notice.aspx")
    End Sub
End Class