Public Class Frm_Admin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Session("UserID") = Nothing
            Session("OfficeID") = Nothing
            Session("DesignationID") = Nothing
            Session("UserName") = Nothing
            Session("Office_Guj") = Nothing
            Session("Office_Eng") = Nothing
            Session("Designation") = Nothing
            Session("OfficeDefinitionID") = Nothing
            Session("OfficeDefinition") = Nothing
            Session("DeptID") = Nothing

            Response.Redirect(ConfigurationManager.AppSettings("AdmURL") & "?Rurl=" & ConfigurationManager.AppSettings("AppURL"))
            Response.Redirect("Frm_AdminHome.aspx")
        End If
    End Sub

End Class