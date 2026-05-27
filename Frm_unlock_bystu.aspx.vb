Public Class Frm_unlock_bystu
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim message As String
    Dim strid As String
    Dim rval As Integer
    Dim ds3 As New DataSet
    Private Sub Frm_unlock_bystu(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("Designation") = "Help Desk"
        'Session("UserName") = "Aashish"
        'Session("DesignationID") = 1582
        'Session("UserID") = 20
        'Session("Designation") = "Help Desk Controller"
        ''Session("StudentId") = "1H114B700051"
        ''Session("name") = "PANDEY ANKIT SOMENDRAKUMAR"


        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If

        'If TryCast(Me.Master, Site_new).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='frm_stu_notice.aspx';", True)

        'End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        bind()
    End Sub
    Public Sub bind()



        '-------To check Whether StudentID exists in Student Registeration Table or Not----'
        ds3 = objdl.Check_StuID(Session("StudentId"))

        If ds3.Tables(0).Rows.Count > 0 Then
            divStudentDetails.Visible = True
            lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
            Session("Student") = ds3.Tables(0).Rows(0)("Student").ToString

            lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
            lbl_maryr.Text = ds3.Tables(0).Rows(0)("Marty_ph").ToString
            lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
            lbl_ph.Text = ds3.Tables(0).Rows(0)("PH").ToString
            lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

            lbl_sch_loc.Text = ds3.Tables(0).Rows(0)("school_taluka").ToString
            lbl_per.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
            lbl_pertile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString

            lbl_inst.Text = ds3.Tables(0).Rows(0)("Institute").ToString
            lbl_course.Text = ds3.Tables(0).Rows(0)("Course").ToString
            lbl_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
            Session("lock") = ds3.Tables(0).Rows(0)("DocVerfyLocked").ToString
            If ds3.Tables(0).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                lbl_verify.Text = "YES"
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application is locked at Help-center.You can not unlock your application');window.location='Frm_home.aspx';", True)
                Exit Sub
            Else
                lbl_verify.Text = "NO"
            End If

            lbl_acno.Text = ds3.Tables(0).Rows(0)("Bank_AC").ToString
            lbl_yrly_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
            lbl_printid.Text = ds3.Tables(0).Rows(0)("print_id").ToString
            lbl_email.Text = ds3.Tables(0).Rows(0)("EmailID").ToString
            lbl_mob.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString
        Else
            Response.Write("<script>alert('Application is not Locked or Checked the Provided Details.'); window.location = 'frm_stu_notice.aspx';</script>")
            Response.End()
        End If
    End Sub

    Protected Sub btn_unlock_Click(sender As Object, e As EventArgs) Handles btn_unlock.Click


            If Session("lock") = "Y" Then

                objdl.VBShowMess("The Application has been locked at Help Center, Now Application cannot be unlocked.")

            Else
         
            rval = objdl.Student_unlock(Session("StudentId"), 0, Session("Student"), "Unlocked by student", Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If rval > 0 Then
                    objdl.VBShowMess("Unlock Successfully..")
                Else
                    objdl.VBShowMess("Unlock is not Done !!!..")
                End If

            End If





    End Sub
End Class