<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Application_Receipt_ren.aspx.vb" Inherits="CMScholarship.Frm_Application_Receipt_ren" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="../Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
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
                            <asp:ListItem Value="1">Keyboard</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">Barcode Reader</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left"
                    width="100%">

                    <tr>
                    
                    
                    <td align="right" id="std" visible="true" class="style17">
                            Standard
                        </td>
                        <td id="std1" visible="true"  width="26%">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" 
                                RepeatDirection="Horizontal" Width="261px">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D" >DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    
                    <td align="right" runat="server" id="td_s1"  >
                            &nbsp;&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2"  >
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left"  width="70%">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>



                    <tr>
                        <td align="right" class="style17">
                            Board
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>

                        <td align="right" style="width: 25%;">
                            Passing Year
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>



                        
                    </tr>
                    <tr>
                      <td class="style17"></td>
                        <td align="right">
                            Seat No
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" 
                                ControlToValidate="txt_seatno" ErrorMessage="Enter Your SeatNo" 
                                Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                 <%--   <tr>
                        
                    </tr>--%>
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
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server">
    </rsweb:ReportViewer>
</asp:Content>
