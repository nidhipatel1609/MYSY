Imports System.Data.SqlClient

Public Class Frm_helpcenter_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1 As New DataSet
    Dim userid, cid As New Integer


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        ' Session("DesignationID") = 2058
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            bind_help_center(ddl_HCenter)
            ddl_HCenter.Items.Insert(0, New ListItem("--All Helpcenter--", 0))
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--All Commissionarate--", 0))

        End If

    End Sub
    Public Sub bind_help_center(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "A_get_help_center_data"
        objdl.DDLFill(sqlstr, "Office_Name", "Office_id", ddl)


    End Sub

    Public Sub bind_commi(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "A_get_comm_data"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

    End Sub
    Protected Sub ddl_HCenter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_HCenter.SelectedIndexChanged
        bindsso()
        divDocVerification.Visible = False
    End Sub

    Protected Sub bindsso()
        cid = ddl_commi.SelectedValue
        If ddl_HCenter.SelectedValue <> 0 Then
            ds = objdl.get_help_center_user(ddl_HCenter.SelectedValue)
            tr_name.Visible = True
            tr_des.Visible = True
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_name.Text = ds.Tables(0).Rows(0)("Full_name").ToString
                lbl_des.Text = ds.Tables(0).Rows(0)("Designation").ToString
                lbl_uid.Text = ds.Tables(0).Rows(0)("Login_name").ToString
                Session("userid") = Convert.ToInt32(ds.Tables(0).Rows(0)("userid").ToString)
                userid = Convert.ToInt32(Session("userid").ToString)
                Session("userid") = userid

                lbl_mob.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString


            End If
        Else
            tr_name.Visible = False
            tr_des.Visible = False

            Session("userid") = 0
            userid = Convert.ToInt32(Session("userid").ToString)
            Session("userid") = userid
        End If


        ds1 = objdl.get_student_by_ssouser_ren(userid, cid, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
        lbl_ver.Text = ds1.Tables(1).Rows(0)("Column1").ToString + "/" + ds1.Tables(3).Rows(0)("Column1").ToString
        lbl_rec.Text = ds1.Tables(2).Rows(0)("Column1").ToString + "/" + ds1.Tables(3).Rows(0)("Column1").ToString
        Panel_keybord.Visible = True

    End Sub

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click

        bindgrd()

    End Sub

    Protected Sub bindgrd()
        cid = ddl_commi.SelectedValue
        userid = Convert.ToInt32(Session("userid").ToString)
        ds1 = objdl.get_student_by_ssouser_ren(userid, cid, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
        GVDocument.DataSource = ds1.Tables(0)
        GVDocument.DataBind()
        If GVDocument.Rows.Count < 1 Then
            objdl.VBShowMess("All student applications.")
            divDocVerification.Visible = False
            div_btn.Visible = False
        Else
            divDocVerification.Visible = True
            div_btn.Visible = True
        End If
    End Sub

    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click
        Dim NoOfRows As Integer = GVDocument.Rows.Count

        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(1) {New DataColumn("StudentId", GetType(String)), _
                                              New DataColumn("renewal_id", GetType(Integer))
                                              })


        For i = 0 To NoOfRows - 1
            Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

            If chk_rec.Checked = True Then
                Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Values(0).ToString
                Dim ren_id As Integer = Convert.ToInt32(GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Values(1))
                dt.Rows.Add(studentid, ren_id)
            End If

        Next
        'objdl.update_tran_detail(dt)
        objdl.set_rec_status_ren(dt)



        bindsso()
        bindgrd()
        objdl.VBShowMess("Selected student applications are successfully reconciled regarding this user.")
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

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_helpcenter.aspx")
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        bindsso()
        divDocVerification.Visible = False
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        cid = ddl_commi.SelectedValue
        Session("cid") = cid
        Session("cna") = ddl_commi.SelectedItem.Text
        Session("ren") = "Y"
        userid = Convert.ToInt32(Session("userid"))
        ds = objdl.rpt_get_student_by_ssouser_ren(userid, cid, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
        If ds.Tables(0).Rows.Count > 0 Then
            Dim url As String = "Rpt_Reconcile.aspx"
            Dim s As String = "window.open('" & url + "', 'popup_window', 'width=800,height=800,left=100,top=100,resizable=yes');"
            ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

            'Response.Redirect("~\Reports\Rrm_Reconcile.aspx")
        Else
            objdl.VBShowMess("There is no data for report..")
            Exit Sub


        End If
    End Sub





End Class