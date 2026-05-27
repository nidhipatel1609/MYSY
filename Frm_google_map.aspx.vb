Public Class Frm_google_map1
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim Msg As String
    Dim SqlStr As String
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            district()
            ds = objdl.bindgrid_Google_map("AHMEDABAD")
            grv_info.DataSource = ds
            grv_info.DataBind()
        End If
    End Sub
    Public Sub district()
        SqlStr = "Y_Bind_district_googlemap_sp"
        objdl.DDLFill(SqlStr, "Name", "Name", ddlCDistrict)
        '  ddlCDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
    End Sub

    Protected Sub ddlCDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCDistrict.SelectedIndexChanged
        ds = objdl.bindgrid_Google_map(ddlCDistrict.SelectedItem.Text)
        grv_info.DataSource = ds
        grv_info.DataBind()
    End Sub
    Protected Sub show(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim dt As DataTable = objdl.find_lon_lat(id)
        rptMarkers.DataSource = dt
        rptMarkers.DataBind()
        ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>show_map();</script>", Msg))
    End Sub
End Class