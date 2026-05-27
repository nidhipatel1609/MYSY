<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_Ren_entry.aspx.vb" Inherits="CMScholarship.Frm_Ren_entry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style17
        {
            width: 8%;
        }
    </style>
    <script type="text/javascript">


        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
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
                <tr runat ="server" id ="rw_ren" visible ="true" >
                    <td align="right" style="width: 25%;">
                        Select Renewal 
                    </td>
                    <td style="width: 25%;"  >
                        <asp:dropdownlist ID="ddl_ren" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                             <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:dropdownlist>
                    </td>
                </tr>

            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="100%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style17">
                            Standard
                        </td>
                        <td id="std1" visible="true" width="26%">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1">
                            &nbsp;&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2">
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left" Width="70%">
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
                        <td class="style17">
                        </td>
                        <td align="right">
                            Seat No
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td>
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
            <table id="Table5" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
<%--                <tr>
                    <td align="right" style="width: 50%;">
                        Mobile Number
                        <asp:TextBox ID="txt_mob" runat="server" MaxLength="10" onkeypress="return isNumberKey(event)"></asp:TextBox>
                    </td>
                    <td>
                    Admission Year
                    <asp:DropDownList ID="ddl_adm_year" runat="server" CssClass="dropdown" Width="61%">
                        <asp:ListItem Value="2015">2015</asp:ListItem>
                           <asp:ListItem Value="2015">2015</asp:ListItem>
                              <asp:ListItem Value="2015">2015</asp:ListItem>


                    </asp:DropDownList>
                    </td>
                </tr>--%>
              
                <tr>
                    <td>
                    </td>
                    <td style="width: 50%;">
                        <asp:Button ID="btn_ok" runat="server" BackColor="#561420" 
                            BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                            Style="text-align: center" Text="GET Student Details" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
