<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_datewise_hod_lock.aspx.vb" Inherits="CMScholarship.Rpt_datewise_hod_lock"
    Culture="en-GB" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            height: 32px;
        }
        .style17
        {
            height: 30px;
        }
        .style18
        {
            width: 290px;
        }
        .style19
        {
            height: 30px;
            width: 290px;
        }
        .style20
        {
            height: 32px;
            width: 290px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset style="width: 90%">
        <legend>-:Date Wise Lock Application Report:-</legend>
        <table align="center">
            <tr>
                <td align="left" class="style18">
              &nbsp;1:
              Select application with sahay:
                </td>
                <td align="left">
                    &nbsp;
                    <asp:RadioButtonList ID="rbl_sahay" runat="server" Height="20px" RepeatDirection="Horizontal"
                        Width="393px">
                        <asp:ListItem Text="Greater-than zero" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Zero" Value="1"></asp:ListItem>
                        <asp:ListItem Text="All" Value="2"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr runat="server" >
                <td align="left" class="style19">
                    2:
                    Select application</td>
                <td align="left" class="style17">
                    <asp:RadioButtonList ID="rbl_date" runat="server" Height="20px" RepeatDirection="Horizontal"
                        Width="393px" AutoPostBack="True">
                        
                        <asp:ListItem Text="Datewise" Value="dw"></asp:ListItem>
                        <asp:ListItem Text="All" Value="all"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr runat="server" id="rw_sd" visible="false">
                <td align="right" class="style18">
                    Select start date
                </td>
                <td align="left">
                    <asp:TextBox ID="txt_sdate" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_sdate"
                        ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="Date"></asp:RequiredFieldValidator>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                </td>
            </tr>
            <tr runat="server" id="rw_ed" visible="false">
                <td align="right" class="style20">
                    Select End date
                </td>
                <td align="left" class="style16">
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
                <td colspan="2" align="center">
                    <asp:Button ID="btn_Show" runat="server" Text="Show" Style="height: 26px" ValidationGroup="Date"
                        Enabled="true" />
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset style="width: 90%">
        <asp:Panel ID="Pnl_data" runat="server" Visible="false">
            <legend>-:Show Data:-</legend>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="80%" Font-Names="Verdana"
                Font-Size="8pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                WaitMessageFont-Size="14pt">
            </rsweb:ReportViewer>
        </asp:Panel>
    </fieldset>
</asp:Content>
