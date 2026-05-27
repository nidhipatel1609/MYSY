Public Class frm_stu_reg_list
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub lb_tec_deg_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_tec_deg_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 1
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_deg_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_tec_deg_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 1
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_deg_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_tec_deg_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 1
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_deg_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_tec_deg_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 1
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_dip_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_tec_dip_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 7
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_dip_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_tec_dip_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 7
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_dip_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_tec_dip_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 7
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_tec_dip_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_tec_dip_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 7
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_med_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_med_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 2
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_med_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_med_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 2
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_med_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_med_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 2
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_med_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_med_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 2
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_high_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_high_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 3
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_high_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_high_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 3
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_high_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_high_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 3
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_high_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_high_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 3
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_agr_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_agr_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 4
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_agr_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_agr_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 4
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_agr_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_agr_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 4
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_agr_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_agr_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 4
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_vet_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_vet_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 5
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_vet_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_vet_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 5
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_vet_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_vet_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 5
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_vet_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_vet_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 5
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_ayu_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_ayu_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 6
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_ayu_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_ayu_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 6
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_ayu_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_ayu_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 6
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_ayu_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_ayu_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 6
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_nur_pen_fresh_Click(sender As Object, e As EventArgs) Handles lb_nur_pen_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 8
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_nur_pen_ren_Click(sender As Object, e As EventArgs) Handles lb_nur_pen_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 1
        Session("commi") = 8
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_nur_rej_fresh_Click(sender As Object, e As EventArgs) Handles lb_nur_rej_fresh.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 8
        Session("apptype") = 0
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub

    Protected Sub lb_nur_rej_ren_Click(sender As Object, e As EventArgs) Handles lb_nur_rej_ren.Click
        Session("sch_yr") = ddl_schyear.SelectedValue
        Session("stat") = 2
        Session("commi") = 8
        Session("apptype") = 1
        Response.Redirect("frm_stu_reg_list_sub.aspx")
    End Sub
End Class