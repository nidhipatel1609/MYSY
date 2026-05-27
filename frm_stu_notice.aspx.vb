Imports System.Web.UI.WebControls

Public Class frm_stu_notice
    Inherits System.Web.UI.Page

   


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Session.RemoveAll()
        Session.Clear()
        Session.Abandon()
        ' mpeSchemePopup.Show()
        ' mpeImgPopUp.Show()

        ' btn_updl.Visible = True


    End Sub

    'Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs)
    '    mpeSchemePopup.Visible = False
    '    '  mpeImgPopUp.Hide()
    'End Sub

    
End Class