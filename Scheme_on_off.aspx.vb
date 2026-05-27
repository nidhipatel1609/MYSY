Imports System.Data.SqlClient
Imports System.IO
Imports System.Globalization
Imports System.Data


Imports System.Net.NetworkInformation


Public Class Scheme_on_off
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds3, ds4, ds8 As DataSet
    Dim officeid, comm, comm2, rval As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr, tcase As String
    Dim IPAddress As String
    Dim msg As String
    Dim cms_sec As New CMS_Security
    Dim extensionsave As String = ""
    Dim flag As Int16 = 1
    Dim objupds As New UploadDocumentDB
    Dim objupdl As New UploadDocument
    Private verify As AadharVerifySJED

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 2058
        ' Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        Session("Schyr") = 2017
        Session("OfficeID") = 21441
        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")
        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 231
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 236
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 231
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "236,231"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2018
        Session("UserName") = "ABC"
        Session("Schyr") = 2020
        'If Session("Rolestr") = Nothing Then
        '    Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
        '    Response.End()

        'End If
        'Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        'Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        'Dim host As String = HttpContext.Current.Request.Url.Host
        '' path = path.Replace("", "")
        'Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))

        'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        'Else
        '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
        '    Response.End()

        'End If
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
        '    Response.End()

        'End If



    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            appyear()
            Schemeactivity()
            Selectctdt()
            binddata()

        End If
    End Sub

    Protected Sub ddl_appyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_appyear.SelectedIndexChanged
        binddata()
    End Sub

    Protected Sub txt_startdate_TextChanged(sender As Object, e As EventArgs) Handles txt_startdate.TextChanged

    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If (txt_startdate.Text = "") Then
            objdl.VBShowMess("Please Insert Scheme Start date..")
            Exit Sub
        End If
        If (txt_enddate.Text = "") Then
            objdl.VBShowMess("Please Insert Scheme End date..")
            Exit Sub
        End If

        Dim IPAddress As String = Request.UserHostAddress

        Session("OfficeID") = "123"
        Session("UserID") = "456"
        Session("DesignationID") = "789"


        objdl.insert_scheme_onoff(ddl_appyear.SelectedValue, ddl_param.SelectedValue, txt_startdate.Text, txt_enddate.Text, "Y", Session("OfficeID").ToString(), Session("UserID").ToString(), Session("DesignationID").ToString(), ddl_ctdt.SelectedValue, IPAddress)
    End Sub



    Protected Sub appyear()
        Try
            SqlStr = "Select_schyear"
            objdl.DDLFill(SqlStr, "schyear", "schyear", ddl_appyear)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception


            'ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Coagent service is offline');</script>")

            'Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")


            'Dim UserID = Session("DesignationID")
            'Dim PageName = Path.GetFileName(Request.Path)
            'Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            'Dim Msg1 = _errMsg
            'Dim EntryByIP_Address = Request.UserHostAddress
            'Dim EntryByMAC_Address = getMacAddress()


            '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address)
            '    Session("Generr") = _errMsg
            '    Response.Redirect("./GenericErrorsPage.aspx")
            'Finally

            '    If conn.State = ConnectionState.Open Then
            '        conn.Close()
            '    End If
            'GC.Collect()

        End Try

    End Sub

    Public Sub binddata()

        Try

            Dim ds_edit As New DataSet
            ds_edit = objdl.select_scheme_onoff(ddl_appyear.SelectedValue)
            GrdUpdl.DataSource = ds_edit
            GrdUpdl.DataBind()
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception


            'ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Coagent service is offline');</script>")

          

            'GC.Collect()

        End Try

    End Sub




    Protected Sub Schemeactivity()
        Try
            SqlStr = "Select_mschemeactivity"
            objdl.DDLFill(SqlStr, "Activity_name", "Activity_id", ddl_param)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception


          

        End Try

    End Sub

    Protected Sub Selectctdt()
        Try
            SqlStr = "select_ctdt"
            objdl.DDLFill(SqlStr, "CT_Name", "CT_DT", ddl_ctdt)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception




        End Try

    End Sub
End Class