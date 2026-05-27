<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="Frm_stu_fakelogin.aspx.vb" Inherits="CMScholarship.Frm_stu_fakelogin"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="WebControlCaptcha" Namespace="WebControlCaptcha" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <%--  <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />--%>
    <style type="text/css">
        .style17
        {
            height: 27px;
        }
        .style18
        {
            height: 21px;
        }
    </style>
    <%--<script lang="JavaScript" type="text/javascript">
        function click() {
            if (event.button == 2) { alert('Sorry, right click is not allowed...') }
        }
        document.onmousedown = click
    </script>--%>
    <script src="Scripts/password.js" type="text/javascript"></script>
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
                            <%--=============================== Aashish========================================================--%>
                            <tr id="App_type" runat="server" visible="false">
                                <td align="right">
                                    Applicaion type:
                                </td>
                                <td style="vertical-align: middle">
                                    <asp:RadioButtonList ID="rbl_app_type" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1" Selected="True">New</asp:ListItem>
                                        <asp:ListItem Value="2">Renewal</asp:ListItem>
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
                                    Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="95%">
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
                                </td>
                            </tr>
                            <tr runat="server" visible="false" id="captcha_row">
                                <td align="right">
                                    Enter text shown in the image
                                </td>
                                <td>
                                    <cc1:CaptchaControl ID="CaptchaControl1" runat="server" BorderStyle="None" CaptchaChars="abcdefghijklmnopqrstuvwxyz123456789"
                                        CaptchaWidth="150" Font-Names="Calibri" Font-Size="12px" CaptchaLength="4" Text="">
                                    </cc1:CaptchaControl>
                                    <asp:Label ID="lblInvalidMsg" Visible="false" runat="server" BackColor="White" ForeColor="Red">Invalid Captcha</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <%-- <asp:Button ID="Btn_ChangPass" runat="server" Style="text-align: center" Text="Change Password" />--%>
                                    <asp:Button ID="btn_login" runat="server" Style="text-align: center; height: 31px;"
                                        Text="Login" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                    <asp:Button ID="btn_back" runat="server" Style="text-align: center; height: 31px;"
                                        Text="Back" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                    <input id="txtUNAME1" runat="server" style="width: 77px" visible="false" />
                                    <%--<input id="st" runat="server" style="width: 77px" clientidmode="Static" visible="true"  />--%>
                                    <input id="st" runat="server" style="width: 77px" clientidmode="Static" type="hidden" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnk_newregi" runat="server">If you have not registered plz. click for Registration</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="Lnk_ChangPass" runat="server">Change Password</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnk_forgot" runat="server">Forgot Password</asp:LinkButton>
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
                            <tr id="std_reg" runat="server">
                                <td align="right">
                                    Admission After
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
                                <td align="right">
                                    Admission Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_adm_year" runat="server" CssClass="dropdown" Width="61%">
                                        <asp:ListItem Value="2016">2016</asp:ListItem>
                                    </asp:DropDownList>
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
                                    &nbsp;Passing Year
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_Ryr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        Width="61%">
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
                            <tr>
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
                                        ValidationExpression="(((0|1)[1-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
                                        ErrorMessage="(dd/MM/yyyy)" ValidationGroup="Group1" ForeColor="Red" />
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
                            <%--  <table id="Table5" class="Login" cellpadding="2" cellspacing="2">--%>
                            <%--   <tr>
                            <td align="right">
                                <asp:CheckBox ID="chk_fservice" runat="server" AutoPostBack="True" Text=" " />
                            </td>
                            <td style="color: #000066;">
                                Has your father become Permanently Disabled /Martyr (Shahid) during Millitary /
                                Para Millitary /Police Service?
                            </td>
                        </tr>--%>
                            <%--<tr>
                        <td colspan="2">
                            <asp:CheckBox ID="chk_NLI" runat="server" AutoPostBack="True" Style="color: #000066"
                                Text="Have you got the admission in National Level Institutions (Like IIT, NIT, NID, IIIT, NDA, AFMC, AIIMS etc)?" />
                        </td>
                    </tr>--%>
                            <%--<tr>
                            <td align="right">
                                <asp:CheckBox ID="chk_PH" runat="server" AutoPostBack="True" Text=" " />
                            </td>
                            <td style="color: #000066;">
                                Do you belong to Differently Abled (PH) Category?
                            </td>
                        </tr>--%>
                            <%-- <tr>
                            <td align="right">
                                <asp:CheckBox ID="chk_cast" runat="server" AutoPostBack="True" Text=" " />
                            </td>
                            <td style="color: #000066;">
                                Do&nbsp; you belong to SC or ST or SEBC Category?
                            </td>
                        </tr>--%>
                            <%--<tr>
                            <td align="right">
                                <asp:CheckBox ID="chk_tribal" runat="server" AutoPostBack="True" Text=" " />
                            </td>
                            <td style="color: #000066;">
                                Have you passed the HSC exam from the school located in taluka having below 50%
                                literacy rate?(only for girls)<br />
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Noticeboard/3LIST OF TALUKAS HAVING BELOW 50 LITERACY RATE.pdf"
                                    Target="_newtab">Click Here to view Taluka</asp:HyperLink>
                                &nbsp;<br />
                            </td>
                        </tr>--%>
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
                                    <asp:Label ID="Label31" runat="server" Width="108px">Old Password</asp:Label>
                                </td>
                                <td align="left" style="width: 200px; height: 10px">
                                    <asp:TextBox ID="TxtOldPass" runat="server" CssClass="designguj" TabIndex="3" Width="100px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 110px; height: 10px">
                                    <asp:Label ID="Label32" runat="server" Width="110px">New Password</asp:Label>
                                </td>
                                <td align="left" style="width: 200px; height: 14px">
                                    <asp:TextBox ID="TxtNewPass1" runat="server" CssClass="designguj" TabIndex="4" Width="100px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 110px; height: 10px">
                                    <asp:Label ID="Label23" runat="server" Width="110px" Height="15px">New Password</asp:Label>
                                </td>
                                <td align="left" style="width: 200px; height: 15px">
                                    <asp:TextBox ID="TxtNewPass2" runat="server" CssClass="designguj" TabIndex="5" Width="98px"
                                        TextMode="Password" ClientIDMode="Static" AutoCompleteType="Disabled"></asp:TextBox>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TxtNewPass1"
                                        ControlToValidate="TxtNewPass2" ErrorMessage="Password is not match!!" ForeColor="Red"></asp:CompareValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 125px; height: 20px">
                                    <asp:Button ID="BtnNewPass" runat="server" TabIndex="20" Text="Change Password" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                                <td align="left" style="width: 200px; height: 20px">
                                    <asp:Button ID="BtnBack" runat="server" CssClass="BtnBack" TabIndex="21" Text="Back"
                                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="vertical-align: middle; width: 200px; height: 20px">
                                    <asp:Label ID="LblMsgChg" runat="server" ForeColor="Maroon"></asp:Label>
                                </td>
                                <td style="width: 200px">
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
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
                                    &nbsp;Passing Year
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
                            <tr>
                                <td align="right">
                                    Birth Date (DD/MM/YYYY)
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_brth_forgt" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_brth_forgt"
                                        ErrorMessage="(dd/MM/yyyy)" ForeColor="Red" ValidationExpression="(((0|1)[1-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
                                        ValidationGroup="Group2" />
                                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_brth_forgt"
                                        Format="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_brth_forgt"
                                        WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                    </asp:TextBoxWatermarkExtender>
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
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
