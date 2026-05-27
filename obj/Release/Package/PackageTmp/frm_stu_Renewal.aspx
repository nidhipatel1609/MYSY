<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/renewalmaster.Master"
    CodeBehind="frm_stu_Renewal.aspx.vb" Inherits="CMScholarship.frm_stu_Renewal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .defInput
        {
        }
        .style1
        {
            width: 706px;
        }
        u
        {
            text-decoration: underline;
        }
        .style17
        {
            vertical-align: top;
            width: 47%;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
            height: 27px;
        }
        .style18
        {
            height: 27px;
        }
        .style24
        {
            width: 35px;
        }
        .style25
        {
            width: 62px;
        }
        .style26
        {
            height: 34px;
        }
        .style31
        {
            width: 60%;
            height: 29px;
            margin-left: 80px;
        }
        .style32
        {
            vertical-align: middle;
            width: 47%;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
        }
        .style33
        {
            width: 10%;
        }
    </style>
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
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
            var yr = parseInt(document.getElementById('<%=lbl_ren_yr.ClientID%>').value)
            // var total = yr * sum


            //            if (total > 750000) {

            //                document.getElementById('rbl_amount_2').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'none';
            //                document.getElementById('tbl_7lac').style.display = 'inline-table';

            //            }

            //            else if (total <= 400000) {
            //                document.getElementById('rbl_amount_0').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'none';
            //                document.getElementById('tbl_7lac').style.display = 'none';
            //            }
            //            else if (total > 400000 || total <= 750000) {

            //                document.getElementById('rbl_amount_1').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'inline-table';
            //                document.getElementById('tbl_7lac').style.display = 'none';
            //            }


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
        function isNumberKey2() {
            char = 'abcdefghijklmnopqrstuvwxyz'.charAt(code);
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
            <ContentTemplate>
                <fieldset style="width: 90%">
                    <legend>-: Admission Details:- </legend>
                    <table width="100%" runat="server" id="studetal" visible="false" cellspacing="7"
                        cellpadding="2">
                        <tr>
                            <td colspan="2">
                                <table align="right" style="height: 13px; width: 100%;">
                                    <tr>
                                        <td colspan="3" style="margin-left: 40px" class="style26">
                                            <asp:Label ID="lbl_ren_yr" runat="server" Text="Label" ForeColor="Red" Font-Bold="True"></asp:Label><br />
                                            <%-- "* Before Filling this Admission related Information,Candidate is requested to make sure that his/her admission is finalized."
                                            <asp:Label ID="lblmsg3" runat="server" Text="ઓનલાઇન અરજી લોક (Lock) કર્યા બાદ ઉમેદવાર કોઇપણ વિગતો માં ફેરફાર કરી શકશે નહિ."
                                                ForeColor="Red"></asp:Label>--%>
                                        </td>
                                        <%--* It is assumed that Candidate is not going to change his/her final admission.
                                        * Once this information is filled & locked,candidate will be unable to change the detail.--%>
                                    </tr>
                                    <tr>
                                        <td align="right" class="style1">
                                            <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                                                Width="20px" Visible="false" />
                                        </td>
                                        <td>
                                            <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                                Width="21px" Visible="false" />
                                        </td>
                                        <td align="right">
                                            <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"
                                                Width="200px"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name:
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_name" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                HSC passing year:
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_hscyr" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name Of the University&nbsp;
                            </td>
                            <td class="td-data">
                                <%-- <asp:DropDownList ID="ddl_uni" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_othuni" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                    Height="27px" Width="279px"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_othuni"
                                    WatermarkText="Enter University " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>--%>
                                <asp:Label ID="lbl_uni" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of the Programme
                            </td>
                            <td class="td-data">
                                <%-- <asp:DropDownList ID="ddl_programe" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_othprograme" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txt_othprograme"
                                    WatermarkText="Enter Programme " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>--%>
                                <asp:Label ID="lbl_programe" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of the Institute
                            </td>
                            <td class="td-data">
                                <%-- <asp:DropDownList ID="ddl_institute" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_oth_inst" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                    Height="24px" Width="282px"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txt_oth_inst"
                                    WatermarkText="Enter Institute " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>--%>
                                <asp:Label ID="lbl_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of the Branch
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_course" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Type of Institute
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_Type_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Tution Fees (Rs.)
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_pre_fees" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Total sahay received in previous year(in Rs.)
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_pre_eli_amt" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Tuition fees sahay (in Rs.)
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_tut_fee_sahay" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Book-equipment sahay (in Rs.)
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_book_equip_sahay" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Hostel-food sahay (in Rs.)
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_hostel_sahay" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                            <td class="style32">
                                Bank information
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_bank_info" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Bank IFSC code
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_bnk_ifsc" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Bank account number
                            </td>
                            <td class="td-data">
                                <asp:Label ID="lbl_bnk_act" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td class="td-label">
                                Enrollment number <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="Txt_en_no" runat="server" MaxLength="20"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                State<span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="DDLState" runat="server" AutoPostBack="True" Enabled="False">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                <asp:Label ID="Label6" runat="server" Text="District"></asp:Label>
                                <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="DDLDistrict" runat="server" AutoPostBack="True" Enabled="False">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                <asp:Label ID="Label7" runat="server" Text="Select Bank"></asp:Label>
                                <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True" Enabled="False">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                <asp:Label ID="Label9" runat="server" Text="Select Branch"></asp:Label>
                                <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True" Enabled="False">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="ifsc" runat="server" visible="False">
                            <td id="Td1" class="td-label" runat="server">
                                IFSC Code<span class="mandotry">*</span>
                            </td>
                            <td id="Td2" class="td-data" runat="server">
                                <asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                <asp:Label ID="Label10" runat="server" Text="Saving Account No."></asp:Label>
                                <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="TxtBankAC" runat="server" MaxLength="20" Enabled="False"></asp:TextBox>
                                &nbsp;
                            </td>
                        </tr>
                        <%--        <tr>
                            <td class="td-label">
                                Do you have Aadhar card?
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbl_aadhar" runat="server" AutoPostBack="True" Height="20px"
                                    RepeatDirection="Horizontal" RepeatLayout="Flow" Width="250px">
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="0">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>--%>
                        <tr runat="server" id="r_aad" visible="true">
                            <td class="td-label">
                                Aadhaar card number <span class="mandotry">*</span>
                            </td>
                            <td>
                                <table>
                                    <tr>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_aadhar" runat="server" MaxLength="12" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Do you have Ration card?
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbl_ration" runat="server" AutoPostBack="True" Height="20px"
                                    RepeatDirection="Horizontal" RepeatLayout="Flow" Width="250px">
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="0">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr runat="server" id="r_rat" visible="false">
                            <td class="td-label">
                                Ration card number
                            </td>
                            <td>
                                <table>
                                    <tr>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_ration" runat="server" MaxLength="20"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%--    <tr>
                            <td class="style16">
                                Renewal for Academic year 
                            </td>
                            <td class="td-data">
                                &nbsp;</td>
                        </tr>--%>
                        <tr>
                            <td class="td-label">
                                Exam System <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rbl_sys" runat="server" RepeatDirection="Horizontal" AutoPostBack="True"
                                    Height="20px" Width="250px" RepeatLayout="Flow">
                                    <asp:ListItem Value="1">Yearly </asp:ListItem>
                                    <asp:ListItem Value="0">Semester</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Result System <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rbl_result" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                    Width="250px" Height="20px" RepeatLayout="Flow">
                                    <asp:ListItem Value="1">Mark </asp:ListItem>
                                    <asp:ListItem Value="0">Grade</asp:ListItem>
                                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr runat="server" id="ma_row" visible="false">
                            <td class="style17">
                                Marks obtained <span class="mandotry">*</span>
                                <br />
                                <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="(Please enter total marks obtained for all subjects )"></asp:Label>
                            </td>
                            <td class="style18">
                                <table width="100%">
                                    <tr runat="server" id="m1" visible="false">
                                        <td width="70%">
                                            For
                                            <asp:Label ID="sem1" runat="server" align="right" Text="Semester"></asp:Label>
                                            &nbsp;total marks obtained
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="m_1_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td width="10%">
                                            out of
                                        </td>
                                        <td class="style33">
                                            <asp:TextBox ID="m_1_2" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                OnTextChanged="m_1_2_TextChanged" AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td>
                                            =
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="m_1_3" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td>
                                            %
                                        </td>
                                    </tr>
                                    <tr runat="server" id="m2" visible="false">
                                        <td width="70%">
                                            &nbsp;For
                                            <asp:Label ID="sem2" runat="server" align="right" Text="Semester"></asp:Label>
                                            &nbsp;total marks obtained
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="m_2_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td width="10%">
                                            out of
                                        </td>
                                        <td class="style33">
                                            <asp:TextBox ID="m_2_2" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                OnTextChanged="m_2_2_TextChanged" AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td>
                                            =
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="m_2_3" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td>
                                            %
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="gr_row" runat="server" visible="false">
                            <td class="style32">
                                Grade(SPI) <span class="mandotry">*<br />
                                </span>&nbsp;<asp:Label ID="Label2" runat="server" ForeColor="Red" Text="(Please enter total marks obtained for all subjects )"></asp:Label>
                            </td>
                            <td>
                                <table>
                                    <tr runat="server" id="gr1" visible="false">
                                        <td width="20%">
                                            <asp:Label ID="sp1" runat="server" align="right" Text="Semester"></asp:Label>
                                        </td>
                                        <td class="style24">
                                            <asp:TextBox ID="g_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td>
                                            SPI out of
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddl_g_1" runat="server" AutoPostBack="True">
                                                <asp:ListItem Selected="True">5</asp:ListItem>
                                                <asp:ListItem>10</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            Equivalent percentage
                                        </td>
                                        <td class="style25">
                                            <asp:TextBox ID="g_1_1" runat="server" AutoPostBack="True" onkeypress="return isNumberKey(event)"
                                                Width="40px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr runat="server" id="gr2" visible="false">
                                        <td width="20%">
                                            <asp:Label ID="sp2" runat="server" align="right" Text="Semester"></asp:Label>
                                        </td>
                                        <td class="style24">
                                            <asp:TextBox ID="g_2" runat="server" Width="40px" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True"></asp:TextBox>
                                        </td>
                                        <td>
                                            SPI out of
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddl_g_2" runat="server" AutoPostBack="True">
                                                <asp:ListItem Selected="True">5</asp:ListItem>
                                                <asp:ListItem>10</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            Equivalent percentage
                                        </td>
                                        <td class="style25">
                                            <asp:TextBox ID="g_2_1" runat="server" AutoPostBack="True" onkeypress="return isNumberKey(event)"
                                                Width="40px"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Is your attendance more than 75%?<span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rdl_attendance" runat="server" RepeatDirection="Horizontal"
                                    Width="250px" Height="20px" RepeatLayout="Flow">
                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Has any disciplinary action been taken by institute against you? <span class="mandotry">
                                    *</span>
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rdl_discipline" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                    Width="250px" Height="20px" RepeatLayout="Flow">
                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr runat="server" id="dis1" visible="false">
                            <td class="style32">
                                Please enter details<span class="mandotry">*</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_desp_det" runat="server" Width="100%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Yearly Tution Fees (Rs.)<span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_tut_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                    Enabled="False">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Yearly Other Fees (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="style31">
                                <asp:TextBox ID="txt_oth_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                    Enabled="False">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style32">
                                Yearly Total Fees (Rs.)
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_Tot_fees" runat="server" Enabled="False" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                <asp:HiddenField ID="hdn_tot" runat="server" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset style="width: 90%">
                    <legend>-: Hostel Details:- </legend>
                    <table width="100%">
                        <%--          <tr>
                                <td colspan="2">
                                    <table align="right" style="height: 13px; width: 100%;">
                                        <tr>
                                            <td align="right" class="style1">
                                                <asp:Image ID="Image1" runat="server" Height="16px" ImageUrl="~/image/lock.png" Width="20px"
                                                    Visible="False" />
                                            </td>
                                            <td>
                                                <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                                    Width="21px" Visible="False" />
                                            </td>
                                            <td align="right">
                                                <asp:Label ID="Label3" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        --%>
                        <%--  <tr runat="server" id="tr_sh" visible="false">
                            <td class="td-label">
                                Are you staying in same Hostel?
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rbl_sh" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                    <asp:ListItem Value="Y" Selected="True">Yes </asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                       </tr>

                        --%>
                        <tr>
                            <td class="td-label">
                                Are you staying in Hostel located at other than present residential taluka? :
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rbl_hostel" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="True">
                                    <asp:ListItem Value="Y">Yes </asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <asp:Panel ID="pnl_hostel_data" runat="server" Visible="False">
                            <tr>
                                <td class="td-label">
                                    Type of Hostel- :
                                </td>
                                <td class="td-data">
                                    <asp:RadioButtonList ID="rbl_hostel_type" runat="server" RepeatDirection="Horizontal"
                                        AutoPostBack="True">
                                        <asp:ListItem Value="G">Government / Grant-in-aid(GIA) </asp:ListItem>
                                        <asp:ListItem Value="P">Private</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <asp:Panel ID="pnl_pri" runat="server" Visible="False">
                                <tr>
                                    <td class="td-label">
                                        Room No:<span class="mandotry">*</span>
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_room" runat="server" Width="50px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Block No:<span class="mandotry">*</span>
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_block" runat="server" Width="50px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Address:<span class="mandotry">*</span>
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox runat="server" MaxLength="200" TextMode="MultiLine" Width="200px" ID="txt_add_hostel"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        <asp:Label ID="lbl_Cdis" runat="server" Text="District"></asp:Label><span class="mandotry">*</span>
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddlCDistrict" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        <asp:Label ID="Label63" runat="server" Text="Taluka"></asp:Label><span class="mandotry">*</span>
                                    </td>
                                    <td class="style2">
                                        <asp:DropDownList ID="ddlCTaluka" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        <asp:Label ID="lbl_city" runat="server" Text="City/Village"></asp:Label><span class="mandotry">*</span>
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddlVillage" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <asp:Label ID="Label3" runat="server" Text="Label" ForeColor="Red">આપે ગુજરાત રાજ્ય બહારની સંસ્થામાં પ્રવેશ મેળવી હોસ્ટેલમાં રહેતા હોય તો Taluka ,District અને State માં Out of Gujarat સીલેકટ કરવું. હોસ્ટેલના એડ્રેસમાં Taluka ,District અને State ની વિગતો આપવી.</asp:Label>
                                </tr>
                            </asp:Panel>
                        </asp:Panel>
                    </table>
                </fieldset>
                <table width="100%">
                    <tr>
                        <td align="center" colspan="2">
                            <table align="center">
                                <tr>
                                    <td align="center" colspan="2">
                                        <asp:Button ID="btn_save" runat="server" Text="Save" BackColor="#561420" Font-Bold="True"
                                            ForeColor="White" BorderColor="#561420" />
                                        <asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                                            ForeColor="White" BorderColor="#561420" />
                                    </td>
                                </tr>
                            </table>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
