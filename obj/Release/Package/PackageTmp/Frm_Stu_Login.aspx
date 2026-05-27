<%@ Page Title="Home Page" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false"
    CodeBehind="Frm_Stu_Login.aspx.vb" Inherits="CMScholarship._Default" EnableViewStateMac="true"
    ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="WebControlCaptcha" Namespace="WebControlCaptcha" TagPrefix="cc1" %>
<%@ Register Assembly="WebControlCaptcha" Namespace="WebControlCaptcha" TagPrefix="aspx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
 

    <style type="text/css">
        .style17 {
            height: 27px;
        }

        .style18 {
            height: 21px;
        }

        .auto-style1 {
            width: 110px;
            height: 14px;
        }

        .auto-style2 {
            width: 200px;
            height: 14px;
        }

        .auto-style3 {
            height: 28px;
        }

        .auto-style4 {
            width: 276px;
        }
    </style>
 
 <script src="Scripts/crypto-js.js" type="text/javascript" ></script>
    <script src="Scripts/jquery-3.7.0.min.js" type="text/javascript" ></script>
     <script src="Scripts/password.js" type="text/javascript"></script>
    
   
    <!-- Use a CryptoJS library for SHA1 hashing -->
    

  
 <%--   <script src="Scripts/crypto-js.min.js" type="text/javascript"></script>--%>
  
    <script type="text/javascript">
        function generateCaptchafirst() {
            var captchaLength = 6;
            var chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
            var captcha = '';

            // Generate CAPTCHA code
            for (var i = 0; i < captchaLength; i++) {
                var randomIndex = Math.floor(Math.random() * chars.length);
                captcha += chars[randomIndex];
            }
           

            // Display CAPTCHA code in the designated element
            document.getElementById("captchaDisplayfirst").innerText = captcha;

            // Store CAPTCHA in the hidden input field
            document.getElementById("<%= HiddenField1first.ClientID%>").value = captcha;






            return true;

        }

        // Generate CAPTCHA when the page loads
        window.addEventListener('load', function () {

            generateCaptchafirst();
        });

       

       
    </script>


    <script type="text/javascript">
        // Disable copy event for the TextBox
        document.getElementById('<%= userCaptcha.ClientID %>').addEventListener('copy', function (event) {
            event.preventDefault(); // Prevent the copy action
        });

        // Disable paste event for the TextBox
        document.getElementById('<%= userCaptcha.ClientID %>').addEventListener('paste', function (event) {
            event.preventDefault(); // Prevent the paste action
        });
</script>
      <script type="text/javascript">
          // Disable copy event for the TextBox
          document.getElementById('<%= captchafirst.ClientID%>').addEventListener('copy', function (e) {
              e.preventDefault(); // Prevent the copy action
          });

          document.getElementById('<%= captchafirst.ClientID %>').addEventListener('paste', function (e) {
              e.preventDefault(); // Prevent the paste action
          });

</script>

    <script type="text/javascript">



 
        function generateSalt(length) {

            let st = '';
            const charset = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
            for (let i = 0; i < length; i++) {
                st += charset.charAt(Math.floor(Math.random() * charset.length));
            }
            return st;  // This is a random salt
        }




     
    
      




        function saltGenerate() {
           
            
            var password = document.getElementById("txt_passwrd").value;


            if (password) {

                var st = '<%= Session("serversalt")%>';
               
              //  var st = document.getElementById("HiddenSalt").value;
             
              //  var st = generateSalt(16);  // Generate a 16-character salt
                var passenc = Encpt(password);
                var combined = passenc + st;
                var secretKey = "1234567890123456";


                const iv = CryptoJS.enc.Utf8.parse('1234567890123456');  // 16-byte IV (matching the VB.NET side)
                const key = CryptoJS.enc.Utf8.parse(secretKey);  // Ensure the key is exactly 16 bytes (128-bit key)
                const encrypted = CryptoJS.AES.encrypt(combined, key, { iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

              
              


                document.getElementById("<%= txt_passwrd.ClientID%>").value = encrypted;
                document.getElementById("<%= Hiddentxt_passwrds.ClientID%>").value = encrypted;


                document.getElementById("<%= st.ClientID %>").value = st;
               
               // var saltenc = document.getElementById("<%= st.ClientID %>").value;

                return true;
            } else {
                alert("Please enter a password.");
                return false; // Prevent form submission if no password is entered
            }
        }


      function saltGeneratechangepass() {

            var password = document.getElementById("TxtNewPass2").value;


            if (password) {

                // Encrypt the password
                // Generate a random salt
                var stchnagepass = generateSalt(16);  // Generate a 16-character salt

                var passenc = Encpt(password);
                var combined = passenc + stchnagepass;
                var secretKey = "1234567890123456";
                // Hash the password with the salt
                const iv = CryptoJS.enc.Utf8.parse('1234567890123456');  // 16-byte IV (matching the VB.NET side)
                const key = CryptoJS.enc.Utf8.parse(secretKey);  // Ensure the key is exactly 16 bytes (128-bit key)
                const encrypted = CryptoJS.AES.encrypt(combined, key, { iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });




                document.getElementById("<%= TxtNewPass2.ClientID%>").value = passenc;
                document.getElementById("<%= TxtNewPass1.ClientID%>").value = passenc;
                document.getElementById("<%= Hiddentxt_passwrdschange.ClientID%>").value = encrypted;


                document.getElementById("<%= stchnagepass.ClientID%>").value = stchnagepass;
                var saltenc = document.getElementById("<%= stchnagepass.ClientID%>").value;

                return true;
            } else {
                alert("Please enter a password.");
                return false; // Prevent form submission if no password is entered
            }
        }


        function encryptPasswordchnage() {

            // Get the password value from the input field
            var password = document.getElementById("TxtNewPass2").value;
            var password2 = document.getElementById("TxtNewPass1").value;

            if (password) {

                // Encrypt the password
                var encryptedPassword = Encpt(password);
                var encryptedPassword2 = Encpt(password2);


                return true;
            } else {
                alert("Please enter a password.");
                return false; // Prevent form submission if no password is entered
            }
        }

 

        function generateCaptcha() {
            var captchaLength = 6;
            var chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
            var captcha = '';

            // Generate CAPTCHA code
            for (var i = 0; i < captchaLength; i++) {
                var randomIndex = Math.floor(Math.random() * chars.length);
                captcha += chars[randomIndex];
            }

            // Display CAPTCHA code in the designated element
            document.getElementById("captchaDisplay").innerText = captcha;

            // Store CAPTCHA in the hidden input field
            document.getElementById("<%= HiddenCaptcha.ClientID %>").value = captcha;
            return true;


        }


        function generateCaptchafirst() {
            var captchaLength = 6;
            var chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
            var captcha = '';

            // Generate CAPTCHA code
            for (var i = 0; i < captchaLength; i++) {
                var randomIndex = Math.floor(Math.random() * chars.length);
                captcha += chars[randomIndex];
            }

            // Display CAPTCHA code in the designated element
            document.getElementById("captchaDisplayfirst").innerText = captcha;

            // Store CAPTCHA in the hidden input field
            document.getElementById("<%= HiddenField1first.ClientID%>").value = captcha;
            return true;

        }

        // Generate CAPTCHA when the page loads
        window.addEventListener('load', function () {
            generateCaptcha();

        });
      

        function Encpt(s) {

            s = SHA1(s);
          
            return s;
        }


      
        function encryptPassword() {
            // Get the password value from the input field
            var password = document.getElementById("txt_passwrd").value;

            if (password) {

                // Encrypt the password
                var encryptedPassword = Encpt(password);

                // Return true to allow form submission
                return true;
            } else {
                alert("Please enter a password.");
                return false; // Prevent form submission if no password is entered
            }
        }

        //function encryptPasswordchnage() {
        //    // Get the password value from the input field
        //    var password = document.getElementById("TxtNewPass2").value;
        //    var password2 = document.getElementById("TxtNewPass1").value;

        //    if (password) {

        //        // Encrypt the password
        //        var encryptedPassword = Encptchange(password);
        //        var encryptedPassword2 = Encptchange(password2);


        //        return true;
        //    } else {
        //        alert("Please enter a password.");
        //        return false; // Prevent form submission if no password is entered
        //    }
        //}




        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }
        function isCharKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123)) || charCode == 32)

                return true;

            return false;
        }



        function validateChngPasswd() {

            var txtpass = document.getElementById('TxtNewPass1').value;
            if (chkbadcharpwd(txtpass) == false) {
                document.getElementById('TxtNewPass1').focus();
                return false;
            }
            else {

                if (check_Email(txtpass) == false) {
                    document.getElementById('TxtNewPass1').focus();
                    //  document.getElementById('hdf2').value = "Y";
                    // alert("The string must contain at least 1 lowercase,1 uppercase,1 numeric,at least one special character and must be eight characters or longer");
                    return false;
                } else {
                    document.getElementById('TxtOldPass').value = SHA1(document.getElementById('TxtOldPass').value);
                    document.getElementById('TxtNewPass1').value = SHA1(document.getElementById('TxtNewPass1').value);
                    document.getElementById('TxtNewPass2').value = SHA1(document.getElementById('TxtNewPass2').value);
                    return true;
                }
            }




        }


        function check_Email(str) {

            var regex = /^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[@#$&])[a-zA-Z0-9@#$&]{8,16}$/;
            // var regex = /^(?=.*[0-9])(?=.*[!@#$%^&*])[a-zA-Z0-9!@#$%^&*]{7,15}$/;
            //    var regex = /^(?=^.{8,}$)(?=.*\d)(?=.*[!@#$%^&*]+)(?![.\n])(?=.*[A-Z])(?=.*[a-z]).*$/g;
            if (regex.test(str)) {
                return true;

            }
            else {
                alert("Password is invalid. It must meet the following criteria:\n" +
                    "- Minimum length: 8 characters\n" +
                    "- Maximum length: 16 characters\n" +
                    "- At least one uppercase letter\n" +
                    "- At least one lowercase letter\n" +
                    "- At least one number\n" +
                    "- At least one special character (@#$&)");
                return false; // Password is invalid
                //alert("Password is invalid (Must have Minimum password length=8,Maximum password length=16,uppercase number =1,lowercase number=1,minimum numbers=1 and minimum special charectors =1). Please try again.");
                //return false;
            }
        }



    </script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div align="center">
        <table width="50%">
            <tr>
                <td>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <asp:Panel ID="Pnl_login" runat="server" Width="100%">
                        <table id="Table1" runat="server" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="Td1" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff; background-color: #561420">
                                    <asp:Label ID="Label1" runat="server">Login If You Have Already Registered </asp:Label>
                                </td>
                            </tr>
                            <%--=============================== Aashish========================================================--%>




                            <tr>
                                <td colspan="2">Department
                                     <asp:DropDownList ID="DropDownList1" runat="server" CssClass="dropdown" Width="61%">
                                     </asp:DropDownList>

                                </td>
                            </tr>


                            <tr id="App_type" runat="server" visible="false">
                                <td align="right" class="auto-style4">Applicaion type:
                                </td>
                                <td style="vertical-align: middle">
                                    <asp:RadioButtonList ID="rbl_app_type" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                        Enabled="false">
                                        <asp:ListItem Value="1" Selected="True">New</asp:ListItem>
                                        <asp:ListItem Value="2">Renewal</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <%-- ====================================================================================================--%>
                            <tr id="std_login" runat="server">
                                <td align="right" class="auto-style4">Admission After
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_std1" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">Diploma</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style4">Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown" Width="95%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="trhide">
                                <td align="right" class="auto-style4">Stream
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1">Science</asp:ListItem>
                                        <asp:ListItem Value="2">General</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style4">(10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="95%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style4">Admission Year (First year)
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_adm_year2" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style4">&nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style4">Password
                                </td>
                                <td class="style17">
                                    <asp:TextBox ID="txt_passwrd" runat="server" TextMode="Password" ClientIDMode="Static"
                                        AutoCompleteType="Disabled"></asp:TextBox>
                                    <asp:HiddenField ID="Hiddentxt_passwrds" runat="server" />
                                </td>
                            </tr>
                            <tr runat="server" visible="true" id="captcha_row">
                                <td align="right" class="auto-style4">Enter text shown in the image
                                </td>
                                <td>
                                    <div id="captchaDisplay" style="font-size: 24px; font-weight: bold;">
                                        <!-- CAPTCHA will appear here -->
                                    </div>
                                    <asp:TextBox ID="userCaptcha" runat="server" CssClass="captchaInput" Required="true" onpaste="return false;" />

                                    <!-- Hidden input to hold the actual CAPTCHA value for comparison when submitted -->
                                    <asp:HiddenField ID="HiddenCaptcha" runat="server" />
                                    <%-- <cc1:CaptchaControl ID="CaptchaControl1" runat="server" BorderStyle="None" CaptchaChars="abcdefghijklmnopqrstuvwxyz123456789"
                                        CaptchaWidth="150" Font-Names="Calibri" Font-Size="12px" CaptchaLength="6" Text=""></cc1:CaptchaControl>--%>

                                    <asp:Label ID="lblInvalidMsg" Visible="false" runat="server" BackColor="White" ForeColor="Red">
            Invalid Captcha</asp:Label>

                                    <%--<asp:Label ID="lblInvalidMsg" Visible="false" runat="server" BackColor="White" ForeColor="Red">Invalid Captcha</asp:Label>--%>
                                </td>
                            </tr>




                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <%-- <asp:Button ID="Btn_ChangPass" runat="server" Style="text-align: center" Text="Change Password" />--%>
                                    <asp:Button ID="btn_login" runat="server" Style="text-align: center; height: 31px; width: 54px;"
                                        Text="Login" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" OnClientClick="return saltGenerate() && encryptPassword() ;" />&nbsp;

                               

                                    <asp:Button ID="btn_back" runat="server" Style="text-align: center; height: 31px;"
                                        Text="Back" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                    <input id="txtUNAME1" runat="server" style="width: 77px" visible="false" />
                                    <%--<input id="st" runat="server" style="width: 77px" clientidmode="Static" visible="true"  />--%>
                                    <input type="hidden" id="st" name="st" runat="server">
                                    <%--<input id="st" runat="server" style="width: 77px" clientidmode="Static" type="hidden" />--%>
                                    <asp:HiddenField ID="HDN_student" runat="server" ClientIDMode="Static" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnk_newregi" runat="server" ForeColor="#561420">If you have not registered plz. click for Registration</asp:LinkButton>
                                </td>
                            </tr>
                            <tr id="trchngpss" runat="server" visible="false">
                                <td colspan="2">
                                    <asp:LinkButton ID="Lnk_ChangPass" runat="server" ForeColor="#561420">Change Password</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnk_forgot" runat="server" ForeColor="#561420">Forgot Password</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlNewregi" runat="server" Visible="false">
                        <table id="Table3" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="Td2" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff; background-color: #561420">
                                    <asp:Label ID="Label2" runat="server">First Time Registration</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="style18"></td>
                            </tr>
                            <tr>
                                <td colspan="2">Department
                                     <asp:DropDownList ID="ddl_department" runat="server" CssClass="dropdown" Width="61%">
                                     </asp:DropDownList>

                                </td>
                            </tr>
                            <tr id="std_reg" runat="server">
                                <td align="right">Admission After
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">Diploma</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="17%">Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Rboard" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="tr_Rsrem" runat="server">
                                <td align="right">Stream
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_Rstream" runat="server" RepeatDirection="Horizontal"
                                        AutoPostBack="True">
                                        <asp:ListItem Value="1">Science</asp:ListItem>
                                        <asp:ListItem Value="2">General</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;(10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Ryr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Admission Year (First year)
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_adm_year" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_Rseatno" runat="server"></asp:TextBox>
                                </td>
                            </tr>

                            <tr>
                                <td align="right">&nbsp;Name (enter Name Exactly as per your last Board/University Marksheet)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_name" runat="server"></asp:TextBox>
                                </td>
                            </tr>


                            <tr>
                                <td align="right">Mobile No
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_mob" runat="server" onkeypress="return isNumberKey(event)" MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>

                            <tr runat="server" visible="true" id="Tr2">
                                <td align="right" class="auto-style4">Enter text shown in the image
                                </td>
                                <td>
                                    <div id="captchaDisplayfirst" style="font-size: 24px; font-weight: bold;">
                                        <!-- CAPTCHA will appear here -->
                                    </div>
                                    <asp:TextBox ID="captchafirst" runat="server" CssClass="captchaInput" Required="true" onpaste="return false;" />

                                    <!-- Hidden input to hold the actual CAPTCHA value for comparison when submitted -->
                                    <asp:HiddenField ID="HiddenField1first" runat="server" />
                                    <%-- <cc1:CaptchaControl ID="CaptchaControl1" runat="server" BorderStyle="None" CaptchaChars="abcdefghijklmnopqrstuvwxyz123456789"
                                        CaptchaWidth="150" Font-Names="Calibri" Font-Size="12px" CaptchaLength="6" Text=""></cc1:CaptchaControl>--%>

                                    <asp:Label ID="validationcaptcahfisrt" Visible="false" runat="server" BackColor="White" ForeColor="Red">
            Invalid Captcha</asp:Label>

                                    <%--<asp:Label ID="lblInvalidMsg" Visible="false" runat="server" BackColor="White" ForeColor="Red">Invalid Captcha</asp:Label>--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="color: #CC3300;" align="center">(This Mobile number will be used as a registered Mobile number for further communication
                                    to you.)
                                </td>
                            </tr>

                            <tr>
                                <td align="center" colspan="2" style="color: #CC3300;">&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <asp:Button ID="btn_save" runat="server" Text="Get Password" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="Group1" />
                                    &nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                            </tr>
                            <%--</table>--%>
                            <asp:HiddenField ID="hdn_otp" runat="server" ClientIDMode="Static" />
                        </table>




                    </asp:Panel>
                    <%--<tr>
                        <td colspan="2">
                            <asp:CheckBox ID="chk_fservice" runat="server" AutoPostBack="True" Style="color: #000066;
                                text-align: center;" Text="Has your father become Physically Disabled /Martyr (Shahid) during Millitary / Para Millitary /Police Service?" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="chk_NLI" runat="server" AutoPostBack="True" Style="color: #000066"
                                Text="Have you got the admission in National Level Institutions (Like IIT, NIT, NID, IIIT, NDA, AFMC, AIIMS etc)?" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="chk_cast" runat="server" AutoPostBack="True" Style="color: #000066"
                                Text="Are you belong to SC/ST Category?" />
                        </td>
                    </tr>--%>
                    <asp:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="Pnl_ChgPass"
                        Radius="12" />
                    <%-- </asp:RoundedCornersExtender>--%>


                    <asp:Panel ID="pnl_forgot" runat="server" Visible="false">
                        <table id="Table6" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;" runat="server">
                            <tr>
                                <td id="Td4" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff; background-color: #561420">
                                    <asp:Label ID="Label4" runat="server">Forgot Password</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2"></td>
                            </tr>
                            <tr id="fTr2" runat="server" visible="true">
                                <td align="right">Admission After
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_fstd" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">Diploma</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="17%">Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Fboard" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="tr1" runat="server">
                                <td align="right">Stream
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_Fstream" runat="server" RepeatDirection="Horizontal"
                                        AutoPostBack="True">
                                        <asp:ListItem Value="1">Science</asp:ListItem>
                                        <asp:ListItem Value="2">General</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;(10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Fyr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_Fstno" runat="server"></asp:TextBox>
                                </td>
                            </tr>


                            <tr>
                                <td align="right">&nbsp;Name (enter Name Exactly as per your last Board/University Marksheet)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_namef" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Mobile No
                                </td>
                                <td class="auto-style3">
                                    <asp:TextBox ID="txt_Fmob" runat="server" onkeypress="return isNumberKey(event)"
                                        MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <%--<td colspan="2" class="style16">
                            (New Password will be sent on your Registered Mobile No.)
                        </td>--%>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <asp:Button ID="btn_forgot_pwd" runat="server" Text="Reset Password" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="Group2" />
                                    &nbsp;<asp:Button ID="btn_forgot_cancel" runat="server" Text="Cancel" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                            </tr>
                        </table>

                    </asp:Panel>
                    <asp:Panel ID="Pnl_ChgPass" runat="server" Width="100%">
                        <table id="Table2" runat="server" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="ChgPasswd" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff; background-color: #561420">
                                    <asp:Label ID="LblTitle" runat="server">Change Password </asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 110px; height: 10px">
                                    <asp:Label ID="Label31" runat="server" Width="108px">Enter OTP</asp:Label>
                                </td>
                                <td align="left" style="width: 200px; height: 10px">
                                    <asp:TextBox ID="TxtOldPass" runat="server" CssClass="designguj" TabIndex="3" Width="100px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled" ValidationGroup="a"></asp:TextBox>
                                </td>


                                <td>&nbsp;Minimum 8 and Maximum 16 characters in length
                            <br />
                                    Must have a combination of Alphanumeric and special (@#$&) characters.<br />
                                    Must have at least one lower,one upper, one special character and one number.

                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style1">
                                    <asp:Label ID="Label32" runat="server" Width="110px">New Password</asp:Label>
                                </td>
                                <td align="left" class="auto-style2">
                                    <asp:TextBox ID="TxtNewPass1" runat="server" CssClass="designguj" TabIndex="4" Width="100px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled" ValidationGroup="a"></asp:TextBox>
                                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="TxtOldPass"
                                        ControlToValidate="TxtNewPass1" ErrorMessage=" New Password must be different than old one."
                                        ForeColor="Red" Operator="NotEqual" ValidationGroup="a"></asp:CompareValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 110px; height: 10px">
                                    <asp:Label ID="Label23" runat="server" Width="110px" Height="15px">New Password</asp:Label>
                                </td>
                                <td align="left" style="width: 200px; height: 15px">
                                    <asp:TextBox ID="TxtNewPass2" runat="server" CssClass="designguj" TabIndex="5" Width="98px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled" ValidationGroup="a"></asp:TextBox>
                                    <asp:HiddenField ID="Hiddentxt_passwrdschange" runat="server" />
                                   <%-- <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TxtNewPass1"
                                        ControlToValidate="TxtNewPass2" ErrorMessage="Password does not match!!" ForeColor="Red"
                                        ValidationGroup="a"></asp:CompareValidator>--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <asp:Button ID="BtnNewPass" runat="server" TabIndex="20" Text="Change Password" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="a" OnClientClick="return saltGeneratechangepass() && encryptPasswordchnage() ;" />

                                    <input type="hidden" id="stchnagepass" name="stchnagepass" runat="server">
                                    &nbsp;
                                    <asp:Button ID="BtnBack" runat="server" CssClass="BtnBack" TabIndex="21" Text="Back"
                                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="vertical-align: middle; width: 200px; height: 20px">
                                    <asp:Label ID="LblMsgChg" runat="server" ForeColor="Maroon" Visible="False"></asp:Label>
                                </td>
                                <td style="width: 200px"></td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>

            <tr>

                <td></td>
            </tr>
        </table>
    </div>
    <div>
        <table>
            <tr>
                <td></td>
            </tr>

        </table>
    </div>
    <div align="center">
        <table style="width: 50%" border="1">
            <tr style="border: thick">
                <th>Department</th>
                <th>All Courses</th>

            </tr>
            <tr>
                <td>Technical</td>
                <td>Bachelor of Engineering , B. Pharm , B. Tech , B. Voc , Architecture, Pharm D, Dual Degree Integrated (Diploma + Degree), D2D</td>

            </tr>
            <tr>
                <td>Medical </td>
                <td>Dental, MBBS, Physiotherapist, BSC Nursing, BPT, Optometry, BPO, Audiology</td>

            </tr>
            <tr>
                <td>Ayurveda </td>
                <td>Ayurveda , Homeopathy , Naturopathy, BHMS</td>

            </tr>
            <tr>
                <td>Higher </td>
                <td>B.A, BBA, B.COM, BSC, BCA, BBA, BCA Integrated, MSC IT Integrated, MBA, MCA Integrated, Integrated MSC (Biotech), Hotel Management, Bachelor of Design, Bachelor in Rural Studies, B.com LLB Integrated</td>

            </tr>
            <tr>
                <td>Diploma </td>
                <td>Diploma in Chemical Engineering, Diploma in Computer Engineering, Diploma in Textile Design, Diploma in Mechanical Engineering, Diploma in Electrical and Electronics Engineering, Diploma in Electronics & Communication Engineering, Diploma in Computer Science and Engineering, Diploma Engineering, Diploma in Horticulture, Diploma in Pharmacy</td>

            </tr>

            <tr>
                <td>Nursing  </td>
                <td>ANM , GNM
</td>

            </tr>
            <tr>
                <td>Veterinary   </td>
                <td>Bachelor of Veterinary Science
, Bachelor of Veterinary Medicine& Surgery
</td>

            </tr>

            <tr>
                <td>Agriculture   </td>
                <td>BSc Agriculture
, BSc in Animal Husbandry
</td>

            </tr>
        </table>

    </div>
</asp:Content>
