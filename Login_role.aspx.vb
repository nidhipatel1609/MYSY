Imports System.Data.SqlClient
Imports System.Net.ServicePointManager
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports System.Net
Public Class Login_role
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not Session("SSO_ROLE_UserId") = Nothing Then
                Dim objAdminService As New AdminService.AdminService()
                Dim DsUser As New DataSet
                DsUser = objAdminService.getUser(Session("UserID"))
                Session("tbl_DSUser") = DsUser

                ddlRoleOffice.Items.Clear()
                If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then
                Else
                    For i As Integer = 0 To DsUser.Tables(0).Rows.Count - 1
                        With DsUser.Tables("UserData").Rows(i)
                            ddlRoleOffice.Items.Add(New ListItem(.Item("Office_Guj") & "(" & .Item("Designation_Guj") & ")", .Item("OfficeCode") & "#" & .Item("DesignationCode")))
                        End With
                    Next
                    ddlRoleOffice.Items.Insert(0, New ListItem("-- Select --", 0))
                End If
            End If
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim LoginBean As New Login_Bean

            Dim dtUser As New DataTable
            Dim DRow As DataRow = dtUser.NewRow()

            If Not Session("SSO_ROLE_UserId") = Nothing Then

                Dim Role_Index As Integer = ddlRoleOffice.SelectedIndex - 1

                Dim OfficeID As Long = CLng(ddlRoleOffice.SelectedValue.Split("#")(0).ToString())

                Dim tbl_DsUser As New DataSet
                tbl_DsUser = DirectCast(Session("tbl_DSUser"), DataSet)
                Session.Remove("tbl_DSUser")

                DRow = tbl_DsUser.Tables(0).Rows(Role_Index)

                Session("FullName") = DRow.Item("FullName")
                Session("UserName") = DRow.Item("UserName")
                Session("OfficeID") = OfficeID
                Session("Office_Guj") = DRow.Item("Office_Guj")
                Session("Office_Eng") = DRow.Item("Office_Eng")
                Session("DesignationID") = DRow.Item("DesignationCode")
                Session("Designation") = DRow.Item("Designation_Eng")
                Session("OfficeDefinitionID") = DRow.Item("Office_Category_Code")
                Session("OfficeDefinition") = DRow.Item("OfficeCategory")
                Session("DeptID") = DRow.Item("DeptID")
                Dim IPAddress As String = Request.UserHostAddress

                Dim Retval As Long = LoginBean.ADD_SSOUserOffice(CLng(Session("UserID")), Convert.ToString(Session("FullName")), Convert.ToString(Session("UserName")), _
                                             CLng(Session("OfficeID")), Convert.ToString(Session("Office_Eng")), Convert.ToInt32(Session("DesignationID")), _
                                             Convert.ToString(Session("Designation")), Convert.ToInt32(Session("OfficeDefinitionID")), Convert.ToString(Session("OfficeDefinition")), IPAddress)

                If Retval > 0 Then
                    Response.Redirect("Home.aspx")
                Else
                    Response.Redirect("Login_SSO.aspx")
                End If
            End If
        Catch ex As Exception
            Dim errMsg As String = ex.Message.ToString()
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", errMsg))
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("Login.aspx")
    End Sub
    Private Shared Function CertificateValidationCallBack(ByVal sender As Object, ByVal certificate As X509Certificate, ByVal chain As X509Chain, ByVal sslPolicyErrors As SslPolicyErrors) As Boolean
        Return True
    End Function

   
End Class