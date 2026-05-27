Public Class Frm_home_renew
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB


    'HiddenField hdnID = (HiddenField)Page.Master.FindControl("hdnField");
    'Dim hdnID As HiddenField = CType(Page.Master.FindControl("hdnField"), HiddenField)
    'Dim param1 As HiddenField =  Me.Page.Master.FindControl("param1")

    ' Dim HDN_student As HiddenField = CType(Page.Master.FindControl("HDN_student"), HiddenField)


    Private Sub Frm_home_Init(sender As Object, e As System.EventArgs) Handles Me.Init





        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If






        'Dim Encryption64 As New Encryption64
        'Dim STUDENTID_ As HiddenField = CType(Master.FindControl("STUDENTID_"), HiddenField)
        'Dim STUDENTID As String = Encryption64.Decrypt(STUDENTID_.Value, "!#$a54?3")
        'If Not Session("STUDENTID_") Is Nothing Then
        '    If Session("STUDENTID_").ToString.ToUpper <> STUDENTID.ToString.ToUpper Then

        '        Response.Redirect("frm_stu_notice.aspx")
        '    Else

        '    End If
        'End If


    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        'objdl.VBShowMess("Renewal student have to compulsory verify their document at help-center. (રીન્યુઅલના વિદ્યાર્થીઓએ ફરજીયાતપણે હેલ્પ-સેન્ટર ખાતે વેરીફીકેશન કરાવવાનું રહેશે)")

        'Dim Encryption64 As New Encryption64
        'Dim STUDENTID As String = Encryption64.Encrypt(Session("StudentId"), "!#$a54?3")
        '' ViewState("STUDENTID_") = STUDENTID
        'Session("STUDENTID_") = Session("StudentId")
        'Dim STUDENTID_ As HiddenField = CType(Master.FindControl("STUDENTID_"), HiddenField)
        'STUDENTID_.Value = STUDENTID



        lbl_name.Text = Session("name").ToString()
        'If Session("msg") <> Nothing Or Session("msg") <> "" Then
        '    objdl.VBShowMess(Session("msg"))
        'Else
        '    Session("msg") = ""


        'End If
        If IsPostBack = False Then
            ViewState("checkstu") = Session("StudentId")

            ViewState("HDN_student") = Session("StudentId")




            'Dim Hname As HiddenField = CType(Page.Master.FindControl("HDN_student"), HiddenField)
            'Hname.Value = Session("StudentId")

        End If

        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
        End If
        If Not ViewState("HDN_student") Is Nothing Then
            If ViewState("HDN_student").ToString <> Session("StudentId").ToString Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            Else
            End If
        End If




    End Sub

End Class