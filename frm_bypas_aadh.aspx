<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_bypas_aadh.aspx.vb" Inherits="CMScholarship.frm_bypas_aadh" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <style type="text/css">
        .modelPopupBack
        {
            background-color: #808080;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
    </style>
    <style type="text/css">
    <script type="text/javascript">


        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
    <script type="text/javascript">
        function confirmation() {
            if (confirm('You cannot modify data after lock, are you sure you want to Lock?')) {
                return true;
            } else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Tab
        specialKeys.push(46); //Delete
        specialKeys.push(36); //Home
        specialKeys.push(35); //End
        specialKeys.push(37); //Left
        specialKeys.push(39); //Right
        function IsAlphaNumeric(e) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
            document.getElementById("error").style.display = ret ? "none" : "inline";
            return ret;
        }
    </script>
    <style type="text/css">
        .Login
        {
            width: 77%;
        }
        .style22
        {
            width: 19%;
        }
        .style25
        {
            width: 28%;
        }
        .style26
        {
            width: 13%;
        }
        .auto-style1
        {
            height: 33px;
        }
        </style>
    <style type="text/css">
        .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 300px;
            height: 140px;
        }
        .style29
        {
            height: 19px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters:-</legend>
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
                <tr runat="server" id="rw_renn" visible="false">
                    <td align="right" style="width: 25%;">
                        Select Application
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="0" Selected="True">Fresh</asp:ListItem>
                            <asp:ListItem Value="1">Renewal</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr runat="server" id="rw_ren" visible="false">
                    <td align="right" style="width: 25%;">
                        Select Renewal
                    </td>
                    <td style="width: 25%;">
                        <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style22">
                            Standard
                        </td>
                        <td id="std1" visible="true" class="style25">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1" class="style26">
                            &nbsp;HSC&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2">
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" class="style22">
                            Board
                        </td>
                        <td class="style25">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" class="style26">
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
                        <td class="style22">
                        </td>
                        <td align="right" class="style25">
                            Seat No
                        </td>
                        <td align="left" class="style26">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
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
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div runat="server" visible="false" id="dv_studata">
        <fieldset style="width: 90%">
            <legend>-:Bypass AADHAAR data for below Student:- </legend>
            <table style="border: thin solid #5D2832; background-color: white; width: 836px;
                font-style: normal; color: #5D2832; font-weight: normal;" visible="false" id="tbl_info"
                runat="server">
                <tr>
                    <td align="right">
                        Studentid
                    </td>
                    <td align="left">
                        :<asp:Label ID="lbl_su" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        Student Name
                    </td>
                    <td align="left">
                        :<asp:Label ID="lbl_stu_name" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style29">
                        Passing Year
                    </td>
                    <td align="left" class="style29">
                        :<asp:Label ID="lbl_pas_yr" runat="server"></asp:Label>
                    </td>
                    <td align="right" class="style29">
                <%--        Admission Year:--%>
                    </td>
                    <td align="left" class="style29">
                       <%-- <asp:Label ID="lbl_adm" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style29">
                        Aadhaar lock status&nbsp; </td>
                    <td align="left" class="style29">
                        <asp:Label ID="lbl_aadh_lock" runat="server"></asp:Label>
                    </td>
                    <td align="right" class="style29">
                        Bypass status
                    </td>
                    <td align="left" class="style29">
                        <asp:Label ID="lbl_bypass" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style29" colspan="2">
                        generate OTP to bypass aadhaar
                    </td>
                    <td align="left" class="style29" colspan="2">
                        <asp:Button ID="Button2" runat="server" Text="Get OTP"  BackColor="#561420" Font-Bold="True" ForeColor="White"  />
                    </td>
                </tr>
                <tr runat="server" id="rw_otp" visible="false">
                    <td align="right" class="style29" colspan="2">
                        Insert Remarks</td>
                    <td align="left" class="style29" colspan="2">
                        <asp:TextBox ID="TextBox2" runat="server" Width="395px"></asp:TextBox>
                    </td>
                </tr>
                <tr runat="server" id="rw_otp1" visible="false">
                    <td align="right" class="style29" colspan="2">
                        &nbsp;<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style29" colspan="2">
                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><asp:Button ID="Button3"
                            runat="server" Text="verify OTP and bypass Aadhaar"  BackColor="#561420" Font-Bold="True" ForeColor="White"  />
                    </td>
                </tr>
       
            </table>
        </fieldset>
<%--        <fieldset>
            <table runat="server" id="tbl_otp" visible="false">
                <tr>
                    <td colspan="4" align="center">
                        <asp:Panel ID="Panel1" runat="server" align="center" Visible="false" Width="100%">
                            <asp:Button ID="Button1" runat="server" Text="Send otp" Style="text-align: center"
                                BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <asp:Button ID="Button4" runat="server" Text="Close" Style="text-align: center" BackColor="#561420"
                                Font-Bold="True" ForeColor="White" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </fieldset>--%>
        <%--        <cc1:ModalPopupExtender ID="mpeSchemePopup" runat="server" PopupControlID="pnlPopUp"
            TargetControlID="btn_updl" BackgroundCssClass="modelPopupBack">
        </cc1:ModalPopupExtender>
        <asp:Panel ID="pnlPopUp" runat="server" Width="70%" BackColor="white" BorderColor="#561420"
            BorderStyle="Solid" BorderWidth="3px" Style="display: none;">
            <br />
            <fieldset class="fieldset" style="width: 90%">
                <table class="mTable">
                    <tr>
                        <td>
                            &nbsp
                        </td>
                    </tr>
                    <tr class="tdCenter">
                        <td>
                            <asp:Label ID="lblPopupHeader" runat="server" CssClass="labelTitle" Text=" :: Upload document :: "></asp:Label>
                            <asp:Label ID="Label1" runat="server" Text=" :: Upload document :: "></asp:Label>
                            <asp:Button ID="btn_can" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                                ForeColor="White" BorderColor="#561420" />
                        </td>
                    </tr>
                </table>
            </fieldset>
            <br />
        </asp:Panel>--%>
    </div>
</asp:Content>
