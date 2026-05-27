Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO

Public Class Generate_bill
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c As New Integer
    Dim SqlStr As String

    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 2058
        ' Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        Session("Schyr") = 2017
        Session("UserID") = 2058
        Session("OfficeID") = 2058

        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")



        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 236S
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 236
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 236
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "236,231"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2019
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
            Dim UserID = Session("Designation")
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
            Dim UserID = Session("Designation")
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
            ' officeid = 69560


            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

            ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'ddl.Enabled = False


            cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


            '  ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))



            GVphase.DataSource = ds1.Tables(0)

            GVphase.DataBind()


            ddl_phase.DataSource = ds1.Tables(0)

            ddl_phase.DataTextField = "billno"
            ddl_phase.DataValueField = "bill_id"
            ddl_phase.DataBind()
            'divDocVerification.Visible = False
            'div_btn.Visible = False
            'Panel_keybord.Visible = True
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("Designation")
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
        Response.Redirect("Generate_bill.aspx")
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        divDocVerification.Visible = True
        Panel1.Visible = True
        GVphase.Visible = True
        If ddl_commi.SelectedValue <> -1 Then
            cid = ddl_commi.SelectedValue
            bindsso()
            divDocVerification.Visible = True
            div_btn.Visible = False

            ' ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

            GVphase.DataSource = ds1.Tables(0)

            GVphase.DataBind()
            ddl_phase.DataSource = ds1.Tables(0)

            ddl_phase.DataTextField = "billno"
            ddl_phase.DataValueField = "bill_id"
            ddl_phase.DataBind()
        Else

        End If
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


    Protected Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
        Try
            '  ddl_schyear.Enabled = False

            cid = ddl_commi.SelectedValue
            ds1 = objdl.get_student_for_bill(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))
            'a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
            'b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
            'c = a + b
            ' lbl_ver.Text = a.ToString + "/" + c.ToString
            ' lbl_rec.Text = b.ToString + "/" + c.ToString
            Panel_keybord.Visible = True
            Dim bill_no As String

            If rbl_app.SelectedValue = 1 Then
                bill_no = ds1.Tables(1).Rows(0)("comm").ToString()
                'lbl_phase.Text = ds1.Tables(2).Rows(0)("name").ToString + "_" + ddl_schyear.SelectedValue.ToString + "_" + ds1.Tables(1).Rows(0)("comm").ToString
            Else
                If (ddl_ren.SelectedValue = 0) Then
                    objdl.VBShowMess("please select Renewal id.")
                    Exit Sub

                Else
                    bill_no = ds1.Tables(1).Rows(0)("comm").ToString()
                    'lbl_phase.Text = ds1.Tables(2).Rows(0)("name").ToString + "_" + ddl_schyear.SelectedValue.ToString + "_Renewal_" + ddl_ren.SelectedItem.Text + "_" + ds1.Tables(1).Rows(0)("comm").ToString

                End If


                objdl.insert_bill_detail(bill_no, cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue), Session("UserID"), Session("DesignationID"), Session("OfficeID"))
            End If
            '  ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

            GVphase.DataSource = ds1.Tables(0)

            GVphase.DataBind()
            ddl_phase.DataSource = ds1.Tables(0)

            ddl_phase.DataTextField = "billno"
            ddl_phase.DataValueField = "bill_id"
            ddl_phase.DataBind()
            ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
            'divDocVerification.Visible = False
            'div_btn.Visible = False

            ' bindgrd2()
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("Designation")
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
        'le.InnerText = ddl_phase.SelectedItem.Text
    End Sub


    Protected Sub btn_remphase_Click(sender As Object, e As EventArgs) Handles btn_remphase.Click
        Try
            ' ddl_schyear.Enabled = False
            If ddl_phase.Items.Count > 0 Then

            Else
                objdl.VBShowMess("Please create phase.")
                'bindgrd()
                'bindgrd2()
                Exit Sub
            End If
            cid = ddl_commi.SelectedValue
            'ds1 = objdl.get_student_for_phase(cid)

            Panel_keybord.Visible = True
            objdl.remove_phase_detail(ddl_phase.SelectedValue, cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
            'ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

            ddl_phase.DataSource = ds1.Tables(0)

            ddl_phase.DataTextField = "billno"
            ddl_phase.DataValueField = "bill_id"
            ddl_phase.DataBind()
            ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
            GVphase.DataSource = ds1.Tables(0)

            GVphase.DataBind()
            'bindgrd()
            'bindgrd2()
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("Designation")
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

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        Try
            If rbl_app.SelectedValue = 1 Then
                tr_ren.Visible = False
                ddl_ren.Items.Clear()
                ddl_ren.Items.Insert(0, New ListItem("0", 0))
                cid = ddl_commi.SelectedValue
                '  ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

                GVphase.DataSource = ds1.Tables(0)

                GVphase.DataBind()
                ddl_phase.DataSource = ds1.Tables(0)

                ddl_phase.DataTextField = "billno"
                ddl_phase.DataValueField = "bill_id"
                ddl_phase.DataBind()


            Else
                cid = ddl_commi.SelectedValue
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

                'ds1 = objdl.get_bill_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))

                GVphase.DataSource = ds1.Tables(0)

                GVphase.DataBind()
                ddl_phase.DataSource = ds1.Tables(0)

                ddl_phase.DataTextField = "billno"
                ddl_phase.DataValueField = "bill_id"
                ddl_phase.DataBind()
            End If




            'bind_commi(ddl_commi)
            'ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("Designation")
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

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
    End Sub

    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        'bind_commi(ddl_commi)
        'ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))
    End Sub
End Class