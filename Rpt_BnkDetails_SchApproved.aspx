<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_BnkDetails_SchApproved.aspx.vb" Inherits="CMScholarship.Rpt_BnkDetails_SchApproved" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_BankAC_SchApprvd" runat="server">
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
                    <td>
                    </td>
                    <td align="left">
                        <asp:Button ID="btn_show_Data" runat="server" Text="Show" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Pnl_data_SchApprvd" runat="server" Visible="false" 
        ScrollBars="both" Height="25%">
        <fieldset style="width: 90%">
            <legend>-:Show Data :-</legend>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server"  Font-Names="Verdana"
                Font-Size="8pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                WaitMessageFont-Size="14pt" SizeToReportContent="True" 
                ToolTip="Student Details whose details has been sent to Bank" Width="840px">
            </rsweb:ReportViewer>
        </fieldset>
    </asp:Panel>
</asp:Content>
