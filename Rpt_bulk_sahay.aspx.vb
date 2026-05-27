Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO



Public Class Rpt_bulk_sahay

    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet
    Dim objdl As New Registration_DB


    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("UserName") = "Aashish"
        'Session("userid") = 119101
        'Session("Designation") = "Senior Technical Director"

        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582

        'Session("DesignationID") = 1582


        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim host As String = HttpContext.Current.Request.Url.Host
        '  path = path.Replace("", "")
        If objdl.get_role_access(path, Session("Rolestr")) = "Y" Then
        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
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
        Dim sqlparam(2) As SqlParameter


        sqlparam(0) = New SqlParameter("@hosttype", Session("htype"))
        sqlparam(1) = New SqlParameter("@instype", Session("itype"))
        sqlparam(2) = New SqlParameter("@comm", Session("cid"))
        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_student_bulk_sahay_rpt", sqlparam)
        


        If ds.Tables(0).Rows.Count > 0 Then
            ' Pnl_data.Visible = True
            ReportViewer1.LocalReport.ReportPath = "Rpt_bulk_sahay.rdlc"
            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_Rpt_bulk_sahay", ds.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.Refresh()

            Dim ReportParameter1 As New ReportParameter("ReportParameter1", Session("htype").ToString)
            ReportViewer1.LocalReport.SetParameters(ReportParameter1)
            Dim ReportParameter2 As New ReportParameter("ReportParameter2", Session("itype").ToString)
            ReportViewer1.LocalReport.SetParameters(ReportParameter2)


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