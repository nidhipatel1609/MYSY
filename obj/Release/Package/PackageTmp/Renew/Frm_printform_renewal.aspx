<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/renewalmaster.Master" CodeBehind="Frm_printform_renewal.aspx.vb" Inherits="CMScholarship.Frm_printform_renewal" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server">
</rsweb:ReportViewer>
    <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" 
        SelectMethod="GetData" 
        TypeName="CMScholarship.CMScholarshipDataSetTableAdapters.RPT_PrintApplForm_ATableAdapter">
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" 
        SelectMethod="GetData" 
        TypeName="CMScholarship.DS_PrintReportTableAdapters.Vw_PrintFormTableAdapter">
    </asp:ObjectDataSource>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" 
    SelectMethod="GetData" 
    TypeName="CMScholarship.DS_PrintFormTableAdapters.Vw_PrintFormTableAdapter">
</asp:ObjectDataSource>


</asp:Content>
