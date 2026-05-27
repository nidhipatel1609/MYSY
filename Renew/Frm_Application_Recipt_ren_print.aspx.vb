Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO


Public Class Frm_Application_Recipt_ren_print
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
        bind()
    End Sub

    Public Sub Bind()
        Try
            '============================
            ' 1. Get Student ID
            '============================
            Dim studentId As String = TryCast(Session("StudentId"), String)
            If String.IsNullOrEmpty(studentId) Then Exit Sub

            '============================
            ' 2. Load Remaining Years
            '============================
            ds4 = objdl.Loadyr(studentId, "A_Get_Rmain_Yr")
            'If ds4.Tables.Count = 0 OrElse ds4.Tables(0).Rows.Count = 0 Then Exit Sub

            '' Add formatted YearData column if not exists
            'If Not ds4.Tables(0).Columns.Contains("yeardata") Then
            '    ds4.Tables(0).Columns.Add("yeardata", GetType(String))
            'End If
            'For Each row As DataRow In ds4.Tables(0).Rows
            '    row("yeardata") = "for " & row("byear").ToString() &
            '                  " (Year-" & row("ID").ToString() & ")"
            'Next
            'Dim rdsYear As New ReportDataSource("DataSet2", ds4.Tables(0))

            '============================
            ' 3. Get Renewal Year Difference
            '============================
            Dim renewalDiff As Integer = Convert.ToInt32(objdl.get_renew_year_diff(studentId))

            '============================
            ' 4. Get SSO User Info for Renewal
            '============================
            Dim dsSSO As DataSet = objdl.get_ssodata_for_print_ren(studentId, renewalDiff)
            If dsSSO.Tables.Count = 0 OrElse dsSSO.Tables(0).Rows.Count = 0 Then Exit Sub

            ' Optional: You can use these if you want
            Dim ssoOfficeName As String = dsSSO.Tables(0).Rows(0)("Office_Name").ToString()
            Dim ssoUserName As String = dsSSO.Tables(0).Rows(0)("Full_name").ToString()

            Dim objUserInfo As New ReportDataSource("DataSet1", dsSSO.Tables(0))

            '============================
            ' 5. Execute Stored Procedures
            '============================
            Dim obj As New DBmanager
            Dim sqlparam As New SqlParameter("@StudentId", studentId)
            Dim sqlparam1() As SqlParameter = {
            New SqlParameter("@StudentId", studentId),
            New SqlParameter("@renewalid", renewalDiff)
        }

            Dim dsAppl As DataSet = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)
            Dim dsMainYr As DataSet = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
            Dim dsRenewYearData As DataSet = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)

            ' Validate renewal year data
            If dsRenewYearData.Tables.Count = 0 OrElse dsRenewYearData.Tables(0).Rows.Count = 0 Then Exit Sub
            If dsRenewYearData.Tables(0).Rows(0)("DocVerfyLocked").ToString() <> "Y" Then Exit Sub

            '============================
            ' 6. Configure ReportViewer
            '============================
            With ReportViewer1
                .ShowParameterPrompts = False
                .ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
                .SizeToReportContent = True
                .ShowRefreshButton = True
                .ShowToolBar = True
                .ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
            End With

            '============================
            ' 7. Load Main Report
            '============================
            Dim mainAssembly As Assembly = Assembly.GetExecutingAssembly()
            Using mainReport As New StreamReader(mainAssembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt_renew.rdlc"))
                ReportViewer1.LocalReport.DataSources.Clear()
                ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
            End Using

            '============================
            ' 8. Add Data Sources
            '============================
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("DS_ApplReceipt", dsAppl.Tables(0)))
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("DS_PrintRenewReport", dsRenewYearData.Tables(0)))
            ReportViewer1.LocalReport.DataSources.Add(objUserInfo)
            'ReportViewer1.LocalReport.DataSources.Add(rdsYear)

            '============================
            ' 9. Load Subreport (Barcode)
            '============================
            Using subReport As New StreamReader(mainAssembly.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
                ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport)
            End Using
            AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
            Session("AttachmentDS") = "SP_Barcode"

            '============================
            ' 10. Render to PDF and Send
            '============================
            Dim mimeType As String = "", encoding As String = "", extension As String = ""
            Dim streamIds As String() = Nothing
            Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
            Dim deviceInfo As String = "<DeviceInfo><SimplePageHeaders>True</SimplePageHeaders></DeviceInfo>"

            Dim bytes As Byte() = ReportViewer1.LocalReport.Render("PDF", deviceInfo, mimeType, encoding, extension, streamIds, warnings)

            Response.Clear()
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-disposition", "filename=Report1.pdf")
            Response.OutputStream.Write(bytes, 0, bytes.Length)
            Response.OutputStream.Flush()
            Response.OutputStream.Close()
            Response.Flush()
            Response.Close()

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alertErr", $"alert('Error: {ex.Message}');", True)
        End Try
    End Sub
    'Public Sub bind()
    '    Dim StudentId As String
    '    StudentId =

    '    Try
    '        Session("Office_Guj") = "Nirma University"
    '     "1H114B700079"
    '     ssoadd = Session("Office_Guj")

    '    ============================================

    '    stid = Session("StudentId")
    '        ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")

    '        yeardata = "for " + ds4.Tables(0).Rows(0)("byear").ToString() + " (Year-" + ds4.Tables(0).Rows(0)("ID").ToString() + ")"


    '        Try
    '            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

    '            Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()


    '            ReportViewer1.ShowParameterPrompts = False
    '            ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
    '            ReportViewer1.SizeToReportContent = True
    '            ReportViewer1.ShowRefreshButton = True
    '            ReportViewer1.ShowToolBar = True
    '            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

    '            Dim obj As New DBmanager
    '            Dim ds As New DataSet
    '            Dim sqlparam As SqlParameter
    '            Dim sqlparam1(1) As SqlParameter
    '            Dim sso_uname As String
    '            Dim sso_oname As String


    '            dss = objdl.get_ssodata_for_print_ren(stid, retdiff)




    '            sso_oname = dss.Tables(0).Rows(0)("Office_Name").ToString()
    '            sso_uname = dss.Tables(0).Rows(0)("Full_name").ToString()


    '            Dim objuserinfo As New ReportDataSource("DataSet1", dss.Tables(0))

    '            sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
    '            sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
    '            sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
    '            ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)
    '            ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
    '            ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
    '            ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
    '            ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)
    '            ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
    '            If ds2.Tables(0).Rows.Count > 0 Then
    '                lock = ds2.Tables(0).Rows(0)("DocVerfyLocked").ToString()
    '                If lock = "Y" Then
    '                    Dim _Massembly As Assembly
    '                    _Massembly = Assembly.GetExecutingAssembly()
    '                    Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt_renew.rdlc"))


    '                    ReportViewer1.LocalReport.DataSources.Clear()
    '                    ReportViewer1.LocalReport.LoadReportDefinition(mainReport)


    '                    Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))
    '                    Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
    '                    Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
    '                    Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
    '                    Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
    '                    ReportViewer1.LocalReport.DataSources.Add(objreportdata)
    '                    ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
    '                    ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
    '                    ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
    '                    ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
    '                    Dim parameters As New List(Of ReportParameter)
    '                    parameters.Add(New ReportParameter("ReportParameter1", yeardata))
    '                    parameters.Add(New ReportParameter("ReportParameter2", sso_oname))
    '                    parameters.Add(New ReportParameter("ReportParameter3", sso_uname))

    '                    Dim paramList As New List(Of ReportParameter) From {
    '            New ReportParameter("ReportParameter1", yeardata),
    '            New ReportParameter("ReportParameter2", sso_oname),
    '            New ReportParameter("ReportParameter3", sso_uname)
    '        }
    '                    ReportViewer1.LocalReport.SetParameters(paramList)


    '                    Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
    '                    ReportViewer1.LocalReport.SetParameters(reportparametre)
    '                    Dim reportparametre2 As New ReportParameter("ReportParameter2", sso_oname)
    '                    ReportViewer1.LocalReport.SetParameters(reportparametre2)
    '                    Dim reportparametre3 As New ReportParameter("ReportParameter3", sso_uname)
    '                    ReportViewer1.LocalReport.SetParameters(reportparametre3)
    '                    Dim _Sassembly1 As Assembly
    '                    _Sassembly1 = Assembly.GetExecutingAssembly()
    '                    Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
    '                    ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
    '                    AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
    '                    Session("AttachmentDS") = "SP_Barcode"

    '            ------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

    '            Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
    '                    Dim streamids As String() = Nothing
    '                    Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
    '                    Dim format As String = "PDF"

    '                    deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
    '                    Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
    '                    Response.Clear()

    '                    If format = "PDF" Then
    '                        Response.ContentType = "application/pdf"
    '                        Response.AddHeader("Content-disposition", "filename=Report1.pdf")
    '                    ElseIf format = "Excel" Then
    '                        Response.ContentType = "application/excel"
    '                        Response.AddHeader("Content-disposition", "filename=Report.xls")
    '                    End If

    '                    Response.OutputStream.Write(bytes, 0, bytes.Length)
    '                    Response.OutputStream.Flush()
    '                    Response.OutputStream.Close()
    '                    Response.Flush()
    '                    Response.Close()

    '                    ReportViewer1.LocalReport.Refresh()
    '             Catch ex As Exception
    '            Throw ex

    '        Finally
    '            con.Close()

    '        End Try
    '        Else
    '        objdl.VBShowMess("Verification is not locked!!")
    '        End If


    '        End If
    '        Below one line code Is working'
    '        ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

    '        Dim reportDSDetail As ReportDataSource
    '        reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
    '        ' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

    '        ReportViewer1.LocalReport.DataSources.Clear()
    '        ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

    '    ------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'


    'End Sub


    Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
        Dim dsBarcode = New DataSet
        dsBarcode.Tables.Add("Barcode")
        dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
        dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
        Dim drEntryPage As DataRow
        drEntryPage = dsBarcode.Tables("Barcode").NewRow()
        Dim temp As String

        temp = Barcode

        Dim sImage As System.Drawing.Image

        sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
        Dim ms = New System.IO.MemoryStream()
        sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
        drEntryPage("Barcode") = ms.ToArray()
        drEntryPage("ApplicationNo") = "Student ID : " & temp
        dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
        Return dsBarcode
    End Function

    Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(Session("StudentId")).Tables("Barcode")))
    End Sub





End Class