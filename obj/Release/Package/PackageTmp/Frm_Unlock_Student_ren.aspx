<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_Unlock_Student_ren.aspx.vb" Inherits="CMScholarship.Frm_Unlock_Student_ren" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            height: 19px;
        }
        .style17
        {
            width: 60%;
            margin-left: 80px;
            height: 19px;
        }
        .style18
        {
            width: 27%;
            margin-left: 80px;
            height: 19px;
        }
        .style19
        {
            width: 33%;
        }
        .style20
        {
            width: 16%;
        }
        .style21
        {
            width: 10%;
        }
    </style>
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
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left"
                    width="100%">

                    <tr>
                    
                    
                    <td align="right" id="std" visible="true" class="style18">
                            Standard
                        </td>
                        <td id="std1" visible="true" class="style19">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D" >DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    
                    <td align="right" runat="server" id="td_s1" class="style21"  >
                            &nbsp;&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2"  >
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left"  width="70%">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>



                    <tr>
                        <td align="right" class="style18">
                            Board
                        </td>
                        <td class="style19">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>

                        <td align="right" class="style21">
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
                      <td class="style18"></td>
                        <td align="right" class="style19">
                            Seat No
                        </td>
                        <td align="left" class="style21">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" 
                                ControlToValidate="txt_seatno" ErrorMessage="Enter Your SeatNo" 
                                Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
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
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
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
                    <td width="20%">
                        Name
                    </td>
                    <td width="55%">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lblCategory" runat="server" Text="Category"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Martyr/Disable
                    </td>
                    <td>
                        <asp:Label ID="lbl_maryr" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                   <%-- <td align="left">
                        Differently Abled(PH)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_ph" runat="server"></asp:Label>
                    </td>--%>
                    <td align="left">
                        <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style16">
                        Percentage
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_per" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                  <%--  <td align="left" class="style16">
                        School&nbsp; Taluka
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_sch_loc" runat="server" Text="Label"></asp:Label>
                    </td>--%>
                    
                </tr>
                <tr>
                    <td align="left">
                        Admitted Institute
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_inst" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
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
                    <td class="td-data">
                        <asp:Label ID="lbl_course" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" width="20%">
                        Yearly Total&nbsp; Fee(Rs.)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Help Center Verified</td>
                    <td class="td-data">
                        <asp:Label ID="lbl_verify" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        Yearly Tuition Fee(Rs.)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_yrly_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style16">
                        Renewal
                        Application<strong> </strong>Print Id
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_printid" runat="server"></asp:Label>
                    </td>
                    <td align="left" class="style16">
                        Saving Account No
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_acno" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                 <tr>
                    <td>
                        Email Id</td>
                    <td>
                        <asp:Label ID="lbl_email" runat="server"></asp:Label>
                    </td>
                    <td align="left">
                        Mobile no</td>
                    <td class="td-data">
                        <asp:Label ID="lbl_mob" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" valign="middle">
                        <strong>Remarks For Unlock</strong>
                        <asp:TextBox ID="txt_remark" runat="server" Width="640px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <asp:Button ID="btn_unlock" runat="server" Text="Unlock"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
</asp:Content>