Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class Rpt_bank_formats
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1 As New DataSet
    Dim userid, cid As New Integer


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        ' Session("DesignationID") = 2058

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
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            ' bind_help_center(ddl_HCenter)
            bind_reportyear(ddl_schyear)
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", 0))

        End If

    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)

        Dim SqlStr As String

        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub
    Public Sub bind_help_center(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "A_get_help_center_data"
        objdl.DDLFill(sqlstr, "Office_Name", "Office_id", ddl)

    End Sub
    Public Sub bind_commi(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "A_get_comm_data"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)


    End Sub
    'Protected Sub ddl_HCenter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_HCenter.SelectedIndexChanged
    '    '  bindsso()

    'End Sub

    'Protected Sub bindsso()
    '    ds = objdl.get_help_center_user(ddl_HCenter.SelectedValue)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        lbl_name.Text = ds.Tables(0).Rows(0)("Full_name").ToString
    '        lbl_des.Text = ds.Tables(0).Rows(0)("Designation").ToString
    '        lbl_uid.Text = ds.Tables(0).Rows(0)("Login_name").ToString
    '        Session("userid") = Convert.ToInt32(ds.Tables(0).Rows(0)("userid").ToString)
    '        userid = Convert.ToInt32(Session("userid").ToString)
    '        ds1 = objdl.get_student_by_ssouser(userid)
    '        lbl_mob.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString

    '        Panel_keybord.Visible = True

    '    End If

    'End Sub

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click
        Pnl_data.Visible = True
        bindrpt("Rpt_Bank_list.rdlc")


    End Sub


    Protected Sub bindrpt(ByVal str As String)
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        Dim sqlparam(3) As SqlParameter


        sqlparam(0) = New SqlParameter("@pid", ddl_phase.SelectedValue)
        sqlparam(1) = New SqlParameter("@cid", ddl_commi.SelectedValue)
        sqlparam(2) = New SqlParameter("@appid", rbl_app.SelectedValue)
        sqlparam(3) = New SqlParameter("@appyr", ddl_schyear.SelectedValue)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_get_bank_list_by_date", sqlparam)

        If ds_record.Tables(0).Rows.Count > 0 Then
            Pnl_data.Visible = True
            ReportViewer1.LocalReport.ReportPath = str.ToString

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Bank_list.rdlc"
            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("dt_stu_banklist", ds_record.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)




            'Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
            'Dim streamids As String() = Nothing
            'Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
            'Dim format As String = "PDF"

            'deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
            'Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
            'Response.Clear()

            'If format = "PDF" Then
            '    Response.ContentType = "application/pdf"
            '    Response.AddHeader("Content-disposition", "filename=Report1.pdf")

            'End If

            'Response.OutputStream.Write(bytes, 0, bytes.Length)
            'Response.OutputStream.Flush()
            'Response.OutputStream.Close()
            'Response.Flush()
            'Response.Close()

            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds for the date.")
        End If

    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        Pnl_data.Visible = False
        If (ddl_commi.SelectedValue <> 0) Then
            ds = objdl.get_sent_phase_for_kcg(ddl_commi.SelectedValue, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
            ddl_phase.DataSource = ds.Tables(0)
            ddl_phase.DataValueField = "phase_id"
            ddl_phase.DataTextField = "phase_name"
            ddl_phase.DataBind()
        Else
            ddl_phase.Items.Clear()
        End If


    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        ddl_phase.Items.Clear()
        bind_commi(ddl_commi)
        ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", 0))

        Pnl_data.Visible = False

    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        Pnl_data.Visible = False
        If (ddl_commi.SelectedValue <> 0) Then
            ds = objdl.get_sent_phase_for_kcg(ddl_commi.SelectedValue, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue))
            ddl_phase.DataSource = ds.Tables(0)
            ddl_phase.DataValueField = "phase_id"
            ddl_phase.DataTextField = "phase_name"
            ddl_phase.DataBind()
        Else
            ddl_phase.Items.Clear()
        End If
    End Sub

    Protected Sub ddl_bank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_bank.SelectedIndexChanged

    End Sub
End Class