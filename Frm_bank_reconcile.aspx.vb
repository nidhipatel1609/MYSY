Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Public Class Frm_bank_reconcile
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1 As New DataSet
    Dim userid, cid As New Integer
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
        'Session("DesignationID") = 2058
        'Session("UserName") = "Ashish"
        'Session("Designation") = "OS"
        'Session("OfficeID") = 21441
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

        If Not IsPostBack Then
            ' bind_help_center(ddl_HCenter)
            ViewState("UserID") = Session("UserID")
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", 0))
        End If
        If ViewState("UserID").ToString <> Session("UserID").ToString Then
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
        End If
    End Sub
    Public Sub bind_help_center(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "A_get_help_center_data"
            objdl.DDLFill(sqlstr, "Office_Name", "Office_id", ddl)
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
        Try
            Dim sqlstr As String
            sqlstr = "A_get_comm_data"
            objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)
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


    'Protected Sub ddl_HCenter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_HCenter.SelectedIndexChanged
    '    bindsso()

    'End Sub

    'Protected Sub bindsso()
    '    ds = objdl.get_help_center_user(ddl_HCenter.SelectedValue)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        lbl_name.Text = ds.Tables(0).Rows(0)("Full_name").ToString
    '        lbl_des.Text = ds.Tables(0).Rows(0)("Designation").ToString
    '        lbl_uid.Text = ds.Tables(0).Rows(0)("Login_name").ToString
    '        Session("userid") = Convert.ToInt32(ds.Tables(0).Rows(0)("userid").ToString)
    '        userid = Convert.ToInt32(Session("userid").ToString)
    '        ds1 = objdl.get_student_by_ssouser(userid)
    '        lbl_mob.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString
    '        'lbl_ver.Text = ds1.Tables(1).Rows(0)("Column1").ToString + "/" + ds1.Tables(3).Rows(0)("Column1").ToString
    '        'lbl_rec.Text = ds1.Tables(2).Rows(0)("Column1").ToString + "/" + ds1.Tables(3).Rows(0)("Column1").ToString
    '        Panel_keybord.Visible = True

    '    End If

    'End Sub

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click
        If (ddl_commi.SelectedValue <> 0) Then
            bindgrd()
        End If



    End Sub

    Protected Sub bindgrd()
        Try
            'userid = Convert.ToInt32(Session("userid").ToString)
            ds1 = objdl.get_student_by_ssouser_for_bank(ddl_commi.SelectedValue, ddl_phase.SelectedValue, rbl_app.SelectedValue)


            GVDocument.DataSource = ds1.Tables(0)
            GVDocument.DataBind()
            gv1.Visible = True

            If GVDocument.Rows.Count < 1 Then
                objdl.VBShowMess("All student applications are reconciled regarding this user.")
                'divDocVerification.Visible = False
                'div_btn.Visible = False
            Else
                divDocVerification.Visible = True
                divDocVerification2.Visible = True
                div_btn.Visible = True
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

    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click

        Try
            Dim NoOfRows1 As Integer = GVDocument.Rows.Count
            For i = 0 To NoOfRows1 - 1
                Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

                If chk_rec.Checked = True Then

                    Dim txt_tran As TextBox = CType(GVDocument.Rows(i).FindControl("txt_tran"), TextBox)
                    If txt_tran.Text.Length < 1 Then
                        objdl.VBShowMess("Please insert transaction detail for all selected student")
                        txt_tran.Focus()
                        Exit Sub
                    End If
                End If

            Next

            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(3) {New DataColumn("StudentId", GetType(String)), _
                                                   New DataColumn("bank_tr_no", GetType(String)), _
                                                   New DataColumn("tran_status", GetType(String)), _
                                                  New DataColumn("tran_fail_res", GetType(Integer))
                                                  })


            Dim NoOfRows As Integer = GVDocument.Rows.Count
            For i = 0 To NoOfRows - 1
                Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

                If chk_rec.Checked = True Then
                    Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                    Dim txt_tran As TextBox = CType(GVDocument.Rows(i).FindControl("txt_tran"), TextBox)
                    Dim ddl_st As DropDownList = CType(GVDocument.Rows(i).FindControl("ddl_status"), DropDownList)
                    Dim ddl_res As DropDownList = CType(GVDocument.Rows(i).FindControl("ddl_reason"), DropDownList)
                    dt.Rows.Add(studentid, txt_tran.Text, ddl_st.SelectedValue, ddl_res.SelectedValue)
                End If

            Next
            objdl.update_tran_detail(dt, rbl_app.SelectedValue)

            ' bindsso()
            bindgrd()
            objdl.VBShowMess("Selected student bank transaction details has successfully saved.")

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


    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim NoOfRows As Integer = GVDocument.Rows.Count
            Dim chk_rec As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)

            If chk_rec.Checked = True Then


                For i = 0 To NoOfRows - 1
                    Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                    chk_rec2.Checked = True
                    'Dim rbl_tran As RadioButtonList = CType(GVDocument.Rows(i).FindControl("rbl_tran"), RadioButtonList)
                    'rbl_tran.Enabled = True
                    Dim txt_tran As TextBox = CType(GVDocument.Rows(i).FindControl("txt_tran"), TextBox)
                    txt_tran.Enabled = True
                Next
            Else
                For i = 0 To NoOfRows - 1
                    Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                    chk_rec2.Checked = False
                    'Dim rbl_tran As RadioButtonList = CType(GVDocument.Rows(i).FindControl("rbl_tran"), RadioButtonList)
                    'rbl_tran.Enabled = False
                    'rbl_tran.ClearSelection()
                    Dim txt_tran As TextBox = CType(GVDocument.Rows(i).FindControl("txt_tran"), TextBox)
                    txt_tran.Enabled = False
                    txt_tran.Text = ""

                Next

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






    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_bank_reconcile.aspx")
    End Sub


    Protected Sub CheckBox1_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim checkbox As CheckBox = sender
            Dim row As GridViewRow = checkbox.NamingContainer
            Dim index As Integer = row.RowIndex
            Dim chk_tran As CheckBox = CType(GVDocument.Rows(index).FindControl("CheckBox1"), CheckBox)

            If chk_tran.Checked = True Then

                'Dim rbl_tran As RadioButtonList = CType(GVDocument.Rows(index).FindControl("rbl_tran"), RadioButtonList)
                'rbl_tran.Enabled = True
                Dim txt_tran As TextBox = CType(GVDocument.Rows(index).FindControl("txt_tran"), TextBox)
                txt_tran.Enabled = True

                Dim ddl_status As DropDownList = CType(GVDocument.Rows(index).FindControl("ddl_status"), DropDownList)
                ddl_status.Enabled = True


            Else
                'Dim rbl_tran As RadioButtonList = CType(GVDocument.Rows(index).FindControl("rbl_tran"), RadioButtonList)
                'rbl_tran.Enabled = False
                'rbl_tran.ClearSelection()
                Dim txt_tran As TextBox = CType(GVDocument.Rows(index).FindControl("txt_tran"), TextBox)
                txt_tran.Enabled = False
                txt_tran.Text = ""

                Dim ddl_status As DropDownList = CType(GVDocument.Rows(index).FindControl("ddl_status"), DropDownList)
                ddl_status.SelectedValue = "S"
                ddl_status.Enabled = False

                Dim ddl_reason As DropDownList = CType(GVDocument.Rows(index).FindControl("ddl_reason"), DropDownList)
                ddl_reason.Visible = False


                Dim sel_all As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)
                sel_all.Checked = False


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







    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        Try
            If (ddl_commi.SelectedValue <> 0) Then
                ds = objdl.get_sent_phase_to_bank(ddl_commi.SelectedValue, rbl_app.SelectedValue)
                ddl_phase.DataSource = ds.Tables(0)
                ddl_phase.DataValueField = "phase_id"
                ddl_phase.DataTextField = "phase_name"
                ddl_phase.DataBind()

            Else
                ddl_phase.Items.Clear()
            End If
            divDocVerification.Visible = False
            div_btn.Visible = False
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

    Protected Sub ddl_status_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim ddl As DropDownList = DirectCast(sender, DropDownList)
            Dim row As GridViewRow = DirectCast(ddl.Parent.Parent, GridViewRow)
            Dim idx As Integer = row.RowIndex

            Dim ddl_reason As DropDownList = DirectCast(row.Cells(0).FindControl("ddl_reason"), DropDownList)

            If ddl.SelectedValue = "S" Then
                ddl_reason.Visible = False

                ddl_reason.Items.Clear()
                ddl_reason.Items.Insert(0, New ListItem("N/A", 0))
            Else
                ddl_reason.Visible = True
                ddl_reason.Items.Clear()

                ddl_reason.Items.Insert(0, New ListItem("1. Account Does Not Exist", 1))
                ddl_reason.Items.Insert(1, New ListItem("2.	Account Suspended", 2))
                ddl_reason.Items.Insert(2, New ListItem("3.	Invalid A/C Number And A/C Type", 3))
                ddl_reason.Items.Insert(3, New ListItem("4.	No Such Account Type", 4))
                ddl_reason.Items.Insert(4, New ListItem("5.	Account Closed", 5))
                ddl_reason.Items.Insert(5, New ListItem("6.	Amount Cannot Exceed 50000 For Minor Account", 6))
                ddl_reason.Items.Insert(6, New ListItem("7.	Beneficiary Name Diff", 7))
                ddl_reason.Items.Insert(7, New ListItem("8.	Above Max Balance", 8))
                ddl_reason.Items.Insert(8, New ListItem("9.	Account Unavailable", 9))
                ddl_reason.Items.Insert(9, New ListItem("10. Operations Suspended", 10))
                ddl_reason.Items.Insert(10, New ListItem("11. Account Transferred", 11))
                ddl_reason.Items.Insert(11, New ListItem("12. Any Other Resons account Freeze", 12))
                ddl_reason.Items.Insert(12, New ListItem("13. Inoperative Account", 13))
                ddl_reason.Items.Insert(13, New ListItem("14. Invalid Ifsc Code", 14))
                ddl_reason.Items.Insert(14, New ListItem("15. Customer Advises Not Authorized", 15))
                ddl_reason.Items.Insert(15, New ListItem("16. Aadhaar mapping does not exist", 16))
                ddl_reason.Items.Insert(16, New ListItem("17. Invalid Aadhaar", 17))



                ddl_reason.SelectedValue = "1"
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


    Protected Sub ddl_phase_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_phase.SelectedIndexChanged
        divDocVerification.Visible = False
        div_btn.Visible = False
    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        ddl_phase.Items.Clear()
        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", 0))

        div_btn.Visible = False
    End Sub
End Class