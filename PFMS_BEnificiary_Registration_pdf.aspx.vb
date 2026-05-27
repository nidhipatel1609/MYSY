Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class PFMS_BEnificiary_Registration_pdf
    Inherits System.Web.UI.Page
    Dim ds, ds1, ds3, ds2, ds5, ds4, dss As New DataSet
    Dim message, stid As String
    Dim retdiff, renid As Integer
    Dim yeardata, ssoadd As String
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim lock As String
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 119094
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'Session("StudentId") = "1H114B700639"
        'Session("Office_Eng") = "Dharamsinh Desai University"
        'Session("FullName") = "Aashish Desai"

        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' bind()
    End Sub
    'Public Sub bind()





    '    ReportViewer1.ShowParameterPrompts = False
    '    ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
    '    ReportViewer1.SizeToReportContent = True
    '    ReportViewer1.ShowRefreshButton = True
    '    ReportViewer1.ShowToolBar = True
    '    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

    '    Dim obj As New DBmanager
    '    ' Dim ds As New DataSet
    '    Dim sqlparam As SqlParameter
    '    Dim sqlparam1(1) As SqlParameter
    '    Dim sso_uname As String
    '    Dim sso_oname As String


    '    dss = objdl.get_ssodata_for_print_ren(stid, retdiff)




    '    sso_oname = dss.Tables(0).Rows(0)("Office_Name").ToString()
    '    sso_uname = dss.Tables(0).Rows(0)("Full_name").ToString()




    '    sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
    '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)
    '    ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
    '    '  ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
    '    ' ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
    '    ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)
    '    'ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
    '    If ds2.Tables(0).Rows.Count > 0 Then
    '        Lock = ds2.Tables(0).Rows(0)("DocVerfyLocked").ToString()
    '        If lock = "Y" Then
    '            Dim _Massembly As Assembly
    '            _Massembly = Assembly.GetExecutingAssembly()
    '            Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt_renew.rdlc"))
    '            ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
    '            Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))
    '            '    Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
    '            Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
    '            Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
    '            ' Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
    '            '  ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
    '            Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre)
    '            Dim reportparametre2 As New ReportParameter("ReportParameter2", sso_oname)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre2)
    '            Dim reportparametre3 As New ReportParameter("ReportParameter3", sso_uname)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre3)
    '            Dim _Sassembly1 As Assembly
    '            _Sassembly1 = Assembly.GetExecutingAssembly()
    '            Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
    '            ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
    '            AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
    '            Session("AttachmentDS") = "SP_Barcode"

    '            '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

    '            Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
    '            Dim streamids As String() = Nothing
    '            Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
    '            Dim format As String = "PDF"

    '            deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
    '            Dim bytes As Byte() = ReportViewer1.LocalReport.Render(Format, DeviceInfo, mimeType, Encoding, extension, streamids, warnings)
    '            Response.Clear()

    '            If format = "PDF" Then
    '                Response.ContentType = "application/pdf"
    '                Response.AddHeader("Content-disposition", "filename=Report1.pdf")
    '                'ElseIf format = "Excel" Then
    '                '    Response.ContentType = "application/excel"
    '                '    Response.AddHeader("Content-disposition", "filename=Report.xls")
    '            End If

    '            Response.OutputStream.Write(bytes, 0, bytes.Length)
    '            Response.OutputStream.Flush()
    '            Response.OutputStream.Close()
    '            Response.Flush()
    '            Response.Close()

    '            ReportViewer1.LocalReport.Refresh()
    '            ' Catch ex As Exception
    '            ' Throw ex

    '            '  Finally
    '            'con.Close()

    '            ' End Try
    '        Else
    '            objdl.VBShowMess("Verification is not locked!!")
    '        End If


    '    End If
    '    'Below one line code is working'
    '    'ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

    '    'Dim reportDSDetail As ReportDataSource
    '    'reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
    '    '' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

    '    'ReportViewer1.LocalReport.DataSources.Clear()
    '    'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

    '    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'


    'End Sub

End Class