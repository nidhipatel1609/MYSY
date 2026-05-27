<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_aad_ver.aspx.vb" Inherits="CMScholarship.Frm_aad_ver" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style17
        {
            width: 8%;
        }
        .style18
        {
            width: 26%;
            margin-left: 80px;
            height: 34px;
        }
        .style19
        {
            width: 26%;
        }
        .style20
        {
            width: 389px;
        }
        .style21
        {
            height: 34px;
        }
        .style22
        {
            width: 389px;
            height: 34px;
        }
        .style23
        {
            width: 60%;
            height: 34px;
            margin-left: 80px;
        }
    </style>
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
            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div id="divStudentDetails" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Candidate Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td colspan="4" align="right">
                        <strong>Application Print Id:</strong>
                        <asp:Label ID="lbl_print" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                        Name
                    </td>
                    <td width="55%">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lbl_mobile" runat="server" Text="Mobile"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Address:
                    </td>
                    <td>
                        <asp:Label ID="lbl_add" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Aadhar Number:
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_aadhar" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="divDocVerification" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Uidi Verification Details:- </legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td colspan="4" align="right">
                        <asp:Image ID="Image1" runat="server"></asp:Image>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="style21">
                        Aadhar Number:
                    </td>
                    <td class="style18">
                        <asp:TextBox ID="txt_Aaadh" runat="server"></asp:TextBox>
                    </td>
                    <td align="left" class="style22">
                        <asp:Label ID="Label9" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="style23">
                        <asp:TextBox ID="txt_dob" runat="server"></asp:TextBox>
                          <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_dob"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                        Name
                    </td>
                    <td class="style19">
                        <asp:TextBox ID="txt_fullname" runat="server"></asp:TextBox>
                    </td>
                    <td align="left" class="style20">
                        <asp:Label ID="Label6" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:DropDownList ID="ddlGender" runat="server">
                            <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                            <asp:ListItem Text="Female" Value="F"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                        Verify status 
                    </td>
                    <td class="style19">
                        <asp:Label ID="lblAadharVerify" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style20">
                        &nbsp;</td>
                    <td class="td-data">
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="div_btn" runat="server">
        <table style="text-align: center" align="center">
            <tr>
                <td style="text-align: center">
                    <asp:Button ID="btnSaveStatus" runat="server" Text="Save Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                        BorderColor="#561420" />
                </td>
                <td style="text-align: center">
                    <asp:Button ID="btnLock" runat="server" Text="Lock" Width="181px" Style="text-align: center"
                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                </td>
                <td>
                    <asp:Button ID="btn_cancel" runat="server" Text="Back" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
