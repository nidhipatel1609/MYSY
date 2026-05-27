<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/delay.Master" CodeBehind="Frm_Del_Reg.aspx.vb" Inherits="CMScholarship.Frm_Del_Reg" %>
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
        .auto-style1 {
            width: 60%;
        }
        .auto-style2 {
            width: 151px;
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
                document.getElementById('hdn_txt').value = "Yes";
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
          
            var txtUserName = document.getElementById("MainContent_txtAadhar").value;
            //var txtUserNameM = document.getElementById("MainContent_txt_maadh").value;
            //var txtUserNameF = document.getElementById("MainContent_txt_faadh").value;

            //var txtpassword = document.getElementById("MainContent_txt_pass").value;

            if (txtUserName.length != 12) {
                document.getElementById("MainContent_txtAadhar").value = ""
                txtUserName = ""
                document.getElementById('go_enc').value = "sa";
                return false

            }


            //else if ( txtUserNameM.length != 12 ) {
            //    document.getElementById("MainContent_txt_maadh").value = ""

            //    txtUserNameM = ""
            //    document.getElementById('go_enc').value = "ma";
            //    return false
            //}


            //else if ( txtUserNameF.length != 12 ) {
            //    document.getElementById("MainContent_txt_faadh").value = ""
            //    txtUserNameF = ""
            //    document.getElementById('go_enc').value = "fa";
            //    return false
            //}




            //else if (txtUserName == "" || txtUserNameM == "" || txtUserNameF=="") {
            //else if (txtUserName == "" ) {
            //    alert('Please enter proper Aadhaar Number');
            //    document.getElementById('go_enc').value = "No";
            //    return false;
            //}
            else {
                document.getElementById('go_enc').value = "Yes";
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

                var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserName), key,

                { keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

                document.getElementById("MainContent_txtAadhar").value = encryptedlogin


                // var encryptedloginM = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserNameM), key,

                //{ keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

                // document.getElementById("MainContent_txt_maadh").value = encryptedloginM


                //var encryptedloginF = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserNameF), key,

                //{ keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

                //document.getElementById("MainContent_txt_faadh").value = encryptedloginF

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

        function noCopyMouse(e) {
            var isRight = (e.button) ? (e.button == 2) : (e.which == 3);


            if (isRight) {
                alert('Copy/Paste is not allowed kindly type.');
                return false;
            }
            return true;
        }


        function noCopyKey(e) {
            var forbiddenKeys = new Array('c', 'x', 'v');
            var keyCode = (e.keyCode) ? e.keyCode : e.which;
            var isCtrl;


            if (window.event)
                isCtrl = e.ctrlKey
            else
                isCtrl = (window.Event) ? ((e.modifiers & Event.CTRL_MASK) == Event.CTRL_MASK) : false;


            if (isCtrl) {
                for (i = 0; i < forbiddenKeys.length; i++) {
                    if (forbiddenKeys[i] == String.fromCharCode(keyCode).toLowerCase()) {
                        alert('Copy/Paste is not allowed kindly type.');
                        return false;
                    }
                }
            }
            return true;
        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server" >
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server" autocomplete="off">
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
  
         <table>
                    <tr>
                        <td>
                            <asp:Label ID="Lbl_spec_remarks" runat="server" Text="" ForeColor="Red" font="bold"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table style="vertical-align: top" width ="100%">
                    <tr>
                        <td  style="width :50%">

                            <asp:Panel ID="pnlCandidateInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate Information:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td class="auto-style2" >
                                                Board/ University
                                            </td>
                                            <td >
                                                <asp:DropDownList ID="ddl_board" runat="server" Enabled="False">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr id="std" runat="server">
                                            <td id="Td1"  runat="server" class="auto-style2">
                                                Admission
                                            </td>
                                            <td id="Td2"  runat="server">
                                                <asp:RadioButtonList ID="rbl_std" runat="server" Enabled="False" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="S">After 10th(SSC)</asp:ListItem>
                                                    <asp:ListItem Value="H" Selected="True">After 12th(HSC)</asp:ListItem>
                                                    <asp:ListItem Value="D">After Diploma</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="r_stream" runat="server">
                                            <td id="Td3"  runat="server" class="auto-style2">
                                                <asp:Label ID="lbl_strm" runat="server" Text="Stream"></asp:Label>
                                            </td>
                                            <td id="Td4"  runat="server">
                                                <asp:RadioButtonList ID="Rbtn_strm" runat="server" Enabled="False" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="1">Science</asp:ListItem>
                                                    <asp:ListItem Value="2">General</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="r_group" runat="server">
                                            <td id="Td5"  runat="server" class="auto-style2">
                                                <asp:Label ID="Label16" runat="server" Text="Group"></asp:Label>
                                            </td>
                                            <td id="Td6"  runat="server">
                                                <asp:DropDownList ID="ddl_group" runat="server">
                                                    <asp:ListItem Value="S">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="A">Group-A(PCM)</asp:ListItem>
                                                    <asp:ListItem Value="B">Group-B(PCB)</asp:ListItem>
                                                    <asp:ListItem Value="AB">Group-AB(PCMB)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style2" >
                                                <asp:Label ID="lblstno" runat="server" Text="Seat/ Enrollment Number"></asp:Label>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txt_stno" runat="server" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style2" >
                                                <asp:Label ID="lbl_Sname" runat="server" Text="Name of Candidate"></asp:Label>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtNameofstudnt" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Enabled="False" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style2" >
                                                <asp:Label ID="lbl_Dob" runat="server" Text="Date of Birth"></asp:Label>           <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtDOB" runat="server" ></asp:TextBox>
                                                       <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDOB"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_gujno" runat="server" Visible="False">
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_jee" runat="server" Text="JEE/GUJCET No"></asp:Label>
                                                </td>
                                                <td >
                                                    <asp:TextBox  autocomplete="off" ID="txt_jee" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                        <tr>
                                            <td class="auto-style2" >
                                                <asp:Label ID="lblgender" runat="server" Text="Gender"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:RadioButtonList ID="rbGender" runat="server" GroupName="g" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="M">Male</asp:ListItem>
                                                    <asp:ListItem Value="F">Female</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style2" >
                                                <asp:Label ID="lbl_category" runat="server" Text="Category"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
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
                                            <td class="auto-style2" >
                                                <asp:Label ID="lbl_aadhar" runat="server" Text="Aadhaar-No"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtAadhar" runat="server" onkeypress="return isNumberKey(event)" Width ="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>

                                            <td colspan ="2" >
                                                <asp:CheckBox ID="cb_aadh" runat="server" 
                                                    Text="I hereby declare that all the particulars provided by me is true and correct. In the event of suppression or distortion of any information provided by me, I understand that my application for availing benefits of the scheme is liable for cancellation. I accept and understand all rules and regulations of 'Mukhyamantri Yuva Swavalamban Yojana' and it is abide to me. I also give permission for use of my Aadhaar number details for authentication and DBT purpose" ForeColor="Red"/>
                                               
                                            </td>
                                          


                                        </tr>
                                        <tr>
                                            <td class="auto-style2">
                                                <asp:Label ID="lbl_rationNo" runat="server" Text="RationCard-No"></asp:Label>
                                                *</td>
                                            <td>
                                                <asp:TextBox autocomplete="off" ID="txtRation" runat="server"  Width="60%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>



                                         <tr>
                                            <td class="auto-style2">
                                                <asp:Label ID="lbl_rationmemberid" runat="server" Text="RationCard-MemberID"></asp:Label>
                                                *</td>
                                            <td>
                                                <asp:TextBox autocomplete="off" ID="txt_rationmember" runat="server" Width="60%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <%--<asp:Panel ID="pnlExamInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend runat="server" id="l2">-: Details of Class 12th Examination :- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_yr" runat="server" Text="Passing Year"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:Label ID="lbl_pyear" runat="server" Text="Label"></asp:Label>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label1" runat="server" Text="Month "></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPMonth" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_perc" runat="server" Text="Aggregate Percentage of all Subjects"></asp:Label>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txt_perc" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="rw_per">
                                            <td  runat="server">
                                                <asp:Label ID="lbl_pertile" runat="server" Text="Aggregate Percentile of all Subjects"></asp:Label>
                                            </td>
                                            <td  runat="server">
                                                <asp:TextBox  autocomplete="off" ID="txt_perctile" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" >
                                                <asp:Label ID="Label14" runat="server" Text="ઉપર જણાવેલ એગ્રિગેટ પર્સઁન્ટાઈલ અથવા પર્સન્ટેજ તમારા બોર્ડ પાસેથી મળેલ છે તો તેમાં કોઇ પણ પ્રકારની વિસંગતતા જણાય તો આપની માર્કશીટ સ્કેન કરી તમામ વિગતો સાથે mysy-kcg@gujgov.edu.in પર મોકલી આપવા વિનંતી. "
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
                            </asp:Panel>--%>
                                  <asp:Panel ID="pnlCommunicationInfo" runat="server"  >
                                <fieldset style="width: 90%">
                                    <legend>-: Present Residential Address:- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_Address" runat="server" Text="Address"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtCAdd1" runat="server" MaxLength="200" Width="200px" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_Cdis" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:DropDownList ID="ddlCDistrict" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label63" runat="server" Text="Taluka"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style2">
                                                <asp:DropDownList ID="ddlCTaluka" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_city" runat="server" Text="City/Village"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:DropDownList ID="ddlVillage" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr id="Tr1" runat="server" visible="False">
                                            <td id="Td7"  runat="server">
                                                <asp:Label ID="lbl_Eward" runat="server" Text="Ward-No"></asp:Label>
                                            </td>
                                            <td id="Td8"  runat="server">
                                                <asp:TextBox  autocomplete="off" ID="txtEWard" runat="server" MaxLength="3" Width="100px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label64" runat="server" Text="Pincode"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtCPincode" runat="server" MaxLength="6" Width="100px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_Mobno" runat="server" Text="Mobile No."></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txt_mobile" runat="server" MaxLength="10" onkeypress="return isNumberKey(event)"  Width ="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_LLno" runat="server" Text="Land Line No."></asp:Label>
                                            </td>
                                            <td >
                                                <b>
                                                    <asp:TextBox  autocomplete="off" ID="txtCStdCode" runat="server" MaxLength="5" Width="20%" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                    <asp:TextBox  autocomplete="off" ID="txtCLLNo" runat="server" MaxLength="10" Width="150px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                </b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_Cemail" runat="server" Text="Email ID"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txtCEmailID" runat="server" MaxLength="100" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <%--<asp:Button ID="btn_next" runat="server" Text="Next" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />--%>
                                            </td>
                                        </tr>
                                    </table>
                                    <table>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="Panel2" runat="server" Visible="False">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate's Disability:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label12" runat="server" Text="Are you belong to Differently Abled(PH) Category?"></asp:Label>
                                            </td>
                                            <td >
                                                <asp:RadioButtonList ID="rbl_disability" runat="server" GroupName="g" RepeatDirection="Horizontal"
                                                    AutoPostBack="True">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_disable" runat="server">
                                            <tr>
                                                <td >
                                                    <asp:Label ID="Label8" runat="server" Text="Type of Disability"></asp:Label>
                                                    &nbsp;
                                                </td>
                                                <td >
                                                    <asp:DropDownList ID="ddl_disabty" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="Label11" runat="server" Text="Percentage(%) of Disability"></asp:Label>
                                                </td>
                                                <td >
                                                    <asp:TextBox  autocomplete="off" ID="txt_disability" runat="server" Text="0" onblur="return Max100(this)"></asp:TextBox>
                                                </td>
                                            </tr>
                                  
                                        </asp:Panel>
                                    </table>
                                </fieldset>
                            </asp:Panel>

                        </td>
                        <td  style="width :50%">
                      
                            <asp:Panel ID="pnlParentInfo" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Parents/Guardian Information:- </legend>
                                    <table width="100%" >
                         <%--               <tr>
                                            <td class="auto-style1" colspan ="2">
                                                  <asp:Label ID="Label145" runat="server" ForeColor="Red" Text="Please select one of the information about your parents from below. (You must submit related document according to selection.)"></asp:Label>
                                               </td>
                                        </tr>
                                             <tr>
                                            <td class="auto-style1" colspan ="2" >
                                        
                                                <asp:RadioButtonList ID="rbl_parents" runat="server" TextAlign ="right"  Width="393px" RepeatColumns ="1" >
                                                    <asp:ListItem Text ="None from this list" Value ="N" selected="True" ></asp:ListItem>

                                                    <asp:ListItem Text ="In case of devorce and living with Father" Value ="G"></asp:ListItem>
                                                    <asp:ListItem Text ="In case of devorce and living with Mother" Value ="P"></asp:ListItem>
                                                    <asp:ListItem Text ="In case of living with Abandonee (tyakta) Mother" Value ="P"></asp:ListItem>
                                                    <asp:ListItem Text ="In case of Demise of Father" Value ="F"></asp:ListItem>
                                                    
                                                    <asp:ListItem Text ="In case of Demise of Mother" Value ="M" ></asp:ListItem>
                                                    <asp:ListItem Text ="In case of Orphan" Value ="O"></asp:ListItem>
                                                    <asp:ListItem Text ="In case of Demise of Both" Value ="B" ></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>--%>
                                        <tr>
                                            <td class="auto-style1">
                                                <asp:Label ID="lbl_mnmae" runat="server" Text="Name of Mother"></asp:Label>
                                                <span class="mandotry">*</span> </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_mname" runat="server" onkeypress="return isCharKey(event)" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td class="auto-style1">
                                                <asp:Label ID="Label7" runat="server" Text="Occupation of Mother"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox autocomplete="off" ID="occ_m" runat="server" onkeypress="return isCharKey(event)"
                                                    Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                  <%--        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="lbl_maadh" runat="server" Text="Aadhaar Number of Mother"></asp:Label>
                                                <span class="mandotry">*</span></td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_maadh" runat="server" Width="100%" ></asp:TextBox>
                                            </td>
                                        </tr>--%>

                                        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="lbl_fname" runat="server" Text="Name of Father/Guardian"></asp:Label><span
                                                    class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_fathername" runat="server" MaxLength="200" onkeypress="return isCharKey(event)" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                       <tr>
                                            <td class="auto-style1">
                                                <asp:Label ID="Label10" runat="server" Text="Mobile of Father/Guardian/Mother"></asp:Label><span
                                                    class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox autocomplete="off" ID="txt_fathermob" runat="server" MaxLength="200"
                                                    onkeypress="return isNumberKey(event)" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>

                                            <tr>
                                            <td class="auto-style1">
                                                <asp:Label ID="Label9" runat="server" Text="Occupation of Father/Guardian"></asp:Label><span
                                                    class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox autocomplete="off" ID="occ_f" runat="server" MaxLength="200"
                                                    onkeypress="return isCharKey(event)" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                           

                                  
                                       <%--       <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="lbl_faadh" runat="server" Text="Aadhaar Number of Father"></asp:Label>
                                                <span class="mandotry">*</span></td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_faadh" runat="server" Width="100%" ></asp:TextBox>
                                            </td>
                                        </tr>--%>
                                        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="Label2" runat="server" Text="Father/Guardian's Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="Txt_FIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event);"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="Label3" runat="server" Text="Mother's Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="Txt_MIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="Label4" runat="server" Text="Other Annual Income (if any) (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="Txt_OIncome" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)"
                                                    onkeydown="return GetAlert(event);" ClientIDMode="Static" MaxLength="6" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="Label5" runat="server" Text="Family's Total Annual Income (Rs.)"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td align="left" style="font-size: x-small">
                                                <asp:TextBox  autocomplete="off" ID="txt_income" runat="server" Enabled="False" Text="0" onblur="GetAlert()"
                                                    onkeypress="return isNumberKey(event)" ClientIDMode="Static" MaxLength="6" Width="100%"></asp:TextBox>
                                                <asp:HiddenField ID="t_income" runat="server" ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                                  <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="lbl_PANM" runat="server" Text="PAN Number of Mother"></asp:Label><span class="mandotry" id ="span_m" visible ="false" runat="server"  >*</span>
                                                </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_PANM" runat="server" MaxLength="10" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                              <tr>
                                            <td class="auto-style1" >
                                                <asp:Label ID="lbl_PANF" runat="server" Text="PAN Number of Father"></asp:Label><span class="mandotry" id ="span_f" visible ="false" runat="server" >*</span>
                                                </td>
                                            <td align="left">
                                                <asp:TextBox  autocomplete="off" ID="txt_PANF" runat="server" MaxLength="10" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1" >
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
                                            <td class="auto-style1" >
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
                                            <td >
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
                                                <td >
                                                    <asp:Label ID="lbl_bpl_no" runat="server" Text="Enter BPL Card No"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:TextBox  autocomplete="off" ID="txt_bpl_cardNo" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_bpl_score" runat="server" Text="Enter BPL Score"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:TextBox  autocomplete="off" ID="txt_bpl_score" runat="server" MaxLength="2" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                    </table>
                                </fieldset>
                                <fieldset style="width: 90%">
                                    <table width="100%">
                                        <tr id="ph" runat="server" visible="False">
                                            <td id="Td9" runat="server">
                                                <asp:CheckBox ID="chk_fservice" runat="server" AutoPostBack="True" Text="Has your Parent become Martyr (Shahid) during Military / Para Military Services?" />
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnl_fatherhd_marytyr" runat="server" Visible="False">
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_fmatyr_hd" runat="server" Text="If Yes"></asp:Label><span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:RadioButtonList ID="rbl_fathersta" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="H">Permanently Disabled</asp:ListItem>
                                                        <asp:ListItem Value="M">Martyr(Shahid)</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_fservice" runat="server" Text="Father's Sevice"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:DropDownList ID="ddl_fservice" runat="server" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                    <asp:TextBox  autocomplete="off" ID="txt_fservice" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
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
                                                <%--<asp:Button ID="btn_next2" runat="server" Text="Next" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />--%>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                            <%--<asp:Panel ID="Panel1" runat="server">
                                <fieldset style="width: 90%">
                                    <legend runat="server" id="l1">-: School Information:- </legend>
                                    <table width="100%">
                                        <tr>
                                            <td colspan="2" >
                                                <asp:Label ID="Label17" runat="server" Text="ઉમેદવારે શાળા(school)ને લગતી નીચેની માહિતી school leaving/Transfer Certificate મુજબ ભરવી."
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_schol" runat="server" Text="School Name"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txt_Schname" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Width="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_ScAdd" runat="server" Text="School Address"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:TextBox  autocomplete="off" ID="txt_Sadd" runat="server" MaxLength="200" TextMode="MultiLine" Width="60%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="rw_Diptype" runat="server" visible="False">
                                            <td  runat="server">
                                                <asp:Label ID="lbl_dipdet" runat="server" Text="Diploma in"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td  runat="server">
                                                <asp:TextBox  autocomplete="off" ID="txt_depdet" runat="server" MaxLength="200" onkeypress="return isCharKey(event)"
                                                    Width="60%"></asp:TextBox>
                                                (e.g.Civil Engineering)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="lbl_Schdis" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td >
                                                <asp:DropDownList ID="ddl_Schdis" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_Schtal" runat="server" Text="Taluka"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:DropDownList ID="ddl_Schtaluka" runat="server" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lbl_Schvil" runat="server" Text="Village"></asp:Label>
                                                    <span class="mandotry">*</span>
                                                </td>
                                                <td >
                                                    <asp:DropDownList ID="ddl_Svillage" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>--%>
                               <asp:Panel ID="Pnl_BankAC" runat="server">
                                <fieldset style="width: 90%">
                                    <legend>-: Candidate's Bank A/C Information:- </legend>
                                    <table width="100%" class="table">
                                        <tr>
                                            <td colspan="2" >
        <%--                                        <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="સહાય વિદ્યાર્થી ના બેંક ખાતામાં જમા કરવામા આવનાર હોઈ, વિધાર્થી નુ રાષ્ટ્રીયકૃત બેંકમાં ખાતુ હોવુ ફરજીયાત છે. આ બેંક ખાતાની માહિતી નીચે આપવી. વિધાર્થીએ પોતનો આધાર નંબર આ બેંક ખાતા સાથે જોડવાનો રહેશે. જે માટે પોતાની બેંક બ્રાન્ચનો સમ્પર્ક કરવાનો રહૅશે.  "></asp:Label>--%>
                                                                                        <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="હું જાણું છું કે હું ખોટો બેન્ક એકાઉન્ટ નંબર કે IFS કોડ લખીશ તો સહાયની રકમ મારા બદલે અન્ય વ્યક્તિને થઇ શકે છે, જે અંગેની જવાબદારી મારી રહેશે એ અંગે હું હક્ક દાવો કરી શકીશ નહિ"></asp:Label>
                                            </td>
                                        </tr>
                                              <%-- <tr>
                                        <td >
                                            Search IFC Code</td>
                                        <td class="style17">
                                            <asp:TextBox  autocomplete="off" ID="txt_ifs" runat="server"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btn_search" runat="server" BackColor="#561420" 
                                                BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                                                Style="text-align: center" Text="Search" />
                                        </td>
                                    </tr>--%>
                                  
                                        <tr>
                                            <td >
                                                State<span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLState" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label6" runat="server" Text="District"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style19">
                                                <asp:DropDownList ID="DDLDistrict" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>

                                              <tr>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="Bank name"></asp:Label>
                                        <span class="mandotry">*</span>
                                    </td>
                                    <td class="style17">
                                        <%--<asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                        <asp:TextBox  autocomplete="off" ID="Txt_bank" runat="server" Width="100%"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" Text="Branch name"></asp:Label>
                                        <span class="mandotry">*</span>
                                    </td>
                                    <td class="style17">
                                        <%--<asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                        <asp:TextBox  autocomplete="off" ID="txt_branch" runat="server" Width="100%"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="ifsc" runat="server" >
                                    <td id="Td10" runat="server">Bank IFS Code<span class="mandotry">*</span>
                                    </td>
                                    <td id="Td11" class="style17" runat="server">
                                        <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                         <asp:TextBox  autocomplete="off" ID="txt_ifsc" runat="server" MaxLength="11" 
                                            Width="100%" TextMode="Password"></asp:TextBox> 
                                    </td>
                                </tr>
                                   <tr  runat="server">
                                            <td id="Td12" runat="server">
                                             Confirm Bank IFS Code<span class="mandotry">*</span>
                                            </td>
                                            <td id="Td13" class="style17" runat="server">
                                                <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                                <asp:TextBox autocomplete="off" ID="txt_ifsc_conf" runat="server" 
                                                    MaxLength="11" Width="100%"></asp:TextBox>
                                            </td>
                                        </tr>

                                <tr>
                                    <td>
                                        <asp:Label ID="Label20" runat="server" Text="Saving Account No."></asp:Label>
                                        <span class="mandotry">*</span>
                                    </td>
                                    <td class="style17">
                                        <asp:TextBox  autocomplete="off" ID="TxtBankAC" runat="server" MaxLength="20"  
                                            onkeypress="return isNumberKey(event)" Width="100%" TextMode="Password"></asp:TextBox>
                                        &nbsp;
                                    </td>
                                </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="Label1" runat="server" Text="Confirm Saving Account No."></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:TextBox autocomplete="off" ID="TxtBankAC_conf" runat="server" 
                                                    MaxLength="20" onkeypress="return isNumberKey(event)"
                                                    Width="100%"></asp:TextBox>
                                           
                                            </td>
                                        </tr>

                              <%--          <tr>
                                            <td >
                                                <asp:Label ID="Label7" runat="server" Text="Select Bank"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label9" runat="server" Text="Select Branch"></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr id="ifsc" runat="server" visible="False">
                                            <td  runat="server">
                                                IFS Code<span class="mandotry">*</span>
                                            </td>
                                            <td class="style17" runat="server">
                                                <asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                                <asp:Label ID="Label18" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td >
                                                <asp:Label ID="Label10" runat="server" Text="Saving Account No."></asp:Label>
                                                <span class="mandotry">*</span>
                                            </td>
                                            <td class="style17">
                                                <asp:TextBox  autocomplete="off" ID="TxtBankAC" runat="server" MaxLength="20"></asp:TextBox>
                                                &nbsp;
                                            </td>
                                        </tr>--%>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>

                <table  style="vertical-align: top" width ="100%">
                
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

                            
                            
                 
                            <%--<asp:Label ID="lbltp" runat="server" Text="Label">School Information</asp:Label></HeaderTemplate>--%>
            
                <table style="width: 90%">
                    <tr>
                        <td style="text-align: center">
                            <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                             <asp:HiddenField ID="go_enc" runat="server" ClientIDMode="Static" />
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
