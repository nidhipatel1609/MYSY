Public Class frm_prev_notice2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session.RemoveAll()
        Session.Clear()
        Session.Abandon()
    End Sub

End Class