<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="PFMS_Print_Batch_Generated_data.aspx.vb" Inherits="CMScholarship.PFMS_Print_Batch_Generated_data" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       <asp:ScriptManager ID="ScriptManager1" runat="server">
               
    </asp:ScriptManager>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server">
        </rsweb:ReportViewer>



</asp:Content>
