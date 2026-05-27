<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="Frm_Admission.aspx.vb" Inherits="CMScholarship.Frm_Admission" ViewStateEncryptionMode="Always"
    EnableViewStateMac="true" %>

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
            var yr = parseInt(document.getElementById('<%= ddl_duration.ClientID%>').value)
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
        function Confirm2(button_id) {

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
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div>
               <table align="right">
                    <tr>
                        <td>
                            <asp:Image ID="ing_lock" runat="server" Height="21px" ImageUrl="~/image/lock.png"
                                Width="24px" Visible="false" />
                        </td>
                        <td>
                            <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                Width="27px" Visible="false" />
                        </td>
                        <td align="right">
                            <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_name" runat="server" Font-Bold="True" ForeColor="#000099"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lbl_seatno" runat="server" Font-Bold="True" ForeColor="#000099"></asp:Label>
                        </td>
                    </tr>
                </table>
        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" AutoPostBack="True"
            BackColor="#F6F0ED">
            <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1">
                <HeaderTemplate>
                    Admission Details</HeaderTemplate>
                <ContentTemplate>
                    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
                        <ContentTemplate>
                            <fieldset style="width: 90%">
                                <legend>-: Admission Details:- </legend>

                                <table width="100%">
                                    <tr>
                                        <td colspan="2">
                                            <table align="right" style="height: 13px; width: 100%;">
                                                <tr>
                                                    <td colspan="3" style="margin-left: 40px">
                                                        <asp:Label ID="lblmsg1" runat="server" Text="પ્રવેશ સંબધિત માહિતી ભરતા પહેલા ઉમેદવાર નો પ્રવેશ આખરી (Final) થયેલ હોવો જોઇશે, આથી ઉમેદવારે પોતાનો પ્રવેશ આખરી (Final) થાય ત્યાર બાદ જ પ્રવેશ સંબંધિત વિગતો ભરવી, ઓનલાઇન અરજી લોક (Lock) કર્યા બાદ ઉમેદવાર કોઇપણ વિગતો માં ફેરફાર કરી શકશે નહિ."
                                                            ForeColor="Red"></asp:Label><br />
                                                        <%-- "* Before Filling this Admission related Information,Candidate is requested to make sure that his/her admission is finalized."
                                            <asp:Label ID="lblmsg3" runat="server" Text="ઓનલાઇન અરજી લોક (Lock) કર્યા બાદ ઉમેદવાર કોઇપણ વિગતો માં ફેરફાર કરી શકશે નહિ."
                                                ForeColor="Red"></asp:Label>--%>
                                                    </td>
                                                    <%--* It is assumed that Candidate is not going to change his/her final admission.
                                        * Once this information is filled & locked,candidate will be unable to change the detail.--%>
                                                </tr>
                                      <%--          <tr>
                                                    <td align="right" class="style1">
                                                        <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                                                            Width="20px" Visible="false" />
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                                            Width="21px" Visible="false" />
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                                                    </td>
                                                </tr>--%>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr id="r_guj" runat="server" visible="false">
                                        <td class="td-label">
                                            Have you taken Admission in :
                                        </td>
                                        <td class="td-data">
                                            <%--<asp:DropDownList ID="ddl_state" runat="server" AutoPostBack="True">
                                    <asp:ListItem Value="-1">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">Gujarat</asp:ListItem>
                                    <asp:ListItem Value="0">Other</asp:ListItem>
                                </asp:DropDownList>--%>
                                            <asp:RadioButtonList ID="rbl_state" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                                <%--<asp:ListItem Value="1" Selected="True">Gujarat State/IIT/NIT </asp:ListItem>   --%>
                                                <asp:ListItem Value="1" Selected="True">Gujarat State </asp:ListItem>
                                                <%--<asp:ListItem Value="0">Other</asp:ListItem>--%>
                                                <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                            </asp:RadioButtonList>
                                            <asp:TextBox ID="txt_oth_state" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_oth_state"
                                                WatermarkText="Enter State " WatermarkCssClass="watermark">
                                            </asp:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Name of the University&nbsp;
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_uni" runat="server" AutoPostBack="True"  style="width: 50%; position: relative">
                                            </asp:DropDownList>
                                            <asp:TextBox ID="txt_othuni" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                                 Width="200px"></asp:TextBox>
                                            <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_othuni"
                                                WatermarkText="Enter University " WatermarkCssClass="watermark">
                                            </asp:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Name of&nbsp; the Programme <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_programe" runat="server" AutoPostBack="True"  style="width: 50%; position: relative; top: 0px; left: 0px;">
                                            </asp:DropDownList>
                                            <asp:TextBox ID="txt_othprograme" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                                Width="200px"></asp:TextBox>
                                            <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txt_othprograme"
                                                WatermarkText="Enter Programme " WatermarkCssClass="watermark">
                                            </asp:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Name of the Institute <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_institute" runat="server" AutoPostBack="True"  style="width: 50%; position: relative">
                                            </asp:DropDownList>
                                            <asp:TextBox ID="txt_oth_inst" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                                 Width="200px"></asp:TextBox>
                                            <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txt_oth_inst"
                                                WatermarkText="Enter Institute " WatermarkCssClass="watermark">
                                            </asp:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Name of the Branch <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_course" runat="server" AutoPostBack="True" style="width: 50%; position: relative">
                                            </asp:DropDownList>
                                            <asp:TextBox ID="Txt_oth_course" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                                Width="200px"></asp:TextBox>
                                            <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="Txt_oth_course"
                                                WatermarkText="Enter Course " WatermarkCssClass="watermark">
                                            </asp:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Type of Institute <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:RadioButtonList ID="rdl_Type_inst" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="G">Goverment </asp:ListItem>
                                                <asp:ListItem Value="A">Grant-in-Aid</asp:ListItem>
                                                <asp:ListItem Value="S">Self Financed</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Institute Address <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_inst_add" runat="server" TextMode="MultiLine" Width="45%"></asp:TextBox>
                                        </td>
                                    </tr>
                                    
<asp:Panel ID="pnl_dis_tal" runat="server">

                                        <tr>
                                            <td class="td-label">
                                                District<span class="mandotry">*</span>&nbsp;
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddl_dist" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                Taluka<span class="mandotry">*</span>&nbsp;
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddl_taluka" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                         
                         </asp:Panel>
                                 
                                    <tr>
                                        <td class="td-label">
                                            Pincode <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_pincode" runat="server" onkeypress="return isNumberKey(event)"
                                                MaxLength="6"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Duration of Programme <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_duration" runat="server" AutoPostBack="True">
                                                <asp:ListItem Value="0">--Select Year--</asp:ListItem>
                                                <asp:ListItem Value="2"> 2 Years</asp:ListItem>
                                                <asp:ListItem Value="3"> 3 Years</asp:ListItem>
                                                <asp:ListItem Value="4"> 4 Years</asp:ListItem>
                                                <asp:ListItem Value="5"> 5 Years</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Have you taken Admission on NRI Seat?:<span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:RadioButtonList ID="rbl_NRI" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                <asp:ListItem Value="N">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="r_tfw" runat="server">
                                        <td class="td-label">
                                            Have you taken Admission on Tuition Fee Waiver (TFW) Seats?<span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:RadioButtonList ID="rbl_TFW" runat="server" RepeatDirection="Horizontal" 
                                                AutoPostBack="True" style="height: 26px">
                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                <asp:ListItem Value="N" >No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Have you applied for any other Scholarship Scheame?<span class="mandotry">*</span>
                                            :
                                        </td>
                                        <td class="td-data">
                                            <asp:RadioButtonList ID="rbl_othSch" runat="server" RepeatDirection="Horizontal"
                                                AutoPostBack="True">
                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                <asp:ListItem Value="N">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="r_othsch" runat="server" visible="false">
                                        <td class="td-label">
                                            Name of other Scholarship
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_othSch" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Yearly Tuition Fees (Rs.) <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_tut_fees" runat="server" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True" Enabled="False"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Yearly other Fees (Rs.) <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_oth_fees" runat="server" onkeypress="return isNumberKey(event)"
                                                AutoPostBack="True"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Yearly Total Fees (Rs.) <span class="mandotry">*</span>
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_Tot_fees" runat="server" Enabled="False" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            <asp:HiddenField ID="hdn_tot" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style='width: 100%'>
                                            <table id="tbl_4lac" runat="server" style='display: none; width: 100%' clientidmode="Static">
                                                <tr>
                                                    <td class="td-label">
                                                        Name of Guarantor
                                                    </td>
                                                    <td class="td-data">
                                                        <asp:TextBox ID="txt_Guarantor" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                        <span class="mandotry">*</span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="td-label">
                                                        Address
                                                    </td>
                                                    <td class="td-data">
                                                        <asp:TextBox ID="txt_address" runat="server"></asp:TextBox>
                                                        <span class="mandotry">*</span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="td-label">
                                                        State
                                                    </td>
                                                    <td class="td-data">
                                                        <asp:TextBox ID="txt_state" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                        <span class="mandotry">*</span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="td-label">
                                                        City
                                                    </td>
                                                    <td class="td-data">
                                                        <asp:TextBox ID="txt_city" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                        <span class="mandotry">*</span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="td-label">
                                                        Pincode
                                                    </td>
                                                    <td class="td-data">
                                                        <asp:TextBox ID="txt_pincde" runat="server" MaxLength="6" Text="0"></asp:TextBox>
                                                        <span class="mandotry">*</span>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table id="tbl_7lac" runat="server" style='display: none; width: 100%' clientidmode="Static">
                                                <caption>
                                                    &gt;
                                                    <tr>
                                                        <td class="td-label">
                                                            Nature of Security
                                                        </td>
                                                        <td class="td-data">
                                                            <asp:TextBox ID="txt_security" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                            <span class="mandotry">*</span>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="td-label">
                                                            Location
                                                        </td>
                                                        <td class="td-data">
                                                            <asp:TextBox ID="txt_location" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                            <span class="mandotry">*</span>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="td-label">
                                                            Present Value
                                                        </td>
                                                        <td class="td-data">
                                                            <asp:TextBox ID="txt_presentvlue" runat="server" onkeypress="return isNumberKey(event)"
                                                                Text="0"></asp:TextBox>
                                                            <span class="mandotry">*</span>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="td-label">
                                                            Original Value
                                                        </td>
                                                        <td class="td-data">
                                                            <asp:TextBox ID="txt_originalvlue" runat="server" onkeypress="return isNumberKey(event)"
                                                                Text="0"></asp:TextBox>
                                                            <span class="mandotry">*</span>
                                                        </td>
                                                    </tr>
                                                </caption>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <%--<asp:Button ID="btn_save" runat="server" Text="Save" />
                                            <asp:Button ID="btn_cancel" runat="server" ForeColor="#0066FF" Text="Back" />--%>
                                        </td>
                                        <%-- <td>
                                <asp:Button ID="btn_lock" runat="server" Text="Lock" OnClientClick="Confirm()" Enabled="False" />
                                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                                <asp:Button ID="btn_ApplPRINT" runat="server" Enabled="False" Text="Print Application" />
                            </td>--%>
                                    </tr>
                                </table>
                            </fieldset>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <table width="100%">
                        <tr width="100%">
                            <td align="center" width="100%">
                                <asp:Button runat="server" Text="Next" ID="btn_next"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:TabPanel>
            <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel2" TabIndex="2">
                <HeaderTemplate>
                    Hostel and Book Grant Details</HeaderTemplate>
                <ContentTemplate>
                    <fieldset style="width: 90%">
                        <legend>-: One Time Book Grant:- </legend>
                        <table width="100%" >
                            <tr>
                                <td>
                                    You are eligible for Book Grant of Rs. :
                                    <asp:Label ID="lbl_bookgrant" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset style="width: 90%">
                        <legend>-: Hostel Details:- </legend>
                        <table width="100%">
                            <tr>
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
                                                <asp:Label ID="Label2" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-label">
                                    Are you staying in Hostel located at other than present&nbsp; taluka of residence? :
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
                                    <asp:Label ID="Label3" runat="server" Text="Label" ForeColor="Red"></asp:Label>
                                </tr>
                                    </asp:Panel>
                                    </asp:Panel>
                            <tr>
                                <td align="center" colspan="2">
                                    <table align="center">
                                        <tr>
                                            <td>
                                                <asp:Button ID="btn_save" runat="server" Text="Save" OnClientClick="Confirm2(this.id)"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"/>
                                                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btn_cancel" runat="server"  Text="Back"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                                            </td>
                                        </tr>
                                    </table>
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </ContentTemplate>
            </asp:TabPanel>
        </asp:TabContainer>
        </div>
    </div>
    <%--    <table align="center">
    <tr>
    <td>  <asp:Button ID="btn_next" runat="server" Text="Next" /></td>
    </tr>
    </table>--%>
</asp:Content>
