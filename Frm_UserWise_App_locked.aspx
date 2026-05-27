<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_UserWise_App_locked.aspx.vb" Inherits="CMScholarship.Frm_UserWise_App_locked"
    ViewStateEncryptionMode="Always" EnableViewStateMac="true" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 18px;
        }
        .style17
        {
            width: 391px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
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

                        <tr>
            <td>
            District:
            </td>
            <td>
                <asp:DropDownList ID="ddl_dist" runat="server" AutoPostBack="True">

                </asp:DropDownList>
            </td>
            </tr>


            </table>
    <asp:Panel ID="Pnl_data" runat="server" Visible="false" ScrollBars="Auto">
        <legend>-:Show Data:-</legend>
           
        <table align="center" width="100%">
            <tr>
                <td Height="10%" class="style16">
                </td>
                <td Height="80%" class="style17">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="238%">
                    </rsweb:ReportViewer>
                </td>
                <td Height="10%">
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
