<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Uni_Barcode_insert.aspx.vb" Inherits="CMScholarship.Uni_Barcode_insert"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <style type="text/css">
        .modelPopupBack {
            background-color: #808080;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
    </style>
    <style type="text/css">
        /* Main Classes */
        .myinput[type="checkbox"]:before {
            position: relative;
            display: block;
            width: 11px;
            height: 11px;
            border: 1px solid #808080;
            content: "";
            background: #FFF;
        }

        .myinput[type="checkbox"]:after {
            position: relative;
            display: block;
            left: 2px;
            top: -11px;
            width: 7px;
            height: 7px;
            border-width: 1px;
            border-style: solid;
            border-color: #B3B3B3 #dcddde #dcddde #B3B3B3;
            content: "";
            background-image: linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
            background-repeat: no-repeat;
            background-position: center;
        }

        .myinput[type="checkbox"]:checked:after {
            background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAQAAABuW59YAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAB2SURBVHjaAGkAlv8A3QDyAP0A/QD+Dam3W+kCAAD8APYAAgTVZaZCGwwA5wr0AvcA+Dh+7UX/x24AqK3Wg/8nt6w4/5q71wAAVP9g/7rTXf9n/+9N+AAAtpJa/zf/S//DhP8H/wAA4gzWj2P4lsf0JP0A/wADAHB0Ngka6UmKAAAAAElFTkSuQmCC'), linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
        }

        .myinput[type="checkbox"]:disabled:after {
            -webkit-filter: opacity(0.4);
        }

        .myinput[type="checkbox"]:not(:disabled):checked:hover:after {
            background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAQAAABuW59YAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAB2SURBVHjaAGkAlv8A3QDyAP0A/QD+Dam3W+kCAAD8APYAAgTVZaZCGwwA5wr0AvcA+Dh+7UX/x24AqK3Wg/8nt6w4/5q71wAAVP9g/7rTXf9n/+9N+AAAtpJa/zf/S//DhP8H/wAA4gzWj2P4lsf0JP0A/wADAHB0Ngka6UmKAAAAAElFTkSuQmCC'), linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
        }

        .myinput[type="checkbox"]:not(:disabled):hover:after {
            background-image: linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
            border-color: #85A9BB #92C2DA #92C2DA #85A9BB;
        }

        .myinput[type="checkbox"]:not(:disabled):hover:before {
            border-color: #3D7591;
        }

        /* Large checkboxes */
        .myinput.large {
            height: 22px;
            width: 22px;
        }

            .myinput.large[type="checkbox"]:before {
                width: 20px;
                height: 20px;
            }

            .myinput.large[type="checkbox"]:after {
                top: -20px;
                width: 16px;
                height: 16px;
            }

            /* Custom checkbox */
            .myinput.large.custom[type="checkbox"]:checked:after {
                background-image: url('data:image/png;base64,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'), linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
            }

            .myinput.large.custom[type="checkbox"]:not(:disabled):checked:hover:after {
                background-image: url('data:image/png;base64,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'), linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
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
    <script type="text/javascript">
        function openInNewTab() {
            window.document.forms[0].target = '_blank';
            setTimeout(function () { window.document.forms[0].target = ''; }, 0);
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
            function confirmation2() {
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
    <style type="text/css">
        .style16 {
            height: 19px;
        }

        .style17 {
            width: 33%;
            height: 19px;
        }

        .style18 {
            width: 33%;
            margin-left: 80px;
        }

        .style19 {
            width: 33%;
            margin-left: 80px;
            height: 19px;
        }

        .style20 {
            width: 60%;
            margin-left: 80px;
            height: 19px;
        }

        .Login {
            width: 77%;
        }

        .style21 {
            height: 19px;
            width: 19%;
        }

        .style22 {
            width: 19%;
        }

        .style23 {
            height: 19px;
            width: 20%;
        }

        .style24 {
            width: 20%;
        }

        .style25 {
            width: 28%;
        }

        .style26 {
            width: 13%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360">
    </asp:ScriptManager>
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
            <asp:Panel ID="Pnl_login" runat="server">
                <fieldset style="width: 90%">
                    <legend>-:Student Parameters for Physical Verification:-</legend>
            
                    <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                        width="90%">
                        <tr>
                            <td align="right" style="width: 25%;">Select Hardware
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
                            <td align="right" style="width: 25%;">Select Application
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
                            <td align="right" style="width: 25%;">Select Renewal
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
                                     <asp:ListItem Value="6">6</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                    <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                        <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                            <tr>
                                <td align="right" id="std" visible="true" class="style22">Standard
                                </td>
                                <td id="std1" visible="true" class="style25">
                                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">DtoD</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td align="right" runat="server" id="td_s1" class="style26">&nbsp;HSC&nbsp; Stream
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
                                <td align="right" class="style22">Board
                                </td>
                                <td class="style25">
                                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                        ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                                </td>
                                <td align="right" class="style26">Passing Year
                                </td>
                                <td style="width: 25%;">
                                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                        ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td class="style22"></td>
                                <td align="right" class="style25">Seat No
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
                                <td align="right" style="width: 25%;">Student Details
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
                                <asp:Button ID="btn_back0" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                    Text="Clear" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="Panel1" runat="server" ScrollBars="Both">
                <div id="divinsert" runat="server" visible="false" align="center">
                    &nbsp;
                    <fieldset style="width: 90%">
                        <legend>-: Student Data:- </legend>
                        <table align="center" class="Login">
                            <tr>
                                <td colspan="4" align="right" valign="middle">
                                    <strong>Application Print Id:</strong>
                                    <asp:Label ID="lbl_print" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" colspan="4" valign="middle">
                                    <asp:Label ID="lbl_ren_yr" runat="server" Font-Bold="True" ForeColor="Red" Text="Label"
                                        Visible="False"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" colspan="4" valign="middle">
                                    <asp:Label ID="lbl_delayed" runat="server" Font-Bold="True" ForeColor="Red" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style23" valign="middle">Name
                                </td>
                                <td class="style17" align="left" valign="middle">
                                    <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">
                                    <asp:Label ID="lblCategory" runat="server" Text="Category"></asp:Label>
                                </td>
                                <td width="15%" class="style16" align="left" valign="middle">
                                    <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style23" valign="middle">Address:
                                </td>
                                <td class="style19" align="left" valign="middle">
                                    <asp:Label ID="lbl_add" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">
                                    <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                                </td>
                                <td class="style20" align="left" valign="middle">
                                    <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Yearly Family Income:
                                </td>
                                <td class="style18" align="left" valign="middle">
                                    <asp:Label ID="lbl_yfi" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">
                                    <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Email
                                </td>
                                <td class="style18" align="left" valign="middle">
                                    <asp:Label ID="lbl_email" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Percentage
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_per" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Admitted Institute
                                </td>
                                <td class="style18" align="left" valign="middle">
                                    <asp:Label ID="lbl_inst" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Percentile
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_pertile" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Course
                                </td>
                                <td class="style18" align="left" valign="middle">
                                    <asp:Label ID="lbl_course" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Yearly Total&nbsp; Fee(Rs.)
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_tution" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Bank
                                </td>
                                <td class="style18" align="left" valign="middle">
                                    <asp:Label ID="lbl_bank_name" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Yearly Tuition Fee(Rs.)
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_yrly_tution" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style24" valign="middle">Enrollment Number
                                </td>
                                <td align="left" class="style18" valign="middle">
                                    <asp:Label ID="lbl_enroll" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Mobile number
                                </td>
                                <td align="left" class="td-data" valign="middle">
                                    <asp:Label ID="lbl_mob" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">TFW Seat
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_tfw" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style22" valign="middle">Saving Account No
                                </td>
                                <td class="td-data" align="left" valign="middle">
                                    <asp:Label ID="lbl_acno" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style16">NRI Seat
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_nri" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">Other Scholarship
                                </td>
                                <td align="left" class="style20" valign="middle">
                                    <asp:Label ID="lbl_other" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style16">Hostel Address
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_hostel_address" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">&nbsp;Aadhaar No
                                </td>
                                <td align="left" class="style20" valign="middle">&nbsp;<asp:Label ID="lbl_aadhaa" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style16">Bank IFS Code
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_ifsc" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">Help Centre Office
                                </td>
                                <td align="left" class="style20" valign="middle">
                                    <asp:Label ID="lbl_hc_name" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style16">Help Centre Executive
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_HC_exec" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">Help Center Mobile
                                </td>
                                <td align="left" class="style20" valign="middle">
                                    <asp:Label ID="lbl_HC_mob" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" class="style16">Scholarship Year
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_sch_yr" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle">Corona eligiblity
                                </td>
                                <td align="left" class="style20" valign="middle">
                                    <asp:Label ID="lbl_corona" runat="server" Text="N"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td align="left" class="style16">Admission in Managemnet Quota?
                                </td>
                                <td align="left" class="style16">
                                    <asp:Label ID="lbl_manquota" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td align="left" class="style21" valign="middle"></td>
                                <td align="left" class="style20" valign="middle">
                                    <asp:Label ID="Label3" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <fieldset style="width: 90%">
                                        <legend>-:Candidate's MYSY History:-</legend>
                                        <asp:GridView ID="gv_det" runat="server" AutoGenerateColumns="False" align="center"
                                            DataKeyNames="Studentid" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None"
                                            BorderWidth="1px" CellPadding="4" ForeColor="red" GridLines="Horizontal">
                                            <Columns>
                                                <asp:BoundField DataField="renewal_no" HeaderText="renewal" />
                                                <asp:BoundField DataField="passing_year" HeaderText="passing year" />
                                                <asp:BoundField DataField="sch_year" HeaderText="scholarship year" />
                                                <asp:BoundField DataField="tution_fee_sahay" HeaderText="tution fee sahay" />
                                                <asp:BoundField DataField="hostel_sahay" HeaderText="hostel sahay" />
                                                <asp:BoundField DataField="book_sahay" HeaderText="book sahay" />
                                                <asp:BoundField DataField="kkn_sahay" HeaderText="kkn sahay" />
                                                <asp:BoundField DataField="phase_kcg_status" HeaderText="phase kcg status" />
                                                <asp:TemplateField HeaderText="exempted_tag">
                                                    <ItemTemplate>
                                                        <%--         <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("exempted_tag") %>' Visible="false" />--%>
                                                        <%-- <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Doc_Status") %>'Visible="false" ForeColor='<%# Convert.ToString(Eval("Doc_Status")) == "1" ? System.Drawing.Color.Green: Convert.ToString(Eval("StatusID")) == "2" ? System.Drawing.Color.Red: System.Drawing.Color.Purple%>'></asp:Label>--%>
                                                        <asp:DropDownList ID="ddlStatus" runat="server" SelectedValue='<%# Eval("exempted_tag") %>'
                                                            BackColor='<%# System.Drawing.ColorTranslator.FromHtml(Eval("colore")) %>'>
                                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                            <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Button ID="btn_exempted" runat="server" Text="update" OnClick="exemptedClick"
                                                            Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                                            BorderColor="#561420" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="revised_tag">
                                                    <ItemTemplate>
                                                        <%--                   <asp:Label ID="lblStatus1" runat="server" Text='<%# Eval("revised_tag") %>' Visible="false" />--%>
                                                        <%-- <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Doc_Status") %>'Visible="false" ForeColor='<%# Convert.ToString(Eval("Doc_Status")) == "1" ? System.Drawing.Color.Green: Convert.ToString(Eval("StatusID")) == "2" ? System.Drawing.Color.Red: System.Drawing.Color.Purple%>'></asp:Label>--%>
                                                        <asp:DropDownList ID="ddlStatus1" runat="server" SelectedValue='<%# Eval("revised_tag") %>'
                                                            BackColor='<%# System.Drawing.ColorTranslator.FromHtml(Eval("colorr")) %>'>
                                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                            <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Button ID="btn_revised" runat="server" Text="update" OnClick="revisedClick"
                                                            Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                                            BorderColor="#561420" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle BackColor="#561420" ForeColor="Red" />
                                            <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="White" ForeColor="Red" HorizontalAlign="Right" />
                                            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#561420" />
                                            <SortedAscendingHeaderStyle BackColor="#561420" />
                                            <SortedDescendingCellStyle BackColor="#561420" />
                                            <SortedDescendingHeaderStyle BackColor="#561420" />
                                        </asp:GridView>
                                        <%--          <asp:Button ID="btnSaveStatus" runat="server" Text="Save Status" Width="181px" Style="text-align: center"
                                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                                        ValidationGroup="a" />--%>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                        <table style="border: thin ridge #561420">
                            <tr>
                                <td colspan="9">
                                    <div id="divAadhdata" runat="server">
                                        <fieldset style="width: 90%">
                                            <legend>-:Candidate's Aadhaar Details :-</legend>
                                            <table align="center" class="Login" width="100%">
                                                <tr>
                                                    <td align="right" class="style22">Student Name as Aadhaar Card
                                                    </td>
                                                    <td class="style21">
                                                        <asp:TextBox ID="txt_aadhname" runat="server" Width="385px"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="ReqValidtxtaadh" runat="server" ControlToValidate="txt_aadhname"
                                                            ErrorMessage="Insert student name as Aadhaar" ForeColor="Red" Font-Bold="True"
                                                            ValidationGroup="a"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="style21" colspan="2" align="center">
                                                        <asp:Label ID="Label1" runat="server" Text="કૃપા કરીને, ઉપરોક્ત બૉક્સમા જો આધારકાર્ડ પ્રમાણે નામ ન હોય તો સુધારવુ, તો જ આધાર વેરિફિકેશન શક્ય થશે."
                                                            Font-Bold="True" ForeColor="Red"></asp:Label>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="style22">Aadhaar Card Number
                                                    </td>
                                                    <td class="style21">
                                                        <asp:Label ID="lbl_Aadhnum" runat="server" Text="Label"></asp:Label>
                                                        <%--                        <asp:TextBox ID="txt_Aadhnum" runat="server" Width="157px" MaxLength="12" Enabled="False"></asp:TextBox>
                        &nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="reqvalidtxtaadhnum" runat="server" ControlToValidate="txt_Aadhnum"
                            ErrorMessage="Insert Aadhaar number" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="style22">Gender as Aadhaar Card
                                                    </td>
                                                    <td class="style21">
                                                        <asp:Label ID="lbl_gender" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="style22">Aadhaar status:
                                                    </td>
                                                    <td valign="middle" class="style20">
                                                        <asp:Label ID="lbl_status" runat="server" Text="Pending" Font-Bold="True" Font-Italic="True"></asp:Label>
                                                        &nbsp;
                                                        <asp:LinkButton ID="lbn_Aadhar" runat="server" ValidationGroup="a">Check Aadhaar Status</asp:LinkButton>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="3">
                                                        <%--<marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                            scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" /> Aadhaar service will not work on 22th September 2017 (Friday) from 11:00 to 18:00.</marquee>--%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </div>
                                </td>
                            </tr>
                            <tr align="center">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Status
                                </td>
                                <td class="style16" align="left">
                                    <%--<asp:DropDownList ID="ddl_stat" runat="server" Width="100px" AutoPostBack="True">
                                <asp:ListItem Text="Approved" Value="0" Selected="true"> </asp:ListItem>
                                <asp:ListItem Text="Pending" Value="1"> </asp:ListItem>
                                <asp:ListItem Text="Rejected" Value="2"> </asp:ListItem>
                            </asp:DropDownList>--%>
                                    <asp:DropDownList ID="ddl_stat" runat="server" Width="100px" AutoPostBack="True">
                                        <asp:ListItem Text="--Select--" Value="0" Selected="true"> </asp:ListItem>
                                        <asp:ListItem Text="Approved" Value="A"> </asp:ListItem>
                                        <asp:ListItem Text="Pending" Value="P"> </asp:ListItem>
                                        <asp:ListItem Text="Rejected" Value="R"> </asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Reason
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:DropDownList ID="ddl_res" runat="server" AutoPostBack="True" Width="400px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr align="center">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Reason Details
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="txt_remarks" runat="server" Width="345px"></asp:TextBox>
                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Depremarks" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks fresh..
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="txt_deppreviousremarks" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Tr2" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks renewal 1
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="TextBox4" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Tr3" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks renewal 2
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="TextBox5" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Tr4" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks renewal 3
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="TextBox6" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Tr5" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks renewal 4
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="TextBox7" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>

                            <tr align="center" runat="server" id="Tr6" visible="false">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Previous  Department Remarks renewal 5
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="TextBox8" runat="server" Width="345px" Enabled="false" TextMode="MultiLine"></asp:TextBox>


                                </td>
                            </tr>


                            <tr align="center">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Department Remarks
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:TextBox ID="txt_comm_remark" runat="server" Width="345px"></asp:TextBox>
                                    <asp:Button ID="btn_lock0" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                        Text="Save Dep remarks" />
                                </td>
                            </tr>
                            <tr align="center" runat="server" id="rw_1">
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">&nbsp;
                                </td>
                                <td class="style16" align="left">&nbsp;
                                </td>
                                <td class="style16" style="font-weight: bolder; color: #561420" align="right">Document&nbsp; by Department
                                </td>
                                <td class="style16" align="left" colspan="6">
                                    <asp:Button ID="btn_updl" runat="server" Text="Upload Document" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" OnClick="Upload_File" />
                                </td>
                            </tr>
                            <tr runat="server" id="rw_2">
                                <td colspan="4">
                                    <asp:LinkButton ID="lbn_down" runat="server">Download department document</asp:LinkButton>
                                    &nbsp;<asp:LinkButton ID="lbn_rem" runat="server">remove document</asp:LinkButton>
                                </td>
                            </tr>
                            <caption>
                                &nbsp;<tr align="center">
                                    <td align="center" colspan="9" style="font-weight: bolder; color: #561420">
                                        <%--              <asp:GridView ID="dep_grv" runat="server" AutoGenerateColumns="False" align="center"
                                        DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                        BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                        <Columns>
                                
                                            <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                         
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_ID") %>'
                                                        runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EditRowStyle ForeColor="#561420" />
                                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                        <RowStyle BackColor="White" ForeColor="#003399" />
                                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                        <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                        <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                        <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                        <SortedDescendingHeaderStyle BackColor="#002876" />
                                    </asp:GridView>
                                        --%>
                                    </td>
                                </tr>
                                <tr align="center">
                                    <td align="right" class="style16" style="font-weight: bolder; color: #561420">Seat No
                                    </td>
                                    <td align="left" class="style16">
                                        <asp:Label ID="lbl_seat" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    <td align="right" class="style16" style="font-weight: bolder; color: #561420">Name
                                    </td>
                                    <td align="left" class="style16" colspan="5">
                                        <asp:Label ID="lbl_stu" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr align="center">
                                    <td style="font-weight: bolder; color: #561420">Tution fee sahay
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_tf_sahay" runat="server" MaxLength="6" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </td>
                                    <td style="font-weight: bolder; color: #561420">Hostel sahay
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_h_sahay" runat="server" MaxLength="5" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </td>
                                    <td style="font-weight: bolder; color: #561420">Book sahay
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_b_sahay" runat="server" MaxLength="5" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td>Yearly Tuition Fee(Rs.)
                                <asp:TextBox ID="TextBox1" runat="server" Enabled="false"></asp:TextBox>
                                    </td>

                                    <td>TFW Seat
                                <asp:TextBox ID="TextBox2" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td>Hostel Status
                                <asp:TextBox ID="TextBox3" runat="server" Enabled="false"></asp:TextBox>
                                    </td>

                                </tr>
                                <tr id="tr_kkn" runat="server" align="center" visible="false">
                                    <td colspan="4" style="font-weight: bolder; color: #561420">Kanya kelavni nidhi sahay
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_kkn" runat="server" MaxLength="6" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr1" runat="server" align="center">
                                    <td colspan="4" style="font-weight: bolder; color: #561420">Is this student eligible for next year scholarship ?
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>
                                        <asp:RadioButtonList ID="rbl_eli" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <%--
                                        <tr ID="tr2" runat="server" align="center" visible="false">
                                    <td colspan="4" style="font-weight: bolder; color: #561420">
                                        Has this student exempted from income criteria once in his/her course duration 
                                        for the scheme ?
                                    </td>
                                    <td>
                                              <asp:RadioButtonList ID="rbl_exempt" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td>
                                 
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>

                                         <tr ID="tr3" runat="server" align="center" visible="false">
                                    <td colspan="4" style="font-weight: bolder; color: #561420">
                                        Has this student allowed with revised ITR before for the scheme ?
                                    </td>
                                    <td>
                                                      <asp:RadioButtonList ID="rbl_revised" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td>
                 
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td align="center" colspan="3">
                                        <asp:Button ID="btn_save" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                            Text="Save" />
                                    </td>
                                    <td align="center" colspan="3">
                                        <asp:Button ID="btn_lock" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                            Text="Lock" Visible="False" />
                                    </td>
                                    <td align="center" colspan="3">
                                        <asp:Button ID="btn_back" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                            Text="Back" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" colspan="4">
                                        <asp:Button ID="btn_prnt" runat="server" BackColor="#561420" BorderColor="#561420"
                                            Font-Bold="True" ForeColor="White" Style="text-align: center" Text="Print Receipt"
                                            Width="181px" />
                                    </td>
                                    <td align="center" colspan="3">
                                        <asp:Button ID="btn_un_pen" runat="server" BackColor="#561420" BorderColor="#561420"
                                            Font-Bold="True" ForeColor="White" OnClientClick="Confirm(this.id)" Style="text-align: center"
                                            Text="Unlock Pending Documents " Width="181px" />
                                    </td>
                                    <td align="center" colspan="2">&nbsp;
                                    </td>
                                </tr>
                            </caption>
                        </table>
                        <table>
                            <tr>
                                <td>
                                    <%--<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/frm_stu_docs.aspx">view all documents</asp:HyperLink>--%>
                                    <asp:LinkButton ID="LinkButton1" runat="server" ClientIDMode="Static">View all documents</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">

                                    <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                        DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                        BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                        <Columns>
                                            <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                            <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                                            <%--   <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Doc_Status") %>' Visible="false" />
                                            --%><%-- <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Doc_Status") %>'Visible="false" ForeColor='<%# Convert.ToString(Eval("Doc_Status")) == "1" ? System.Drawing.Color.Green: Convert.ToString(Eval("StatusID")) == "2" ? System.Drawing.Color.Red: System.Drawing.Color.Purple%>'></asp:Label>--%>
                                            <%--   <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            <asp:ListItem Value="V">Verification Success</asp:ListItem>
                                            <asp:ListItem Value="F">Verification Failed</asp:ListItem>
                                            <asp:ListItem Value="P">Verification Pending</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_remarks" runat="server" Text='<%# Eval("Remarks") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                
                                                <ItemTemplate>
                                                   
                                                    <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_ID") %>'
                                                        ForeColor="#561420" runat="server" OnClick="DownloadFile" OnClientClick="openInNewTab();"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Marked<br />for<br /> review*">
                                                <ItemTemplate>
                                                    <%-- <asp:CheckBox ID="chb" runat="server" />--%>
                                                    <input id="chb" type="checkbox" class="myinput large custom" runat="server" tooltip="Optional : If you want to mark this document for review then you can do it." />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EditRowStyle ForeColor="#561420" />
                                        <FooterStyle BackColor="#99CCCC" ForeColor="#561420" />
                                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                        <RowStyle BackColor="White" ForeColor="#003399" />
                                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                        <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                        <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                        <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                        <SortedDescendingHeaderStyle BackColor="#002876" />
                                    </asp:GridView>

                                    <asp:Label ID="lbl_review" runat="server" Text="*Marked for review is optional" Visible="false" ForeColor="red" Font-Bold="true" Font-Italic="true"></asp:Label>
                                    <br />

                                    <asp:Button ID="btn_savestat" runat="server" Text="Save review status (Optional)"
                                        BackColor="#561420" BorderColor="#561420" Font-Bold="True" ForeColor="White"
                                        Visible="false" ToolTip="If you want to mark above documents for user(department's internal) review then you can check individual document and click here. It is not mendatory." />
                                    <br />
                                    <br />
                                    <asp:GridView ID="GVDocument1" runat="server" AutoGenerateColumns="False" align="center"
                                        DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                        BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                        <Columns>
                                            <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                            <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                                            <%--   <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Doc_Status") %>' Visible="false" />
                                            --%><%-- <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Doc_Status") %>'Visible="false" ForeColor='<%# Convert.ToString(Eval("Doc_Status")) == "1" ? System.Drawing.Color.Green: Convert.ToString(Eval("StatusID")) == "2" ? System.Drawing.Color.Red: System.Drawing.Color.Purple%>'></asp:Label>--%>
                                            <%--   <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            <asp:ListItem Value="V">Verification Success</asp:ListItem>
                                            <asp:ListItem Value="F">Verification Failed</asp:ListItem>
                                            <asp:ListItem Value="P">Verification Pending</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_remarks" runat="server" Text='<%# Eval("Remarks") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDownload" Text="Show Document" ForeColor="#561420" CommandArgument='<%# Eval("Doc_ID") %>'
                                                        runat="server" OnClick="DownloadFile" BackColor='<%# System.Drawing.ColorTranslator.FromHtml(Eval("color")) %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EditRowStyle ForeColor="#561420" />
                                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                        <RowStyle ForeColor="#003399" />
                                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                        <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                        <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                        <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                        <SortedDescendingHeaderStyle BackColor="#002876" />
                                    </asp:GridView>
                                    <asp:GridView ID="GVpending" runat="server" AutoGenerateColumns="True" align="center"
                                        BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px"
                                        CellPadding="4" ForeColor="#561420">
                                        <EditRowStyle ForeColor="#561420" />
                                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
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
                        </table>
                    </fieldset>
                </div>
            </asp:Panel>
            <asp:ModalPopupExtender ID="mpeSchemePopup" runat="server" PopupControlID="pnlPopUp"
                TargetControlID="btn_updl" BackgroundCssClass="modelPopupBack">
            </asp:ModalPopupExtender>
      <%--  </ContentTemplate>--%>
        <%--    <Triggers>

   

        <asp:PostBackTrigger ControlID = "FileUpload1" />

    </Triggers>--%>
    <%--</asp:UpdatePanel>--%>
    <asp:Panel ID="pnlPopUp" runat="server" Width="70%" BackColor="white" BorderColor="#561420"
        BorderStyle="Solid" BorderWidth="3px" Style="display: none;">
        <br />
        <fieldset class="fieldset" style="width: 90%">
            <table class="mTable">
                <tr>
                    <td>&nbsp
                    </td>
                </tr>
                <tr class="tdCenter">
                    <td>
                        <asp:Label ID="lblPopupHeader" runat="server" CssClass="labelTitle" Text=" :: Upload document :: "></asp:Label>
                        <asp:FileUpload ID="FileUpload1" runat="server" Font-Bold="True" ForeColor="#333333" /><asp:Button
                            ID="btn_upl" runat="server" Text="Upload" BackColor="#561420" Font-Bold="True"
                            ForeColor="White" BorderColor="#561420" />
                        <asp:Button ID="btn_can" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                            ForeColor="White" BorderColor="#561420" />
                    </td>
                </tr>
            </table>
        </fieldset>
        <br />
    </asp:Panel>
</asp:Content>
