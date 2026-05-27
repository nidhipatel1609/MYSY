Public Class renewalmaster
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load








        If IsPostBack = False Then
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Cache.SetNoStore()
            Session("Master") = "Site"
        End If

        If Session("name") = Nothing Or Session("name") = "" Then
            myTopnav.Visible = False
        Else
            myTopnav.Visible = True




        End If



        '-------------------------------------------backlog---------------------------------
        'If Session("backlogentry") = "Yes" Then

        '    'Session("adm_year") = "2016"
        '    'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Aadhar Updation"))
        '    ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Logout"))
        '    n7.Visible = False
        '    n8.Visible = True
        '    '  NavigationMenu.Items.Remove(NavigationMenu.FindItem("Scan Document"))

        'Else
        '    'Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    'NavigationMenu.Items.Remove(NavigationMenu.FindItem("Back"))
        '    n7.Visible = True
        '    n8.Visible = False

        'End If
        '-------------------------------------------backlog---------------------------------

        If Session("studentpagetype") = "Openstatus" Then
            myTopnav.Visible = False
            Response.Redirect("frm_stu_notice.aspx")
        End If
    End Sub

    Public Function check_valid_id(ByVal id As String) As String
        Dim str As String
        'If HDN_student.Value <> "" Then
        If HDN_student.Value = id Then
            str = "Y"
        Else
            str = "N"
        End If
        'Else
        'str = "Y"
        'End If





        Return str
    End Function
End Class