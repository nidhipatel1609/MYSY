<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Modify_Record.aspx.vb" Inherits="CMScholarship.Frm_Modify_Record"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 25%;
            height: 12px;
        }
        .style17
        {
            width: 13%;
        }
        .style19
        {
            width: 11%;
        }
        .style20
        {
            width: 212px;
        }
    </style>
    <script type="text/javascript">
        function Confirm() {

            if (document.getElementById("MainContent_lnk_CancelReg").className == "aspNetDisabled") {
                return false;
            }
            if (confirm("This will Cancel the registration of the Student, Are you Sure ?")) {


                document.getElementById('hdn_txt').value = "Yes";
            } else {

                document.getElementById('hdn_txt').value = "No";
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Pnl_login" runat="server">
                <fieldset style="width: 95%">
                    <legend>-: Student ID :-</legend>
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
                    </table>
                    <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                        <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                            <tr>
                                <td align="right" id="std" visible="true" class="style17">
                                    Standard
                                </td>
                                <td id="std1" visible="true">
                                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                        <asp:ListItem Value="D">DtoD</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td align="right" runat="server" id="td_s1" class="style19">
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
                                <td align="right" class="style17">
                                    Board
                                </td>
                                <td style="width: 25%;">
                                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                        ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                                </td>
                                <td align="right" class="style19">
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
                                <td class="style17">
                                </td>
                                <td align="right">
                                    Seat No
                                </td>
                                <td align="left" class="style19">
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
                                <asp:Button ID="btn_ok" runat="server" Style="text-align: center; height: 31px;"
                                    Text="GET Student Details" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                    BorderColor="#561420" />
                                <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="pnl_grid" runat="server" Visible="false" ScrollBars="Auto">
                <fieldset style="width: 95%">
                    <legend>-: Student Details:-</legend>
                    <table width="100%">
                        <tr>
                            <td colspan="2">
                                <asp:GridView ID="grv_data" runat="server" CellPadding="4" ForeColor="#561420" GridLines="Horizontal"
                                    BackColor="White" BorderColor="#561420" BorderStyle="None" BorderWidth="1px">
                                    <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                    <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                                    <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F7F7F7" />
                                    <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
                                    <SortedDescendingCellStyle BackColor="#E5E5E5" />
                                    <SortedDescendingHeaderStyle BackColor="#242121" />
                                </asp:GridView>
                                <br />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>
            <table>
                <tr>
                    <td>
                        <div id="divSelectData" runat="server" class="login_middel_left_data">
                            <fieldset>
                                <legend>-:Select Data for Modification:-</legend>
                                <table id="Table5" runat="server" class="Login" cellpadding="2" cellspacing="2" style="width: 30%;
                                    min-height: 300px;">
                                    <tr>
                                        <td>
                                            <div behavior="scroll" style="width: 98%; font-size: small">
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnl_dob" runat="server">Date of Birth</asp:LinkButton>
                                                </div>
                                                      <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnl_name" runat="server">Name</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_aadhar" runat="server" Visible="False">Aadhaar No</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_enroll" runat="server" Visible="False">Enrolment No</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_special_remarks" runat="server" Visible="False">Special remarks</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_Gndr" runat="server">Gender</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_percentage" runat="server">Percentage</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_percentile" runat="server">Percentile</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_pr_sci" runat="server">Science Percentile</asp:LinkButton>
                                                </div>
                                                <%--       <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_sah" runat="server">Sahay update</asp:LinkButton>
                            </div>--%>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_eligible" runat="server">Eligibility</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_D_eligible" runat="server">Delayed Eligibility</asp:LinkButton>
                                                </div>
                                                <div style="padding: 5px;">
                                                    <asp:LinkButton ID="lnk_ren_eli" runat="server">Renewal eligiblity</asp:LinkButton>
                                                </div>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_neet" runat="server">NEET eligiblity</asp:LinkButton>
                                            </div>
                                              <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_corona" runat="server">Corona eligiblity</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnl_mob" runat="server">Mobile No</asp:LinkButton>
                                            </div>
                                                  <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnl_fathmob" runat="server">Gardian/Father/Mother Mobile No</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_martyr" runat="server" Visible="False">Martyr</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_Caste" runat="server" Visible="False">Caste</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_PH" runat="server" Visible="False">PH</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_Tribal" runat="server" Visible="False">Taluka (Having < 50% literacy Ratio)</asp:LinkButton>
                                            </div>
                                            <%--        <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_sahay" runat="server">Unlock Sahay</asp:LinkButton>
                            </div>--%>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_BnkDetails" runat="server">Bank Details</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_admission" runat="server">Admission Details</asp:LinkButton>
                                            </div>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_schyear" runat="server" Visible="False">Scholarship year change</asp:LinkButton>
                                            </div>
                                            <%--<div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_Admission" runat="server" Enabled="false" Visible="false">Admission Details</asp:LinkButton>
                            </div>
                            <div style="padding: 5px;">
                                <asp:LinkButton ID="lnk_FeeDetails" runat="server" Enabled="false" Visible="false">Fee Details</asp:LinkButton>
                            </div>--%>
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_CancelReg" runat="server" OnClientClick="Confirm()" Visible="False">Cancel Registration</asp:LinkButton>
                                                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                                            </div>
                                       
                                            <div style="padding: 5px;">
                                                <asp:LinkButton ID="lnk_Back" runat="server">Back</asp:LinkButton>
                                            </div>
                                       </td></tr></table> 
            </fieldset> </div> </td>
            <td>
                <div id="divDataModified" runat="server" class="login_middel_right_data">
                    <fieldset style="width: 92%; min-height: 300px;">
                        <legend>-:Modify Details:-</legend>
                        <table id="Table6" runat="server" class="Login" cellpadding="2" cellspacing="2" style="width: 93%;
                            min-height: 300px;">
                            <tr>
                                <td valign="top">
                                    <div id="Pnl_data" visible="false" runat="server" valign="top" style="top: auto">
                                        <table width="100%">
                                            <tr>
                                                <td align="right" id="odt" class="style16">
                                                    <asp:Label ID="lbl_Field" runat="server"></asp:Label>
                                                </td>
                                                <td class="style16">
                                                    <asp:Label ID="lbl_data" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="dt">
                                                <td align="right" style="width: 25%;">
                                                    <asp:Label ID="lbl_New_Field" runat="server"></asp:Label>
                                                </td>
                                                <td style="width: 25%;">
                                                    <asp:TextBox ID="txt_data" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_data"
                                                        Format="dd/MM/yyyy">
                                                    </asp:CalendarExtender>
                                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_data"
                                                        WatermarkText="DD/MM/YYYY " WatermarkCssClass="watermark">
                                                    </asp:TextBoxWatermarkExtender>
                                                </td>
                                            </tr>
                                            <tr id="tr_eli" runat="server" visible="false">
                                                <td align="right" style="width: 25%;">
                                                    select scheme year
                                                </td>
                                                <td style="width: 25%;">
                                                    <asp:DropDownList ID="ddl_Ryr" runat="server" AutoPostBack="True" CssClass="dropdown"
                                                        Width="61%">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr id="btn">
                                                <td align="right" colspan="2" style="text-align: center;">
                                                    <asp:Button ID="btn_Modify" runat="server" Style="text-align: center" Text="Modify"
                                                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                                    <asp:Label ID="lblCancelMsg" runat="server" Style="text-align: center" ForeColor="Blue"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    <asp:Panel ID="pnl_ren" runat="server" Visible="false">
                                        <fieldset style="width: 90%">
                                            <legend>-: Candidate's Renewal Information:- </legend>
                                            <table width="100%" class="table">
                                                <tr>
                                                    <td class="style20">
                                                        Candidate is eligible for
                                                        <asp:Label ID="lbl_renewal" runat="server" Text="0" Style="font-weight: 700"></asp:Label>
                                                        &nbsp;Renewal
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="style20">
                                                        <asp:Button ID="btn_decrease" runat="server" Text="<<" Style="text-align: center"
                                                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        &nbsp;&nbsp;
                                                        <asp:Button ID="btn_increase" runat="server" Text=">>" Style="text-align: center"
                                                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </asp:Panel>

                              
                                    <%--<asp:Panel ID="pnl_sahay" runat="server" Visible="false">
                            <fieldset style="width: 90%">
                                <legend>-: Candidate&#39;s Sahay Information:- </legend>
                                <table width="100%" class="table">
                                    <tr>
                                        <td class="style20">
                                            Candidate Tution fee sahay
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_tut" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style20">
                                            Candidate hostel sahay
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_host" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style20">
                                            Candidate book sahay
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_book" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="style20">
                                            <asp:Button ID="btn_sahay" runat="server" Text="Save" Style="text-align: center"
                                                BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                            &nbsp;
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </asp:Panel>--%>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </div>
            </td>
          </tr> </table> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <%-- </table> </div>--%>
</asp:Content>
