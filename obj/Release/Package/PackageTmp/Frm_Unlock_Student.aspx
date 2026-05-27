<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Unlock_Student.aspx.vb" Inherits="CMScholarship.Frm_Unlock_Student" EnableViewStateMac="true" ViewStateEncryptionMode ="Always"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 11%;
        }
        #Table1
        {
            width: 96%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  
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
                            <asp:ListItem Value="1" Selected="True">Keyboard</asp:ListItem>
                            <asp:ListItem Value="2" >Barcode Reader</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>
   
    <asp:Panel ID="Panel_keybord" runat="server">
        <table id="Table1" runat="server" align="center" cellpadding="2" 
            cellspacing="2">
            <tr>

                            <td id="std" align="right" visible="true" class="style16">
                    Standard
                </td>
                <td id="std1" visible="true">
                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                        <asp:ListItem Selected="True" Value="H">12th(HSC)</asp:ListItem>
                        <asp:ListItem Value="D" >DtoD</asp:ListItem>
                    </asp:RadioButtonList>
                </td>

               
                <td align="right" runat="server" id="td_s1">
                    HSC Stream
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
             <td align="right" class="style16">
                    Board
                </td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                        ErrorMessage="Select Board" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
                <td align="right" style="width: 25%;">
                    Passing Year
                </td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                        ErrorMessage="Select Year" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
              
            </tr>
            <tr>

            <td class="style16">
            
            </td>
              <td align="right">
                    Seat No
                </td>
                <td align="left">
                    <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                        ErrorMessage="Enter Your SeatNo" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            <td>
            
            </td>
            </tr>

<%--            <tr>
                <td align="center" colspan="4">
                    <asp:Button ID="Student_detail" runat="server" Style="text-align: center" Text="Get Student Details" />--%>
                    <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
               <%-- </td>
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

            </fieldset>
            <table width="100%">
               <tr>
                <td align="center" colspan="4">
                    <asp:Button ID="Student_detail" runat="server" Style="text-align: center" Text="Get Student Details" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                    <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                </td>
            </tr>
        </table>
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
                    <td align="left">
                        Differently Abled(PH)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_ph" runat="server"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        School&nbsp; Taluka
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_sch_loc" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        Percentage
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_per" runat="server" Text="Label"></asp:Label>
                    </td>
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
                    <td>
                        Application<strong> </strong>Print Id
                    </td>
                    <td>
                        <asp:Label ID="lbl_printid" runat="server"></asp:Label>
                    </td>
                    <td align="left">
                        Saving Account No
                    </td>
                    <td class="td-data">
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
                        <asp:Button ID="btn_unlock" runat="server" Text="Unlock" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"/>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
</asp:Content>
