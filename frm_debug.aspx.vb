Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing


Public Class frm_debug
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds3, ds4, ds8 As DataSet
    Dim officeid, comm, comm2, rval As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String
    Dim IPAddress As String
    Dim msg As String
    Dim cms_sec As New CMS_Security
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Session("DesignationID") = 21446
        Session("Designation") = "OS"
        Session("OfficeID") = 21441
        Session("OfficeID") = 21441
        Session("UserName") = "rutul.mehta"
        Session("RoleID") = 273
        Session("Schyr") = 2016
        Session("UserID") = 14
        Session("FullName") = "Aasdhish"
        Session("Schyr") = 2017

        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")
        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 273
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 273
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 273
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "273,272,273,777"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2017
        Session("usr_mob_no") = "1234567890"




        If Session("Rolestr") = Nothing Then
            Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            Response.End()

        End If

        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim host As String = HttpContext.Current.Request.Url.Host
        '  path = path.Replace("", "")
        Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
        If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        Else
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If

        Session("Rolestr") = "236,231,234"

    End Sub

End Class