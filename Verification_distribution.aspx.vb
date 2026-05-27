Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing

Public Class Verification_distribution
    Inherits System.Web.UI.Page
    Dim Objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            getdata()
        End If
    End Sub
    Public Sub getdata()
        'Try
        'Dim DsUser, DsUser2 As New DataSet
        'Dim dtuser As New DataTable
        'Dim DRow As DataRow = dtuser.NewRow()


        ' Dim objAdminService As New SSO_WebService.SSOService
        ' Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")


        Session("OfficeID") = 21441

        Session("LiveTokan") = "abc"

        Label2.Text = Session("OfficeID").ToString()
        Label3.Text = Session("LiveTokan").ToString()
        'DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("OfficeID=" + Session("OfficeID").ToString()),Session("LiveTokan").ToString())
        ' encrDecrpOBJ = Nothing

        'If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then
        '    Label1.Text = "nothing"
        'Else

        '    'If DsUser.Tables(0).Rows.Count > 1 Then
        '    '    Session("SSO_ROLE_UserId") = Session("UserID")
        '    '    Response.Redirect("Login_Role.aspx")
        '    '    Exit Sub
        '    'End If

        '    If DsUser.Tables(0).Rows.Count > 1 Then
        '        DropDownList1.DataSource = DsUser.Tables(0)
        '        DropDownList1.DataTextField = "User_Name"
        '        DropDownList1.DataValueField = "UserID"
        '        DropDownList1.DataBind()
        '    Else
        '        'setsession(0)
        '    End If


        'End If
        'Catch ex As Exception
        '    Throw ex
        'End Try
    End Sub
End Class