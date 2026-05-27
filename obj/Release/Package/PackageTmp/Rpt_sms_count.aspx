<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Rpt_sms_count.aspx.vb" Inherits="CMScholarship.Rpt_sms_count" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="Pnl_data" runat="server" Height="300px" ScrollBars="Vertical" Visible="false">
        <div id="divDocVerification" runat="server">
            <fieldset style="width: 90%">
                <legend>-:Report:- </legend>
                <table width="100%" class="table" align="center">
                    <tr>
                        <td class="td-data">
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="217px" Width="778px">
                            </rsweb:ReportViewer>
                            <br />
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </asp:Panel>
</asp:Content>
