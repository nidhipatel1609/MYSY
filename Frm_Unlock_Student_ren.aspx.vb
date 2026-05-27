Imports System.Net.NetworkInformation
Imports System.IO

Public Class Frm_Unlock_Student_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim message As String
    Dim strid As String
    Dim rval As Integer
    Dim retdiff As Integer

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

    Private Sub Frm_Unlock_Student_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 80256
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'ElseIf Session("Designation") <> "Help Desk Controller" Then
        '    Response.Redirect("Frm_Admin.aspx")

        'End If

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




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            retdiff = Convert.ToInt32(Session("retdiff"))

            If Not IsPostBack Then
                bind_board(ddl_board)
                bind_year2(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())
                divStudentDetails.Visible = False
                pnl_barcode.Visible = True
                'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                'Session("retdiff") = retdiff
                ViewState("UserID") = Session("UserID")

            End If
            If ViewState("UserID").ToString <> Session("UserID").ToString Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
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
    Public Sub bind_year2(ByVal ddl As DropDownList)
        Try
            Dim SqlStr As String
            SqlStr = "Y_Get_N_ControlyearN"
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
    'Public Sub bind_year(ByVal ddl As DropDownList)
    '    Dim sqlstr As String
    '    sqlstr = "Y_Get_Controlyear"
    '    objdl.GetYear(sqlstr, "year1", "id", ddl)
    '    ddl.SelectedValue = Year(Now())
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

    Public Sub bind()
        Try
            Dim ds3, ds4 As New DataSet
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
            Session("retdiff") = retdiff

            '-------To check Whether StudentID exists in Student Registeration Table or Not----'
            ds3 = objdl.Check_StuID(Session("strid"))
            ds4 = objdl.Verify_password_ren(Session("strid"), retdiff)
            If ds3.Tables(0).Rows.Count > 0 Then
                divStudentDetails.Visible = True
                lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
                lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
                lbl_maryr.Text = ds3.Tables(0).Rows(0)("Marty_ph").ToString
                lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                ' lbl_ph.Text = ds3.Tables(0).Rows(0)("PH").ToString
                lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

                'lbl_sch_loc.Text = ds3.Tables(0).Rows(0)("school_taluka").ToString
                lbl_per.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
                lbl_pertile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString

                lbl_inst.Text = ds3.Tables(0).Rows(0)("Institute").ToString
                lbl_course.Text = ds3.Tables(0).Rows(0)("Course").ToString
                lbl_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
                Session("lock") = ds4.Tables(0).Rows(0)("DocVerfyLocked").ToString
                If ds4.Tables(0).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                    lbl_verify.Text = "YES"
                Else
                    lbl_verify.Text = "NO"
                End If

                lbl_acno.Text = ds3.Tables(0).Rows(0)("Bank_AC").ToString
                lbl_yrly_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                lbl_printid.Text = ds4.Tables(0).Rows(0)("print_id").ToString
                lbl_email.Text = ds3.Tables(0).Rows(0)("EmailID").ToString
                lbl_mob.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString
            Else
                objdl.VBShowMess("Application is not Locked or Checked the Provided Details.")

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

    Protected Sub Student_detail_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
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


                'strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
                Session("strid") = strid
                retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
                Session("retdiff") = retdiff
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
                    Session("strid") = txt_stid.Text
                    'strid = UCase(strid)
                    'Dim s As String = strid
                    'Dim words As String() = s.Split(New Char() {"H"c})
                    'If words(0).Length > 1 Then
                    '    strid = strid.Substring(1)
                    'End If
                    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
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

    Protected Sub btn_unlock_Click(sender As Object, e As EventArgs) Handles btn_unlock.Click
        Try
            If Session("Rolestr").ToString.Contains("236") Then
                'If Session("DesignationID") = 2058 Then

                If txt_remark.Text = "" Then
                    message = "Enter the Remarks for Unlock"
                    objdl.VBShowMess(message)
                    txt_remark.Focus()
                    Exit Sub
                End If
                rval = objdl.Student_unlock_ren(Session("strid"), Session("UserID"), Session("UserName"), txt_remark.Text, retdiff, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If rval > 0 Then
                    objdl.VBShowMess("Unlock Successfully..")
                Else
                    objdl.VBShowMess("Unlock is not Done !!!..")
                End If
            Else

                If Session("lock") = "Y" Then

                    objdl.VBShowMess("The Application has been locked at Help Center, Now Application cannot be unlocked.")

                Else
                    If txt_remark.Text = "" Then
                        message = "Enter the Remarks for Unlock"
                        objdl.VBShowMess(message)
                        txt_remark.Focus()
                        Exit Sub
                    End If
                    rval = objdl.Student_unlock_ren(Session("strid"), Session("UserID"), Session("UserName"), txt_remark.Text, retdiff, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                    If rval > 0 Then
                        objdl.VBShowMess("Unlock Successfully..")
                    Else
                        objdl.VBShowMess("Unlock is not Done !!!..")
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