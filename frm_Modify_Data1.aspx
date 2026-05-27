<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_Modify_Data.aspx.vb" Inherits="CMScholarship.frm_Modify_Data1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function Confirm() {

            if (document.getElementById("MainContent_lnk_CancelReg").className == "aspNetDisabled") {
                return false;
            }
            if (confirm("This will Cancel the registration of the Student, Are you Sure ?")) {


                document.getElementById('hdn_txt').value = "Yes";
            } else {

                document.getElementById('hdn_txt').value = "No";
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 95%">
            <legend>-: Student ID :-</legend>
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
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="pnl_grid" runat="server" Visible="false">
        <fieldset style="width: 95%">
            <legend>-: Student Details:-</legend>
            <table width="100%">
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="grv_data" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div id="divSelectData" runat="server" class="login_middel_left_data">
        <fieldset style="width: 92%">
            <legend>-:Select Data for Modification:-</legend>
            <table id="Table5" runat="server" class="Login" cellpadding="2" cellspacing="2" style="width: 98%;
                min-height: 300px;">
                <tr>
                    <td>
                        <div behavior="scroll" style="width: 98%; font-size: small">
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnl_dob" runat="server">Date of Birth</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Gndr" runat="server">Gender</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnl_mob" runat="server">Mobile No</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_martyr" runat="server">Martyr</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Caste" runat="server">Caste</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_PH" runat="server">PH</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Tribal" runat="server">Taluka (Having < 50% literacy Ratio)</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_BnkDetails" runat="server">Bank Details</asp:LinkButton>
                            </div>
                            <%--<div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Admission" runat="server" Enabled="false" Visible="false">Admission Details</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_FeeDetails" runat="server" Enabled="false" Visible="false">Fee Details</asp:LinkButton>
                            </div>--%>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_CancelReg" runat="server" OnClientClick="Confirm()">Cancel Registration</asp:LinkButton>
                                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Back" runat="server">Back</asp:LinkButton>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="divDataModified" runat="server" class="login_middel_right_data">
        <fieldset style="width: 92%; min-height: 300px;">
            <legend>-:Modify Details:-</legend>
            <table id="Table6" runat="server" class="Login" cellpadding="2" cellspacing="2" style="width: 93%;
                min-height: 300px;">
                <tr>
                    <td valign="top">
                        <div id="Pnl_data" visible="false" runat="server" valign="top" style="top: auto">
                            <table width="100%">
                                <tr>
                                    <td align="right" style="width: 25%;" id="odt">
                                        <asp:Label ID="lbl_Field" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;">
                                        <asp:Label ID="lbl_data" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="dt">
                                    <td align="right" style="width: 25%;">
                                        <asp:Label ID="lbl_New_Field" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;">
                                        <asp:TextBox ID="txt_data" runat="server"></asp:TextBox>
                                        <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_data"
                                            Format="dd/MM/yyyy">
                                        </asp:CalendarExtender>
                                        <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_data"
                                            WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                        </asp:TextBoxWatermarkExtender>
                                        <%-- <asp:TextBox ID="txt_data" runat="server" Style="text-transform: uppercase"></asp:TextBox>
                                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_data"
                                                Format="MM/dd/yyyy">
                                            </asp:CalendarExtender>--%>
                                        <%--   <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_data"
                                                        WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                       <%--  <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_data">
                                                    </asp:TextBoxWatermarkExtender>--%>
                                    </td>
                                </tr>
                                <tr id="btn">
                                    <td align="right" colspan="2" style="text-align: center;">
                                        <asp:Button ID="btn_Modify" runat="server" Style="text-align: center" Text="Modify" />
                                        <asp:Label ID="lblCancelMsg" runat="server" Style="text-align: center" ForeColor="Blue"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
           
        </fieldset>
    </div>
</asp:Content>
          
         