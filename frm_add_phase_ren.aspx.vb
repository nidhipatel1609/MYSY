Imports System.Data.SqlClient

Public Class frm_add_phase_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c As New Integer


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        'Session("DesignationID") = 1271
        'Session("Designation") = "OS"
        'Session("OfficeID") = 21441
        'Session("UserName") = "rutul.mehta"
        'Session("RoleID") = 188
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
            bindgrd()
        Else
            objdl.VBShowMess("Please select one of the commissionarate..")

        End If


    End Sub

    Protected Sub bindgrd()
        cid = ddl_commi.SelectedValue

        ds1 = objdl.get_phase_for_commi(cid)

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
    End Sub





    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveforkcg.Click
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
            objdl.send_to_kcg(dt)
            objdl.VBShowMess("Selected student details has successfully saved.")
            '  bindsso()
            bindgrd()


        End If
        ' objdl.VBShowMess("Selected student applications are successfully reconciled regarding this user.")
    End Sub


    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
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





End Class