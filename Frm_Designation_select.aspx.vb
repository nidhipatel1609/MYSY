Public Class Frm_Designation_select
    Inherits System.Web.UI.Page
    Dim DsUser = New DataSet()

    Private Sub Frm_Designation_select_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        ' Session("desdetail") = "aashish"
        'If Session("desdetail") = Nothing Or Session("desdetail") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If
       


    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim mymenu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        mymenu.Visible = False

        DsUser = Session("desdetail")
        ddl_designation.DataSource = DsUser.Tables(0)
        ddl_designation.DataTextField = "Designation_Eng"
        ddl_designation.DataValueField = "DesignationCode"
        ddl_designation.DataBind()

    End Sub

    Protected Sub ddl_designation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_designation.SelectedIndexChanged




    End Sub


    Protected Sub btn_get_Click(sender As Object, e As EventArgs) Handles btn_get.Click


        Dim did As Integer = Convert.ToInt32(ddl_designation.SelectedValue)
        Dim dname As Integer = ddl_designation.SelectedItem.Text.ToString()
        Session("DesignationID") = did
        Session("Designation") = dname
        Response.Redirect("uni_hod_home.aspx")
    End Sub
End Class