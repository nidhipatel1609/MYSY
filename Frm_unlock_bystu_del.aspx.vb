Imports System.Net.NetworkInformation
Imports System.IO

Public Class Frm_unlock_bystu_del
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim message As String
    Dim strid As String
    Dim rval As Integer
    Dim retdiff As Integer

    Private Sub Frm_unlock_bystu_del(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 80256
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'ElseIf Session("Designation") <> "Help Desk Controller" Then
        '    Response.Redirect("Frm_Admin.aspx")

        'End If
        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
    End Sub
    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        bind()
    End Sub

    Public Sub bind()
        Try
            Dim ds3, ds4 As New DataSet
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            Session("retdiff") = retdiff

            '-------To check Whether StudentID exists in Student Registeration Table or Not----'

            ds3 = objdl.Verify_password_del(Session("StudentId"), retdiff)

            If ds3.Tables(1).Rows.Count > 0 Then
                If ds3.Tables(1).Rows(0)("AppLocked").ToString = "Y" Then

                Else
                    ' objdl.VBShowMess("Application is not Locked or Checked the Provided Details.")
                    'Response.Redirect("frm_stu_notice.aspx")
                    'ScriptManager.RegisterStartupScript(Me.GetType(), Guid.NewGuid().ToString(), "alert('Application is not Locked or Checked the Provided Details.');window.location='frm_stu_notice.aspx';", True)
                    'ScriptManager.RegisterStartupScript(Me, Me.GetType(), Guid.NewGuid().ToString(), "alert('Application is not Locked or Checked the Provided Details.');window.location.href='frm_stu_notice.aspx';", True)



                    Response.Write("<script>alert('Please lock the application first'); window.location = 'Frm_Del_Home.aspx';</script>")
                    Response.End()

                End If

                If ds3.Tables(1).Rows(0)("DocVerfyLocked").ToString = "Y" Then


                    ' objdl.VBShowMess("Application is not Locked or Checked the Provided Details.")
                    'Response.Redirect("frm_stu_notice.aspx")
                    ' ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Application is not Locked or Checked the Provided Details.');window.location='frm_stu_notice.aspx';", True)
                    Response.Write("<script>alert('Application is verified at helpceter you cannot unlock it now')</script>")
                    Server.Transfer("Frm_Del_Home.aspx")

                End If
            Else
                Response.Write("<script>alert('Please lock the application first'); window.location = 'Frm_Del_Home.aspx';</script>")
                Response.End()
            End If

            If ds3.Tables(0).Rows.Count > 0 Then
                divStudentDetails.Visible = True
                lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
                Session("Student") = ds3.Tables(0).Rows(0)("Student").ToString
                lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
                lbl_maryr.Text = ds3.Tables(0).Rows(0)("Marty_ph").ToString
                lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                ' lbl_ph.Text = ds3.Tables(0).Rows(0)("PH").ToString
                lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

                'lbl_sch_loc.Text = ds3.Tables(0).Rows(0)("school_taluka").ToString
                lbl_per.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
                lbl_pertile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString

                lbl_inst.Text = ds3.Tables(0).Rows(0)("Institute").ToString
                lbl_course.Text = ds3.Tables(0).Rows(0)("Course").ToString
                lbl_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
                Session("lock") = ds3.Tables(1).Rows(0)("DocVerfyLocked").ToString
                If ds3.Tables(0).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                    lbl_verify.Text = "YES"
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application is locked at Help-center.You can not unlock your application');window.location='Frm_home.aspx';", True)
                    Exit Sub

                Else
                    lbl_verify.Text = "NO"
                End If


                If ds3.Tables(1).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                    lbl_verify.Text = "YES"
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application is locked at Help-center.You can not unlock your application');window.location='Frm_home.aspx';", True)
                    Exit Sub

                Else
                    lbl_verify.Text = "NO"
                End If

                lbl_acno.Text = ds3.Tables(0).Rows(0)("Bank_AC").ToString
                lbl_yrly_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                lbl_printid.Text = ds3.Tables(1).Rows(0)("print_id").ToString
                lbl_email.Text = ds3.Tables(0).Rows(0)("EmailID").ToString
                lbl_mob.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString
            Else
                ' objdl.VBShowMess("Application is not Locked or Checked the Provided Details.")
                'Response.Redirect("frm_stu_notice.aspx")
                '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Application is not Locked or Checked the Provided Details.');window.location='frm_stu_notice.aspx';", True)
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Sub btn_unlock_Click(sender As Object, e As EventArgs) Handles btn_unlock.Click


        Try

            If Session("lock") = "Y" Then

                objdl.VBShowMess("The Application has been locked at Help Center, Now Application cannot be unlocked.")
                Exit Sub
            Else

                rval = objdl.Student_unlock_del(Session("StudentId"), 0, Session("Student"), "Unlocked by student", Session("retdiff"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If rval > 0 Then
                    objdl.VBShowMess("Unlock Successfully..")
                Else
                    objdl.VBShowMess("Unlock is not Done !!!..")
                End If

            End If


        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try



    End Sub

End Class