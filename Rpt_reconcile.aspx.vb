Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO



Public Class Rpt_reconcile
    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet
    Dim objdl As New Registration_DB


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        'Session("DesignationID") = 2058
        ''Session("DesignationID") = 1271
        'Session("Designation") = "OS"
        'Session("OfficeID") = 21441
        'Session("UserName") = "rutul.mehta"
        'Session("RoleID") = 188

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
            bind()
        End If
    End Sub

    Protected Sub bind()


        '--------------------31/May/2014--------------------------'
        Dim cid, userid As Int32
        cid = Session("cid")
        userid = Convert.ToInt32(Session("userid"))
        'Try



        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

        Dim obj As New DBmanager
        ' Dim ds As New DataSet
        Dim sqlparam(1) As SqlParameter


        sqlparam(0) = New SqlParameter("@User_id", userid)
        sqlparam(1) = New SqlParameter("@commid", cid)
        If Session("ren") = "Y" Then
            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_get_student_by_ssouser_ren", sqlparam)

        Else
            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Rpt_get_student_by_ssouser", sqlparam)
        End If

       

        If ds.Tables(0).Rows.Count > 0 Then
            ' Pnl_data.Visible = True
            ReportViewer1.LocalReport.ReportPath = "Rpt_kcg_reconcile.rdlc"
            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_reconcile_data", ds.Tables(0))
            Dim reportparametre As New ReportParameter("ReportParameter1", Session("cna").ToString)
            ReportViewer1.LocalReport.SetParameters(reportparametre)
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.Refresh()
        Else
            '  Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds for the date.")
        End If

        'ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
        'Below one line code is working'
        'ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

        'Dim reportDSDetail As ReportDataSource
        'reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
        '' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

        'ReportViewer1.LocalReport.DataSources.Clear()
        'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
        'Dim _Massembly As Assembly
        '_Massembly = Assembly.GetExecutingAssembly()
        'Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_kcg_reconcile.rdlc"))
        'ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        'Dim objreportdata As New ReportDataSource("ds_reconcile_data", ds.Tables(0))
        ''Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
        'ReportViewer1.LocalReport.DataSources.Add(objreportdata)
        ' ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
        ' ReportViewer1.LocalReport.SetParameters(RptParameters)


        'Dim ReportParameter1 As New ReportParameter("ReportParameter1", yeardata)
        'ReportViewer1.LocalReport.SetParameters(ReportParameter1)
        'Dim ReportParameter2 As New ReportParameter("ReportParameter2", yeardata)
        'ReportViewer1.LocalReport.SetParameters(ReportParameter2)

        'Dim _Sassembly1 As Assembly
        '_Sassembly1 = Assembly.GetExecutingAssembly()
        'Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
        'ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
        'AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
        'Session("AttachmentDS") = "SP_Barcode"

        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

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
        '    'ElseIf format = "Excel" Then
        '    '    Response.ContentType = "application/excel"
        '    '    Response.AddHeader("Content-disposition", "filename=Report.xls")
        'End If

        'Response.OutputStream.Write(bytes, 0, bytes.Length)
        'Response.OutputStream.Flush()
        'Response.OutputStream.Close()
        'Response.Flush()
        'Response.Close()

        'ReportViewer1.LocalReport.Refresh()
        ' Catch ex As Exception
        ' Throw ex

        '  Finally
        'con.Close()

        ' End Try
        '--------------------31/May/2014--------------------------'

    End Sub

    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'



End Class