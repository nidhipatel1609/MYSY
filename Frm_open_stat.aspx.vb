Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Globalization
Imports CMScholarship.Encryption64
Imports System.Security.Cryptography
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.Reflection


Public Class Frm_open_stat
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2 As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String
    Dim ds As New DataSet

    Dim objent As New Registration
    Dim coun As Integer
    Dim msg As String
    Private Sub Rpt_stu_status(sender As Object, e As System.EventArgs) Handles Me.Init



        'If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then
        '    Response.Cookies("ASP.NET_SessionId").Value = String.Empty
        '    Response.Cookies("ASP.NET_SessionId").Expires = DateTime.Now.AddMonths(-20)
        'End If

        'If Request.Cookies("AuthToken") IsNot Nothing Then
        '    Response.Cookies("AuthToken").Value = String.Empty
        '    Response.Cookies("AuthToken").Expires = DateTime.Now.AddMonths(-20)
        'End If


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
        'dr("RoleID") = 236S
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 236
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2019
        btn_ok.Attributes.Add("OnClick", "return validateform()")

        Session("Openstate") = "Y"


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
                'bind()
                RegenerateId()
                Dim salt As String = GenerateSalt()
                Session("serversalt") = salt


               




                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())
                'pnl_barcode.Visible = True

                Session("retdiff") = ddl_ren.SelectedValue

                officeid = Convert.ToInt64(Session("OfficeID"))
                ' officeid = 69560


                'If Session("StudentId") = Nothing Or Session("StudentId") = "" Then

                'Else
                '    getstudata(Session("StudentId"))

                'End If

                'ds2 = objdl.Get_commCode_by_SSOId(officeid)
                'Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


            End If
            ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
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
    '=================== diploma  15-3-2016 ===========================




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

    Function GenerateSalt() As String
        ' Create a byte array to hold the salt (16 bytes = 128 bits)
        Dim saltBytes(15) As Byte
        Using rng As New RNGCryptoServiceProvider()
            ' Fill the array with cryptographically secure random bytes
            rng.GetBytes(saltBytes)
        End Using
        Dim base64Salt As String = Convert.ToBase64String(saltBytes)
        Return base64Salt.Substring(0, 16)
        ' Convert the byte array to a base64 string
        'Return Convert.ToBase64String(saltBytes)
    End Function
    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try


            Dim Hiddentxt_passwrdsss As String = Hiddentxt_passwrds.Value
            Dim secretKey As String = "1234567890123456"

            Dim decryptpass As String = Decrypt(Hiddentxt_passwrdsss, secretKey)

            'If Session("alreadysessionsalt") = "" Then
            '    Session("salt") = Session("alreadysessionsalt")
            'End If

            Dim last16Chars As String = decryptpass.Substring(decryptpass.Length - 16)






            'Dim saltvalue As String = st.Value
            'Session("salthiden") = saltvalue
            Dim clientsalt As String = st.Value


            'If (last16Chars <> Session("serversalt")) Then
            '    objdl.VBShowMess("Invalid Request")
            '    Exit Sub
            'End If


            'If (clientsalt <> Session("serversalt")) Then
            '    objdl.VBShowMess("Invalid Request")
            '    Exit Sub
            'Else
            Dim userCaptchafirst As String
            userCaptchafirst = captchafirst.Text
            Dim actualCaptchafirst As String = HiddenField1first.Value


            If String.IsNullOrEmpty(userCaptchafirst) OrElse String.IsNullOrEmpty(actualCaptchafirst) Then
                validationcaptcahfisrt.Visible = True
                Exit Sub
            Else


                If userCaptchafirst = actualCaptchafirst Then
                    validationcaptcahfisrt.Visible = False

                    '--=====================================================================================

                    'If rbl_hrd.SelectedValue = 1 Then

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
                        Session("strid") = strid
                        Session("StudentId") = Session("strid")
                        Session("stu") = strid
                        getstudata(strid)
                    Else
                        objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                        Exit Sub
                    End If

                    'strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                    'bind2()

                    'Else
                    '---Added 18/Jun/2014  - Standard added---'

                    '---Added 18/Jun/2014  - Standard added---'



                    'If txt_stid.Text = "" Then
                    '    message = "Kindly use the barcode reader device to get Student details"
                    '    objdl.VBShowMess(message)
                    '    Exit Sub
                    'Else
                    '    strid = txt_stid.Text
                    '    Session("stu") = strid
                    '    getstudata(strid)
                    '    ' bind2()


                    'End If



                    'End If

                    ' ddl_res.Items.Clear()


                Else

                    validationcaptcahfisrt.Visible = True
                End If
            End If
            'End If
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








    Public Function Get_OldPasswd(ByVal usernm As String, ByVal EncStr As String) As String
        Try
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
    End Function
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

                    retpwdsalt = ret_PWD

                    '+ PwdSalt

                    retpwdsalt = retpwdsalt

                    'If (Session("salt") = Session("salthiden")) Then


                    'Else
                    '    msg = "Salt invalid"
                    'End If
                    If Enc(EncStr, PwdSalt) = Enc(retpwdsalt, PwdSalt) Then
                        msg = "T"
                        Session("salt") = PwdSalt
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

    Public Sub getstudata(ByVal stid As String)
        Try


            Dim Hiddentxt_passwrdsss As String = Hiddentxt_passwrds.Value
            Dim secretKey As String = "1234567890123456"

            Dim decryptpass As String = Decrypt(Hiddentxt_passwrdsss, secretKey)

            'If Session("alreadysessionsalt") = "" Then
            '    Session("salt") = Session("alreadysessionsalt")
            'End If

            Dim last16Chars As String = decryptpass.Substring(decryptpass.Length - 16)






            'Dim saltvalue As String = st.Value
            'Session("salthiden") = saltvalue
            Dim clientsalt As String = st.Value


            'If (last16Chars <> Session("serversalt")) Then
            '    objdl.VBShowMess("Invalid Request")
            '    Exit Sub
            'End If


            'If (clientsalt <> Session("serversalt")) Then
            '    objdl.VBShowMess("Invalid Request")
            '    Exit Sub
            'Else
            '   retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            If rbl_app.SelectedValue = "1" Then

                If ddl_ren.SelectedValue <> "0" Then
                    retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
                Else
                    objdl.VBShowMess("Please select student Renewal Number")
                    ddl_ren.Focus()
                    Exit Sub
                End If
            Else

                retdiff = 0
            End If






            ds = objdl.Verify_password(Session("strid"))
            If ds.Tables(0).Rows.Count > 0 Then



                '    Dim expiryDateValue As Object = ds.Tables(0).Rows(0)("Password_Expiry_date")

                '    ' Check if the expiry date value is DBNull or empty
                '    If IsDBNull(expiryDateValue) OrElse String.IsNullOrWhiteSpace(expiryDateValue.ToString()) Then
                '        ' Handle the case where the expiry date is null or empty
                '        objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                '        Exit Sub
                '    End If

                '    Dim passexpirydate As DateTime
                '    Dim currentDate As DateTime = DateTime.Now


                '    passexpirydate = DateTime.Parse(expiryDateValue.ToString())

                '    If IsDBNull(passexpirydate) OrElse String.IsNullOrWhiteSpace(passexpirydate.ToString()) Then
                '        ' Handle the case where the expiry date is null or empty
                '        objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                '        Exit Sub
                '    End If

                '    If passexpirydate <= currentDate Then
                '        objdl.VBShowMess("Your password is Expired.Please Change Your Password..")
                '        Exit Sub
                '    End If
            End If
            Dim hdnMasterid As HiddenField = CType(Me.Master.FindControl("HDN_student"), HiddenField)
            hdnMasterid.Value = Session("strid").ToString

            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$


            'If CaptchaControl1.IsValid Then
            ' lblInvalidMsg.Visible = False
            ' txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Dim str = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
            Dim exist As Integer = 0
            Dim pass As String = ""

            Dim pwdString As String = Get_Passwd(stid.Trim, Session("serversalt"), decryptpass)

            If pwdString = "T" Then
                Dim ds As New DataSet
                stid = stid
                If rbl_app.SelectedValue = "0" Then
                    ds2 = objdl.checkschlogin(stid, "fresh")
                    'If ds2.Tables(0).Rows(0)("stat") = "N" Then

                    '    'ScriptManager.RegisterStartupScript(TryCast(sender, Control), Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not allowed to login for this year's scholarship.');window.location='frm_stu_notice.aspx';", True)
                    '    Session.Clear()
                    '    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage("You are not allowed to login for this year's scholarship."), True)
                    '    Exit Sub

                    'End If
                Else
                    ds2 = objdl.checkschlogin(stid, "renewal")
                    'If ds2.Tables(0).Rows(0)("stat") = "N" Then

                    '    'ScriptManager.RegisterStartupScript(TryCast(sender, Control), Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not allowed to login for this year's scholarship.');window.location='frm_stu_notice.aspx';", True)
                    '    Session.Clear()
                    '    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage("You are not allowed to login for this year's scholarship."), True)
                    '    Exit Sub

                    'End If
                End If



                'Session("Std") = rbl_std1.SelectedValue
                ds = objdl.Verify_password(stid)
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






                    ds = objdl.check_stu_stat(Session("strid"), retdiff, rbl_app.SelectedValue)

                    If ds.Tables(0).Rows.Count = 0 Then
                        objdl.VBShowMess("You have not registered. Please do the registration")
                        dv_studata.Visible = False
                        Exit Sub
                        'Response.Redirect("Frm_home.aspx")

                    End If

                    If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
                        objdl.VBShowMess("You have not registered. Please do the registration")
                        ' Response.Redirect("Frm_home.aspx")
                        dv_studata.Visible = False
                        Exit Sub
                        'objdl.VBShowMess("You have not registered. Please do the registration")
                        'Response.Redirect("Frm_home_renew.aspx")

                    End If
                    dv_studata.Visible = True

                    If rbl_app.SelectedValue = 0 Then
                        lbl_apptype.Text = "Fresh"
                        Session("Apptype") = "fresh"
                        lbl_schyear.Text = ds.Tables(0).Rows(0)("sch_year").ToString()
                    Else
                        lbl_apptype.Text = retdiff.ToString + "-Renewal"
                        Session("Apptype") = "renewal"
                        If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
                            objdl.VBShowMess("You have not registered. Please do the registration")
                            dv_studata.Visible = False
                            Exit Sub
                        End If


                        lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()
                    End If



                    'bind_yr(ddl_ren_yr, Session("StudentId"))

                    If (ds.Tables(0).Rows(0)("Pending_For_bank_detail_KCG").ToString() = "Y") Then
                        bank.Visible = True

                    Else
                        bank.Visible = False
                    End If

                    lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
                    lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

                    lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()


                    If ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" And ds.Tables(0).Rows(0)("appstatus").ToString() = "A" Then
                        lbl_phase.Text = ds.Tables(0).Rows(0)("phase_name").ToString()
                    Else

                        lbl_phase.Text = "--"
                    End If




                    If ds.Tables(0).Rows(0)("AppLocked").ToString() = "Y" Then
                        lbl_locked.Text = "Completed"
                        lbl_locked.ForeColor = Drawing.Color.Green
                    Else
                        lbl_locked.Text = "Pending"
                        lbl_locked.ForeColor = Drawing.Color.Red
                    End If




                    If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" Then
                        lbl_dockverlocked.Text = "Completed"
                        lbl_dockverlocked.ForeColor = Drawing.Color.Green
                        lbl_help.Text = ds.Tables(0).Rows(0)("Office_Name").ToString()
                        lbl_co.Text = ds.Tables(0).Rows(0)("Full_name").ToString()
                        ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()

                    Else
                        lbl_dockverlocked.Text = "Pending"
                        lbl_dockverlocked.ForeColor = Drawing.Color.Red
                        lbl_help.Text = "--"
                        lbl_co.Text = "--"
                        ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()

                    End If


                    'If ds.Tables(0).Rows(0)("reconcile_flag").ToString() = "Y" Then
                    '    lbl_kcg_rec.Text = "Done"
                    '    lbl_kcg_rec.ForeColor = Drawing.Color.Green
                    'Else
                    '    lbl_kcg_rec.Text = "Pending"
                    '    lbl_kcg_rec.ForeColor = Drawing.Color.Red
                    'End If




                    If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
                        lbl_pen_reg.Text = "Completed"
                        lbl_pen_reg.ForeColor = Drawing.Color.Green
                        lbl_Tsahay.Text = ds.Tables(0).Rows(0)("tution_fee_sahay1").ToString()
                        lbl_Bsahay.Text = ds.Tables(0).Rows(0)("book_Sahay1").ToString()
                        lbl_Hsahay.Text = ds.Tables(0).Rows(0)("hostel_sahay1").ToString()

                        lbl_totsahay.Text = ds.Tables(0).Rows(0)("tot_sahay").ToString()

                        lbl_additionpay.Text = ds.Tables(0).Rows(0)("Additional_Tution_payment").ToString()
                        lbl_additionalbookshay.Text = ds.Tables(0).Rows(0)("Additional_book_payment").ToString()
                        lbl_additionalhostelsahay.Text = ds.Tables(0).Rows(0)("Addtional_hostel_payment").ToString()
                        TFS.Visible = True
                        BFS.Visible = True
                        HFS.Visible = True
                        Totshaya.Visible = True
                        tution_Additional.Visible = True
                        Tr1.Visible = True
                        Tr2.Visible = True




                        If (lbl_additionpay.Text = "0") Then
                            tution_Additional.Visible = False

                        Else
                            tution_Additional.Visible = True
                        End If


                        If (lbl_additionalbookshay.Text = "0") Then
                            Tr1.Visible = False
                        Else
                            Tr1.Visible = True
                        End If

                        If (lbl_additionalhostelsahay.Text = "0") Then

                            Tr2.Visible = False
                        Else
                            Tr2.Visible = True
                        End If
                    Else
                        lbl_Tsahay.Text = "--"
                        lbl_Bsahay.Text = "--"
                        lbl_Hsahay.Text = "--"
                        TFS.Visible = False
                        BFS.Visible = False
                        HFS.Visible = False
                        Totshaya.Visible = False
                        tution_Additional.Visible = False
                        Tr1.Visible = False
                        Tr2.Visible = False
                    End If
                    If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And (ds.Tables(0).Rows(0)("kcg_status").ToString() <> "Y") Then
                        lbl_pen_reg.Text = "Approved and file under process"
                        lbl_pen_reg.ForeColor = Drawing.Color.Green

                    End If
                    If ds.Tables(0).Rows(0)("appstatus").ToString() = "P" Then
                        lbl_pen_reg.Text = "Pending"
                        lbl_pen_reg.ForeColor = Drawing.Color.Red
                        ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
                        lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                        If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                            lbl_remarks.Text = "--"
                        Else
                            lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                        End If

                        If ds.Tables(0).Rows(0)("PendocVerfyLockedst").ToString() = "Y" Then
                            LinkButton1.Visible = False
                            rw_remarks.Visible = False
                            rw_pd.Visible = False
                            lbl_pen_reg.Text = "Under Scrunity"
                        Else

                            LinkButton1.Visible = True
                            rw_remarks.Visible = True
                            rw_pd.Visible = True
                        End If

                        rw_pen_reg.Visible = True
                        rw_remarks.Visible = True

                    End If
                    If ds.Tables(0).Rows(0)("appstatus").ToString() = "R" Then
                        lbl_pen_reg.Text = "Rejected"
                        lbl_pen_reg.ForeColor = Drawing.Color.Red
                        ds2 = objdl.get_pen_reason(2, ds.Tables(0).Rows(0)("penreason"))
                        lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                        If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                            lbl_remarks.Text = "--"
                        Else
                            lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                        End If
                        rw_pen_reg.Visible = True
                        rw_remarks.Visible = True
                    End If
                    If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" And ds.Tables(0).Rows(0)("appstatus").ToString() = "0" Then
                        lbl_pen_reg.Text = "Under scrutiny"
                        lbl_pen_reg.ForeColor = Drawing.Color.Red
                        'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
                        'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                        'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                        'rw_pen_reg.Visible = True
                        'rw_remarks.Visible = True
                    End If

                    If ds.Tables(0).Rows(0)("Bank_list_dt").ToString() = "" Then
                        lbl_sahay_disburshed.Text = "Pending"
                        lbl_sahay_disburshed.ForeColor = Drawing.Color.Red
                    Else
                        lbl_sahay_disburshed.Text = "Completed"
                        lbl_sahay_disburshed.ForeColor = Drawing.Color.Green
                    End If

                    lbl_pdus.Text = ds.Tables(0).Rows(0)("pendstatus").ToString()
                    If ds.Tables(0).Rows(0)("pendstatus").ToString() = "Not required" Or ds.Tables(0).Rows(0)("pendstatus").ToString() = "Uploaded and Verified" Then
                        lbl_pdus.ForeColor = Drawing.Color.Green
                        rw_suchna.Visible = False
                    ElseIf ds.Tables(0).Rows(0)("pendstatus").ToString() = "Uploaded and Verified but not accepted" Then
                        lbl_pdus.Text = ds.Tables(0).Rows(0)("pendstatus").ToString() + ".Unlocked on date:" + ds.Tables(0).Rows(0)("udate").ToString()
                        rw_suchna.Visible = True
                        lbl_pdus.ForeColor = Drawing.Color.Red
                    Else
                        rw_suchna.Visible = False
                        lbl_pdus.ForeColor = Drawing.Color.Red
                    End If




                    'Session("StudentId") = stid
                    'Session("std") = rbl_std1.SelectedValue
                    'Session("seatNo") = ds.Tables(0).Rows(0)("seatNo").ToString()
                    'Session("name") = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
                    'Session("LastLogin") = ds.Tables(0).Rows(0)("Last_LoginDt").ToString()
                    'Session("Martyr") = ds.Tables(0).Rows(0)("Martyr_tag").ToString()
                    'Session("ph") = ds.Tables(0).Rows(0)("ph").ToString()
                    'Session("MobNo") = ds.Tables(0).Rows(0)("MobNo").ToString
                    'Session("Cast") = ds.Tables(0).Rows(0)("cast_Sc_St").ToString
                    'Session("lock") = ds.Tables(0).Rows(0)("AppLocked").ToString
                    'Session("adm_year") = ds.Tables(0).Rows(0)("adm_year").ToString
                    'ClearInputs(Page.Controls)

                    '================================================= Aashish 12/08/2015 ==================================================
                    'If rbl_app_type.SelectedValue = 1 Then


                    '    Session("Apptype") = "fresh"
                    '    Response.Redirect("Frm_home.aspx")
                    '    objdl.VBShowMess("you are successfully login...")

                    'Else


                    '    Session("Apptype") = "renewal"
                    '    Response.Redirect("Frm_home_renew.aspx")
                    '    objdl.VBShowMess("you are successfully login...")


                    'End If

                    '================================================= Aashish ==================================================
                    Panel_keybord.Enabled = False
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







            'End If








            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$



            'divStudentDetails.Visible = False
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






    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        Try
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

    ' Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
    'If rbl_hrd.SelectedValue = 1 Then
    '    Panel_keybord.Visible = True
    '    pnl_barcode.Visible = False

    '    txt_seatno.Text = ""
    '    txt_seatno.Focus()
    'Else
    '    Panel_keybord.Visible = False
    '    pnl_barcode.Visible = True

    '    txt_stid.Text = ""
    '    txt_stid.Focus()
    'End If
    ' End Sub

    'Public Sub bind_rej(ByVal ddl As DropDownList)
    '    If rbl_app.SelectedValue = 0 Then
    '        dsw = objdl.Bind_rej_result("0")
    '    Else
    '        dsw = objdl.Bind_rej_result("1")
    '    End If

    '    ddl.DataSource = dsw
    '    ddl.DataValueField = "Value"
    '    ddl.DataTextField = "Reason"
    '    ddl.DataBind()
    '    'SqlStr = "A_Bind_rej_result_sp"
    '    'objdl.DDLFill(SqlStr, "Reason", "Value", ddl)

    'End Sub
    'Public Sub bind_pen(ByVal ddl As DropDownList)
    '    If rbl_app.SelectedValue = 0 Then
    '        dsw = objdl.Bind_pen_result("0")
    '    Else
    '        dsw = objdl.Bind_pen_result("1")
    '    End If

    '    ddl.DataSource = dsw
    '    ddl.DataValueField = "Value"
    '    ddl.DataTextField = "Reason"
    '    ddl.DataBind()
    '    ' SqlStr = "A_Bind_pen_result_sp"
    '    ' objdl.DDLFill(SqlStr, "Reason", "Value", ddl)

    'End Sub

    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("Frm_open_stat.aspx")
    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged

        dv_studata.Visible = False
        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        txt_passwrd.Text = ""

        Response.Redirect("frm_stu_notice.aspx")
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        If rbl_app.SelectedValue = 0 Then
            Response.Redirect("Frm_Scan_document_oth.aspx")
        Else
            Response.Redirect("Frm_Renewal_Scan_document_oth.aspx")

        End If
    End Sub





    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        Response.Redirect("frm_openforgot.aspx")
    End Sub


    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("retdiff") = ddl_ren.SelectedValue
    End Sub

    'Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
    '    If rbl_app.SelectedValue = "0" Then
    '        Response.Redirect("~/Frm_print.aspx")
    '    Else
    '        Response.Redirect("~/Frm_print_renew.aspx")
    '        Session("selren_id") = ddl_ren.SelectedValue
    '    End If
    'End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Response.Redirect("Update_bank_detail.aspx")
    End Sub
End Class
