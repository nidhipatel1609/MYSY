<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_Appli_Lock_Btw_Datewise.aspx.vb" Inherits="CMScholarship.Rpt_Appli_Lock_Btw_Datewise" Culture = "en-GB" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
                    <asp:Label ID="Label1" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_sdate" runat="server" CausesValidation="True" ></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                </td>
                <td>
                    Select End date
                </td>
                      <td>
                    <asp:Label ID="Label2" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_edate" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_edate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                    

                        <asp:CompareValidator ID="CompareValidator2" ValidationGroup = "Date" ForeColor = "Red"
                         runat="server" ControlToValidate = "txt_edate" ControlToCompare = "txt_sdate" 
                         Operator = "GreaterThanEqual" Type = "Date" 
                        ErrorMessage="Start date must be less than End date." 
                        CultureInvariantValues="True" Display="Dynamic"></asp:CompareValidator>
                </td>
           

             
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="btn_Show" runat="server" Text="Show" Style="height: 26px"  ValidationGroup="Date"  Enabled="true"/>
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
