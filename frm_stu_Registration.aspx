<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="frm_stu_Registration.aspx.vb" Inherits="CMScholarship.frm_stu_Registration"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .defInput
        {
        }
        .style1
        {
            padding: 0px 0px 0px 60px;
            vertical-align: top;
            width: 40%;
            height: 14px;
        }
        .style2
        {
            width: 60%;
            height: 14px;
        }
        .style16
        {
            vertical-align: top;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
        }
        .style17
        {
            margin-left: 80px;
        }
        .style18
        {
            vertical-align: top;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
            height: 29px;
        }
        .style19
        {
            margin-left: 80px;
            height: 29px;
        }
        .style20
        {
            height: 4px;
        }
        .style21
        {
            vertical-align: top;
            width: 40%;
            height: 40px;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
        }
        .style22
        {
            width: 60%;
            height: 40px;
            margin-left: 80px;
        }
    </style>
   
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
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
                ValidateForm()
            }
            else if (document.getElementById(button_id).value == "Update") {

                if (confirm("Your details will be updated and You need to upload all your documents again, are you sure?")) {

                    document.getElementById('hdn_txt').value = "Yes";
                    ValidateForm()
                } else {

                    document.getElementById('hdn_txt').value = "No";
                }
            }
        }

    </script>
     <script src="./Scripts/aes.js" type="text/javascript"></script>
    <script type="text/javascript">

        function ValidateForm() {
          
            var txtUserName = document.getElementById("MainContent_TabContainer1_TabPanel1_txtAadhar").value;
            //var txtpassword = document.getElementById("MainContent_txt_pass").value;

            if (txtUserName == "") {
                alert('Please enter Aadhaar Number');
                return false;
            }
            //else if (txtpassword == "") {
            //    alert('Please enter Password');
            //    return false;
            //}
            else {
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

                var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserName), key,

                { keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

                document.getElementById("MainContent_TabContainer1_TabPanel1_txtAadhar").value = encryptedlogin



                //var encryptedloginpass = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpassword), key,

                //{ keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

                //document.getElementById("MainContent_txt_pass").value = encryptedloginpass


                //encryptedlogin = encryptedlogin.Replace(" ", "+");
                //var c = encryptedlogin.Length % 4;
                //if ((c) != 0)
                //{encryptedlogin = encryptedlogin.PadRight((imag.Length + (4 - c)), "=");}




                //alert('encrypted Username :' + encryptedlogin);
                //alert('encrypted password :' + encryptedpassword);


                return true
            }
        }
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
        <ContentTemplate>
            <div>
                <table align="right" style="height: 26px">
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
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" 
                    BackColor="#F6F0ED">
                    <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1" BackColor="#F6F0ED">
                        <HeaderTemplate>
                            Registration</HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlCandidateInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate Information:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td class="td-label">
                                                Board/ University
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddl_board" runat="server" Enabled="False">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr id="std" runat="server">
                                            <td class="td-label" runat="server">
                                                Admission
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:RadioButtonList ID="rbl_std" runat="server" Enabled="False" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="S">After 10th(SSC)</asp:ListItem>
                                                    <asp:ListItem Value="H" Selected="True">After 12th(HSC)</asp:ListItem>
                                                    <asp:ListItem Value="D">After Diploma</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="r_stream" runat="server">
                                            <td class="td-label" runat="server">
                                                <asp:Label ID="lbl_strm" runat="server" Text="Stream"></asp:Label>
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:RadioButtonList ID="Rbtn_strm" runat="server" Enabled="False" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="1">Science</asp:ListItem>
                                                    <asp:ListItem Value="2">General</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="r_group" runat="server">
                                            <td class="td-label" runat="server">
                                                <asp:Label ID="Label16" runat="server" Text="Group"></asp:Label>
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:DropDownList ID="ddl_group" runat="server">
                                                    <asp:ListItem Value="S">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="A">Group-A(PCM)</asp:ListItem>
                                                    <asp:ListItem Value="B">Group-B(PCB)</asp:ListItem>
                                                    <asp:ListItem Value="AB">Group-AB(PCMB)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lblstno" runat="server" Text="Seat/ Enrollment Number"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_stno" runat="server" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Sname" runat="server" Text="Name of Candidate"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtNameofstudnt" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Enabled="False" Width="45%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Dob" runat="server" Text="Date of Birth"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtDOB" runat="server" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_gujno" runat="server" Visible="False">
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_jee" runat="server" Text="JEE/GUJCET No"></asp:Label>
                                                </td>
                                                <td class="td-data">
                                                    <asp:TextBox ID="txt_jee" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lblgender" runat="server" Text="Gender"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:RadioButtonList ID="rbGender" runat="server" GroupName="g" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="M">Male</asp:ListItem>
                                                    <asp:ListItem Value="F">Female</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_category" runat="server" Text="Category"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddlCategory" runat="server">
                                                    <asp:ListItem Selected="True">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="General">General</asp:ListItem>
                                                    <asp:ListItem Value="SEBC">SEBC</asp:ListItem>
                                                    <asp:ListItem Value="SC">SC</asp:ListItem>
                                                    <asp:ListItem Value="ST">ST</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_aadhar" runat="server" Text="Aadhaar-No"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtAadhar" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>

                                            <td class="td-label" >
                                                
                                               
                                            </td>
                                            <td class="td-data">
                                             <asp:CheckBox ID="cb_aadh" runat="server" 
                                                    Text=" મારા આધારડેટા નો ઉપયોગ કરવા સંમતિ આપુ છુ" ForeColor="Red"/>
                                                

                                            </td>


                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_rationNo" runat="server" Text="RationCard-No"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtRation" runat="server" MaxLength="20"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="Panel2" runat="server" Visible="False">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate's Disability:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label12" runat="server" Text="Are you belong to Differently Abled(PH) Category?"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:RadioButtonList ID="rbl_disability" runat="server" GroupName="g" RepeatDirection="Horizontal"
                                                    AutoPostBack="True">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_disable" runat="server">
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="Label8" runat="server" Text="Type of Disability"></asp:Label>
                                                    &nbsp;
                                                </td>
                                                <td class="td-data">
                                                    <asp:DropDownList ID="ddl_disabty" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="Label11" runat="server" Text="Percentage(%) of Disability"></asp:Label>
                                                </td>
                                                <td class="td-data">
                                                    <asp:TextBox ID="txt_disability" runat="server" Text="0" onblur="return Max100(this)"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="Pnl_BankAC" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate's Bank A/C Information:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td colspan="2" class="td-label">
                                                <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="સહાય વિદ્યાર્થી ના બેંક ખાતામાં જમા કરવામા આવનાર હોઈ, વિધાર્થી નુ રાષ્ટ્રીયકૃત બેંકમાં ખાતુ હોવુ ફરજીયાત છે. આ બેંક ખાતાની માહિતી નીચે આપવી. વિધાર્થીએ પોતનો આધાર નંબર આ બેંક ખાતા સાથે જોડવાનો રહેશે. જે માટે પોતાની બેંક બ્રાન્ચનો સમ્પર્ક કરવાનો રહૅશે.  "></asp:Label>
                                            </td>
                                        </tr>
                                               <tr>
                                        <td class="style16">
                                            Search IFC Code</td>
                                        <td class="style17">
                                            <asp:TextBox ID="txt_ifs" runat="server"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btn_search" runat="server" BackColor="#561420" 
                                                BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                                                Style="text-align: center" Text="Search" />
                                        </td>
                                    </tr>
                                  
                                        <tr>
                                            <td class="style16">
                                                State<span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLState" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style18">
                                                <asp:Label ID="Label6" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style19">
                                                <asp:DropDownList ID="DDLDistrict" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style16">
                                                <asp:Label ID="Label7" runat="server" Text="Select Bank"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label9" runat="server" Text="Select Branch"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr id="ifsc" runat="server" visible="False">
                                            <td class="td-label" runat="server">
                                                IFS Code<span class="mandotry">*</span>
                                            </td>
                                            <td class="style17" runat="server">
                                                <asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                                <asp:Label ID="Label18" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style16">
                                                <asp:Label ID="Label10" runat="server" Text="Saving Account No."></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:TextBox ID="TxtBankAC" runat="server" MaxLength="20"></asp:TextBox>
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="pnlCommunicationInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Present Residential Address:- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Address" runat="server" Text="Address"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtCAdd1" runat="server" MaxLength="200" Width="200px" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Cdis" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddlCDistrict" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style1">
                                                <asp:Label ID="Label63" runat="server" Text="Taluka"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style2">
                                                <asp:DropDownList ID="ddlCTaluka" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_city" runat="server" Text="City/Village"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddlVillage" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr runat="server" visible="False">
                                            <td class="td-label" runat="server">
                                                <asp:Label ID="lbl_Eward" runat="server" Text="Ward-No"></asp:Label>
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:TextBox ID="txtEWard" runat="server" MaxLength="3" Width="100px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label64" runat="server" Text="Pincode"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtCPincode" runat="server" MaxLength="6" Width="100px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Mobno" runat="server" Text="Mobile No."></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_mobile" runat="server" MaxLength="10" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_LLno" runat="server" Text="Land Line No."></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <b>
                                                    <asp:TextBox ID="txtCStdCode" runat="server" MaxLength="5" Width="7%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                    <asp:TextBox ID="txtCLLNo" runat="server" MaxLength="10" Width="150px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                </b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Cemail" runat="server" Text="Email ID"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txtCEmailID" runat="server" MaxLength="100" Width="25%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <asp:Button ID="btn_next" runat="server" Text="Next" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                                            </td>
                                        </tr>
                                    </table>
                                    <table>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="tabparent" runat="server" TabIndex="2">
                        <HeaderTemplate>
                            Parent's Information</HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlParentInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Parents/Guardian Information:- </legend>
                                    <table width="100%" style="height: 397px">
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_mnmae" runat="server" Text="Name of Mother"></asp:Label><span
                                                    class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txt_mname" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_PANM" runat="server" Text="PAN Number of Mother"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txt_PANM" runat="server" MaxLength="10"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_fname" runat="server" Text="Name of Father/Guardian"></asp:Label><span
                                                    class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txt_fathername" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_PANF" runat="server" Text="PAN Number of Father"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txt_PANF" runat="server" MaxLength="10"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label2" runat="server" Text="Father/Guardian's Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="Txt_FIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event);"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label3" runat="server" Text="Mother's Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="Txt_MIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label4" runat="server" Text="Other Annual Income (if any) (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="Txt_OIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label5" runat="server" Text="Family's Total Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left" style="font-size: x-small">
                                                <asp:TextBox ID="txt_income" runat="server" Enabled="False" Text="0" onblur="GetAlert()"
                                                    onkeypress="return isNumberKey(event)" ClientIDMode="Static" MaxLength="6"></asp:TextBox>
                                                <asp:HiddenField ID="t_income" runat="server" ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style21">
                                                <asp:Label ID="Label13" runat="server" Text="Do you belong to BPL Family?"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style22">
                                                <asp:RadioButtonList ID="rbl_bpl" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td class="style21">
                                                <asp:Label ID="Label19" runat="server" Text="Has your Parent become Martyr (Shahid) during Military / Para Military Services?"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style22">
                                                <asp:RadioButtonList ID="rblMartyr" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                <%--        <tr>
                                            <td class="style21">
                                                <asp:Label ID="Label20" runat="server" Text="Whether annual income of parents is eligible for Income Tax Return?"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style22">
                                                <asp:RadioButtonList ID="rblitreturn" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>--%>

                                        <asp:Panel ID="pnl_Bpl" runat="server" Visible="False">
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_bpl_no" runat="server" Text="Enter BPL Card No"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:TextBox ID="txt_bpl_cardNo" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_bpl_score" runat="server" Text="Enter BPL Score"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:TextBox ID="txt_bpl_score" runat="server" MaxLength="2" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                    </table>
                                </fieldset>
                                <fieldset style="width: 90%">
                                    <table width="100%">
                                        <tr id="ph" runat="server" visible="False">
                                            <td runat="server">
                                                <asp:CheckBox ID="chk_fservice" runat="server" AutoPostBack="True" Text="Has your Parent become Martyr (Shahid) during Military / Para Military Services?" />
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_fatherhd_marytyr" runat="server" Visible="False">
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_fmatyr_hd" runat="server" Text="If Yes"></asp:Label><span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:RadioButtonList ID="rbl_fathersta" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="H">Permanently Disabled</asp:ListItem>
                                                        <asp:ListItem Value="M">Martyr(Shahid)</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_fservice" runat="server" Text="Father's Sevice"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:DropDownList ID="ddl_fservice" runat="server" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                    <asp:TextBox ID="txt_fservice" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="Label22" runat="server" Text="Is your father a Domicile of Gujarat State?"></asp:Label><span
                                                        class="mandotry">*</span>
                                                </td>
                                                <td align="left" colspan="2">
                                                    <asp:RadioButtonList ID="rbCitizen" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Selected="True" Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btn_next2" runat="server" Text="Next" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" TabIndex="3">
                        <HeaderTemplate>
                            <asp:Label ID="lbltp" runat="server" Text="Label">School Information</asp:Label></HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel1" runat="server">
                                <fieldset style="width: 90%">
                                    <legend runat="server" id="l1">-: School Information:- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td colspan="2" class="td-label">
                                                <asp:Label ID="Label17" runat="server" Text="ઉમેદવારે શાળા(school)ને લગતી નીચેની માહિતી school leaving/Transfer Certificate મુજબ ભરવી."
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_schol" runat="server" Text="School Name"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_Schname" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Width="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_ScAdd" runat="server" Text="School Address"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_Sadd" runat="server" MaxLength="200" TextMode="MultiLine" Width="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="rw_Diptype" runat="server" visible="False">
                                            <td class="td-label" runat="server">
                                                <asp:Label ID="lbl_dipdet" runat="server" Text="Diploma in"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:TextBox ID="txt_depdet" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Width="60%"></asp:TextBox>
                                                (e.g.Civil Engineering)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_Schdis" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:DropDownList ID="ddl_Schdis" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_Schtal" runat="server" Text="Taluka"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:DropDownList ID="ddl_Schtaluka" runat="server" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td-label">
                                                    <asp:Label ID="lbl_Schvil" runat="server" Text="Village"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td class="td-data">
                                                    <asp:DropDownList ID="ddl_Svillage" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="pnlExamInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend runat="server" id="l2">-: Details of Class 12th Examination :- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_yr" runat="server" Text="Passing Year"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="td-data">
                                                <asp:Label ID="lbl_pyear" runat="server" Text="Label"></asp:Label>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="Label1" runat="server" Text="Month "></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPMonth" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                <asp:Label ID="lbl_perc" runat="server" Text="Aggregate Percentage of all Subjects"></asp:Label>
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_perc" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="rw_per">
                                            <td class="td-label" runat="server">
                                                <asp:Label ID="lbl_pertile" runat="server" Text="Aggregate Percentile of all Subjects"></asp:Label>
                                            </td>
                                            <td class="td-data" runat="server">
                                                <asp:TextBox ID="txt_perctile" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" class="td-label">
                                                <asp:Label ID="Label14" runat="server" Text="ઉપર જણાવેલ એગ્રિગેટ પર્સઁન્ટાઈલ અથવા પર્સન્ટેજ તમારા બોર્ડ પાસેથી મળેલ છે તો તેમાં કોઇ પણ પ્રકારની વિસંગતતા જણાય તો આપની માર્કશીટ સ્કેન કરી તમામ વિગતો સાથે mysygujarat2017@gmail.com પર મોકલી આપવા વિનંતી. "
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right">
                                                <asp:Button ID="btn_save" runat="server" BackColor="#561420" BorderColor="#561420"
                                                    Font-Bold="True" ForeColor="White" OnClientClick="Confirm(this.id)" 
                                                    Text="Save" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btn_cancel" runat="server" BackColor="#561420" BorderColor="#561420"
                                                    Font-Bold="True" ForeColor="White" Text="Cancel" />
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <%--            <asp:TabPanel ID="TabPanel4" runat="server" TabIndex="4">
                <HeaderTemplate>
                    Bank Information</HeaderTemplate>
                <ContentTemplate>
                    <asp:Panel ID="Panel4" runat="server">
                        <fieldset style="width: 90%">
                            <legend>-: Std:10th (SSC) Information:- </legend>
                            <table width="100%">
                                <tr>
                                    <td class="td-label">
                                        Board
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_board" runat="server" CssClass="dropdown">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        School Name
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_school" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Year of Passing
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_yr" runat="server">
                                            <asp:ListItem>Select Year</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Percentage in SSC
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_perSSC" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                            ControlToValidate="txt_bnk_perSSC" ErrorMessage="Plz, Enter SSC Percentage" 
                                            ForeColor="Red"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset style="width: 90%">
                            <legend>-: Parent/Guardian's Information:- </legend>
                            <table width="100%">
                                <tr>
                                    <td class="td-label">
                                        Parrent/Guardian's Name
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_name" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Relation with applicant
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_relatn" runat="server">
                                            <asp:ListItem Value="0">--Select Relation--</asp:ListItem>
                                            <asp:ListItem Value="1">Father</asp:ListItem>
                                            <asp:ListItem Value="2">Grand Father</asp:ListItem>
                                            <asp:ListItem Value="3">Grand Mother</asp:ListItem>
                                            <asp:ListItem Value="4">Mother</asp:ListItem>
                                            <asp:ListItem Value="5">Uncle</asp:ListItem>
                                            <asp:ListItem Value="6">Husband</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Occupation
                                    </td>
                                    <td class="td-data">
                                        <asp:RadioButtonList ID="rbl_bnk_occuptn" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="1">Salaried</asp:ListItem>
                                            <asp:ListItem Value="2">Farmers</asp:ListItem>
                                            <asp:ListItem Value="3">Professional</asp:ListItem>
                                            <asp:ListItem Value="4">Retiered</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        In Service/Business for
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_fservice" runat="server">
                                            <asp:ListItem Value="1">More than 10 Year</asp:ListItem>
                                            <asp:ListItem Value="2">5 - 10  Year</asp:ListItem>
                                            <asp:ListItem Value="3">3 - 5 Year</asp:ListItem>
                                            <asp:ListItem Value="4">1 - 3 Year</asp:ListItem>
                                            <asp:ListItem Value="5">Less than 1 Year</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Total Annual Family Income
                                    </td>
                                    <td class="td-data">
                                        <asp:RadioButtonList ID="rdl_bnk_incm" runat="server" RepeatDirection="Horizontal"
                                            Enabled="False">
                                            <asp:ListItem Value="1">Upto 4.5 lakh</asp:ListItem>
                                            <asp:ListItem Value="2">More than 4.5 lakh</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Current address
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_curadd" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Permanent address
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_permadd" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Your Current Residence </td>
                                    <td class="td-data">
                                        <asp:RadioButtonList ID="rbl_bnk_house" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="O">Owned</asp:ListItem>
                                            <asp:ListItem Value="R">Rented</asp:ListItem>
                                            <asp:ListItem Value="C">Company /Government Accommodation</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Length of stay at Current Residence
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_stay" runat="server">
                                            <asp:ListItem Value="1">More than 10 Year</asp:ListItem>
                                            <asp:ListItem Value="2">5 - 10  Year</asp:ListItem>
                                            <asp:ListItem Value="3">3 - 5 Year</asp:ListItem>
                                            <asp:ListItem Value="4">1 - 3 Year</asp:ListItem>
                                            <asp:ListItem Value="5">Less than 1 Year</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        KYC / ID Proof
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_kyc" runat="server" AutoPostBack="True">
                                            <asp:ListItem Value="1">Adhar Card</asp:ListItem>
                                            <asp:ListItem Value="2">Voter ID Card</asp:ListItem>
                                            <asp:ListItem Value="3">Driving Licence</asp:ListItem>
                                            <asp:ListItem Value="4">PAN Card</asp:ListItem>
                                            <asp:ListItem Value="5">Passport</asp:ListItem>
                                            <asp:ListItem Value="6">Other</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txt_bnk_kyc" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_bnk_kyc"
                                            WatermarkText="type Document name" Enabled="True">
                                        </asp:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        KYC / ID Proof No
                                    </td>
                                    <td class="td-data">
                                        <asp:TextBox ID="txt_bnk_kycNo" runat="server" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label" rowspan="2">
                                       Assets at Home
                                    </td>
                                    <td class="td-data">
                                        <asp:CheckBoxList ID="chk_bnk_assest" runat="server" RepeatDirection="Horizontal"
                                            RepeatLayout="Flow">
                                            <asp:ListItem Value="1">Car</asp:ListItem>
                                            <asp:ListItem Value="2">Scooter</asp:ListItem>
                                            <asp:ListItem Value="3">Telephone</asp:ListItem>
                                            <asp:ListItem Value="4">Cell Phone</asp:ListItem>
                                            <asp:ListItem Value="5">Computer</asp:ListItem>
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-data">
                                        <asp:CheckBoxList ID="chk_bnk_assest2" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="6">Laptop</asp:ListItem>
                                            <asp:ListItem Value="7">Washing Machine</asp:ListItem>
                                            <asp:ListItem Value="8">Microwave</asp:ListItem>
                                            <asp:ListItem Value="9">TV</asp:ListItem>
                                            <asp:ListItem Value="10">Refrigerator</asp:ListItem>
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1" colspan="2">
                                        (Select DENA Bank District &amp; Branch from where you want to avail education loan)</td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        District
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_district" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td-label">
                                        Branch Of Bank
                                    </td>
                                    <td class="td-data">
                                        <asp:DropDownList ID="ddl_bnk_branch" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_bnk_adm" runat="server" Text="Tick, If Is admission is Finalize and fill the following details"
                                        AutoPostBack="True" />
                                </td>
                            </tr>
                        </table>
                        <asp:Panel ID="pnl_bnk_course" Enabled="False" runat="server">
                            <fieldset style="width: 90%">
                                <legend>-: Course Details:- </legend>
                                <table width="100%">
                                    <tr>
                                        <td class="td-label">
                                            Name of University</td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_uni" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Name of Institute
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_insti" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Address of the Institute
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_instiadd" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Course Applied
                                        </td>
                                        <td class="td-data">
                                            <asp:DropDownList ID="ddl_bnk_course" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Duration of the Course
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_dur" runat="server" MaxLength="3" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                            <asp:DropDownList ID="ddl_Bnk_Dur" runat="server">
                                                <asp:ListItem Value="1">1 Year</asp:ListItem>
                                                <asp:ListItem Value="2">2 Years</asp:ListItem>
                                                <asp:ListItem Value="3">3 Years</asp:ListItem>
                                                <asp:ListItem Value="4">4 Years</asp:ListItem>
                                                <asp:ListItem Value="5">5 Years</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                            <fieldset style="width: 90%">
                                <legend>-: Course Expenses:- </legend>
                                <table width="100%">
                                    <tr>
                                        <td class="td-label">
                                            Yearly Tution Fees
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_tution" runat="server" onkeyup="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Total Course Tution Fees
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_Tot_tution" runat="server" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Yearly Other Fee
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_other" runat="server" onkeyup="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Total Course Other Fee
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_Tot_other" runat="server" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Margin Money
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_margin" runat="server" Enabled="False">0</asp:TextBox>
                                            Rs.
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Maximum Loan Amount
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_bnk_loan" runat="server" Enabled="False">0</asp:TextBox>
                                            Rs.
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </asp:Panel>
                        <table width="100%">
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <asp:Button ID="btn_bnk_save" runat="server" Text="Submit" value="clear" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </ContentTemplate>
            </asp:TabPanel>
                    --%>
                </asp:TabContainer>
                <table style="width: 90%">
                    <tr>
                        <td style="text-align: center">
                            <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
