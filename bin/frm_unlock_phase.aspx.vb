Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO
Public Class frm_unlock_phase
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c, retVal As New Integer
    Dim SqlStr, IPAddress, Msg As String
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
        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 236
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        ''Session("UserID") = 72
        ''Session("FullName") = "A J Desai"
        ''Session("UserName") = "aj"
        ''Session("Schyr") = 2017
        'Session("UserName") = "Aashish"
        'Session("Rolestr") = "236"
        'Session("OfficeID") = 21445
        'Session("Rolestr") = 236
        'Session("UserID") = 321
        'Session("FullName") = "Aashish"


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
            bind_reportyear(ddl_schyear)
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If
        IPAddress = Request.UserHostAddress.ToString()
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

            'Dim sqlstr As String
            'sqlstr = "A_get_comm_data"
            'objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

            'officeid = Convert.ToInt64(Session("OfficeID"))



            'ds2 = objdl.Get_commCode_by_SSOId(officeid)
            'Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

            'ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'ddl.Enabled = False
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


    'Protected Sub bindsso()

    '    cid = ddl_commi.SelectedValue
    '    ds1 = objdl.get_student_for_phase(cid)
    '    a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
    '    b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
    '    c = a + b
    '    lbl_ver.Text = a.ToString + "/" + c.ToString
    '    lbl_rec.Text = b.ToString + "/" + c.ToString
    '    Panel_keybord.Visible = True
    '    lbl_phase.Text = ds1.Tables(4).Rows(0)("name").ToString + "_Phase_" + ds1.Tables(3).Rows(0)("comm").ToString

    'End Sub

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click
        If ddl_commi.SelectedValue <> -1 Then
            ' ddl_schyear.Enabled = False


            bindgrd()
        Else
            objdl.VBShowMess("Please select one of the commissionarate..")

        End If


    End Sub

    Protected Sub bindgrd()
        Try
            cid = ddl_commi.SelectedValue

            ds1 = objdl.get_phase_to_unlock(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

            GVDocument1.DataSource = ds1.Tables(0)
            GVDocument1.DataBind()
            If GVDocument1.Rows.Count < 1 Then
                objdl.VBShowMess("All student applications marked as phase..")
                divDocVerification.Visible = False
                div_btn.Visible = False
            Else
                divDocVerification.Visible = True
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





    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveforkcg.Click
        Try
            Dim NoOfRows1 As Integer = GVDocument1.Rows.Count


            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

            Dim flag As Integer = 0
            Dim NoOfRows As Integer = GVDocument1.Rows.Count
            For i = 0 To NoOfRows - 1
                Dim chk_rec As CheckBox = CType(GVDocument1.Rows(i).FindControl("chek"), CheckBox)

                If chk_rec.Checked = True Then
                    flag = flag + 1
                    Dim studentid As String = GVDocument1.DataKeys(GVDocument1.Rows(i).RowIndex).Value.ToString
                    dt.Rows.Add(studentid)
                End If

            Next

            If flag = 0 Then

                objdl.VBShowMess("Please select student to create phase.")

            Else
                retVal = objdl.unlock_phase(dt, rbl_app.SelectedValue, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If retVal <> 0 Then
                    'Msg = "Your application has been successfully registered."
                    'objdl.VBShowMess(Msg)
                    'Response.Redirect("Frm_home.aspx")
                    'ClearInputs(Page.Controls)
                    ' ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully registered.');window.location='Frm_home.aspx';", True)
                    Msg = "Selected phase has been unlocked."
                    objdl.VBShowMess(Msg)


                    'ElseIf retVal = 2627 Then
                    '    objdl.VBShowMess("you have already apply for scolarship in current year.")
                Else
                    Msg = "Please try again later.."
                    objdl.VBShowMess(Msg)
                End If
                'objdl.VBShowMess("Selected student details has successfully saved.")
                '  bindsso()
                bindgrd()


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
        Try
            Dim NoOfRows As Integer = GVDocument1.Rows.Count
            Dim chk_rec As CheckBox = CType(GVDocument1.HeaderRow.FindControl("chkHeader"), CheckBox)

            If chk_rec.Checked = True Then


                For i = 0 To NoOfRows - 1
                    Dim chk_rec2 As CheckBox = CType(GVDocument1.Rows(i).FindControl("CheckBox1"), CheckBox)
                    chk_rec2.Checked = True

                Next
            Else
                For i = 0 To NoOfRows - 1
                    Dim chk_rec2 As CheckBox = CType(GVDocument1.Rows(i).FindControl("CheckBox1"), CheckBox)
                    chk_rec2.Checked = False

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
        Response.Redirect("frm_add_phase.aspx")
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged

        If ddl_commi.SelectedValue <> -1 Then

            'bindsso()
            divDocVerification.Visible = True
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
        divDocVerification.Visible = False
    End Sub


    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        divDocVerification.Visible = False
    End Sub

    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        divDocVerification.Visible = False
    End Sub
End Class