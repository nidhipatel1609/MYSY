Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO

Public Class Add_students_bill
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c, retval As New Integer
    Dim SqlStr As String



    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017
        'Session("UserID") = 2058
        'Session("OfficeID") = 2058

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
            'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            'Else
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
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
            bind_reportyear(ddl_schyear)
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If
    End Sub

    Public Sub bind_reportyear(ByVal ddl As DropDownList)

        Try

            SqlStr = "A_Get_Schyr_report"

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

    Public Sub bind_commi(ByVal ddl As DropDownList)
        Try

            Dim sqlstr As String
            sqlstr = "A_get_comm_data"
            objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

            officeid = Convert.ToInt64(Session("OfficeID"))
            'officeid = 69560


            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

            ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'ddl.Enabled = False


            'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            cid = ddl_commi.SelectedValue

            ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))





            ddl_phase.DataSource = ds1.Tables(0)

            ddl_phase.DataTextField = "billno"
            ddl_phase.DataValueField = "bill_id"
            ddl_phase.DataBind()
            divDocVerification.Visible = False
            div_btn.Visible = False
            Panel_keybord.Visible = True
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

    Protected Sub bindsso()

        '  a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
        '  b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
        '  c = a + b
        '  lbl_ver.Text = a.ToString + "/" + c.ToString
        '  lbl_rec.Text = b.ToString + "/" + c.ToString
        '  Panel_keybord.Visible = True
        '  lbl_phase.Text = ds1.Tables(4).Rows(0)("name").ToString + "_Phase_" + ds1.Tables(3).Rows(0)("comm").ToString

    End Sub

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click

        If ddl_phase.Items.Count > 0 Then
            '  ddl_schyear.Enabled = False
            bindgrd()
            bindgrd2()
        Else
            objdl.VBShowMess("Please create phase.")

        End If

    End Sub

    Protected Sub bindgrd()
        Try
            If ddl_phase.Items.Count > 0 Then
                le.InnerText = ddl_phase.SelectedItem.Text
                cid = ddl_phase.SelectedValue

                ds1 = objdl.get_student_from_bill(ddl_phase.SelectedValue, ddl_phase.SelectedItem.Text, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))
                GVDocumentphase.DataSource = ds1.Tables(0)
                GVDocumentphase.DataBind()
                divDocVerification.Visible = True
                div_btn.Visible = True
            Else
                GVDocumentphase.DataSource = Nothing
                GVDocumentphase.DataBind()
                objdl.VBShowMess("Phase is empty.")
                Exit Sub

            End If

            'If GVDocumentphase.Rows.Count < 1 Then
            '    objdl.VBShowMess("Phase is empty.")
            '    divDocVerification.Visible = False
            '    div_btn.Visible = False
            'Else
            '    divDocVerification.Visible = True
            '    div_btn.Visible = True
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
    Protected Sub btnSavephase_Click(sender As Object, e As EventArgs) Handles btnSavephase.Click
        Try
            If ddl_phase.Items.Count > 0 Then

            Else
                objdl.VBShowMess("Please create phase.")
                bindgrd()
                bindgrd2()
                Exit Sub
            End If

            Dim NoOfRows1 As Integer = GVDocument.Rows.Count


            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

            Dim flag As Integer = 0
            Dim NoOfRows As Integer = GVDocument.Rows.Count
            For i = 0 To NoOfRows - 1
                Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

                If chk_rec.Checked = True Then
                    flag = flag + 1
                    Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString


                    If (flag <> 0) Then

                    End If

                    dt.Rows.Add(studentid)
                End If

            Next



            If flag = 0 Then

                objdl.VBShowMess("Please select student to Add in bill.")

            Else
                retval = objdl.update_stu_bill_detail(ddl_phase.SelectedItem.Text, ddl_phase.SelectedValue, ddl_commi.SelectedValue, dt, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")), Convert.ToInt32(Session("UserID")), ddl_ren.SelectedValue)



                If retval = 999 Then
                    objdl.VBShowMess("Some student has aadhaar verification still remaining.Please complete and then add them to phase")
                    Exit Sub
                Else
                    objdl.VBShowMess("Selected student details has successfully saved.")
                End If

                ' bindsso()
                bindgrd()
                bindgrd2()


            End If
            ' objdl.VBShowMess("Selected student applications are successfully reconciled regarding this user.")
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

        Dim NoOfRows As Integer = GVDocument.Rows.Count
        Dim chk_rec As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chk_rec.Checked = True Then


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = True

            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = False

            Next

        End If



    End Sub

    Protected Sub chkHeader2_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim NoOfRows As Integer = GVDocumentphase.Rows.Count
        Dim chk_rec As CheckBox = CType(GVDocumentphase.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chk_rec.Checked = True Then


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocumentphase.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = True

            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocumentphase.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = False

            Next

        End If



    End Sub


    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("frm_edit_phase.aspx")
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        If ddl_commi.SelectedValue <> -1 Then

            bindsso()
            divDocVerification.Visible = False
            div_btn.Visible = False
        Else

        End If
    End Sub

    'Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
    '    cid = ddl_commi.SelectedValue
    '    Session("cid") = cid

    '    userid = Convert.ToInt32(Session("userid"))
    '    ds = objdl.rpt_get_student_by_ssouser(userid, cid)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        Dim url As String = "Rpt_Reconcile.aspx"
    '        Dim s As String = "window.open('" & url + "', 'popup_window', 'width=800,height=800,left=100,top=100,resizable=yes');"
    '        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

    '        'Response.Redirect("~\Reports\Rrm_Reconcile.aspx")
    '    Else
    '        objdl.VBShowMess("There is no data for report..")
    '        Exit Sub


    '    End If
    'End Sub





    Protected Sub btn_remove_Click(sender As Object, e As EventArgs) Handles btn_remove.Click
        Try
            If ddl_phase.Items.Count > 0 Then

            Else
                objdl.VBShowMess("Please create phase.")
                bindgrd()
                bindgrd2()
                Exit Sub
            End If

            Dim NoOfRows1 As Integer = GVDocumentphase.Rows.Count


            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

            Dim flag As Integer = 0
            Dim NoOfRows As Integer = GVDocumentphase.Rows.Count
            For i = 0 To NoOfRows - 1
                Dim chk_rec As CheckBox = CType(GVDocumentphase.Rows(i).FindControl("CheckBox1"), CheckBox)

                If chk_rec.Checked = True Then
                    flag = flag + 1
                    Dim studentid As String = GVDocumentphase.DataKeys(GVDocumentphase.Rows(i).RowIndex).Value.ToString
                    dt.Rows.Add(studentid)
                End If

            Next

            If flag = 0 Then

                objdl.VBShowMess("Please select student to remove from this phase.")

            Else
                objdl.remove_bill_detail(ddl_phase.SelectedItem.Text, ddl_phase.SelectedValue, dt, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), ddl_ren.SelectedValue)
                objdl.VBShowMess("Selected student details has successfully removed from this phase.")
                bindsso()
                bindgrd()
                bindgrd2()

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

    'Protected Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
    '    '  ddl_schyear.Enabled = False

    '    cid = ddl_commi.SelectedValue
    '    ds1 = objdl.get_student_for_phase(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
    '    'a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
    '    'b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
    '    'c = a + b
    '    ' lbl_ver.Text = a.ToString + "/" + c.ToString
    '    ' lbl_rec.Text = b.ToString + "/" + c.ToString
    '    Panel_keybord.Visible = True

    '    If rbl_app.SelectedValue = 1 Then
    '        lbl_phase.Text = ds1.Tables(2).Rows(0)("name").ToString + ddl_schyear.SelectedValue.ToString + "_" + ds1.Tables(1).Rows(0)("comm").ToString
    '    Else
    '        lbl_phase.Text = ds1.Tables(2).Rows(0)("name").ToString + ddl_schyear.SelectedValue.ToString + "_Renewal_" + ds1.Tables(1).Rows(0)("comm").ToString

    '    End If


    '    objdl.insert_phase_detail(lbl_phase.Text, cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
    '    ds1 = objdl.get_phase_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))

    '    ddl_phase.DataSource = ds1.Tables(0)

    '    ddl_phase.DataTextField = "phase_name"
    '    ddl_phase.DataValueField = "phase_id"
    '    ddl_phase.DataBind()
    '    ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
    '    divDocVerification.Visible = False
    '    div_btn.Visible = False

    '    ' bindgrd2()
    'End Sub

    Protected Sub bindgrd2()
        Try
            If ddl_phase.Items.Count > 0 Then
                le.InnerText = ddl_phase.SelectedItem.Text
            Else
                le.InnerText = "--Phase not selected--"

            End If

            cid = ddl_commi.SelectedValue

            ds1 = objdl.get_student_for_bill(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))
            GVDocument.DataSource = ds1.Tables(0)
            GVDocument.DataBind()
            divDocVerification.Visible = True
            div_btn.Visible = True
            'If GVDocument.Rows.Count < 1 Then
            '    objdl.VBShowMess("All student applications marked as phase..")
            '    divDocVerification.Visible = False
            '    div_btn.Visible = False
            'Else
            '    divDocVerification.Visible = True
            '    div_btn.Visible = True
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

    Protected Sub ddl_phase_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_phase.SelectedIndexChanged
        divDocVerification.Visible = False
        div_btn.Visible = False
        le.InnerText = ddl_phase.SelectedItem.Text
    End Sub

    'Protected Sub btn_remphase_Click(sender As Object, e As EventArgs) Handles btn_remphase.Click
    '    ' ddl_schyear.Enabled = False
    '    If ddl_phase.Items.Count > 0 Then

    '    Else
    '        objdl.VBShowMess("Please create phase.")
    '        bindgrd()
    '        bindgrd2()
    '        Exit Sub
    '    End If
    '    cid = ddl_commi.SelectedValue
    '    'ds1 = objdl.get_student_for_phase(cid)

    '    Panel_keybord.Visible = True
    '    objdl.remove_phase_detail(ddl_phase.SelectedValue, cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
    '    ds1 = objdl.get_phase_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))

    '    ddl_phase.DataSource = ds1.Tables(0)

    '    ddl_phase.DataTextField = "phase_name"
    '    ddl_phase.DataValueField = "phase_id"
    '    ddl_phase.DataBind()
    '    ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
    '    bindgrd()
    '    bindgrd2()

    'End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged

        If rbl_app.SelectedValue = 1 Then
            tr_ren.Visible = False
            ddl_ren.Items.Clear()
            ddl_ren.Items.Insert(0, New ListItem("0", 0))
        Else
            tr_ren.Visible = True
            ddl_ren.Items.Clear()
            ddl_ren.Items.Insert(0, New ListItem("All", 0))
            ddl_ren.Items.Insert(1, New ListItem("1", 1))
            ddl_ren.Items.Insert(2, New ListItem("2", 2))
            ddl_ren.Items.Insert(3, New ListItem("3", 3))
            ddl_ren.Items.Insert(4, New ListItem("4", 4))
            ddl_ren.Items.Insert(5, New ListItem("5", 5))
            ddl_ren.Items.Insert(6, New ListItem("6", 6))
            ddl_ren.Items.Insert(7, New ListItem("7", 7))
            ddl_ren.Items.Insert(8, New ListItem("8", 8))

        End If




        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))

    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
    End Sub


    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
    End Sub
End Class