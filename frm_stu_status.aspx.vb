Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy
Imports Microsoft.VisualBasic
Imports System.Data

Imports System.Collections.Generic
Imports System.Web

Public Class frm_stu_status
    Inherits System.Web.UI.Page
    Dim ds, ds2 As New DataSet
    Dim objdl As New Registration_DB
    Dim objent As New Registration
    Dim retdiff, coun, apptype As Integer



    Private Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit

        'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        If Session("Master") = "Site" Then
            Me.MasterPageFile = "~/Site.Master"
            apptype = 0
        Else
            Me.MasterPageFile = "~/renewalmaster.Master"
            apptype = 1
        End If


    End Sub




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        'Session("StudentId") = "1H116B400017"
        'Session("name") = "Aashish"
        'Session("StudentId") = "1H215G408757"
        'Session("name") = "PANDEY ANKIT SOMENDRAKUMAR"




        If IsPostBack = False Then


            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            ds = objdl.check_stu_stat(Session("StudentId"), retdiff, apptype)

            If ds.Tables(0).Rows.Count = 0 Then
                'objdl.VBShowMess("You have not registered. Please do the registration")

                'Response.Redirect("Frm_home.aspx")
                If Session("Master") = "Site" Then
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home.aspx';", True)
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
                End If


            End If

            If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
                '  objdl.VBShowMess("You have not registered. Please do the registration")
                '  Response.Redirect("Frm_home.aspx")
                If Session("Master") = "Site" Then
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home.aspx';", True)
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
                End If
                'objdl.VBShowMess("You have not registered. Please do the registration")
                'Response.Redirect("Frm_home_renew.aspx")

            End If


            If apptype = 0 Then
                lbl_apptype.Text = "Fresh"
                Session("Apptype") = "fresh"
                lbl_schyear.Text = ds.Tables(0).Rows(0)("sch_year").ToString()
            Else
                lbl_apptype.Text = retdiff.ToString + "-Renewal"
                Session("Apptype") = "renewal"
                If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
                    'dv_studata.Visible = False
                    Exit Sub
                End If


                lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()
            End If



            'bind_yr(ddl_ren_yr, Session("StudentId"))
        


            lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
            lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

            lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()
        


            If ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
                lbl_phase.Text = ds.Tables(0).Rows(0)("phase_name").ToString()
            Else

                lbl_phase.Text = "--"
            End If





            If ds.Tables(0).Rows(0)("AppLocked").ToString() = "Y" Then
                lbl_locked.Text = "Done"
                lbl_locked.ForeColor = Drawing.Color.Green
            Else
                lbl_locked.Text = "Pending"
                lbl_locked.ForeColor = Drawing.Color.Red
            End If

          


            If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" Then
                lbl_dockverlocked.Text = "Done"
                lbl_dockverlocked.ForeColor = Drawing.Color.Green
                lbl_help.Text = ds.Tables(0).Rows(0)("Office_Name").ToString()
                lbl_co.Text = ds.Tables(0).Rows(0)("Full_name").ToString()
                ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
            Else
                lbl_dockverlocked.Text = "Pending"
                lbl_dockverlocked.ForeColor = Drawing.Color.Red
                lbl_help.Text = "--"
                lbl_co.Text = "--"
                ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
            End If


            'If ds.Tables(0).Rows(0)("reconcile_flag").ToString() = "Y" Then
            '    lbl_kcg_rec.Text = "Done"
            '    lbl_kcg_rec.ForeColor = Drawing.Color.Green
            'Else
            '    lbl_kcg_rec.Text = "Pending"
            '    lbl_kcg_rec.ForeColor = Drawing.Color.Red
            'End If


            If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
                lbl_pen_reg.Text = "Done"
                lbl_pen_reg.ForeColor = Drawing.Color.Green

            ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "P" Then
                lbl_pen_reg.Text = "Pending"
                lbl_pen_reg.ForeColor = Drawing.Color.Red
                ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
                lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                    lbl_remarks.Text = "--"
                Else
                    lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                End If

                rw_pen_reg.Visible = True
                rw_remarks.Visible = True
            ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "R" Then
                lbl_pen_reg.Text = "Rejected"
                lbl_pen_reg.ForeColor = Drawing.Color.Red
                ds2 = objdl.get_pen_reason(2, ds.Tables(0).Rows(0)("penreason"))
                lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                    lbl_remarks.Text = "--"
                Else
                    lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                End If
                rw_pen_reg.Visible = True
                rw_remarks.Visible = True
            Else
                lbl_pen_reg.Text = "--"
                lbl_pen_reg.ForeColor = Drawing.Color.Red
                'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
                'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
                'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
                'rw_pen_reg.Visible = True
                'rw_remarks.Visible = True
            End If

            If ds.Tables(0).Rows(0)("Bank_list_dt").ToString() = "" Then
                lbl_sahay_disburshed.Text = "Pending"
                lbl_sahay_disburshed.ForeColor = Drawing.Color.Red
            Else
                lbl_sahay_disburshed.Text = "Done"
                lbl_sahay_disburshed.ForeColor = Drawing.Color.Green
            End If
        End If
    End Sub

    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        If Session("Master") = "Site" Then
            Response.Redirect("Frm_home.aspx")
        Else
            Response.Redirect("Frm_home_renew.aspx")

        End If



    End Sub
End Class