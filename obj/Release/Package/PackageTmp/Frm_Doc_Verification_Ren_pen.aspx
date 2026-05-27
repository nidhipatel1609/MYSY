<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_Doc_Verification_Ren_pen.aspx.vb" Inherits="CMScholarship.Frm_Doc_Verification_Ren_pen" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            height: 19px;
        }
        .style17
        {
            width: 60%;
            height: 19px;
            margin-left: 80px;
        }
        .style19
        {
            width: 33%;
            height: 19px;
            margin-left: 80px;
        }
        .style20
        {
            width: 11%;
        }
        .style21
        {
            height: 19px;
            width: 16%;
        }
        .style22
        {
            width: 16%;
        }
        .style23
        {
            height: 19px;
            width: 44%;
        }
        .style24
        {
            width: 44%;
        }
        .style25
        {
            width: 44%;
            margin-left: 80px;
        }
        .style26
        {
            width: 44%;
            height: 19px;
            margin-left: 80px;
        }
        .style27
        {
            height: 19px;
            width: 122px;
        }
        .style29
        {
            height: 19px;
            width: 470px;
        }
        .style30
        {
            width: 7%;
        }
    </style>
      <script type="text/javascript">
          function openInNewTab() {
              window.document.forms[0].target = '_blank';
              setTimeout(function () { window.document.forms[0].target = ''; }, 0);
          }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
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
                            <tr runat ="server" id ="rw_ren"  >
                    <td align="right" style="width: 25%;">
                        Select Renewal 
                    </td>
                    <td style="width: 25%;"  >
                        <asp:dropdownlist ID="ddl_ren" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                             <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                              <asp:ListItem Value="6">6</asp:ListItem>
                        </asp:dropdownlist>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="100%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style19">
                            Standard
                        </td>
                        <td id="std1" visible="true" width="26%">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                Width="234px">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1" class="style20">
                            &nbsp;&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2">
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left" Width="70%">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" class="style19">
                            Board
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" class="style20">
                            Passing Year
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="style19">
                        </td>
                        <td align="right">
                            Seat No
                        </td>
                        <td align="left" class="style20">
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
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                        <asp:HiddenField ID="stu_hdn" runat="server" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div id="divStudentDetails" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Candidate Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td colspan="4" align="right">
                        <strong>Application Print Id:</strong>
                        <asp:Label ID="lbl_print" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="20%" class="style16">
                        Name
                    </td>
                    <td class="style23">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td class="style21">
                        <asp:Label ID="lblCategory" runat="server" Text="Category"></asp:Label>
                    </td>
                    <td width="15%" class="style16">
                        <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Enrollment number
                    </td>
                    <td class="style24">
                        <asp:Label ID="lbl_en_no" runat="server" Text="Label" Font-Bold="False"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Name Of the University&nbsp;
                    </td>
                    <td class="style25">
                        <asp:Label ID="lbl_uni" runat="server" Text="Label" Font-Bold="False"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Name of the Programme
                    </td>
                    <td class="style25">
                        <asp:Label ID="lbl_programe" runat="server" Text="Label" Font-Bold="False"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        Percentage
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_per" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Name of the Institute
                    </td>
                    <td class="style25">
                        <asp:Label ID="lbl_inst" runat="server" Text="Label" Font-Bold="False"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        Percentile
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_pertile" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Course
                    </td>
                    <td class="style25">
                        <asp:Label ID="lbl_course" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        Yearly Total&nbsp; Fee(Rs.)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="style16">
                        Bank
                    </td>
                    <td class="style26">
                        <asp:Label ID="lbl_bank" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style21">
                        Yearly Tuition Fee(Rs.)
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_yrly_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
         
                <tr>
                    <td align="left" class="style16">
                        Bank IFSC code:
                    </td>
                    <td class="style26">
                        <asp:Label ID="lbl_ifsc" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style22">
                        Saving Account No
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_acno" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>       <tr>
                    <td align="left" class="style16">
                        Bank branch
                    </td>
                    <td class="style17" colspan="3">
                        <asp:Label ID="lbl_brnch" runat="server"></asp:Label>
                    </td>
                </tr>
                <%-- <tr>
                    <td align="left" class="style16">
                        Aadhaar Card:
                    </td>
                     <td class="style17">
                        <asp:Label ID="lbl_Aadh" runat="server" Text="Label"></asp:Label>
                    </td>

                    <td align="left">
                        &nbsp;</td>
                    <td class="td-data">
                        &nbsp;</td>
                </tr>--%>
            </table>
        </fieldset>
    </div>
<%--    <div id="divstudentrendetail" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Candidate's renewal Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td colspan="4" align="right" class="style16">
                        <strong>Renewal Print Id:</strong>
                        <asp:Label ID="lbl_ren_print" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="style27">
                        Renwewal for year
                    </td>
                    <td class="style29">
                        <asp:Label ID="lbl_ren_yr" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" colspan="1" class="style16">
                        Yearly Tuition Fee(Rs.)
                    </td>
                    <td class="style16" align="right">
                        <asp:Label ID="lbl_ren_tut_fee" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="style27">
                        Percentage
                    </td>
                    <td class="style29">
                        <asp:Label ID="lbl_ren_per" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" colspan="1" class="style16">
                        Yearly 
                        Other Fee (Rs.)
                    </td>
                    <td align="right" class="style16">
                        <asp:Label ID="lbl_ren_oth_fee" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="style27">
                    </td>
                    <td align="left">
                        Yearly Total Fee (Rs.)
                    </td>
                    <td align="right">
                        <asp:Label ID="lbl_ren_tot_fee" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>--%>
<%--    <div id="divAadhdata" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Candidate's Aadhaar Details :-</legend>
            <table align="center" class="Login" width="100%">
           
                <tr>
                    <td align="right" class="style30">
                        Student Name as Aadhaar Card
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
                    <td align="right" class="style30">
                        Aadhaar Card Number
                    </td>
                    <td class="style21">
                        <asp:TextBox ID="txt_Aadhnum" runat="server" Width="157px" MaxLength="12" 
                            Enabled="False"></asp:TextBox>
                        &nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="reqvalidtxtaadhnum" runat="server" ControlToValidate="txt_Aadhnum"
                            ErrorMessage="Insert Aadhaar number" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                 <tr>
                    <td align="right" class="style30" >
                        Gender as Aadhaar Card</td>
                    <td class="style21">
                        <asp:Label ID="lbl_gender" runat="server" Text="Label"></asp:Label>
                    </td>
                   
                </tr>
               <tr>
                    <td align="right" class="style30" >
                        Aadhaar status:</td>
                    <td  valign="middle" class="style21" >
                        <asp:Label ID="lbl_status" runat="server" Text="Pending" Font-Bold="True" 
                            Font-Italic="True"></asp:Label>

                        &nbsp;
                        <asp:LinkButton ID="lbn_Aadhar" runat="server" ValidationGroup="a">Check Aadhaar Status</asp:LinkButton>
                    </td>
                   
                </tr>
                     <tr>
                    <td colspan="3">
                       
                    </td>

                </tr>

            </table>
        </fieldset>
    </div>--%>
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
                         <%--   <asp:LinkButton ID="LinkButton1" runat="server">Upload pending document now</asp:LinkButton>--%>
                        </td>
                    </tr>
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
                    <tr runat="server" id="BFS" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                            Book Sahay info
                        </td>
                        <td class="style17">
                            <asp:Label ID="lbl_Bsahay" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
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
                    <tr id="Tr1" runat="server">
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
                            <%--<asp:Button ID="btn_back" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Style="text-align: center;" Text="clear" ValidationGroup="z" />--%>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>


    <div id="divDocVerification" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Document Verification:- </legend>
            <table width="100%" class="table" align="center">
                               <tr>
                     <td  colspan="4" align ="center" style="color: #FF0000">
                    This module is to verify only pending documents
                </td>
                </tr>
                
                 <tr>
                    <td class="td-data">
                        <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                             DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420"
                            BorderStyle="Solid" BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                            <Columns>
                                <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                                              <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_remarks" runat="server" Text='<%# Eval("Remarks") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
          

                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_ID") %>'
                                            runat="server" OnClick="DownloadFile" OnClientClick="openInNewTab();"></asp:LinkButton>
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
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="div_btn" runat="server">
        <table style="text-align: center" align="center">
            <tr>
        <%--        <td style="text-align: center">
                    <asp:Button ID="btnSaveStatus" runat="server" Text="Save Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                        BorderColor="#561420" ValidationGroup="a" />
                </td>--%>
                <td style="text-align: center">
                    <asp:Button ID="btnLock" runat="server" Text="Verify all" Width="181px" Style="text-align: center"
                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                        ValidationGroup="a" />
                </td>

<%--                      <td style="text-align: center" class="auto-style1">
                    <asp:Button ID="btn_prnt" runat="server" Text="Print Receipt" Width="181px" Style="text-align: center"
                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                        ValidationGroup="a" />
                </td>--%>

                <td>
                    <asp:Button ID="btn_cancel" runat="server" Text="Back" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
        </table>
    </div>
    <rsweb:reportviewer ID="ReportViewer1" runat="server" Visible="false" >
                        </rsweb:reportviewer>
</asp:Content>
