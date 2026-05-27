Public Class Admin
    Inherits System.Web.UI.MasterPage

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Cache.SetNoStore()



            uname.Text = Session("UserName").ToString()
            schyr.Text = "Scholarship Year: " + Session("Schyr").ToString()
            ViewState("checkadm") = Session("UserName")


        End If

        If ViewState("checkadm") = Session("UserName") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_admin.aspx';", True)
            Exit Sub
        End If




        Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
        Dim roleid As Integer = 0
        If Session("RoleID") Is Nothing Then
        Else
            roleid = Convert.ToInt32(Session("RoleID"))
        End If



        If strupr = 1582 Then ' HDC  origional
            'If strupr = 1269 Then ' HDC sso testing  
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("University user"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Sanction Sahay"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("KCG"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("System Admin"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Renewal Help Center"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Help Center"))

        ElseIf strupr = 2058 Then 'KCG User director origional 
            ' ElseIf strupr = 1272 Then 'SSO TESTING
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("University user"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Sanction Sahay"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Reports"))
            ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("System Admin"))
            ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Help Center"))
            ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Renewal Help Center"))
            ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("Update Master"))
            ' NavigationMenu.Items.Remove(NavigationMenu.FindItem("MIS Reports"))

        ElseIf strupr = 2061 Or strupr = 1271 Or strupr = 2060 Or strupr = 2075 Or strupr = 1508 Or strupr = 2329 Or strupr = 2357 Or strupr = 1450 Then  'HOD(commissnarate:diploma Technical = 2329,degree Technical = 1271,higher = 2061,Nursing=1450 ,medical=2060,agri=2075,vet=1508,aurved=2357 )  office supritendant origional
            'ElseIf strupr = 1268 Then 'SSO TESTING
            If strupr = 1450 Then
                Session("OfficeID") = 70000
            End If
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("University user"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Help Center"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Renewal Help Center"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Reports"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("KCG"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("System Admin"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("Update Master"))

        ElseIf strupr = 1873 Or strupr = 1810 Then 'OSD  origional
            'ElseIf strupr = 1267 Then 'SSO TESTING
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("MIS Reports"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Sanction Sahay"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("Help Center"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("Renewal Help Center"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("System Admin"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("Reports"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("KCG"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Update Master"))
            'NavigationMenu.Items.Remove(NavigationMenu.FindItem("abc"))

        ElseIf strupr = 1532 Or strupr = 2863 Or strupr = 2864 Or strupr = 2865 Or strupr = 2866 Or strupr = 2872 Or strupr = 2873 Then 'help center  origional (strupr = 2872 Or strupr = 2873 aayush)
            'ElseIf strupr = 1266 Then 'SSO TESTING
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("MIS Reports"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("University user"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Sanction Sahay"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("System Admin"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("KCG"))
            NavigationMenu.Items.Remove(NavigationMenu.FindItem("Update Master"))
        Else
            Session.Clear()
            menu.Visible = False
            'Dim str As String = "<script language=""'javascript''"">window.alert('You are not Authenticated');window.location='Frm_Admin.aspx';</script>"
            'str.Replace("""""", """")
            'RegisterStartupScript("save", "&lt;script type=\""text/javascript\""&gt; alert('Save successfully');  window.location.href = ""your url""; &lt;/script&gt;")
            ' Response.Redirect("Frm_Admin.aspx")
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not assigned any Access Rights !!');window.location='Frm_Admin.aspx';", True)


        End If

        '==============================================================09/11/2015==========================
        '' Session("Designation") = "Help Desk Controller"
        ''   NavigationMenu.Items.RemoveAt(1)
        'If Session("Designation") = "Office Superintendent" Then
        'Response.Redirect("uni_hod_home.aspx")
        'ElseIf Session("Designation") = "OSD" Then
        '    Response.Redirect("uni_update_enroll.aspx")
        'ElseIf Session("Designation") <> "Help Desk Controller" Then
        '    'If False Then
        '    Dim mnuItem As MenuItem = NavigationMenu.FindItem("System Admin")
        '    ' Find particular item
        '    If mnuItem Is Nothing Then
        '    Else
        '        NavigationMenu.Items.RemoveAt(1)
        '        '   NavigationMenu.Items.RemoveAt(1)
        '    End If
        'End If
        ''End If
        '==============================================================================================







    End Sub

    Protected Sub NavigationMenu_MenuItemClick(sender As Object, e As System.Web.UI.WebControls.MenuEventArgs) Handles NavigationMenu.MenuItemClick
        If e.Item.Value = "Logout" Then
            Session.Clear()
            menu.Visible = False
            Response.Redirect("~/Frm_Admin.aspx")
        Else
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                menu.Visible = False
                Response.Redirect("~/Frm_Admin.aspx")
            End If
        End If

        'If Session("Designation") <> "Help Desk Controller" Then

        '    Dim mnuItem As MenuItem = NavigationMenu.FindItem("System Admin")
        '    ' Find particular item
        '    If mnuItem Is Nothing Then
        '    Else
        '        NavigationMenu.Items.RemoveAt(1)
        '        '   NavigationMenu.Items.RemoveAt(1)
        '    End If
        'End If
    End Sub


    'Protected Sub Btn_Alogin_Click(sender As Object, e As EventArgs) Handles Btn_Alogin.Click
    '    Form1.Visible = True
    '    form2.Visible = False
    'End Sub



End Class