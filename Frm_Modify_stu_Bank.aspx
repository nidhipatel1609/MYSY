<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_Modify_stu_Bank.aspx.vb" Inherits="CMScholarship.Frm_Modify_stu_Bank" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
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
        <script type="text/javascript">






            function GetAlert() {
                if (document.getElementById('<%= txt_tut_fees.ClientID%>').value == '') {
                    document.getElementById('<%= txt_tut_fees.ClientID%>').value = 0;
                    var T = 0;

                }
                else {
                    var T = parseInt(document.getElementById('<%= txt_tut_fees.ClientID%>').value)


                }
                //var T = parseInt(document.getElementById('<%= txt_tut_fees.ClientID%>').value)
                if (document.getElementById('<%= txt_oth_fees.ClientID%>').value == '') {
                    var O = 0;
                    document.getElementById('<%= txt_oth_fees.ClientID%>').value = 0;

                }
                else {
                    var O = parseInt(document.getElementById('<%= txt_oth_fees.ClientID%>').value)


                }

                var sum = T + O;

                //  alert(sum);
                document.getElementById('<%= txt_Tot_fees.ClientID%>').value = sum;
                document.getElementById('<%=hdn_tot.ClientID%>').value = sum;



            }

            function isCharKey(evt) {
                var charCode = (evt.which) ? evt.which : event.keyCode;
                if (((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123)) || charCode == 32)

                    return true;

                return false;
            }
            function isNumberKey(evt) {
                var charCode = (evt.which) ? evt.which : event.keyCode;
                if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                    return false;

                return true;
            }



            function Confirm() {
                // var confirm_value = document.createElement("INPUT");
                //  confirm_value.type = "hidden";
                // confirm_value.name = "confirm_value";
                if (confirm("Your Admission Details Will Be Locked and You Can't Update it, Are You Sure?")) {
                    // confirm_value.value = "Yes";
                    document.getElementById('hdn_txt').value = "Yes";
                } else {
                    // confirm_value.value = "No";
                    document.getElementById('hdn_txt').value = "No";
                }
                //document.forms[0].appendChild(confirm_value);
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
        .auto-style1 {
            height: 33px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters:-</legend>
            <%--         <table cellpadding="2" cellspacing="2" align="center" width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        &nbsp; Select Application :
                    </td>
                    <td align="left" style="width: 25%;">--%>
            <%--<asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                            Width="492px" Style="margin-left: 64px">
                            <asp:ListItem Selected="True" Text="Fresh" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Renew" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>--%>
            <%--     <asp:DropDownList ID="ddl_aap" runat="server"  Width="341px">
                            <asp:ListItem Value="0"> Fresh Application</asp:ListItem>
                            <asp:ListItem Value="1"> Renewal Application</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>--%>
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
                <tr>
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
                  <tr runat ="server" id ="rw_ren" visible ="false" >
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
                            BackColor="#561420" Font-Bold="True" ForeColor="White" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div runat="server" visible="false" id="dv_studata">
     <asp:Panel ID="Pnl_BankAC" runat="server" >
                            <fieldset style="width: 90%">
                                <legend>-: Candidate's Bank A/C Information:- </legend>
                                <table width="100%" class="table">
                                    <%--              <tr>
                                        <td >
                                            Search IFC Code</td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_ifs" runat="server"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btn_search" runat="server" BackColor="#561420" 
                                                BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                                                Style="text-align: center" Text="Search" />
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td colspan="2">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            State
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="DDLState" runat="server" AutoPostBack="True" Enabled="false">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label6" runat="server" Text="District"></asp:Label>
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="DDLDistrict" runat="server" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label7" runat="server" Text="Select Bank"></asp:Label>
                                            <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <%--<asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                            </asp:DropDownList>--%>
                                            <asp:TextBox ID="Txt_bank" runat="server" autocomplete="off" Width="100%"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label9" runat="server" Text="Select Branch"></asp:Label>
                                            <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <%--<asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                            </asp:DropDownList>--%>
                                            <asp:TextBox autocomplete="off" ID="txt_branch" runat="server" Width="100%"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Bank IFS Code<span class="mandotry">*</span>
                                        </td>
                                        <td>
                                            <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                            <asp:TextBox autocomplete="off" ID="txt_ifsc" runat="server" MaxLength="11" Width="100%"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" Text="Saving Account No."></asp:Label>
                                            <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="TxtBankAC" runat="server" Width="100%"></asp:TextBox>
                                            &nbsp;
                                        </td>
                                    </tr>
                                   
                       
                                    <%--             <tr id="ifsc" runat="server" visible="False">
                                        <td id="Td1"  runat="server">
                                            IFS Code<span class="mandotry">*</span>
                                        </td>
                                        <td id="Td2" class="style17" runat="server">
                                            <asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td align="center" class="td-label" colspan="2">
                                            <asp:Button ID="btn_bank_modify" runat="server" Style="text-align: center" Text="Modify"
                                                BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                            <fieldset style="width: 90%">
                                <legend>-: Candidate's Fee Information:- </legend>
                                <table width="100%" class="table">
                              <tr>
                            <td class="td-label">
                                Yearly Tution Fees  (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_tut_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Other Fees (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_oth_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Total Fees (Rs.)
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_Tot_fees" runat="server" Enabled="False" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                <asp:HiddenField ID="hdn_tot" runat="server" />
                            </td>
                        </tr>
                           <tr>
                                        <td align="center" class="td-label" colspan="2">
                                            <asp:Button ID="Button1" runat="server" Style="text-align: center" Text="Modify"
                                                BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                        </td>
                                    </tr>

                            </table>
                            </fieldset>

                        </asp:Panel>
                        </div> 
</asp:Content>
