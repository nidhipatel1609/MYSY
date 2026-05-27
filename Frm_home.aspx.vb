Public Class Frm_home
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds2 As New DataSet

    Private Sub Frm_home_Init(sender As Object, e As System.EventArgs) Handles Me.Init


      

        If Session("StudentId") = Nothing Or Session("StudentId") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If

        'ds = objdl.check_logintime(Session("StudentId"))

        'Dim dbLoginTime As String = (ds.Tables(0).Rows(0)("Last_LoginDt"))

        ''Dim dbLoginTime As String = ds.Tables(0).Rows(0)("Last_LoginDt").ToString("yyyy-MM-dd HH:mm:ss")
        'If (Session("LastLogin") <> dbLoginTime) Then
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('You are already logged in'); window.location='frm_stu_notice.aspx';", True)
        '    'Response.Redirect("frm_stu_notice.aspx")
        'End If



     
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        lbl_name.Text = Session("name").ToString()
      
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