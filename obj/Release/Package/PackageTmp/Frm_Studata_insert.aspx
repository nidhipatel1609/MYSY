<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Studata_insert.aspx.vb" Inherits="CMScholarship.Frm_Studata_insert"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style22
        {
            height: 34px;
        }
    </style>
    <script lang="JavaScript" type="text/javascript">
        function click() {
            if (event.button == 2) { alert('Sorry, right click is not allowed...') }
        }
        document.onmousedown = click
    </script>
    <script type="text/javascript">


        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }
        function validateEmail() {
            var x = document.forms["myForm"]["email"].value;
            var atpos = x.indexOf("@");
            var dotpos = x.lastIndexOf(".");
            if (atpos < 1 || dotpos < atpos + 2 || dotpos + 2 >= x.length) {
                alert("Not a valid e-mail address");
                return false;
            }
        }
        function isCharKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123)) || charCode == 32)

                return true;

            return false;
        }
        function GetAlert(event) {

            if (typeof (event) == "undefined") {
                cal();
            } else {
                if (event.keyCode == 13) {
                    cal();
                }
            }

        }
        function cal() {
            if (document.getElementById('Txt_FIncome').value == '') {
                var fincome = 0;

            }
            else {
                var fincome = parseInt(document.getElementById('Txt_FIncome').value);


            }
            if (document.getElementById('Txt_MIncome').value == '') {
                var mincome = 0;
            }
            else {
                var mincome = parseInt(document.getElementById('Txt_MIncome').value);

            }
            if (document.getElementById('Txt_OIncome').value == '') {
                var oincome = 0;
            }
            else {
                var oincome = parseInt(document.getElementById('Txt_OIncome').value);

            }

            var sum = fincome + mincome + oincome;


            document.getElementById('txt_income').value = sum;
            document.getElementById('t_income').value = sum;
        }
        function Max100(val) {

            var x = (val.value);

            if (x < 0 || x >= 100) {
                alert("Please enter less than or equal to 100.");
                val.value = "";
                focus()

            }
        }

    </script>
    <script type="text/javascript">
        function Confirm(button_id) {

            if (document.getElementById(button_id).value == 'Save') {

            }
            else if (document.getElementById(button_id).value == "Update") {

                if (confirm("Your details will be updated and You need to upload all your documents again, are you sure?")) {

                    document.getElementById('hdn_txt').value = "Yes";
                } else {

                    document.getElementById('hdn_txt').value = "No";
                }
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div runat="server" id="divstusel" align="center">
        <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
            width="100%">
            <%--       <tr>
                <td>
                    <table align="center" width="100%" class="Login" cellpadding="2" cellspacing="2"
                        style="border: solid 1px #4b6c9e;">
                    </table>
                </td>
            </tr>--%>
            <tr>
                <td>
                    <div>
                        <asp:Panel ID="Panel_keybord" runat="server" Visible="true">
                            <table id="Table4" runat="server" width="100%" class="Login" cellpadding="2" cellspacing="2"
                                style="border: solid 1px #4b6c9e;">
                                <tr>
                                    <td id="Td2" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff;
                                        background-color: #561420">
                                        <asp:Label ID="Label2" runat="server">Browse Student Details</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" id="std" visible="true" width="50%">
                                        Standard
                                    </td>
                                    <td id="std1" visible="true" align="left">
                                        <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                            <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                            <asp:ListItem Value="D">Diploma</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" runat="server" id="td_s1">
                                        Stream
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
                                    <td align="left" class="style22">
                                        <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown" Width="50%">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                            ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" class="style22">
                                        Passing Year
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                            ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                        Seat No
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                            ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <div>
                        <asp:Panel ID="pnl_barcode" runat="server" Visible="false">
                            <table id="Table1" runat="server">
                                <tr>
                                    <td style="width: 40%;">
                                    </td>
                                    <td align="right" style="width: 25%;">
                                        Student Details
                                    </td>
                                    <td style="width: 25%;">
                                        <asp:TextBox ID="txt_stid" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 10%;">
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnl_1" runat="server">
                            <table align="center">
                                <tr>
                                    <td>
                                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center; height: 31px;"
                                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                                            Text="GET Student Details" ValidationGroup="a" />
                                        &nbsp:
                                        <asp:Button ID="Button1" runat="server" Text="Cancel" Style="text-align: center;
                                            height: 31px;" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                                        </asp:ScriptManager>
                                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <div runat="server" id="divstuinsert" visible="false">
                        <table id="Table3" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;"
                            width="100%">
                            <tr>
                                <td id="Td1" align="center" colspan="4" style="height: 17px; width: 100%; color: #ffffff;
                                    background-color: #561420">
                                    <asp:Label ID="Label1" runat="server">Browse Student Details</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    seatNo<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_seatNo2" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                                <td align="right" width="15%">
                                    Percentage<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Percentage" runat="server" Width="60%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    NameOfCandidate<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_NameOfCandidate" runat="server" Width="60%"></asp:TextBox>
                                </td>
                                <td align="right" width="15%">
                                    Percentile<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Percentile" runat="server" Width="60%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    Gender<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <%--<asp:TextBox ID="txt_Gender" runat="server" Width="60%"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_gender" runat="server">
                                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td align="right" width="15%">
                                    Stream
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Stream" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    DateOfBirth<span class="mandotry">*</span>
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_DateOfBirth" runat="server" Width="60%" Format="dd/MM/yyyy"></asp:TextBox>
                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_DateOfBirth"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_DateOfBirth"
                                        
                                        ValidationExpression="((0[1-9]|1[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
                                        ErrorMessage="Invalid date format.(dd/MM/yyyy)" ValidationGroup="Group1" ForeColor="Red" />
                                </td>
                                <td align="right" width="15%">
                                    passing_year
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_passing_year" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    MobileNo
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_MobileNo" runat="server" Width="60%" MaxLength="10" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </td>
                                <td align="right" width="15%">
                                    Board
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Board" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    EmailID
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_EmailID" runat="server" Width="60%"></asp:TextBox>
                                </td>
                                <td align="right" width="15%">
                                    Eligible
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Eligible" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    Category
                                </td>
                                <td align="left" width="30%">
                                    <%--<asp:TextBox ID="txt_Category" runat="server" Width="60%"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_cat" runat="server">
                                        <asp:ListItem Text="--Select--" Value="--Select--"></asp:ListItem>
                                        <asp:ListItem Text="General" Value="General"></asp:ListItem>
                                        <asp:ListItem Text="SEBC" Value="SEBC"></asp:ListItem>
                                        <asp:ListItem Text="SC" Value="SC"></asp:ListItem>
                                        <asp:ListItem Text="ST" Value="ST"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td align="right" width="15%">
                                    Std
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_Std" runat="server" Width="60%" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="15%">
                                    CAdd1
                                </td>
                                <td align="left" width="30%">
                                    <asp:TextBox ID="txt_CAdd1" runat="server" Width="60%"></asp:TextBox>
                                </td>
                               <td align="right" style="width: 25%;">
                                        select scheme year
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="ddl_Ryr" runat="server" AutoPostBack="True" CssClass="dropdown" Width="61%">
                                        </asp:DropDownList>
                                    </td>
                            </tr>
                            <tr>
                            <td align="right" colspan ="2">
                                    <asp:Button ID="btn_insert" runat="server" Text="Insert" Style="text-align: center;
                                        height: 31px;" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="Group1"/>
                                </td>
                                <td align="left" width="30%" colspan ="2">
                                    &nbsp;
                                    <%--<asp:Button ID="btn_delete" runat="server" Text="Delete" />--%>
                                    &nbsp;
                                    <asp:Button ID="btn_reset" runat="server" Text="Reset" Style="text-align: center;
                                        height: 31px;" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                               

                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
