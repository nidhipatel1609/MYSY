Public Class Frm_print_renew
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds As New DataSet
    Dim lock As String
    Dim retdiff As Integer

    '--- Added 03/AUG/2015 ---- '
    Private Sub Frm_print_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("StudentId") = Nothing Or Session("StudentId") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
        'If TryCast(Me.Master, renewalmaster).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='~/frm_stu_notice.aspx';", True)

        'End If

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        If Session("selren_id") <> Nothing Then

            retdiff = Convert.ToInt32(Session("selren_id"))

        End If

        If (Session("rensta") = 1) Then
            ds = objdl.Verify_password_ren(Session("StudentId"), Session("ren_year_id"))
        Else

            ds = objdl.Verify_password_ren(Session("StudentId"), retdiff)
        End If
        ' objdl.Verify_password_ren_update_login(Session("StudentId"))
        If ds.Tables(0).Rows.Count > 0 Then
            lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
            If lock = "Y" Then
                Response.Redirect("~\Renew\Frm_PrintForm_renewal.aspx")
            Else

                objdl.VBShowMess("Please lock the application to take a print out!!..")

                ' Response.Redirect("frm_stu_ren.aspx")
                Exit Sub
            End If
            ' Page.ClientScript.RegisterStartupScript(Me.GetType(), "open", "window.open(~/Reports/Frm_PrintForm.aspx?StudentId=' + '" + CStr(Session("StudentId")) + "',blank", "left=20,top=20,width=1000,height=1140,toolbar=0,resizable=1") ');", True)
        Else
            ' Response.Redirect("frm_stu_ren.aspx")


        End If

    End Sub





End Class