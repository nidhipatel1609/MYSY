<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Reset_Passwrd.aspx.vb" Inherits="CMScholarship.Frm_Reset_Passwrd" EnableViewStateMac="true" ViewStateEncryptionMode ="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset style="width: 90%">
        <legend>-: Password Reset:- </legend>
        <table id="Table1" runat="server" class="Login" cellpadding="2" cellspacing="2" align="center">
       
            <tr>
                <td align="right">
                    Board
                </td>
                <td>
                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown" Width="95%">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                        <td align="right">
                            Standard
                        </td>
                        <td>
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" 
                                RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H">12th(HSC)</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
            <tr>
                <td align="right">
                    Stream
                </td>
                <td>
                    <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                        <asp:ListItem Value="1">Science</asp:ListItem>
                        <asp:ListItem Value="2">General</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td align="right">
                    12th Passing Year
                </td>
                <td>
                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown"
                        Width="95%">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="right">
                    SeatNo
                </td>
                <td>
                    <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: center">
                    <asp:Button ID="btn_ResetPwd" runat="server" Style="text-align: center" Text="Reset Password" />
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:Panel ID="pnl_confirm" runat="server" Visible="false">
        <fieldset style="width: 90%">
            <legend>-: Confirm Details:- </legend>
            <table id="Table2" runat="server" class="Login" cellpadding="2" cellspacing="2"  
                align="center">
                <tr>
                    <td align="right">
                        Student Name:
                    </td>
                    <td>
                        <asp:Label ID="lbl_name" runat="server" Text="Label" style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Birth Date:
                    </td>
                    <td>
                        <asp:Label ID="lbl_dob" runat="server" Text="Label" style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Button ID="btn_confirm" runat="server" Style="text-align: center" 
                            Text="Confirm" />
                        <asp:Button ID="btn_cancel" runat="server" Style="text-align: center" Text="cancel" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
