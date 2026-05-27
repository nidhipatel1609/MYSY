Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkInformation
Imports System.IO


Public Class Rpt_sms_count
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, cid, officeid As New Integer


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            Pnl_data.Visible = True
            bindrpt()
        End If
     

    End Sub
    Protected Sub bindrpt()
        Try
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
            ReportViewer1.SizeToReportContent = True
            ReportViewer1.ShowRefreshButton = True
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
            Dim obj As New DBmanager
            Dim ds_record As DataSet
            'Dim sqlparam(3) As SqlParameter


            'sqlparam(0) = New SqlParameter("@pid", ddl_phase.SelectedValue)
            'sqlparam(1) = New SqlParameter("@cid", ddl_commi.SelectedValue)
            'sqlparam(2) = New SqlParameter("@appid", rbl_app.SelectedValue)
            'sqlparam(3) = New SqlParameter("@appyr", Convert.ToInt32(ddl_schyear.SelectedValue))
            ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_rpt_sms_count")

            If ds_record.Tables(0).Rows.Count > 0 Then
                Pnl_data.Visible = True
                ReportViewer1.LocalReport.ReportPath = ".\rpt_sms_count.rdlc"
                Dim reportDSDetail As ReportDataSource
                reportDSDetail = New ReportDataSource("dt", ds_record.Tables(0))

                ReportViewer1.LocalReport.DataSources.Clear()
                ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
                'Dim reportparametre As New ReportParameter("ReportParameter1", ddl_commi.SelectedItem.Text)
                'ReportViewer1.LocalReport.SetParameters(reportparametre)

                'Dim reportparametre2 As New ReportParameter("ReportParameter2", ddl_phase.SelectedItem.Text)
                'ReportViewer1.LocalReport.SetParameters(reportparametre2)

                'Dim reportparametre3 As New ReportParameter("ReportParameter3", rbl_app.SelectedValue)
                'ReportViewer1.LocalReport.SetParameters(reportparametre3)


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

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
End Class