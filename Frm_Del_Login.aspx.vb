Imports System.Globalization
Imports CMScholarship.Encryption64
Imports System.Security.Cryptography
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.IO
Imports System.Reflection


Public Class Frm_Del_Login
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
    Dim sc_st_cast, mstr As String
    Dim eligible, neet_eli, corona_eli As String
    Dim iretvalsms, adm_year As Integer
    Dim Percentile As Decimal
    Dim percentage, Pr_Sci As Decimal
    Dim gender, p As String
    Dim otp As String
    Dim cast As String
    Dim ds, ds2 As New DataSet
    Dim IPAddress As String
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init







        btn_login.Attributes.Add("OnClick", "return validateform()")
        BtnNewPass.Attributes.Add("OnClick", "return validateChngPasswd()")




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
            IPAddress = Request.UserHostAddress.ToString()
            If IsPostBack = False Then
                RegenerateId()
                rbl_stream.SelectedValue = 1
                'p = Request.QueryString("p")

                Session.Clear()
                Session.Abandon()
                Session.RemoveAll()

                bind_board(ddl_board)
                bind_commi(ddl_department)
                bind_commi1(DropDownList2)
                DropDownList2.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
                ddl_department.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
                'bind_year(ddl_yr)

                p = "3"
                If p = "1" Then
                    rbl_app_type.SelectedValue = 1
                    bind_year2(ddl_yr)
                    lnk_newregi.Visible = True
                    Label1.Text = "Login"
                ElseIf p = "3" Then
                    '-- default setting 
                    'rbl_app_type.SelectedValue = 2
                    'bind_year2(ddl_yr)
                    'lnk_newregi.Visible = False
                    'Label1.Text = "Renewal Application"
                    ' -- default setting 

                    ''-- modified setting 
                    rbl_app_type.SelectedValue = 1
                    bind_year2(ddl_yr)
                    lnk_newregi.Visible = True
                    Label1.Text = "Login"
                    ''-- modified setting 

                Else
                    Response.Redirect("frm_stu_notice.aspx")

                End If

                ' bind_twelveyear(ddl_adm_year)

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

    Public Sub bind_commi(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_commi_for activescheme_del"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)


        'officeid = 69560



        'ddl.Enabled = False


        'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


    End Sub
    Public Sub bind_commi1(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_commi_for activescheme_del"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)


        'officeid = 69560



        'ddl.Enabled = False


        'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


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
            'ddl.Items.Remove("2017")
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

    Protected Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        Try



            Dim Hiddentxt_passwrdsss As String = Hiddentxt_passwrds.Value
            Dim secretKey As String = "1234567890123456"

            Dim decryptpass As String = Decrypt(Hiddentxt_passwrdsss, secretKey)



            Dim saltvalue As String = st.Value
            '   Dim encryptedPassword As String = HiddenField1.Value

            Dim userCaptcha1 As String
            userCaptcha1 = userCaptcha.Text
            Dim actualCaptcha As String = HiddenCaptcha.Value






            RegenerateId()


            If (ddl_department.SelectedValue = -1) Then
                objdl.VBShowMess("Please Select Department..")
                Exit Sub
            End If

            Session("ddldept") = ddl_department.SelectedValue

            If (ddl_board.SelectedValue = "" Or rbl_std1.SelectedValue = "" Or rbl_stream.SelectedValue = "" Or ddl_yr.SelectedItem.Text = "" Or txt_seatno.Text = "") Then
                objdl.VBShowMess("Please Select All Details..")
                Exit Sub
            Else
                If String.IsNullOrEmpty(userCaptcha1) OrElse String.IsNullOrEmpty(actualCaptcha) Then
                    lblInvalidMsg.Visible = True
                    Exit Sub
                Else


                    If userCaptcha1 = actualCaptcha Then
                        lblInvalidMsg.Visible = False

                        Dim dsstuid As DataSet
                        dsstuid = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                        If dsstuid.Tables(0).Rows.Count <> 0 Then
                            txtUNAME1.Value = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                        Else
                            objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                            Exit Sub
                        End If



                        ds = objdl.Verify_password(txtUNAME1.Value)
                        If ds.Tables(0).Rows.Count > 0 Then



                            'Dim expiryDateValue As Object = ds.Tables(0).Rows(0)("Password_Expiry_date")

                            '' Check if the expiry date value is DBNull or empty
                            'If IsDBNull(expiryDateValue) OrElse String.IsNullOrWhiteSpace(expiryDateValue.ToString()) Then
                            '    ' Handle the case where the expiry date is null or empty
                            '    objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                            '    Exit Sub
                            'End If

                            'Dim passexpirydate As DateTime
                            'Dim currentDate As DateTime = DateTime.Now


                            'passexpirydate = DateTime.Parse(expiryDateValue.ToString())

                            'If IsDBNull(passexpirydate) OrElse String.IsNullOrWhiteSpace(passexpirydate.ToString()) Then
                            '    ' Handle the case where the expiry date is null or empty
                            '    objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                            '    Exit Sub
                            'End If

                            'If passexpirydate <= currentDate Then
                            '    objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                            '    Exit Sub
                            'End If
                        End If



                        'txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
                        Dim str = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
                        Dim exist As Integer = 0
                        Dim pass As String = ""

                        Dim pwdString As String = Get_Passwd(txtUNAME1.Value.Trim, st.Value, decryptpass)

                        If pwdString = "T" Then
                            Dim ds As New DataSet


                            Dim dsstuid2 As DataSet
                            dsstuid2 = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                            If dsstuid2.Tables(0).Rows.Count <> 0 Then
                                stid = dsstuid2.Tables(0).Rows(0)("StudentId").ToString
                            Else
                                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                                Exit Sub
                            End If


                            'stid = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                            ds2 = objdl.checkschlogindelayed(stid, "renewal")
                            If ds2.Tables(0).Rows(0)("stat") = "N" Then
                                If ds2.Tables(0).Rows(0)("eliyear").ToString = "" Then
                                    'ScriptManager.RegisterStartupScript(TryCast(sender, Control), Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not allowed to login for this year's scholarship.');window.location='frm_stu_notice.aspx';", True)
                                    Session.Clear()
                                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage("You are not allowed to login for this year's delayed scholarship."), True)
                                    Exit Sub
                                Else
                                    Session.Clear()
                                    Dim ma As String
                                    ma = "You are not allowed to login for this year's delayed scholarship."

                                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(ma), True)
                                    Exit Sub


                                End If
                            End If
                            If ds2.Tables(0).Rows(0)("DocVerfyLocked").ToString = "N" Then
                            Else
                                Session.Clear()
                                Dim ma As String
                                ma = "You have verified your application at help-center. You can check your status on homepage."

                                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(ma), True)
                                Exit Sub
                            End If

                            Session("del_ren_id") = ds2.Tables(0).Rows(0)("ren_no")


                            Session("Std") = rbl_std1.SelectedValue
                            ds = objdl.Verify_password(stid)
                            If ds.Tables(1).Rows.Count > 0 Then
                                mstr = "This student is blocked due to this reason: " + ds.Tables(1).Rows(0)("Block_reason").ToString

                                objdl.VBShowMess(mstr)
                                Exit Sub


                            End If

                            If ds.Tables(0).Rows.Count > 0 Then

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
                                Session("special_rem") = ds.Tables(0).Rows(0)("special_rem").ToString




                                ClearInputs(Page.Controls)

                                '================================================= Aashish 12/08/2015 ==================================================
                                'If rbl_app_type.SelectedValue = 1 Then


                                'Session("Apptype") = "fresh"
                                'Response.Redirect("Frm_home.aspx")
                                'objdl.VBShowMess("you are successfully login...")

                                'Else


                                Session("Apptype") = "renewal"
                                Response.Redirect("Frm_Del_Home.aspx")
                                objdl.VBShowMess("you are successfully login...")


                                'End If

                                '================================================= Aashish ==================================================

                            Else
                                objdl.VBShowMess("You have not registered. Plz do the registration")
                            End If
                        Else
                            objdl.VBShowMess(pwdString)
                            Exit Sub
                        End If
                    Else
                        lblInvalidMsg.Visible = True
                    End If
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

    Protected Sub lnk_newregi_Click(sender As Object, e As EventArgs) Handles lnk_newregi.Click
        Try
            ClearInputs(Page.Controls)
            pnlNewregi.Visible = True

            Pnl_login.Visible = False
            bind_board(ddl_Rboard)
            bind_year2(ddl_Ryr)
            rbl_Rstream.SelectedValue = 1
            rbl_std.SelectedValue = "H"

            ' hdn_otp.Value = Session("TestOTP")
            ' CalendarExtender1.SelectedDate = Convert.ToDateTime("01/01/1997")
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

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try



            Dim userCaptchafirst As String
            userCaptchafirst = captchafirst.Text
            Dim actualCaptchafirst As String = HiddenField1first.Value


            If String.IsNullOrEmpty(userCaptchafirst) OrElse String.IsNullOrEmpty(actualCaptchafirst) Then
                validationcaptcahfisrt.Visible = True
                Exit Sub
            Else


                If userCaptchafirst = actualCaptchafirst Then
                    validationcaptcahfisrt.Visible = False





                    If (DropDownList2.SelectedValue = -1) Then
                        objdl.VBShowMess("Please Select Departmenr")
                        Exit Sub
                    End If

                    'If CaptchaControl2.IsValid Then
                    '    lblInvalidMsg2.Visible = False
                    'Dim ds As New DataSet
                    If sch_ques.SelectedIndex = -1 Then
                        objdl.VBShowMess("Please, select proper option")
                        sch_ques.Focus()
                        Exit Sub
                    End If
                    If ddl_adm_year.SelectedIndex = -1 Then
                        objdl.VBShowMess("Please, select proper option")
                        ddl_adm_year.Focus()
                        Exit Sub
                    End If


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



                            Dim dsstuid As DataSet
                            dsstuid = objdl.getstuid(ddl_Rboard.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)

                            If dsstuid.Tables(0).Rows.Count <> 0 Then
                                stid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                            Else
                                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                                Exit Sub
                            End If



                            ' stid = objdl.StudentId(ddl_Rboard.SelectedValue, rbl_std.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)
                            ds = objdl.logindatadel(stid, txt_mob.Text)
                        End If




                    End If
                    check_registred()
                    If flag = 0 Then
                        Exit Sub
                    End If
                    If ds.Tables(0).Rows.Count > 0 Then
                        eligible = Trim(ds.Tables(0).Rows(0)("Eligible").ToString())
                        neet_eli = Trim(ds.Tables(0).Rows(0)("neet_eli").ToString())
                        corona_eli = Trim(ds.Tables(0).Rows(0)("corona_eli").ToString())
                        '=================== diploma  15-3-2016 ===========================

                        percentage = ds.Tables(0).Rows(0)("Percentage").ToString()
                        Percentile = ds.Tables(0).Rows(0)("Percentile").ToString()
                        Pr_Sci = ds.Tables(0).Rows(0)("Pr_Sci").ToString()
                        '=================== diploma  15-3-2016 ===========================


                        ' Percentile = ds.Tables(0).Rows(0)("Percentile").ToString()
                        ' pr_sci = ds.Tables(0).Rows(0)("pr_sci").ToString()
                        gender = ds.Tables(0).Rows(0)("gender").ToString().Trim()
                        'Or (chk_cast.Checked = True And Percentile >= 95 And rbl_Rstream.SelectedValue = 2)
                        '(chk_fservice.Checked = False And LCase(eligible) = LCase("y")) Or chk_fservice.Checked = True Or (chk_tribal.Checked = True) Or (Percentile >= 75 And rbl_Rstream.SelectedValue = 1) Then
                        ' 
                        If (LCase(eligible) = LCase("y")) And ((Percentile >= 80 Or Pr_Sci >= 80) And rbl_Rstream.SelectedValue = 2) Then
                            'Or (chk_fservice.Checked = True And percentage >= 75) Or (chk_tribal.Checked = True And LCase(gender) = "female" And percentage >= 75)
                            save()

                            '============================ 04th oct 2015============================

                            'ElseIf (LCase(eligible) = LCase("y")) Or ((chk_cast.Checked = True Or chk_PH.Checked = True) And (Percentile >= 94 And rbl_Rstream.SelectedValue = 2)) Or ((chk_cast.Checked = True Or chk_PH.Checked = True) And (Percentile >= 91 And rbl_Rstream.SelectedValue = 1)) Then

                            '    save()
                        ElseIf ((LCase(eligible) = LCase("y") And (Percentile >= 80 Or Pr_Sci >= 80)) Or (LCase(corona_eli) = LCase("y") And LCase(eligible) = LCase("y"))) Then
                            save()
                        ElseIf ((LCase(eligible) = LCase("y") And (Percentile >= 80 Or Pr_Sci >= 80)) Or (LCase(neet_eli) = LCase("y") And LCase(eligible) = LCase("y"))) And rbl_Rstream.SelectedValue = 1 Then

                            save()

                        ElseIf (LCase(eligible) = LCase("y")) And (((Percentile >= 80 Or Pr_Sci >= 80) And rbl_Rstream.SelectedValue = 0)) Then

                            save()

                            '============================ 04th oct 2015============================
                            '=================== diploma  15-3-2016 ===========================
                        ElseIf ((LCase(eligible) = LCase("y")) And rbl_Rstream.SelectedValue = 3 And ((percentage >= 65) Or (Percentile >= 65))) Then

                            save()
                            '=================== diploma  15-3-2016 ===========================
                        Else
                            objdl.VBShowMess("You are not eligible for Mukhyamantri Yuva Swavalamban Yojana, Incase of any query, Please send the scan copy of last marksheet, birthdate proof and admission order on mysy-kcg@gujgov.edu.in")
                        End If
                    Else
                        objdl.VBShowMess("Incorrect information or you are not eligible for Mukhyamantri Yuva Swavalamban Yojana, Incase of any query, Please send the scan copy of last marksheet, birthdate proof and admission order on mysy-kcg@gujgov.edu.in")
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
    Public Sub RegenerateId()
        Try
            Dim manager = New SessionIDManager()
            Dim oldId As String = manager.GetSessionID(Context)
            Dim newId As String = manager.CreateSessionID(Context)
            Dim isAdd, isRedir As Boolean
            manager.SaveSessionID(Context, newId, isRedir, isAdd)
            Dim ctx = HttpContext.Current.ApplicationInstance
            Dim mods As HttpModuleCollection = ctx.Modules
            Dim ssm = CType(mods.[Get]("Session"), SessionStateModule)
            Dim fields = ssm.[GetType]().GetFields(BindingFlags.NonPublic Or BindingFlags.Instance)
            Dim store As SessionStateStoreProviderBase = Nothing
            Dim rqIdField As FieldInfo = Nothing
            Dim rqLockIdField As FieldInfo = Nothing
            Dim rqStateNotFoundField As FieldInfo = Nothing

            For Each Field In fields
                If Field.Name.Equals("_store") Then store = CType(Field.GetValue(ssm), SessionStateStoreProviderBase)
                If Field.Name.Equals("_rqId") Then rqIdField = Field
                If Field.Name.Equals("_rqLockId") Then rqLockIdField = Field
                If Field.Name.Equals("_rqSessionStateNotFound") Then rqStateNotFoundField = Field
            Next

            Dim lockId As Object = rqLockIdField.GetValue(ssm)
            If (lockId IsNot Nothing) AndAlso (oldId IsNot Nothing) Then store.ReleaseItemExclusive(Context, oldId, lockId)
            rqStateNotFoundField.SetValue(ssm, True)
            rqIdField.SetValue(ssm, newId)
            Session.Remove(oldId)
        Catch ex As Exception
        Finally
        End Try
    End Sub
    Public Sub save()
        Try
            If ds.Tables(0).Rows(0)("NameOfCandidate").ToString() <> "" Then

                '   Dim str As String = Date.Parse(ds.Tables(0).(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
                If ds.Tables(1).Rows(0)("mobcount").ToString() <> "0" Then
                    objdl.VBShowMess("This mobile number is already registered in MYSY portal for this year, Please enter other mobile number")
                    Exit Sub
                End If


                Dim str As String = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
                Dim name As String
                name = txt_name.Text
                name = Replace(name, " ", "")
                name = Replace(name, "'", "")
                str = Replace(str, "'", "")
                If name.ToUpper = str.ToUpper Then

                Else
                    objdl.VBShowMess("Please insert your name exactly as per your last Board/University Marksheet")
                    Exit Sub
                End If
                Session("StudentId") = ds.Tables(0).Rows(0)("StudentId").ToString()
                Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                Dim IPAddress As String = Request.UserHostAddress.ToString()
                Session("TestOTP") = cms_sec.GenerateOTP()                         'GenerateOTP()
                retVal = objdl.setOTPGenerated(txt_mob.Text, Session("StudentId"), Session("TestOTP"), IPAddress)

                If retVal > 0 Then
                    If Session("TestOTP") Is Nothing Or Session("TestOTP") = "" Then
                        Msg = "No OTP has been generated"
                        objdl.VBShowMess(Msg)
                        Exit Sub
                    Else
                        Session("chngpassType") = "New"
                        password_Save()
                        'code for send sms......................
                        Msg = "You have Successfully registered. Your USER-ID and OTP will be sent on your mobile; Once you receive, Kindly Change Your Password with that Otp and Login With new Password."
                        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                        Dim msgString As New StringBuilder
                        ' msgString.Append("Your seat No is successfully registered in Mukhya Mantri Yuva Swavalamban Yojana. Your seat No is " + Trim(txt_Rseatno.Text) + " and Password is : " + Session("TestOTP") + ". Please login and apply.Education Dept.")

                        msgString.Append("Your seat no is successfully registered in MYSY yojana. Your seat no is" + Trim(txt_Rseatno.Text) + " and password is: " + Session("TestOTP") + ".Please login and fill the form within 7 days.")
                        cms_sec.sendersms_id(txt_mob.Text, msgString.ToString(), "1407160766992869606", IPAddress, path)

                        'end code for send sms
                    End If

                Else
                    Msg = "There is some error, Please try again"
                    ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                End If
            Else
                objdl.VBShowMess("Your Birthdate is mismatched, Please click on the link INSTRUCTION FOR CBSC STUDENT on Notice Board ")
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


    Public Sub clear()
        txt_Rseatno.Text = ""
        ddl_Ryr.ClearSelection()
        txt_mob.Text = ""
        txt_name.Text = ""
        txt_passwrd.Text = ""
        txt_seatno.Text = ""
        ddl_yr.ClearSelection()

    End Sub
    Public Sub check_registred()
        Try
            Dim ds As New DataSet

            Dim dsstuid As DataSet
            dsstuid = objdl.getstuid(ddl_Rboard.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)

            If dsstuid.Tables(0).Rows.Count <> 0 Then
                stid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
            Else
                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                Exit Sub
            End If


            '  stid = objdl.StudentId(ddl_Rboard.SelectedValue, rbl_std.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)
            ds = objdl.check_registed(stid)
            If ds.Tables(0).Rows.Count > 0 Then

                objdl.VBShowMess("You are already registerd..Please login with your username and password..")
                Pnl_login.Visible = True
                pnlNewregi.Visible = False
                flag = 0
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
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Public Sub password_Save()
        Try




            Dim pwd As String
            pwd = HashPasswordForStoringInConfigFile(Session("TestOTP"), "SHA1")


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


            iretvalsms = objdl.insert_login_delayed(Session("StudentId"), Session("TestOTP"), txt_mob.Text, marty, ph, sc_st_cast, tribal, adm_year)
            pnlNewregi.Visible = False
            Pnl_login.Visible = True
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

                    retpwdsalt = retpwdsalt
                    If Enc(EncStr, PwdSalt) = Enc(retpwdsalt, PwdSalt) Then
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
        Try
            Dim Hiddentxt_passwrdssschnage As String = Hiddentxt_passwrdschange.Value
            Dim saltvaluechange As String = stchnagepass.Value

            Dim secretKey As String = "1234567890123456"

            Dim decryptpass As String = Decrypt(Hiddentxt_passwrdssschnage, secretKey)

                Dim dsstuid As DataSet
                If (Session("chngpassType") = "New") Then
                    dsstuid = objdl.getstuid(ddl_Rboard.SelectedValue, rbl_Rstream.SelectedValue, ddl_Ryr.SelectedItem.Text, txt_Rseatno.Text)
                End If
                If (Session("chngpassType") = "Forgot") Then
                    dsstuid = objdl.getstuid(ddl_Fboard.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)
                End If

                If dsstuid.Tables(0).Rows.Count <> 0 Then
                    txtUNAME1.Value = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                Else
                    objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                    Exit Sub
                End If

                'txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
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

                Dim pwdString As String = Get_OldPasswd(txtUNAME1.Value.Trim, st.Value, TxtOldPass.Text.Trim)

                If pwdString = "T" Then
                Else

                    objdl.VBShowMess(pwdString)
                    Exit Sub
                End If


                LblMsgChg.Text = ""
                Dim IPAddress As String = Request.UserHostAddress.ToString()
                retVal = objdl.ChangePassword(txtUNAME1.Value, TxtNewPass1.Text, IPAddress)
                Pnl_login.Enabled = True
                Pnl_login.Visible = True
                Pnl_ChgPass.Visible = False
                txt_passwrd.Enabled = True
                btn_login.Visible = True
                pnl_forgot.Visible = False
                txt_Fstno.Text = ""
                rbl_Fstream.ClearSelection()
                txt_namef.Text = ""
                txt_Fmob.Text = ""
                txt_namef.Text = ""
                txt_Fmob.Text = ""
                pnlNewregi.Visible = False
                txt_name.Text = ""
                txt_seatno.Text = ""
                rbl_Rstream.ClearSelection()
                objdl.VBShowMess("Password Has Been Changed.")

           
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

    Protected Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Pnl_login.Enabled = True
        Pnl_ChgPass.Visible = False
        txt_passwrd.Focus()
    End Sub

    Protected Sub Lnk_ChangPass_Click(sender As Object, e As EventArgs) Handles Lnk_ChangPass.Click
        Try
            If txt_seatno.Text = "" Then
                objdl.VBShowMess("first select Board,Stream,Year,Seatno then click change password.")
                Exit Sub
            End If
            Pnl_login.Enabled = False
            Pnl_ChgPass.Visible = True
            TxtOldPass.Focus()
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

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub



    Protected Sub rbl_std1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std1.SelectedIndexChanged
        Try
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

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        Try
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
                ' ddl_adm_year.Items.Clear()
                ' bind_tenyear(ddl_adm_year)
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
                '  ddl_adm_year.Items.Clear()
                '  bind_twelveyear(ddl_adm_year)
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
                ' ddl_adm_year.Items.Clear()
                ' bind_diplomayear(ddl_adm_year)
                '=================== admission   01-08-2016 ===========================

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



    Protected Sub btn_forgot_pwd_Click(sender As Object, e As EventArgs) Handles btn_forgot_pwd.Click
        Try

          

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

                            'stid = objdl.StudentId(ddl_Fboard.SelectedValue, rbl_fstd.SelectedValue, rbl_Fstream.SelectedValue, ddl_Fyr.SelectedItem.Text, txt_Fstno.Text)


                            ds = objdl.Forgotdata(stid)
                            If ds.Tables(0).Rows.Count > 0 Then

                                ' Dim brthdt As String = Date.Parse(ds.Tables(0).Rows(0)("DateOfBirth").ToString()).ToString("dd/MM/yyyy")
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
                                        Session("chngpassType") = "Forgot"
                                        password_Reset()
                                        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                        'code for send sms......................
                                        Msg = "Your USER-ID and OTP will be sent on your mobile; Once you receive, Kindly Change Your Password with that Otp and Login With new Password."
                                        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                                        Dim msgString As New StringBuilder
                                msgString.Append("Your user-id is " + Trim(txt_Fstno.Text) + " in Mukhya Mantri Yuva Swavalamban Yojana. To reset your password, please enter OTP: " + Session("TestOTP") + " and generate new password.")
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
            pnlNewregi.Visible = False
            pnl_forgot.Visible = True

            Pnl_login.Visible = False
            Pnl_login.Enabled = False
            Pnl_ChgPass.Visible = True
            rbl_fstd.Enabled = False
            ddl_Fboard.Enabled = False
            rbl_Fstream.Enabled = False
            ddl_Fyr.Enabled = False
            txt_Fstno.Enabled = False
            txt_namef.Enabled = False
            txt_Fmob.Enabled = False
            btn_forgot_pwd.Enabled = False
            btn_forgot_cancel.Enabled = False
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

    Protected Sub lnk_forgot_Click(sender As Object, e As EventArgs) Handles lnk_forgot.Click

        Response.Redirect("frm_openforgot.aspx")
        Try
            bind_board(ddl_Fboard)
            bind_year2(ddl_Fyr)
            pnl_forgot.Visible = True
            Pnl_login.Visible = False
            ' CalendarExtender2.SelectedDate = Convert.ToDateTime("01/01/1997")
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
        Response.Redirect("frm_stu_notice.aspx")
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

        Try

            If rbl_app_type.SelectedValue = 1 Then

                bind_year2(ddl_yr)
                lnk_newregi.Visible = True
            Else
                bind_year2(ddl_yr)
                lnk_newregi.Visible = True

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


    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("frm_stu_notice.aspx")
    End Sub

    Protected Sub ddl_yr_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_yr.SelectedIndexChanged

    End Sub

    Protected Sub sch_ques_SelectedIndexChanged(sender As Object, e As EventArgs) Handles sch_ques.SelectedIndexChanged
        Try
            '  ddl_adm_year.Items.Clear()
            ddl_adm_year.Items.Clear()
            If ddl_Ryr.SelectedValue Is Nothing Then
                rw_adm.Visible = False
                sch_ques.Items.Clear()
            Else
                If sch_ques.SelectedValue = "Yes" Then
                    rw_adm.Visible = True
                    ddl_adm_year.Items.Insert(0, New ListItem(ddl_Ryr.SelectedValue, ddl_Ryr.SelectedValue))
                    ddl_adm_year.Items.Insert(0, New ListItem("--Select--", 0))
                ElseIf sch_ques.SelectedValue = "No" Then
                    rw_adm.Visible = True
                    ds = objdl.get_adm_year(ddl_Ryr.SelectedValue)
                    ddl_adm_year.DataSource = ds.Tables(0)
                    ddl_adm_year.DataTextField = "year1"
                    ddl_adm_year.DataValueField = "id"
                    ddl_adm_year.DataBind()
                    ddl_adm_year.Items.Insert(0, New ListItem("--Select--", 0))
                Else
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





    Protected Sub ddl_Ryr_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Ryr.SelectedIndexChanged
        Try
            'ddl_adm_year.ClearSelection()

            If sch_ques.SelectedValue = "Yes" Then
                rw_adm.Visible = True
                ddl_adm_year.Items.Insert(0, New ListItem(ddl_Ryr.SelectedValue, ddl_Ryr.SelectedValue))
                ddl_adm_year.Items.Insert(0, New ListItem("--Select--", 0))
            ElseIf sch_ques.SelectedValue = "No" Then
                rw_adm.Visible = True
                ds = objdl.get_adm_year(ddl_Ryr.SelectedValue)
                ddl_adm_year.DataSource = ds.Tables(0)
                ddl_adm_year.DataBind()
                ddl_adm_year.Items.Insert(0, New ListItem("--Select--", 0))
            Else
                'rw_adm.Visible = False
                sch_ques.ClearSelection()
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



    Protected Sub ddl_department_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_department.SelectedIndexChanged

    End Sub
End Class