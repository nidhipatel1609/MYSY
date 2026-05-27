<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_Appli_Lock_Datewise.aspx.vb" Inherits="CMScholarship.Rpt_Appli_Lock_Datewise"
    Culture="en-GB" %>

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
                    Select date
                </td>
                  <td>
                    <asp:Label ID="Label1" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_date" runat="server"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_date"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                </td>
              
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btn_Show" runat="server" Text="Show" Style="height: 26px" />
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
                <LocalReport ReportPath="RPT_Application_Lock.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DS_App_lock" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.DS_app_lockTableAdapters.Y_RPT_Application_LockTableAdapter">
            </asp:ObjectDataSource>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server"></asp:SqlDataSource>
        </asp:Panel>
    </fieldset>
</asp:Content>
