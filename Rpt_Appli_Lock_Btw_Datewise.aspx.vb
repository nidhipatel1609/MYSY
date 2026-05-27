Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient

Public Class Rpt_Appli_Lock_Btw_Datewise
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Private Sub Rpt_Appli_Lock_Btw_Datewise_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        '-----14/OCT/2015----------'
        'Session("Designation") = "Help Desk Controller"
        'Session("userid") = 20
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"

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
        '-----14/OCT/2015----------'

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       
    End Sub

    Protected Sub btn_Show_Click(sender As Object, e As EventArgs) Handles btn_Show.Click

        'Dim d As String = txt_sdate.Text
        'Dim Sdate as DateTime.Parse(d)
        'Dim Edate As Date = CalendarExtender2.SelectedDate.Value
        'If Sdate.CompareTo(Edate) > 0 Then
        '    objdl.VBShowMess("start date is Greter than End date")

        '    Exit Sub
        '    'ElseIf Sdate.CompareTo(Edate) < 0 Then
        '    '    objdl.VBShowMess("start date is Greter than End date")
        '    'Else
        '    '    ' dates are equal '
        'End If
        bind()
    End Sub
    Public Sub bind()

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        Dim sqlparam(2) As SqlParameter


        sqlparam(0) = New SqlParameter("@sdt", txt_sdate.Text)
        sqlparam(1) = New SqlParameter("@edt", txt_edate.Text)
        sqlparam(2) = New SqlParameter("@userid", Session("userid"))

        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_RPT_Application_Lock_btw_dt", sqlparam)

        If ds_record.Tables(0).Rows.Count > 0 Then
            Pnl_data.Visible = True
            ReportViewer1.LocalReport.ReportPath = "RPT_Application_Lock_dt_btw.rdlc"
            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("Ds_app_Rec_bt_btw", ds_record.Tables(0))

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
End Class