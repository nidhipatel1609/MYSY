Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing



Public Class frm_stu_reg_list_sub
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2, schyr, stat, commi, apptype As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack = True Then
            bind()
        End If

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
        schyr = Convert.ToInt32(Session("sch_yr"))
        stat = Convert.ToInt32(Session("stat"))
        commi = Convert.ToInt32(Session("commi"))
        apptype = Convert.ToInt32(Session("apptype"))

        Dim sqlparam(3) As SqlParameter


        sqlparam(0) = New SqlParameter("@panrej", stat)
        sqlparam(1) = New SqlParameter("@commid", commi)
        sqlparam(2) = New SqlParameter("@sch_year", schyr)
        sqlparam(3) = New SqlParameter("@appid", apptype)
        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_get_Pen_rej_students", sqlparam)

        If ds_record.Tables(0).Rows.Count > 0 Then
            ' Pnl_data.Visible = True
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
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('No Record found.');window.location='frm_stu_reg_list.aspx';", True)
            'objdl.VBShowMess("No Record found.")
            'Response.Redirect("frm_stu_reg_list.aspx")
        End If
    End Sub
End Class