<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_datewise_kcg.aspx.vb" Inherits="CMScholarship.Rpt_datewise_kcg" Culture = "en-GB" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
  
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset style="width: 90%">
        <legend>-:Date Wise Lock Application Report:-</legend>
        <table align="center">
            <tr>
                <td>
                    Select start date
                </td>
                <td>
                    <asp:TextBox ID="txt_sdate" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_sdate"
                        ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="Date"></asp:RequiredFieldValidator>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                </td>
                <td>
                    Select End date
                </td>
                <td>
                    <asp:TextBox ID="txt_edate" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_edate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_edate"
                        ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="Date"></asp:RequiredFieldValidator>
                    <%--Format="yyyy-MM-dd"--%>
                    <asp:CompareValidator ID="CompareValidator2" ValidationGroup="Date" ForeColor="Red"
                        runat="server" ControlToValidate="txt_edate" ControlToCompare="txt_sdate" Operator="GreaterThanEqual"
                        Type="Date" ErrorMessage="Start date must be less than End date." CultureInvariantValues="True"
                        Display="Dynamic"></asp:CompareValidator>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="right">
                    &nbsp; Select Application
                </td>
                <td colspan="2" align="left">
                    <asp:RadioButtonList ID="rbl_apptype" runat="server" RepeatDirection="Horizontal"
                        Style="height: 26px;">
                        <asp:ListItem Text="Fresh" Selected="True" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Renew" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="btn_Show" runat="server" Text="Show" Style="height: 26px" ValidationGroup="Date"
                        Enabled="true" />
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset style="width: 90%">
        <asp:Panel ID="Pnl_data" runat="server" Visible="false">
            <legend>-:Show Data:-</legend>
        </asp:Panel>
    </fieldset>
</asp:Content>
