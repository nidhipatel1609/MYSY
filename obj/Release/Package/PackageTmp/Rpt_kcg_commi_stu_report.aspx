<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_kcg_commi_stu_report.aspx.vb" Inherits="CMScholarship.Rpt_kcg_commi_stu_report" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: auto">
        <table>
            <tr>
                <td>
                    Scholarship Year:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
        <asp:Panel ID="Panel1" runat="server"  ScrollBars="Auto"  height="500px" width="900px">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Style="margin-bottom: 0px"
                Width="928px">
            </rsweb:ReportViewer>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
        </asp:Panel>
    </div>
</asp:Content>
