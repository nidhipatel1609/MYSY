<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Frm_open_stat.aspx.vb"
    MasterPageFile="~/index.Master" Inherits="CMScholarship.Frm_open_stat" %>
    <%@ Register Assembly="WebControlCaptcha" Namespace="WebControlCaptcha" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" width="100%">
    <title>Mukhyamantri Yuva Swavalamban Yojana</title>
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
    <%-- <asp:ContentPlaceHolder ID="head" runat="server">
    </asp:ContentPlaceHolder>--%>
      <script src="Scripts/crypto-js.js" type="text/javascript" ></script>
    <script src="Scripts/jquery-3.7.0.min.js" type="text/javascript" ></script>
     <script src="Scripts/password.js" type="text/javascript"></script>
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

    </script>
    <style type="text/css">
        .style16
        {
            height: 19px;
        }
        
        .style17
        {
            width: 33%;
            height: 19px;
        }
        
        .style18
        {
            width: 33%;
            margin-left: 80px;
        }
        
        .Login
        {
            width: 77%;
        }
        
        .style21
        {
            height: 19px;
            width: 19%;
        }
        
        .style22
        {
            width: 19%;
        }
        
        .style23
        {
            height: 19px;
            width: 20%;
        }
        
        .style25
        {
            width: 28%;
        }
        
        .style26
        {
            width: 13%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="main" style="background-color: White; margin-bottom: 0px; margin-top: 0px;
        width: 100%">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Pnl_login" runat="server">
            <fieldset>
                <legend>-:Student Parameters:-</legend>
                <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="right" style="width: 25%;">
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 25%;">
                            Select Application
                        </td>
                        <td style="width: 25%;" align="right">
                            <asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left">
                                <asp:ListItem Value="0" Selected="True">Fresh</asp:ListItem>
                                <asp:ListItem Value="1">Renewal</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="left">
                            <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="નોંધ: રીન્યુઅલ સહાયની જાણકારી માટે રીન્યુઅલ વિકલ્પ પસંદ કરો."></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="rw_ren" visible="false">
                        <td align="right" style="width: 25%;">
                            Select Renewal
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
                <asp:Panel ID="Panel_keybord" runat="server" Visible="true">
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
                                    ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" class="style26">
                                Passing Year
                            </td>
                            <td style="width: 25%;">
                                <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                    ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>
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
                                    ErrorMessage="Enter Your SeatNo" Font-Bold="True" ForeColor="Red" ValidationGroup="a"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="style22">
                                &nbsp;
                            </td>
                            <td align="right" class="style25">
                                Password
                            </td>
                            <td align="left" class="style26">
                                <asp:TextBox ID="txt_passwrd" runat="server" ClientIDMode="Static" TextMode="Password"
                                    AutoCompleteType="Disabled"></asp:TextBox>

                                  <asp:HiddenField ID="Hiddentxt_passwrds" runat="server" />
                            </td>

                            <td>
                                <asp:RequiredFieldValidator ID="ReqValidSeatNo0" runat="server" ControlToValidate="txt_passwrd"
                                    ErrorMessage="Enter Your Password" Font-Bold="True" ForeColor="Red" ValidationGroup="a"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                                <tr runat="server" visible="true" id="Tr3">
                                <td align="right" class="auto-style4">Enter text shown in the image
                                </td>
                                <td>
                                    <div id="captchaDisplayfirst" style="font-size: 24px; font-weight: bold;">
                                        <!-- CAPTCHA will appear here -->
                                    </div>
                                    <asp:TextBox ID="captchafirst" runat="server" CssClass="captchaInput" Required="true" onpaste="return false;"  />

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
                            <td colspan="4">
                                <asp:LinkButton ID="LinkButton2" runat="server">Forgot Password</asp:LinkButton>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="center">
                            <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                                BackColor="#561420" Font-Bold="True" ForeColor="White" ValidationGroup="a" OnclientClick="return saltGenerate() && encryptPassword() ;" />
                            <asp:Button ID="Button1" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Style="text-align: center;" Text="Back" ValidationGroup="z" />

                      <input type="hidden" id="st" name="st" runat="server">
                                    <asp:HiddenField ID="HDN_student" runat="server" ClientIDMode="Static" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </asp:Panel>
        <div runat="server" visible="false" id="dv_studata">
            <fieldset>
                <legend>-: Student Application Latest Details:- </legend>
                <table style="width: 900px">
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Latest Applicaion type:
                        </td>
                        <td class="style23">
                            <asp:Label ID="lbl_apptype" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Student Name:
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_stuname" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Seat/ Enrollment Number:
                        </td>
                        <td class="style21">
                            <asp:Label ID="lbl_hscseat" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Scholarship year:
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_schyear" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Department:
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_dep" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Help Center:
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_help" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator:
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_co" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Application locked by student?
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_locked" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Application verified by &amp; submitted at help center?
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_dockverlocked" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Application sanctioned by commissionerate?
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_pen_reg" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="rw_pen_reg" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label1" runat="server" Text="Reason"></asp:Label>
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_reas" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="rw_remarks" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label3" runat="server" Text="Remarks"></asp:Label>
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_remarks" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="rw_pd" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label2" runat="server" Text="Pending document upload status"></asp:Label>
                            <br />
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_pdus" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                            &nbsp;&nbsp;
                            <asp:LinkButton ID="LinkButton1" runat="server">Upload pending document now</asp:LinkButton>
                        </td>
                    </tr>
                 <tr runat="server" visible="false" id="bank">

                     <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label4" runat="server" Text="Bank Documents"></asp:Label>
                            <br />
                        </td>
                        <td class="style17">
                            <asp:Label ID="Label5" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                            &nbsp;&nbsp;
                            <asp:LinkButton ID="LinkButton3" runat="server">Upload Bank Document</asp:LinkButton>
                        </td>
                 </tr>
                    <tr runat="server" id="rw_suchna" visible="false">
                        <td align="left" style="color: #ff0000; font-weight: bold" class="auto-style1" colspan="2">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="lbl_suchna" runat="server" Text="Your wrongly uploaded document is unlocked by the commissionerate. Please upload proper document as mentioned in the remarks for pending documents and get it verified at help center."></asp:Label>
                            <br />
                        </td>
                    </tr>
                    <tr runat="server" id="TFS" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Tuition Sahay info
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_Tsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                        <tr runat="server" id="tution_Additional" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                           Additional Tuition Sahay info (Already Included in Tuition Sahay info)
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_additionpay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>

                    <tr runat="server" id="BFS" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Book Sahay info
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_Bsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                      <tr runat="server" id="Tr1" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                           Additional Book Sahay info (Already Included in Book Sahay info)
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_additionalbookshay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>

                    <tr runat="server" id="HFS" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Hostel Sahay info
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_Hsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>

                       <tr runat="server" id="Tr2" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                           Additional Hostel Sahay info (Already Included in Hostel Sahay info)
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_additionalhostelsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>


                     <tr runat="server" id="Totshaya" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Total Amount
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_totsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Phase info
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_phase" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" visible="false" id="rw_sa">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Sahay disbursed to student?
                        </td>
                        <td class="style18">
                            <asp:Label ID="lbl_sahay_disburshed" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Student print
                        </td>
                        <td class="style18">
                          <%--  <asp:LinkButton ID="LinkButton3" runat="server">Get print</asp:LinkButton>--%>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            &nbsp;
                        </td>
                        <td class="style18">
                            <asp:Button ID="btn_back" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Style="text-align: center;" Text="clear" ValidationGroup="z" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </div>
</asp:Content>
