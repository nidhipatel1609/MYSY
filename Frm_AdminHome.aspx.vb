Imports System.Net
Imports System.Net.ServicePointManager
Imports System.Net.SecurityProtocolType
Imports System.Security.Cryptography.X509Certificates
Imports System.Web.Services.Description
Imports System.Web.UI.Page
Imports System.ServiceModel



Public Class Frm_AdminHome
    Inherits System.Web.UI.Page
    Dim Objdl As New Registration_DB

    Public Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            
            ServicePointManager.Expect100Continue = True

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls Or CType(3072, SecurityProtocolType)

            If Not ((Request.QueryString("gid") = "") Or IsNothing(Request.QueryString("gid"))) Then

                GetSSOUserSession()

            End If
            If Session("UserID") = Nothing Then
                Response.Redirect("Frm_admin.aspx")
                Exit Sub
            End If
            'Catch ex As Exception

            'Dim trace = New Diagnostics.StackTrace(ex, True)
            ''Dim line As String = Strings.Right(trace.ToString, 5)
            'Dim nombreMetodo As String = ""
            'Dim Xcont As Integer = 0


            'Dim Msg As String = "Error in Line number: " & line.Trim() & ex.Message

            'Page.ClientScript.RegisterStartupScript(Page.GetType(), "", "<script>alert('" & Msg & "');</script>")

            'End Try

        End If
    End Sub
    Public Sub GetSSOUserSession()
        Try
            Dim DsUser, DsUser2 As New DataSet
            Dim dtuser As New DataTable
            Dim DRow As DataRow = dtuser.NewRow()
            '   Dim LoginBean As New Login_Bean
            Dim userid As String
            Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
            Dim gid As String = ""
            gid = encrDecrpOBJ.Decrypt(Request.QueryString("gid").ToString().Replace(" ", "+"))



            'Dim objAdminService As New AdminService_local.AdminService 'testing porpose
            'origional=======
            ' Dim objAdminService As New SSO_WebService.SSOService
            'origional=======
            Dim ssoService As New SSO_WebService.SSOService()
            Dim endpointAddress As String = ConfigurationManager.AppSettings("SSOServiceEndpoint") ' Add this key in Web.config
            ssoService.Url = endpointAddress

            '----07/Aug/2014----'
            ' Session("UserID") = objAdminService.getUserID_with_DisposeToken(gid)
            'origional=======
            Session("UserID") = ssoService.IsValidTokan(gid, encrDecrpOBJ.Encrypt(ConfigurationManager.AppSettings("AppURL")))
            Session("LiveTokan") = ssoService.GetLiveTokan(encrDecrpOBJ.Encrypt(Session("UserID")), encrDecrpOBJ.Encrypt(ConfigurationManager.AppSettings("AppURL")))
            'origional=======

            '----07/Aug/2014----'
            encrDecrpOBJ = Nothing

            If Session("UserID") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("AdmURL") & "?Rurl=" & ConfigurationManager.AppSettings("AppURL"))
            Else


                ''DsUser = objAdminService.getUser(Session("UserID"))  'testing porpose    ' DsUser = objAdminService.getUserOfApp
                ''DsUser2 = objAdminService.getUserAppRole(Session("UserID"), 127)
                ''origional=======
                'DsUser = objAdminService.getUser(Session("UserID"), Session("LiveTokan").ToString)
                'DsUser2 = objAdminService.getUserAppRole(Session("UserID"), 127, Session("LiveTokan").ToString)
                ''origional=======

                'DsUser = objAdminService.getUser(Session("UserID"))  'testing porpose    ' DsUser = objAdminService.getUserOfApp
                'DsUser2 = objAdminService.getUserAppRole(Session("UserID"), ConfigurationManager.AppSettings("appid").ToString)
                'origional=======
                DsUser = ssoService.getUser(Session("UserID"), Session("LiveTokan").ToString)
                DsUser2 = ssoService.getUserAppRole(Session("UserID"), ConfigurationManager.AppSettings("appid").ToString, Session("LiveTokan").ToString)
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

            Dim trace = New System.Diagnostics.StackTrace(ex, True)
            Dim line As String = Strings.Right(trace.ToString, 5)
            Dim nombreMetodo As String = ""
            Dim Xcont As Integer = 0

            For Each sf As StackFrame In trace.GetFrames
                Xcont = Xcont + 1
                nombreMetodo = nombreMetodo & Xcont & "- " & sf.GetMethod().ReflectedType.ToString & " " & sf.GetMethod().Name & vbCrLf
            Next
            'Result &= "Error en Linea number: " & line & ex.Message & vbCrLf & "Metodos : " & vbCrLf & nombreMetodo
            'Return Result
            Objdl.VBShowMess("Error en Linea number: " & line & ex.Message & vbCrLf & "Metodos : " & vbCrLf & nombreMetodo)
            Return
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


        get_role()


        Response.Redirect("uni_hod_home.aspx")
        'Else
        '===========================================================
        'If Session("Designation") <> "Help Desk Controller" Then

        '    Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(1)


        'End If

    End Sub

    Public Sub get_role()




        Dim DsUser2 As New DataSet
        Dim cou As Integer = 0
        Dim rolestr As String = ""
        Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
        Dim roleid As Integer = 0


        DsUser2 = CType(Session("desdetail2"), System.Data.DataSet)


        cou = DsUser2.Tables(0).Rows.Count
        If DsUser2.Tables(0).Rows.Count > 0 Then




            If cou = 1 Then
                Session("RoleID") = DsUser2.Tables(0).Rows(0)("RoleID")
                If Session("RoleID") Is Nothing Then
                Else

                    roleid = Convert.ToInt32(Session("RoleID"))
                End If
                rolestr = rolestr + "," + roleid.ToString

                Session("Rolestr") = rolestr
            Else
                For ind As Integer = cou - 1 To 0 Step -1

                    Session("RoleID") = DsUser2.Tables(0).Rows(ind)("RoleID")
                    If Session("RoleID") Is Nothing Then
                    Else

                        roleid = Convert.ToInt32(Session("RoleID"))
                    End If
                    rolestr = rolestr + "," + roleid.ToString




                Next
                Session("Rolestr") = rolestr

            End If

            If cou = 0 Then
                Session("Rolestr") = "000,"
            End If




        Else
            'Session.Clear()

            'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not Assigend any Access Rights !!');window.location='Frm_Admin.aspx';", True)
            Session("Rolestr") = "000,"
        End If

    End Sub





    Private Sub ShowAlert(msg As String)
        Dim cleanMessage As String = msg.Replace("'", "").Replace(vbCrLf, "\n").Replace(vbLf, "\n").Replace(vbCr, "\n")
        Dim script As String = "alert('" & cleanMessage & "');"
        ClientScript.RegisterStartupScript(Me.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub



    Protected Sub btn_get_Click(sender As Object, e As EventArgs) Handles btn_get.Click
        setsession(ddl_designation.SelectedIndex)
    End Sub

End Class