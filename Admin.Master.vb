Public Class Admin
    Inherits System.Web.UI.MasterPage

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        
    End Sub

    Private Sub make_menu()
        


  





        Dim DsUser2 As New DataSet
        Dim cou As Integer = 0
        Dim rolestr As String = ""
        Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))



        Dim roleid As Integer = 0

        If strupr = 1450 Then
            Session("OfficeID") = 70000
        End If

        DsUser2 = CType(Session("desdetail2"), System.Data.DataSet)

    
        cou = DsUser2.Tables(0).Rows.Count
        'Label6.Text = cou
        'Exit Sub

        If DsUser2.Tables(0).Rows.Count > 0 Then
            home()


          
            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("kcg").ToString) Then ' If roleid = 236 or roleid = 230 Then 'SSO TESTING
                KCG()
                'PFMS()
                System_Admin()
                Mst()
                MIS()

            End If
            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("commi").ToString) Then 'SSO TESTING
                commi_operator()
                commi()
                System_Admin()
                Mst()
                MIS()
            End If
            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("commiop").ToString) Then 'SSO TESTING

                commi_operator()

                MIS()

            End If

            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("helpcentre").ToString) Then

                'If Session("Rolestr").ToString.Contains(558) Then
                'SSO TESTING
                Help_Center()
                Help_Center_ren()
                Reports()
            End If
            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("uni").ToString) Then 'SSO TESTING
                University()

                Help_Center()
                Help_Center_ren()
                Reports()
            End If

            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("mis").ToString) Then 'SSO TESTING
                MIS()
            End If

            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("cmd").ToString) Then 'SSO TESTING
                cmd()
            End If

            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("SuperUser").ToString) Then 'SSO TESTING
                Superuserallocation()
            End If


            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("commiallotee").ToString) Then 'SSO TESTING
                commialotee()

            End If
          
            Logout()


        Else
            Session.Clear()
            myTopnav.Visible = False
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not Assigend any Access Rights !!');window.location='Frm_Admin.aspx';", True)
        End If

    End Sub




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Cache.SetNoStore()



            uname.Text = Session("UserName").ToString()

            schyr.Text = "Scholarship Year: " + Session("Schyr").ToString()


            '  If Not Session("UserID") Is Nothing Then
            ViewState("UserID") = Session("UserID")
            ' End If


        End If

        make_menu()

        If Not ViewState("UserID") Is Nothing Then
            If ViewState("UserID").ToString <> Session("UserID").ToString Then
                ' ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                '  ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorVariable", String.Format("errorDescription = '{0}'; CloseWindow();", "Session timeout please login again"), True)
                ' Page.ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Erroe :Session timeout please login again');", True)
                Session.Clear()
                Session.Abandon()
                Session.RemoveAll()
                Response.End()
                Exit Sub
            Else
            End If
        End If

    End Sub


    Protected Sub home()

        Home_p.Visible = True


    End Sub
    Protected Sub University()

        University_user.Visible = True
        University_user_p1.Visible = True
        University_user_p2.Visible = True





    End Sub
    Protected Sub KCG()
        KCG_p.Visible = True
        KCG_p1.Visible = True
        KCG_p2.Visible = True
        KCG_p3.Visible = True
        KCG_p4.Visible = True
        KCG_p5.Visible = True
        KCG_p6.Visible = True
        KCG_p7.Visible = True
        KCG_p8.Visible = True
        KCG_p9.Visible = True
        KCG_p10.Visible = True
        KCG_p11.Visible = True
        KCG_p12.Visible = True
        KCG_p13.Visible = True
        KCG_p14.Visible = True
        KCG_p15.Visible = True
        KCG_p16.Visible = True
        KCG_p17.Visible = True
        KCG_p18.Visible = True
        bankpend.Visible = True
        A23.Visible = True







    End Sub




    Protected Sub PFMS()
        div_pfms.Visible = True
        pf1.Visible = True
        pf2.Visible = True
        pf3.Visible = True
        pf4.Visible = True
        pf5.Visible = True

        pf6.Visible = True

        pf7.Visible = True



    End Sub
    Protected Sub commi()
        commi_p.Visible = True
        commi_p1.Visible = True
        commi_p2.Visible = True
        commi_p3.Visible = True
        commi_p4.Visible = True
        commi_p5.Visible = True
        commi_p6.Visible = True
        commi_p7.Visible = True
        commi_p8.Visible = True
        commi_p9.Visible = True
        commi_p10.Visible = True
        commi_p11.Visible = True
        commi_p12.Visible = False
        commi_p13.Visible = True
        commi_p14.Visible = False
        commi_p15.Visible = True
        cmo_16.Visible = True
        cmo_17.Visible = True


    End Sub
    Protected Sub commi_operator()

        commi_operator_p.Visible = True
        commi_operator_p1.Visible = True
        commi_operator_p2.Visible = True
        commi_operator_p3.Visible = True
        commi_operator_p4.Visible = True



    End Sub
    Protected Sub Help_Center()
        bankpend.Visible = True
        Help_Center_P.Visible = True
        Help_Center_P2.Visible = True
        Help_Center_P3.Visible = True
        Help_Center_P4.Visible = True
        A23.Visible = True



    End Sub
    Protected Sub Help_Center_ren()
        Help_Center_ren_p.Visible = True
        Help_Center_ren_p1.Visible = True
        Help_Center_ren_p2.Visible = True
        Help_Center_ren_p3.Visible = True
        A23.Visible = True
        bankpend.Visible = True


    End Sub
    Protected Sub System_Admin()
        System_Admin_p.Visible = True
        System_Admin_p1.Visible = True
        System_Admin_p2.Visible = True
        System_Admin_p3.Visible = True
        System_Admin_p4.Visible = True
        System_Admin_p5.Visible = True
        System_Admin_p6.Visible = True





    End Sub
    Protected Sub MIS()
        'A25.Visible = True
        MIS_p.Visible = True
        MIS_p1.Visible = True
        MIS_p2.Visible = True
        MIS_p3.Visible = True
        '  MIS_p4.Visible = True
        '  MIS_p5.Visible = True
        MIS_p6.Visible = True
        '  MIS_p7.Visible = True
        MIS_p8.Visible = True
        MIS_p9.Visible = True
        MIS_p10.Visible = True
        MIS_p11.Visible = True
        MIS_p12.Visible = True
        MIS_p13.Visible = True
        MIS_p14.Visible = True
        MIS_p15.Visible = True
        MIS_p16.Visible = True
        MIS_p17.Visible = True
        MIS_p18.Visible = True
        MIS_p19.Visible = True
        MIS_p20.Visible = True
        MIS_p21.Visible = True
        MIS_p22.Visible = True
        MIS_p23.Visible = True




    End Sub
    Protected Sub cmd()
        CMD_A.Visible = True
        CMD_A1.Visible = True
       



    End Sub


    Protected Sub Superuserallocation()
        Superuser.Visible = True
        KCG_p.Visible = True
        KCG_p1.Visible = True
        KCG_p2.Visible = True
        KCG_p3.Visible = True
        KCG_p4.Visible = True
        KCG_p5.Visible = True
        KCG_p6.Visible = True
        KCG_p7.Visible = True
        KCG_p8.Visible = True
        KCG_p9.Visible = True
        KCG_p10.Visible = True
        KCG_p11.Visible = False
        KCG_p12.Visible = False
        KCG_p13.Visible = True
        KCG_p14.Visible = True
        KCG_p15.Visible = True
        KCG_p16.Visible = True
        KCG_p17.Visible = True
        KCG_p18.Visible = True
        veria1.Visible = True
        A19.Visible = True



    End Sub



    Protected Sub commialotee()
        commi_allotte.Visible = True
        A20.Visible = True
        A21.Visible = True
        A22.Visible = True



    End Sub


    Protected Sub Reports()
        Reports_p.Visible = True
        Reports_p1.Visible = True
        Reports_p2.Visible = True
        Reports_p3.Visible = True
        Reports_p4.Visible = True
        Reports_p5.Visible = True



    End Sub
    Protected Sub Mst()
        Mst_p.Visible = True
        Mst_p1.Visible = True
        Mst_p2.Visible = True
        Mst_p3.Visible = True
        Mst_p4.Visible = True
        Mst_p5.Visible = True



    End Sub
    Protected Sub Logout()

        Logout_p.Visible = True



    End Sub








End Class