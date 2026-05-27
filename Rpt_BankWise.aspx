<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_BankWise.aspx.vb" Inherits="CMScholarship.Rpt_BankWise" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_BankAC" runat="server">
        <fieldset style="width: 90%">
            <legend>-: Candidate's Bank A/C Information:- </legend>
            <table width="100%" class="table">
                <tr>
                    <td class="td-label" align="right">
                        <asp:Label ID="Label7" runat="server" Text="Select Bank"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="center" class="td-label" colspan="2">
                        <asp:Button ID="btn_show" runat="server" Text="Show" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Pnl_data" runat="server" Visible="false">
        <fieldset style="width: 90%">
            <legend>-:Show Data:-</legend>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Font-Names="Verdana"
                Font-Size="8pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                WaitMessageFont-Size="14pt">
            </rsweb:ReportViewer>
        </fieldset>
    </asp:Panel>
</asp:Content>
