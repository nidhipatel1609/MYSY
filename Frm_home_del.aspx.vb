Public Class Frm_home_del
    Inherits System.Web.UI.Page

    Private Sub Frm_home_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'lbl_name.Text = Session("name").ToString()
        'If Session("msg") <> Nothing Or Session("msg") <> "" Then
        '    objdl.VBShowMess(Session("msg"))
        'Else
        '    Session("msg") = ""
        'End If
        '-------------------------------------------backlog---------------------------------
        If IsPostBack = False Then
            ViewState("checkstu") = Session("StudentId")
        End If

        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
        End If


    End Sub

End Class