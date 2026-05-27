Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Public Class Rpt_datewise_hod_lock
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Private Sub Rpt_Appli_Lock_Btw_Datewise_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        '-----14/OCT/2015----------'
        'Session("Designation") = "Help Desk Controller"
        'Session("DesignationID") = 2061
        'Session("Designation") = "Help Desk Controller"
        'Session("userid") = "229"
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
            '-----14/OCT/2015----------'
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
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

        If rbl_sahay.SelectedValue = "" Then
            objdl.VBShowMess("Please select first option")
            rbl_sahay.Focus()
            Exit Sub
        End If
        If rbl_date.SelectedValue = "" Then
            objdl.VBShowMess("Please select Second option")
            rbl_date.Focus()
            Exit Sub
        End If



        bind()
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
            Dim sqlparam(3) As SqlParameter


            sqlparam(0) = New SqlParameter("@sahay", rbl_sahay.SelectedValue)
            sqlparam(1) = New SqlParameter("@date", rbl_date.SelectedValue)

            If rbl_date.SelectedValue = "all" Then

                sqlparam(2) = New SqlParameter("@sdt", DBNull.Value)
                sqlparam(3) = New SqlParameter("@edt", DBNull.Value)

            Else
                sqlparam(2) = New SqlParameter("@sdt", txt_sdate.Text)
                sqlparam(3) = New SqlParameter("@edt", txt_edate.Text)

            End If



            '  sqlparam(2) = New SqlParameter("@userid", Session("userid"))

            ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_RPT_HOD_Lock_btw_dt", sqlparam)

            If ds_record.Tables(0).Rows.Count > 0 Then
                Pnl_data.Visible = True
                ReportViewer1.LocalReport.ReportPath = "RPT_hod_Lock_by_date.rdlc"
                Dim reportDSDetail As ReportDataSource
                reportDSDetail = New ReportDataSource("Ds_HOD_LOCK_bt_btw", ds_record.Tables(0))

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
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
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

    Protected Sub rbl_date_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_date.SelectedIndexChanged
        If rbl_date.SelectedValue = "all" Then
            txt_sdate.Text = ""
            txt_edate.Text = ""
            rw_sd.Visible = False
            rw_ed.Visible = False
        Else
            rw_sd.Visible = True
            rw_ed.Visible = True
        End If
    End Sub
End Class