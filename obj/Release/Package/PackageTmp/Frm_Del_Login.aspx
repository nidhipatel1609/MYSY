<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/delay.Master"
    CodeBehind="Frm_Del_Login.aspx.vb" Inherits="CMScholarship.Frm_Del_Login" %>

<%@ Register Assembly="WebControlCaptcha" Namespace="WebControlCaptcha" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">

     <script src="Scripts/crypto-js.js" type="text/javascript" ></script>
    <script src="Scripts/jquery-3.7.0.min.js" type="text/javascript" ></script>
     <script src="Scripts/password.js" type="text/javascript"></script>
    <style type="text/css">
        .style17
        {
            height: 27px;
        }
        .style18
        {
            height: 21px;
        }
        .auto-style1
        {
            width: 110px;
            height: 14px;
        }
        .auto-style2
        {
            width: 200px;
            height: 14px;
        }
        .style19
        {
            height: 36px;
        }
        .auto-style3 {
            height: 33px;
        }
    </style>
   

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

             
                 var st = generateSalt(16);  // Generate a 16-character salt
                 var passenc = Encpt(password);
                 var combined = passenc + st;
                 var secretKey = "1234567890123456";


                 const iv = CryptoJS.enc.Utf8.parse('1234567890123456');  // 16-byte IV (matching the VB.NET side)
                 const key = CryptoJS.enc.Utf8.parse(secretKey);  // Ensure the key is exactly 16 bytes (128-bit key)
                 const encrypted = CryptoJS.AES.encrypt(combined, key, { iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });

              
              


                 document.getElementById("<%= txt_passwrd.ClientID%>").value = encrypted;
                document.getElementById("<%= Hiddentxt_passwrds.ClientID%>").value = encrypted;


                document.getElementById("<%= st.ClientID %>").value = st;
                var saltenc = document.getElementById("<%= st.ClientID %>").value;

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



          </script>
    <script type="text/javascript">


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
    <%--<table id="Table4" runat="server" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;
                width: 98%; min-height: 460px;">
                <tr>
                    <td id="Td3" align="center" style="height: 17px; width: 50%; color: #ffffff; background-color: #4b6c9e">
                        <asp:Label ID="Label3" runat="server">Notice Board</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <div behavior="scroll" style="width: 98%; min-height: 350px; font-size: small">--%>
    <%--   <div style="padding: 5px;">
                                <a href="Noticeboard/1EDUCATION DEPARTMENT RESOLUTION FOR CMSS.pdf" target="_newtab"
                                    style="text-decoration: none">* Education&nbsp; Department Resolution for CMSS</a></div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/2 FORMAT FOR AFFIDAVIT.pdf" target="_newtab" style="text-decoration: none">
                                <a href="Noticeboard/Affidavit_format_New.pdf" target="_newtab" style="text-decoration: none">
                                    <a href="Noticeboard/Affidavit%20format_New.pdf">Noticeboard/Affidavit format_New.pdf</a>
                                    * Format for Affidavit</a></div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/3LIST OF TALUKAS HAVING BELOW 50 LITERACY RATE.pdf" target="_newtab"
                                    style="text-decoration: none">* List of Talukas Having Below 50% Literacy Rate</a></div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/4FORMAT FOR INCOME CERTIFICATE.pdf" target="_newtab" style="text-decoration: none">
                                    * Format for Income Certificate</a></div>--%>
    <%--       <div style="padding: 5px;">
                                <a href="Noticeboard/5FORMAT FOR SC CERTIFICATE.pdf" target="_newtab" style="text-decoration: none">
                                    * Format For SC Certificate</a></div>--%>
    <%--  <div style="padding: 5px;">
                                <a href="Noticeboard/6FORMAT FOR ST CERTIFICATE.pdf" target="_newtab" style="text-decoration: none">
                                    * Format For ST Certificate</a></div>--%>
    <%--   <div style="padding: 5px;">
                                <a href="Noticeboard/7FORMAT FOR SEBC CASTE CERTIFICATE.pdf" target="_newtab" style="text-decoration: none">
                                    * Format For SEBC CASTE Certificate</a></div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/8FORMAT FOR NON-CREAMY LAYER CERTIFICATE FOR SEBC CA.pdf" target="_newtab"
                                    style="text-decoration: none">* Format For NON-CREAMY LAYER Certificate For SEBC
                                    CA </a>
                            </div>--%>
    <%--         <div style="padding: 5px;">
                                <a href="Noticeboard/PH-Form-final.pdf" target="_newtab" style="text-decoration: none">
                                    * Format For DIFFERENTLY ABLED (PH)</a></div>--%>
    <%--            <div style="padding: 5px;">
                                <a href="Noticeboard/10FORMAT FOR DOMICILE CERTIFICATE.pdf" target="_newtab" style="text-decoration: none">
                                    * Format For DOMICILE Certificate</a> <a href="Noticeboard/11FORMAT FOR MARTYR-PERMANENTLY DISABLED JAWAN.pdf"
                                        target="_newtab" style="text-decoration: none">in case of MARTYR / PERMANENTLY DISABLED
                                        JAWAN</a></div>--%>
    <%--   <div style="padding: 5px;">
                                <a href="Noticeboard/11FORMAT FOR MARTYR-PERMANENTLY DISABLED JAWAN.pdf" target="_newtab"
                                    style="text-decoration: none">* Format For MARTYR-PERMANENTLY DISABLED JAWAN
                                </a>
                            </div>--%>
    <%--   <div style="padding: 5px;">
                                <a href="Noticeboard/12 CM Scholarship FAQ.pdf" target="_newtab" style="text-decoration: none">
                                    * CM Scholarship FAQ</a><br />
                            </div>--%>
    <%--        <div style="padding: 5px;">
                            
                                <a href="Noticeboard/List%20of%20Help%20Centers_New.pdf" target="_newtab" style="text-decoration: none">
                            
                                    * List of Help Centres </a>
                            </div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/CMSS_HELP.pdf" target="_newtab" style="text-decoration: none">*
                                    Guidelines For CMScholarship </a>
                            </div>--%>
    <%--  <div>
                                &nbsp; <a href="Noticeboard/Important notice only for CBSE students regarding registration.pdf"
                                    target="_newtab" style="text-decoration: none">* Instruction For CBSE Students</a>
                                </div>--%>
    <%--                            <div style="padding: 5px;">
                                <a href="Frm_google_map.aspx" target="_newtab" style="text-decoration: none">* Location
                                    of the Help Center on Map </a>
                            </div>--%>
    <%-- <div style="padding: 5px;">
                                <a href="Noticeboard/Important Instruction and form for returning scholarship.pdf" target="_newtab" style="text-decoration: none; font-weight: 700;">* Important Instruction and form for returning scholarship<img alt="" src="image/nunew_e0.gif" style="height: 28px; width: 38px; vertical-align: middle" />
                                     </a>
                            </div>--%><%-- <div style='height: 25px; width: 548px'>
                                &nbsp;--%>
    <%--<a href="Noticeboard/Important Instruction for Registered Candidates.pdf"
                                    target="_newtab" style="text-decoration: none"><b>* Important Instruction for Registered
                                    Candidates</a>--%>
    <%--</b>--%><%--</div>--%><%-- <marquee style='border-style: none; border-color: inherit; border-width: 0px; font-size: medium;
                                color: Red;' scrollamount='5'>Last date for New Registration is over (New Registration is closed).....Last date for Locking the application is ………10/01/2015...Last date for document verification and application submission at Help Centre is….15/01/2015</marquee>--%>
    <%--<marquee style='border-style: none; border-color: inherit; border-width: 0px; font-size: medium;
                                color: Red;' scrollamount='5'>Last date for document verification and application submission at Help Centre is Over..</marquee>--%>
    <%-- </div>
                    </td>
                </tr>
            </table>--%>
    <%-- </div>--%>
    <%--=============================== Aashish========================================================--%>
    <%-- ====================================================================================================--%>
    <div align="center">
            <table id="Table4" runat="server" Width="100%">
                            <tr>
                                <td>
                                        

                                             <marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                                                scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />This registration is only for Renewal Application for delayed students who have never applied for MYSY. (As mentioned in concerned link on Homepage).</marquee>
                                      

                                </td>

                            </tr>

                        </table>
        <table width="50%">
            <tr>
                <td>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <asp:Panel ID="Pnl_login" runat="server" Width="100%">
                        <table id="Table1" runat="server" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="Td1" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff;
                                    background-color: #561420">
                                    <asp:Label ID="Label1" runat="server">Login If You Have Already Registered </asp:Label>
                                </td>
                            </tr>


                            <tr>
                                <td colspan="2">
                                    Department
                                     <asp:DropDownList ID="ddl_department" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>

                                </td>
                            </tr>


                            <%--=============================== Aashish========================================================--%>
                            <tr id="App_type" runat="server" visible="false">
                                <td align="right">
                                    Applicaion type:
                                </td>
                                <td style="vertical-align: middle">
                                    <asp:RadioButtonList ID="rbl_app_type" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                        Enabled="false">
                                        <asp:ListItem Value="1" Selected="True">New</asp:ListItem>
                                      
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <%-- ====================================================================================================--%>
                            <tr id="std_login" runat="server">
                                <td align="right">
                                    Admission After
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
                                <td align="right">
                                    Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown" Width="95%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="trhide">
                                <td align="right">
                                    Stream
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1">Science</asp:ListItem>
                                        <asp:ListItem Value="2">General</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                   (10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="95%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                         

                                 <tr>
                                <td align="right">
                                    Admission Year (First Year)
                                </td>
                                <td>
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="dropdown" Width="61%">
                                        <asp:ListItem Text="2015" Value="2015"></asp:ListItem>
                                         <asp:ListItem Text="2016" Value="2016"></asp:ListItem>
                                          <asp:ListItem Text="2017" Value="2017"></asp:ListItem>
                                          <asp:ListItem Text="2018" Value="2018"></asp:ListItem>
                                          <asp:ListItem Text="2019" Value="2019"></asp:ListItem>
                                               <asp:ListItem Text="2020" Value="2020"></asp:ListItem>
                                        <asp:ListItem Text="2021" Value="2021"></asp:ListItem>
                                         <asp:ListItem Text="2022" Value="2022"></asp:ListItem>
                                         <asp:ListItem Text="2023" Value="2023"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    &nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    Password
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
                                    <asp:TextBox ID="userCaptcha" runat="server" CssClass="captchaInput" Required="true" />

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
                                    <asp:Button ID="btn_login" runat="server" Style="text-align: center; height: 31px;"
                                        Text="Login" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"  OnclientClick="return saltGenerate() && encryptPassword() ;" />
                                  &nbsp;  <asp:Button ID="btn_back" runat="server" Style="text-align: center; height: 31px;"
                                        Text="Back" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                    <input id="txtUNAME1" runat="server" style="width: 77px" visible="false" />
                                    <%--<input id="st" runat="server" style="width: 77px" clientidmode="Static" visible="true"  />--%>
                                    <input id="st" runat="server" style="width: 77px" clientidmode="Static" type="hidden" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnk_newregi" runat="server" ForeColor="#561420">If you have not registered plz. click for Registration</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" id="tdchange" runat="server" visible="false">
                                    <asp:LinkButton ID="Lnk_ChangPass" runat="server" ForeColor="#561420">Change Password</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" >
                                    <asp:LinkButton ID="lnk_forgot" runat="server" ForeColor="#561420">Forgot Password</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlNewregi" runat="server" Visible="false">
                        <table id="Table3" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="Td2" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff;
                                    background-color: #561420">
                                    <asp:Label ID="Label2" runat="server">First Time Registration</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="style18">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                </td>
                            </tr>



                            <tr>
                                <td colspan="2">
                                    Department
                                    <%-- <asp:DropDownList ID="DropDownList2" runat="server" CssClass="dropdown" Width="61%">--%>
                                         <asp:DropDownList ID="DropDownList2" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>

                                </td>
                            </tr>

                            <tr id="std_reg" runat="server">
                                <td align="right" class="auto-style3">
                                    Admission After
                                </td>
                                <td class="auto-style3">
                                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">Diploma</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                
                            <tr>
                                <td align="right" width="17%">
                                    Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Rboard" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="tr_Rsrem" runat="server">
                                <td align="right">
                                    Stream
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
                                <td align="right">
                                    (10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Ryr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                                        <tr>
                                <td align="center" class="style19" colspan ="2">
                                    Is your university admission year same as your (10 or12 or diploma) passing year 
                                    ?
                                                      <asp:RadioButtonList ID="sch_ques" runat="server" RepeatDirection="Horizontal"
                                        AutoPostBack="True">
                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                        <asp:ListItem Value="No">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                               <%-- <td class="style19">
                             
                           

                                </td>--%>
                            </tr>

                                        <tr id ="rw_adm" runat="server" visible ="false" >
                                <td align="right">
                                    Admission Year (First Year)
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_adm_year" runat="server" CssClass="dropdown" Width="61%">
                                  
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    &nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_Rseatno" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                          <%--  <tr>
                                <td align="right">
                                    Birth Date (DD/MM/YYYY)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_brth" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_brth"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_brth"
                                        WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                    </asp:TextBoxWatermarkExtender>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_brth"
                                        ValidationExpression="((0[1-9]|1[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
                                        ErrorMessage="(dd/MM/yyyy)" ValidationGroup="Group1" ForeColor="Red" />
                                </td>
                            </tr>--%>

                                <tr>
                                <td align="right">
                                    &nbsp;Name (enter Name Exactly as per your last Board/University Marksheet)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_name" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    Mobile No
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_mob" runat="server" onkeypress="return isNumberKey(event)" MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="color: #CC3300;" align="center">
                                    (This Mobile number will be used as a registered Mobile number for further communication
                                    to you.)
                                </td>
                            </tr>
                          
                        
                                <tr runat="server" visible="true" id="Tr3">
                                <td align="right" class="auto-style4">Enter text shown in the image
                                </td>
                                <td>
                                    <div id="captchaDisplayfirst" style="font-size: 24px; font-weight: bold;">
                                        <!-- CAPTCHA will appear here -->
                                    </div>
                                    <asp:TextBox ID="captchafirst" runat="server" CssClass="captchaInput" Required="true" />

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
                        <table id="Table6" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="Td4" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff;
                                    background-color: #561420">
                                    <asp:Label ID="Label4" runat="server">Forgot Password</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                </td>
                            </tr>
                            <tr id="fTr2" runat="server" visible="true">
                                <td align="right">
                                    Admission After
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
                                <td align="right" width="17%">
                                    Board/ University
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Fboard" runat="server" CssClass="dropdown" Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr id="tr1" runat="server">
                                <td align="right">
                                    Stream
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
                                <td align="right">
                                  (10,12 or diploma) Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Fyr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="61%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    &nbsp;Seat/ Enrollment Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_Fstno" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                          <%--  <tr>
                                <td align="right">
                                    Birth Date (DD/MM/YYYY)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_brth_forgt" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_brth_forgt"
                                        ErrorMessage="(dd/MM/yyyy)" ForeColor="Red" ValidationExpression="((0[1-9]|1[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
                                        ValidationGroup="Group2" />
                                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_brth_forgt"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_brth_forgt"
                                        WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                    </asp:TextBoxWatermarkExtender>
                                </td>
                            </tr>--%>
                               <tr>
                                <td align="right">
                                    &nbsp;Name (enter Name Exactly as per your last Board/University Marksheet)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_namef" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    Mobile No
                                </td>
                                <td>
                                    <asp:TextBox ID="TextBox1" runat="server" onkeypress="return isNumberKey(event)"
                                        MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    Mobile No
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_Fmob" runat="server" onkeypress="return isNumberKey(event)"
                                        MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <%--<td colspan="2" class="style16">
                            (New Password will be sent on your Registered Mobile No.)
                        </td>--%>
                            </tr>

                                           <tr runat="server" visible="true" id="Tr4">
                                <td align="right">
                                    Enter text shown in the image
                                </td>
                                <td>
                                    <cc1:CaptchaControl ID="CaptchaControl4" runat="server" BorderStyle="None" CaptchaChars="abcdefghijklmnopqrstuvwxyz123456789"
                                        CaptchaWidth="150" Font-Names="Calibri" Font-Size="12px" CaptchaLength="4" Text="">
                                    </cc1:CaptchaControl>
                                    <asp:Label ID="lblInvalidMsg4" Visible="false" runat="server" BackColor="White" ForeColor="Red">Invalid Captcha</asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <asp:Button ID="btn_forgot_pwd" runat="server" Text="Reset Password" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="Group2" />
                                    &nbsp;<asp:Button ID="btn_forgot_cancel" runat="server" Text="Cancel" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                            </tr>
                            <asp:HiddenField ID="HiddenField1" runat="server" ClientIDMode="Static" />
                        </table>

                         
                    </asp:Panel>
                     <asp:Panel ID="Pnl_ChgPass" runat="server" Width="100%">
                        <table id="Table2" runat="server" class="Login" cellpadding="2" cellspacing="2" style="border: solid 1px #4b6c9e;">
                            <tr>
                                <td id="ChgPasswd" align="center" colspan="2" style="height: 17px; width: 50%; color: #ffffff;
                                    background-color: #561420">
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
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" ValidationGroup="a"  OnclientClick="return saltGeneratechangepass() && encryptPasswordchnage() ;"  />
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
                                <td style="width: 200px">
                                </td>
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

                <td>


                </td>
            </tr>
        </table>
    </div>
     <div>
        <table>

            <tr>

                <td>


                </td>
            </tr>
        </table>
    </div>
     <div>
        <table>

            <tr>

                <td>


                </td>
            </tr>
        </table>
    </div>
     <div>
        <table>

            <tr>

                <td>


                </td>
            </tr>
        </table>
    </div>
     <div>
        <table>

            <tr>

                <td>


                </td>
            </tr>
        </table>
    </div>
     <div>
        <table>

            <tr>

                <td>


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
    <div align="center">
       <table style="width:50%" border="1">
  <tr style="border:thick">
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
