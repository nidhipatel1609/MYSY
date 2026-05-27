Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class Rpt_BankWise
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Private Sub Rpt_BankWise_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack = False Then
            BindBank()
        End If
    End Sub
    Private Sub BindBank()
        DDLBank.DataSource = objdl.get_Bank()
        DDLBank.DataTextField = "Bank_NM"
        DDLBank.DataValueField = "Bank_CD"
        DDLBank.DataBind()
        DDLBank.Items.Insert(0, "---Select---")
    End Sub

    Protected Sub btn_show_Click(sender As Object, e As EventArgs) Handles btn_show.Click
        bind()
    End Sub
    Public Sub bind()
        If DDLBank.SelectedValue = "---Select---" Then
            objdl.VBShowMess("Please select Bank.")
            Pnl_data.Visible = False
            Exit Sub

        End If
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        Dim sqlparam(0) As SqlParameter


        sqlparam(0) = New SqlParameter("@Bank_CD", DDLBank.SelectedValue)


        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_Bankwise", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            ReportViewer1.LocalReport.ReportPath = "Rpt_Bank_wise.rdlc"

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("DS_Bank_Wise", ds_record.Tables(0))

            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)



            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            objdl.VBShowMess("No Record founds for this bank.")
        End If
    End Sub

    Protected Sub DDLBank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBank.SelectedIndexChanged
        bind()
    End Sub
End Class