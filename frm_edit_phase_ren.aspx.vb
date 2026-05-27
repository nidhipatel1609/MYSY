Imports System.Data.SqlClient


Public Class frm_edit_phase_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c As New Integer


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 2058
        Session("DesignationID") = 1271
        Session("Designation") = "OS"
        Session("OfficeID") = 21441
        Session("UserName") = "rutul.mehta"
        Session("RoleID") = 188
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If

    End Sub


    Public Sub bind_commi(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_comm_data"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

        officeid = Convert.ToInt64(Session("OfficeID"))
        ' officeid = 69560


        ds2 = objdl.Get_commCode_by_SSOId(officeid)
        Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

        ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
        ddl.Enabled = False


        cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
        ds1 = objdl.get_phase_for_commi(cid)

        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "phase_id"
        ddl_phase.DataBind()
        divDocVerification.Visible = False
        div_btn.Visible = False
        Panel_keybord.Visible = True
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
            bindgrd()
            bindgrd2()
        Else
            objdl.VBShowMess("Please create phase.")

        End If

    End Sub

    Protected Sub bindgrd()

        If ddl_phase.Items.Count > 0 Then
            le.InnerText = ddl_phase.SelectedItem.Text
            cid = ddl_phase.SelectedValue

            ds1 = objdl.get_student_from_phase(cid)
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
    End Sub



    Protected Sub btnSavephase_Click(sender As Object, e As EventArgs) Handles btnSavephase.Click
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
                dt.Rows.Add(studentid)
            End If

        Next

        If flag = 0 Then

            objdl.VBShowMess("Please select student to create phase.")

        Else
            objdl.update_phase_detail(ddl_phase.SelectedValue, ddl_commi.SelectedValue, dt)
            objdl.VBShowMess("Selected student details has successfully saved.")
            ' bindsso()
            bindgrd()
            bindgrd2()


        End If
        ' objdl.VBShowMess("Selected student applications are successfully reconciled regarding this user.")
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
            objdl.remove_phase_detail(ddl_phase.SelectedValue, dt)
            objdl.VBShowMess("Selected student details has successfully removed from this phase.")
            bindsso()
            bindgrd()
            bindgrd2()

        End If
    End Sub

    Protected Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click


        cid = ddl_commi.SelectedValue
        ds1 = objdl.get_student_for_phase(cid)
        'a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
        'b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
        'c = a + b
        ' lbl_ver.Text = a.ToString + "/" + c.ToString
        ' lbl_rec.Text = b.ToString + "/" + c.ToString
        Panel_keybord.Visible = True
        lbl_phase.Text = ds1.Tables(2).Rows(0)("name").ToString + "_Phase_" + ds1.Tables(1).Rows(0)("comm").ToString

        objdl.insert_phase_detail(lbl_phase.Text, cid)
        ds1 = objdl.get_phase_for_commi(cid)

        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "phase_id"
        ddl_phase.DataBind()
        ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
        divDocVerification.Visible = False
        div_btn.Visible = False

        ' bindgrd2()
    End Sub

    Protected Sub bindgrd2()
        If ddl_phase.Items.Count > 0 Then
            le.InnerText = ddl_phase.SelectedItem.Text
        Else
            le.InnerText = "--Phase not selected--"

        End If

        cid = ddl_commi.SelectedValue

        ds1 = objdl.get_student_for_phase(cid)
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
    End Sub

    Protected Sub ddl_phase_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_phase.SelectedIndexChanged
        divDocVerification.Visible = False
        div_btn.Visible = False
        le.InnerText = ddl_phase.SelectedItem.Text
    End Sub

    Protected Sub btn_remphase_Click(sender As Object, e As EventArgs) Handles btn_remphase.Click
        If ddl_phase.Items.Count > 0 Then

        Else
            objdl.VBShowMess("Please create phase.")
            bindgrd()
            bindgrd2()
            Exit Sub
        End If
        cid = ddl_commi.SelectedValue
        'ds1 = objdl.get_student_for_phase(cid)

        Panel_keybord.Visible = True
        objdl.remove_phase_detail(ddl_phase.SelectedValue, cid)
        ds1 = objdl.get_phase_for_commi(cid)

        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "phase_id"
        ddl_phase.DataBind()
        ddl_phase.SelectedIndex = ddl_phase.Items.Count - 1
        bindgrd()
        bindgrd2()

    End Sub
End Class