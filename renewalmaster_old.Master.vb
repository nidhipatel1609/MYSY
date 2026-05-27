Public Class renewalmaster
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Cache.SetNoStore()
            Session("Master") = "Renewal"
        End If

        If Session("name") = Nothing Or Session("name") = "" Then
            menu.Visible = False
        Else
            menu.Visible = True

        End If

        'If Session("backlogentry") = "Yes" Then

        '    'Session("adm_year") = "2016"
        '    'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Aadhar Updation"))
        '    NavigationMenu.Items.Remove(NavigationMenu.FindItem("Logout"))
        '    '  NavigationMenu.Items.Remove(NavigationMenu.FindItem("Scan Document"))

        'Else
        '    'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    NavigationMenu.Items.Remove(NavigationMenu.FindItem("Back"))


        'End If

    End Sub

    Public Function check_valid_id(ByVal id As String) As String
        Dim str As String
        If HDN_student.Value = id Then
            str = "Y"
        Else
            str = "Y"
        End If
        Return str
    End Function

    Protected Sub NavigationMenu_MenuItemClick(sender As Object, e As System.Web.UI.WebControls.MenuEventArgs) Handles NavigationMenu.MenuItemClick
        If e.Item.Value = "Logout" Then
            Session.Clear()
            Session.Abandon()
            Session.RemoveAll()
            menu.Visible = False
            Response.Redirect("~/frm_stu_notice.aspx")


        Else
            If Session("name") = Nothing Or Session("name") = "" Then
                menu.Visible = False
                Response.Redirect("~/frm_stu_notice.aspx")
            End If
        End If


    End Sub
End Class