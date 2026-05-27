Public Class Frm_AdminHome
    Inherits System.Web.UI.Page
    Dim Objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not ((Request.QueryString("gid") = "") Or IsNothing(Request.QueryString("gid"))) Then
                GetSSOUserSession()
            End If
            If Session("UserID") = Nothing Then
                Response.Redirect("Frm_admin.aspx")
                Exit Sub
            End If
        End If
    End Sub
    Public Sub GetSSOUserSession()
        Try
            Dim DsUser, DsUser2, DsUser3 As New DataSet
            Dim dtuser As New DataTable
            Dim DRow As DataRow = dtuser.NewRow()
            '   Dim LoginBean As New Login_Bean
            Dim userid As String
            Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
            Dim gid As String = ""
            gid = encrDecrpOBJ.Decrypt(Request.QueryString("gid").ToString().Replace(" ", "+"))



            ' Dim objAdminService As New AdminService.AdminService()  'testing porpose
            'origional=======
            Dim objAdminService As New SSO_WebService.SSOService
            'origional=======


            '----07/Aug/2014----'
            'Session("UserID") = objAdminService.getUserID_with_DisposeToken(gid)
            'origional=======
            Session("UserID") = objAdminService.IsValidTokan(gid, encrDecrpOBJ.Encrypt(ConfigurationManager.AppSettings("AppURL")))
            Session("LiveTokan") = objAdminService.GetLiveTokan(encrDecrpOBJ.Encrypt(Session("UserID")), encrDecrpOBJ.Encrypt(ConfigurationManager.AppSettings("AppURL")))
            'origional=======

            '----07/Aug/2014----'
            encrDecrpOBJ = Nothing

            If Session("UserID") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("AdmURL") & "?Rurl=" & ConfigurationManager.AppSettings("AppURL"))
            Else


                ' DsUser = objAdminService.getUser(Session("UserID"))  'testing porpose    ' DsUser = objAdminService.getUserOfApp
                'origional=======
                DsUser = objAdminService.getUser(Session("UserID"), Session("LiveTokan").ToString)
                DsUser2 = objAdminService.getUserAppRole(Session("UserID"), 127, Session("LiveTokan").ToString)
                '




                DsUser3 = objAdminService.getUser(Session("UserID"), Session("LiveTokan").ToString)

                ' not required (web service with role) 
                'origional=======



                Session("desdetail") = DsUser
                Session("desdetail2") = DsUser2
                '--------
                If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "Msg", "<script>alert('You have not Assigend any Access Rights !!')</script>")
                    Response.Redirect(ConfigurationManager.AppSettings("AdmURL") & "?Rurl=" & ConfigurationManager.AppSettings("AppURL"))
                Else

                    'If DsUser.Tables(0).Rows.Count > 1 Then
                    '    Session("SSO_ROLE_UserId") = Session("UserID")
                    '    Response.Redirect("Login_Role.aspx")
                    '    Exit Sub
                    'End If

                    If DsUser.Tables(0).Rows.Count > 1 Then
                        ddl_designation.DataSource = DsUser.Tables(0)
                        ddl_designation.DataTextField = "Designation_Eng"
                        ddl_designation.DataValueField = "DesignationCode"
                        ddl_designation.DataBind()
                    Else
                        setsession(0)
                    End If


                End If
                '--------
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub setsession(ByVal i As Int64)
        Dim DsUser, DsUser2 As New DataSet
        Dim dtuser As New DataTable
        Dim DRow As DataRow = dtuser.NewRow()

        DsUser = CType(Session("desdetail"), System.Data.DataSet)
        DsUser2 = CType(Session("desdetail2"), System.Data.DataSet)
        DRow = DsUser.Tables(0).Rows(i)


        Session("FullName") = DRow.Item("FullName")
        Session("UserName") = DRow.Item("UserName")


        If DsUser2.Tables(0).Rows.Count > 0 Then
            Session("RoleID") = DsUser2.Tables(0).Rows(i)("RoleID")
        End If



        Session("OfficeID") = DRow.Item("OfficeCode")
        Session("Office_Guj") = DRow.Item("Office_Guj")
        Session("Office_Eng") = DRow.Item("Office_Eng")
        Session("DesignationID") = DRow.Item("DesignationCode")
        '---- 02th april 2015 - Below line for sso insert-------'

        Session("usr_mob_no") = DRow.Item("usr_mob_no")
        '---- 02th april 2015 - Below line for sso insert-------'
        '---- 24/JUL/2015 - Below line commented for testing  and added as Help Desk Controller-------'
        Session("Designation") = DRow.Item("Designation_Eng")


        '---- 24/JUL/2015 - Below line commented for testing  and added as Help Desk Controller-------'

        Session("OfficeDefinitionID") = DRow.Item("Office_Category_Code")
        Session("OfficeDefinition") = DRow.Item("OfficeCategory")
        Session("DeptID") = DRow.Item("DeptID")

        Dim IPAddress As String = Request.UserHostAddress
        Dim Retval As Long = Objdl.ADD_SSOUserOffice(CLng(Session("UserID")), Convert.ToString(Session("FullName")), Convert.ToString(Session("UserName")), _
                                    CLng(Session("OfficeID")), Convert.ToString(Session("Office_Eng")), Convert.ToInt32(Session("DesignationID")), Convert.ToString(Session("usr_mob_no")), _
                                    Convert.ToString(Session("Designation")), Convert.ToInt32(Session("OfficeDefinitionID")), Convert.ToString(Session("OfficeDefinition")), IPAddress)
        If Retval > 0 Then
        Else
            Response.Redirect("Frm_Admin.aspx")
        End If
        'Session("Designation") = "Help Desk Controller"
        'If Session("Designation") <> "Help Desk Controller" Then
        '    Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    'mnu.Items(2).ChildItems(0).Enabled = False
        '    '    '**************or ***************

        '    TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(1)

        '    '    'For Each item__1 As MenuItem In TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items
        '    '    '    If item__1.Text.Contains("Reports") Then
        '    '    '        Dim str As String = item__1.ChildItems(1).Text
        '    '    '        item__1.ChildItems.RemoveAt(1)

        '    '    '    End If
        '    '    'Next
        'End If
        '================== added on 19OCT215=======================

        'If Session("Designation") = "OSD" Then

        Response.Redirect("uni_hod_home.aspx")
        'Else
        '===========================================================
        'If Session("Designation") <> "Help Desk Controller" Then

        '    Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(1)


        'End If

    End Sub

    Protected Sub btn_get_Click(sender As Object, e As EventArgs) Handles btn_get.Click
        setsession(ddl_designation.SelectedIndex)
    End Sub

End Class