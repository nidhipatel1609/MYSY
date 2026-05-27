Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class frm_print_verification_renew
    Inherits System.Web.UI.Page
    Dim ds, ds1, ds2, ds4, dss As New DataSet
    Dim retdiff, stid, renid As Integer
    Dim yeardata As String
    Dim objdl As New Registration_DB

    '--- Added 03/AUG/2015 -----
    Private Sub frm_Print_verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
    End Sub
    '--- Added 03/AUG/2015 -----

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        bind()
    End Sub
    Public Sub bind()
        Dim StudentId As String
        StudentId = Session("StudentId")
        Session("StudentId") = Session("StudentId")
        'Try
        ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")

        If ds4.Tables(0).Rows.Count = 0 Then
            objdl.VBShowMess("Please insert valid student information..")
            Exit Sub

        End If
        yeardata = ds4.Tables(0).Rows(0)("ID").ToString() + " (" + ds4.Tables(0).Rows(0)("byear").ToString() + ")"


        'Try
        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

        Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()


        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

        Dim obj As New DBmanager
        ' Dim ds As New DataSet
        Dim sqlparam As SqlParameter
        Dim sqlparam1(1) As SqlParameter
        sqlparam = New SqlParameter("@StudentId", StudentId)

        sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
        sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
        sqlparam1(1) = New SqlParameter("@renewalid", retdiff)

        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_Appln_Verification_Sheet_A", sqlparam)
        ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)
        Dim sso_uname As String
        Dim sso_oname As String
        dss = objdl.get_ssodata_for_print_ren(StudentId, retdiff)




        sso_oname = dss.Tables(0).Rows(0)("Office_Name").ToString()
        sso_uname = dss.Tables(0).Rows(0)("Full_name").ToString()



        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'




        Dim _Massembly As Assembly
        _Massembly = Assembly.GetExecutingAssembly()
        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Appln_Verification_Sheet_renew.rdlc"))
        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
        Dim objreportdata As New ReportDataSource("DS_Appln_Verification", ds.Tables(0))
        Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
        ReportViewer1.LocalReport.DataSources.Add(objreportdata)
        ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
        Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
        ReportViewer1.LocalReport.SetParameters(reportparametre)
        Dim reportparametre2 As New ReportParameter("ReportParameter2", sso_oname)
        ReportViewer1.LocalReport.SetParameters(reportparametre2)
        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

        Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
        Dim streamids As String() = Nothing
        Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
        Dim format As String = "PDF"

        deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
        Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
        Response.Clear()

        If format = "PDF" Then
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-disposition", "filename=Report1.pdf")
            'ElseIf format = "Excel" Then
            '    Response.ContentType = "application/excel"
            '    Response.AddHeader("Content-disposition", "filename=Report.xls")
        End If

        Response.OutputStream.Write(bytes, 0, bytes.Length)
        Response.OutputStream.Flush()
        Response.OutputStream.Close()
        Response.Flush()
        Response.Close()

        ReportViewer1.LocalReport.Refresh()
        ' Catch ex As Exception
        ' Throw ex

        '  Finally
        'con.Close()

        ' End Try
        '--------------------31/May/2014--------------------------'
    End Sub
End Class