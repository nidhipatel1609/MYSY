<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Update_date.aspx.vb" Inherits="CMScholarship.Frm_Update_date" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Birth date Update-</legend>
            <asp:Panel ID="Panel_keybord" runat="server">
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
            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="Show" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Panel_date" runat="server" Visible="false">
        <fieldset style="width: 90%">
            <legend>-:Student Birth date Updated-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="grv_data" runat="server" BackColor="White" BorderColor="#3366CC"
                            BorderStyle="None" BorderWidth="1px" CellPadding="4">
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 25%;" id="odt">
                        Old Birth Date:
                    </td>
                    <td style="width: 25%;">
                        <asp:Label ID="lbl_dob" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="dt" >
                    <td align="right" style="width: 25%;">
                        New Birth Date:
                    </td>
                    <td style="width: 25%;">
                        <asp:TextBox ID="txt_dt" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_dt"
                            Format="dd/MM/yyyy">
                        </asp:CalendarExtender>
                        <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_dt"
                            WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                        </asp:TextBoxWatermarkExtender>
                    </td>
                </tr>
                <tr id="btn">
                    <td align="right" colspan="2" style="text-align: center;">
                        <asp:Button ID="btn_ok0" runat="server" Style="text-align: center" Text="Update Date" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
