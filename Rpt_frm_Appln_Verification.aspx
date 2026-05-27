<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Rpt_frm_Appln_Verification.aspx.vb"
    MasterPageFile="~/Admin.Master" Inherits="CMScholarship.Rpt_frm_Appln_Verification" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Pnl_login" runat="server">
            <fieldset style="width: 90%">
                <legend>-:Student Parameters for Physical Verification:-</legend>
                <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="right" style="width: 25%;">
                            Select Hardware
                        </td>
                        <td style="width: 25%;">
                            <asp:RadioButtonList ID="rbl_hrd" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left">
                                <asp:ListItem Value="1"  Selected="True">Keyboard</asp:ListItem>
                                <asp:ListItem Value="2">Barcode Reader</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="Panel_keybord" runat="server" >
                    <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="center"
                        width="90%">
                        <tr>
                            <td align="right" style="width: 25%;">
                                Board
                            </td>
                            <td style="width: 25%;">
                                <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                    ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                &nbsp;HSC&nbsp; Stream
                            </td>
                            <td align="left">
                                <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                    TextAlign="Left">
                                    <asp:ListItem Value="1">Science</asp:ListItem>
                                    <asp:ListItem Value="2">General</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="width: 25%;">
                                Passing Year
                            </td>
                            <td style="width: 25%;">
                                <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                    ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                HSC Seat No
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                    ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" id="std" visible="false">
                                Standard
                            </td>
                            <td id="std1" visible="false">
                                <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                    <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnl_barcode" runat="server" Visible="false">
                    <table id="Table4" runat="server" cellpadding="2" cellspacing="2" align="center"
                        width="90%">
                        <tr>
                            <td align="right" style="width: 25%;">
                                Student Details
                            </td>
                            <td style="width: 25%;">
                                <asp:TextBox ID="txt_stid" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="Ok" />
                            <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </asp:Panel>
    </div>
</asp:Content>
