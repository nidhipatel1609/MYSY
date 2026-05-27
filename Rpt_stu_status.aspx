<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_stu_status.aspx.vb" Inherits="CMScholarship.Rpt_stu_status" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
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
        .auto-style1
        {
            height: 33px;
        }
        .auto-style2 {
            height: 23px;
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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters:-</legend>
            <%--         <table cellpadding="2" cellspacing="2" align="center" width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        &nbsp; Select Application :
                    </td>
                    <td align="left" style="width: 25%;">--%>
            <%--<asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                            Width="492px" Style="margin-left: 64px">
                            <asp:ListItem Selected="True" Text="Fresh" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Renew" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>--%>
            <%--     <asp:DropDownList ID="ddl_aap" runat="server"  Width="341px">
                            <asp:ListItem Value="0"> Fresh Application</asp:ListItem>
                            <asp:ListItem Value="1"> Renewal Application</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>--%>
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
                <tr>
                    <td align="right" style="width: 25%;">
                        Select Application
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="0" Selected="True">Fresh</asp:ListItem>
                            <asp:ListItem Value="1">Renewal</asp:ListItem>
                        </asp:RadioButtonList>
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
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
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
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" class="style26">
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
                            BackColor="#561420" Font-Bold="True" ForeColor="White" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div runat="server" visible="false" id="dv_studata">
        <fieldset style="width: 90%">
            <legend>-: Student Application Latest Details:- </legend>
            <table style="width: 900px">
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold" width="35%">
                        Latest Applicaion type:
                    </td>
                    <td class="style23">
                        <asp:Label ID="lbl_apptype" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Student Name:
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_stuname" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Seat/ Enrollment Number:
                    </td>
                    <td class="style21">
                        <asp:Label ID="lbl_hscseat" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Scholarship year:
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_schyear" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Department:
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_dep" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Help Center:
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_help" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator:
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_co" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <%--       <tr>
                                            <td align="left" style="color: #561420; font-weight: bold">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator Mobile:
                                            </td>
                                            <td class="style16">
                                                <asp:Label ID="lbl_mobile" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                            </td>
                                        </tr>--%>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Application locked by student?
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_locked" runat="server" Style="font-weight: 700" Text="--"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Application verified by &amp; submitted at help center?
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_dockverlocked" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <%--      <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Application received at KCG?
                    </td>
                    <td class="style29">
                        <asp:Label ID="lbl_kcg_rec" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>--%>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        Application sanctioned by commissionerate?
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_pen_reg" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr runat="server" id="rw_pen_reg" visible="false">
                    <td align="left" style="color: #561420; font-weight: bold">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label1" runat="server" Text="Reason"></asp:Label>
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_reas" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr runat="server" id="rw_remarks" visible="false">
                    <td align="left" style="color: #561420; font-weight: bold">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label3" runat="server" Text="Remarks"></asp:Label>
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_remarks" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr runat="server" id="Tr1" visible="false">
                    <td align="left" style="color: #561420; font-weight: bold">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label2" runat="server" Text="Pending document upload status"></asp:Label>
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_pdus" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr runat="server" id="rw_suchna" visible="false">
                    <td align="left" style="color: #ff0000; font-weight: bold" class="auto-style1" colspan="2">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="lbl_suchna" runat="server" Text="Your wrongly uploaded document is unlocked by the commissionerate. Please upload proper document, as mentioned in remarks for pending documents, and get it verified at help center."></asp:Label>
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
                           Additional Tuition Sahay info(Already Included in Tuition Sahay info)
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
                      <tr runat="server" id="Tr2" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                           Additional Book Sahay info(Already Included in Book Sahay info )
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

                       <tr runat="server" id="Tr3" visible="false">
                        <td align="left" style="color: #561420; font-weight: bold" class="auto-style1">
                           Additional Hostel Sahay info(Already Included in Hostel Sahay info )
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
                    <td align="left" style="color: #561420; font-weight: bold">
                        Phase info
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_phase" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr runat="server" visible="false" id="rw_sa">
                    <td align="left" style="color: #561420; font-weight: bold">
                        Sahay disbursed to student?
                    </td>
                    <td class="style18">
                        <asp:Label ID="lbl_sahay_disburshed" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>

                 <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        The Date of Locking Application</td>
                    <td>
                        <asp:Label ID="lbl_applockdate" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>


                   <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        The Date of Help Center Verification</td>
                    <td>
                        <asp:Label ID="lbl_docdate" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>



                  <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        The Date of Verifying Pending Documnets</td>
                    <td>
                        <asp:Label ID="lbl_pendoscs" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>

                    <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                       The Date of Approval from the Commissionerate
                    </td>
                    <td>
                        <asp:Label ID="lbl_commidate" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>


                    <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                       The Date of Sanctioning the amount and creating the phase.
                    </td>
                    <td>
                        <asp:Label ID="lbl_amountsanction" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>

                
                    <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                       The Date of Sending the phase to KCG 
                    </td>
                    <td>
                        <asp:Label ID="lbl_sendphasedt" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>

                   <tr>
                    <td align="left" style="color: #561420; font-weight: bold" class="auto-style2">
                       The Date of Sent to bank from KCG 
                    </td>
                    <td class="auto-style2">
                        <asp:Label ID="lbl_sentobank" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>


                     <tr>
                    <td align="left" style="color: #561420; font-weight: bold" class="auto-style2">
                       Ration Card Number
                    </td>
                    <td class="auto-style2">
                        <asp:Label ID="lbl_rationcardnum" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td align="left" style="color: #561420; font-weight: bold" class="auto-style2">
                       Ration Card MemberID
                    </td>
                    <td class="auto-style2">
                        <asp:Label ID="lbl_rationmemberid" runat="server" Text="--" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
             
                <tr>
                    <td class="style16">
                        <asp:LinkButton ID="LinkButton1" runat="server">View all documents</asp:LinkButton>
                    </td>
                </tr>


                 <tr id="trbank" runat="server" visible="true">
                     <td>
                     <asp:Button ID="pend_button" runat="server" BackColor="#561420" BorderColor="#561420"
                            Font-Bold="True" ForeColor="White" Style="text-align: center; height: 31px;"
                            Text="Pending  Student For Bank Detail" />
                         </td>
                </tr>
                <tr>
                    <td align="left" style="color: #561420; font-weight: bold">
                        &nbsp;
                    </td>
                    <td class="style18">
                        <asp:Button ID="btn_back" runat="server" BackColor="#561420" BorderColor="#561420"
                            Font-Bold="True" ForeColor="White" Style="text-align: center; height: 31px;"
                            Text="Back" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btn_prnt" runat="server" Text="Print Receipt" Width="181px" Style="text-align: center"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                    </td>
                </tr>
               
            </table>
        </fieldset>
    </div>
    <div id="divDocVerification" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Document Verification:- </legend>
            <table width="100%" class="table" align="center">
                <tr>
                    <td>
                        <%--<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/frm_stu_docs.aspx">view all documents</asp:HyperLink>--%>
                        <%--<asp:LinkButton ID="LinkButton2" runat="server" Visible="false" ForeColor="#561420">View all documents</asp:LinkButton>--%>
                    </td>
                </tr>
                <tr>
                    <td class="td-data">
                        <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                            DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                            BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                            <Columns>
                                <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                                <%--   <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Doc_Status") %>' Visible="false" />
                                --%><%-- <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Doc_Status") %>'Visible="false" ForeColor='<%# Convert.ToString(Eval("Doc_Status")) == "1" ? System.Drawing.Color.Green: Convert.ToString(Eval("StatusID")) == "2" ? System.Drawing.Color.Red: System.Drawing.Color.Purple%>'></asp:Label>--%>
                                <%--   <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            <asp:ListItem Value="V">Verification Success</asp:ListItem>
                                            <asp:ListItem Value="F">Verification Failed</asp:ListItem>
                                            <asp:ListItem Value="P">Verification Pending</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                      <%--          <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_remarks" runat="server" Text='<%# Eval("Remarks") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_ID") %>'
                                            ForeColor="#561420" runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EditRowStyle ForeColor="#561420" />
                            <FooterStyle BackColor="#99CCCC" ForeColor="#561420" />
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
</asp:Content>
