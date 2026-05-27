<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_comm_total.aspx.vb" Inherits="CMScholarship.Rpt_comm_total" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_data" runat="server" Visible="false">
        <fieldset >
            <table>
                <tr>
                    <td align="right">
                        Scholarship Year:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                    <td align="right">
                        Renewal:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <legend>-:Show Data:-</legend>
            <%--   <meta http-equiv="refresh" content="60" />--%>
            <table>
                <tr>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt" 
                            WaitMessageFont-Size="14pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                            Height="100%">
                            <LocalReport ReportPath="Rpt_Total_Application.rdlc">
                                <DataSources>
                                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="Total_Application" />
                                    <rsweb:ReportDataSource DataSourceId="Y_summary_Application" Name="DS_Applcation_summary" />
                                </DataSources>
                            </LocalReport>
                        </rsweb:ReportViewer>
                    </td>
                </tr>
            </table>
            <br />
            <%--<asp:Label ID="lbl_count" runat="server"
                Width="200px" ForeColor="#CC3300" style="font-weight: 700"></asp:Label>--%>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.total_Appli_countTableAdapters.Y_Bank_infoDeleteTableAdapter">
            </asp:ObjectDataSource>
        </fieldset>
    </asp:Panel>
</asp:Content>
