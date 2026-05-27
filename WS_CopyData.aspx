<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="WS_CopyData.aspx.vb" Inherits="CMScholarship.WebForm1" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
                        Select Record:
                    </td>
                    <td class="td-data">
                        <asp:RadioButtonList ID="Rbl_record" runat="server" RepeatDirection="Horizontal"
                            AutoPostBack="True">
                            <asp:ListItem Value="1">Match Record</asp:ListItem>
                            <asp:ListItem Value="2">Not Match Record</asp:ListItem>
                        </asp:RadioButtonList>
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
