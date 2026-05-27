Public Class Frm_print
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds As New DataSet
    Dim lock As String

    '--- Added 03/AUG/2015 ---- '
    Private Sub Frm_print_Init(sender As Object, e As System.EventArgs) Handles Me.Init
 
        If Session("StudentId") = Nothing Or Session("StudentId") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
        'If TryCast(Me.Master, Site_new).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='frm_stu_notice.aspx';", True)

        'End If

    End Sub
    '--- Added 03/AUG/2015 ---- '

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        ds = objdl.Check_application_lock(Session("StudentId"))
        If ds.Tables(0).Rows.Count > 0 Then
            lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
            If lock = "Y" Then
                Response.Redirect("~\Reports\Frm_PrintForm.aspx")
            Else
                objdl.VBShowMess("Please lock the application to take a print out!!..")
                Exit Sub
            End If
            ' Page.ClientScript.RegisterStartupScript(Me.GetType(), "open", "window.open(~/Reports/Frm_PrintForm.aspx?StudentId=' + '" + CStr(Session("StudentId")) + "',blank", "left=20,top=20,width=1000,height=1140,toolbar=0,resizable=1") ');", True)
        End If
    End Sub

End Class