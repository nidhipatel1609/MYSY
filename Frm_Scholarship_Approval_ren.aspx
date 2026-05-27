<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
 CodeBehind="Frm_Scholarship_Approval_ren.aspx.vb" Inherits="CMScholarship.Frm_Scholarship_Approval_ren" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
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
    <div id="divStudentDetails" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Candidate Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td width="20%">
                        Name
                    </td>
                    <td width="55%">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td width="15%">
                        SC/ST
                        <asp:Label ID="lblCategory" runat="server" Text="Category"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        Martyr/Disable
                    </td>
                    <td>
                        <asp:Label ID="lbl_maryr" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        College District
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_col_dis" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        &lt;50 LR Taluka
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_lr_tal" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        College Taluka
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_col_tal" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        Differently Abled(PH)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_ph" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        College Name
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_col_name" runat="server" Text="Label"></asp:Label>
                        <td align="left">
                            Annual Income
                        </td>
                        <td class="td-data">
                            <asp:Label ID="lbl_Annual_Incm" runat="server" Text="Label"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td align="left">
                        College Type
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_col_type" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" width="20%">
                        Tuition Fees
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_tution_fees" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr id="O_s" runat ="server" visible ="false">
                    <td>Other scholarship Apply
                    </td>
                    <td colspan="3">
                        <asp:Label ID="lbl_Scholarship_apply" runat="server" Text="Label" 
                            style="color: #CC3300; font-weight: 700"></asp:Label>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="divstudentrendetail" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Candidate's Previous Year Details:-</legend>
            <table align="center" class="Login" width="100%">
                <tr><td>&nbsp;</td>
                    <td colspan="4" align="right" class="style16">
                        <strong>Renewal Print Id:</strong> 
                        <asp:Label ID="lbl_ren_print" runat="server" Text="Label" 
                            style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
               <tr>
                    
                    <td align="left" class="style16" >
                        Renwewal for year
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_ren_yr" runat="server" Text="Label"></asp:Label>
                    </td>
                     <td align="left"  colspan ="1" class="style16" >
                        Yearly Tuition Fee(Rs.)
                    </td> 
                     <td class="style16" >
                        <asp:Label ID="lbl_ren_tut_fee" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
               
                
                <tr>
                    
                    <td align="left" >
                        Percentage
                    </td>
                    <td >
                        <asp:Label ID="lbl_ren_per" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left"  colspan ="1">
                        Yearly other Fee&nbsp;&nbsp; (Rs.)
                    </td>
                    <td >
                        <asp:Label ID="lbl_ren_oth_fee" runat="server" Text="Label"></asp:Label>
                    </td>

                </tr>
                
                
            
          
                <tr>
                    <td colspan ="2"></td>
                    <td align="left" >
                        Yearly Total Fee&nbsp;&nbsp; (Rs.)
                    </td>
                    <td>
                        <asp:Label ID="lbl_ren_tot_fee" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>


    <div id="div1" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Enter Candidate&#39;s Details For
                
                
                                            <asp:Label ID="lbl_ren_yr0" runat="server" 
                    Text="Label" Font-Bold="True"></asp:Label>
                
                
                &nbsp;:-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                <td>
                
                
                                            &nbsp;</td>
                
                </tr>
                
                <tr>
                    <td width="15%">
                        Enrollment No
                    </td>
                    <td width="30%">
                        <asp:TextBox ID="txt_enrol_No" runat="server" ClientIDMode="Static" onkeypress="return IsAlphaNumeric(event);"
                            ondrop="return false;"></asp:TextBox>
                        <span id="error" style="color: Red; display: none">* Special Characters not allowed</span>
                    </td>
                    <td width="15%">
                        Tuition Fee Waiver
                    </td>
                    <td width="30%" align="left">
                        <asp:RadioButtonList ID="rbl_tut_wier" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                            <asp:ListItem Selected Value="N">No</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td width="15%">
                        Final Tuition Fee
                    </td>
                    <td width="30%">
                        <asp:TextBox ID="txt_fin_fee" runat="server" onkeypress="return isNumberKey(event)"
                            ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                    </td>
                    <td width="20%">
                        Eligible Scholarship Amount
                    </td>
                    <td width="25%">
                        <asp:TextBox ID="txt_eli_amt" runat="server" onkeypress="return isNumberKey(event)"
                            ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="15%">
                        Other Scholarship
                    </td>
                    <td width="30%" align="left">
                        <asp:RadioButtonList ID="rbl_scho" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                            <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td width="30%" align="left">
                        <asp:Label ID="lbl_remark" runat="server" Text="  Details of Scholarships(If Yes)"
                            Visible="false"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_remark" runat="server" TextMode="MultiLine" Width="196px" Visible="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <asp:Button ID="btn_save" runat="server" Text="Save" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
</asp:Content>
