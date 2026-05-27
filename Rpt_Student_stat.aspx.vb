Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Net.NetworkInformation

Public Class Rpt_Student_stat
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2, schyr As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String

    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Private Sub rpt_stu_stat_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 80256
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'ElseIf Session("Designation") <> "Help Desk Controller" Then
        '    Response.Redirect("Frm_Admin.aspx")

        'End If
        Try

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
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Try

            If Not IsPostBack Then
                ' bind_pen(ddl_reason)
                bind_commi(ddl_commi)
                bind_reportyear(ddl_schyear)
                ViewState("UserID") = Session("UserID")
            End If

            If ViewState("UserID").ToString <> Session("UserID").ToString Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)
        Try
            SqlStr = "A_Get_Schyr_report"
            objdl.GetYear(SqlStr, "year1", "id", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_stat.SelectedIndexChanged

    End Sub
    Public Sub bind()
        Try
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
            ReportViewer1.SizeToReportContent = True
            ReportViewer1.ShowRefreshButton = True
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
            Dim obj As New DBmanager
            Dim ds_record As DataSet
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
            Dim sqlparam(5) As SqlParameter


            sqlparam(0) = New SqlParameter("@panrej", ddl_stat.SelectedValue)
            sqlparam(1) = New SqlParameter("@commid", ddl_commi.SelectedValue)
            sqlparam(2) = New SqlParameter("@sch_year", schyr)
            sqlparam(3) = New SqlParameter("@appid", ddl_apptype.SelectedValue)
            sqlparam(4) = New SqlParameter("@fromdate", TextBox1.Text)
            sqlparam(5) = New SqlParameter("@enddate", TextBox2.Text)
            ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_get_Pen_rej_students", sqlparam)

            If ds_record.Tables(0).Rows.Count > 0 Then
                Pnl_data.Visible = True
                ReportViewer1.LocalReport.ReportPath = ".\Pen_rej_reason.rdlc"
                Dim reportDSDetail As ReportDataSource
                reportDSDetail = New ReportDataSource("DS", ds_record.Tables(0))
                ReportViewer1.LocalReport.DataSources.Clear()
                ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
                ReportViewer1.LocalReport.Refresh()
            Else
                'Pnl_data.Visible = False
                ' ReportViewer1.Dispose()
                ReportViewer1.Reset()

                objdl.VBShowMess("No Record founds.")
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub


    Public Sub bind_rej(ByVal ddl As DropDownList)
        Try
            If ddl_apptype.SelectedValue = 0 Then
                dsw = objdl.Bind_rej_result("0")
            Else
                dsw = objdl.Bind_rej_result("1")
            End If

            ddl.DataSource = dsw
            ddl.DataValueField = "Value"
            ddl.DataTextField = "Reason"
            ddl.DataBind()
            'SqlStr = "A_Bind_rej_result_sp"
            'objdl.DDLFill(SqlStr, "Reason", "Value", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub bind_pen(ByVal ddl As DropDownList)
        Try
            If ddl_apptype.SelectedValue = 0 Then
                dsw = objdl.Bind_pen_result("0")
            Else
                dsw = objdl.Bind_pen_result("1")
            End If

            ddl.DataSource = dsw
            ddl.DataValueField = "Value"
            ddl.DataTextField = "Reason"
            ddl.DataBind()
            ' SqlStr = "A_Bind_pen_result_sp"
            ' objdl.DDLFill(SqlStr, "Reason", "Value", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub


    Public Sub bind_commi(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "A_get_comm_data"
            objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            ReportViewer1.Visible = True
            bind()
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
End Class