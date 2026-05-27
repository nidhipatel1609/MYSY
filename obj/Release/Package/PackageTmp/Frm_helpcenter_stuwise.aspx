<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_helpcenter_stuwise.aspx.vb" Inherits="CMScholarship.Frm_helpcenter_stuwise"
    Culture="en-gb" EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            width: 17%;
        }
        .style17
        {
            width: 34%;
        }
        .style18
        {
            width: 31%;
        }
        #Table4
        {
            width: 101%;
        }
        #Table3
        {
            width: 102%;
        }
        #Table1
        {
            width: 99%;
            margin-right: 5px;
        }
        .style22
        {
            width: 13%;
        }
        .style23
        {
            width: 24%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%--  <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="width: 25%; color: #5D2832;">
                        Select Help Center
                    </td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_HCenter" runat="server" CssClass="dropdown" AutoPostBack="True"
                            Width="500px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 25%; color: #5D2832;">
                       Select commissionerate</td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" 
                            CssClass="dropdown" Width="500px">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <tr>
                        <td align="right" id="std" visible="true">
                            Name
                        </td>
                        <td id="std1" visible="true" width="40%">
                            <asp:Label ID="lbl_name" runat="server" Font-Bold="True" Text="Label" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right">
                            Login Name
                        </td>
                        <td id="Td1" runat="server" align="left" width="20%">
                            <asp:Label ID="lbl_uid" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Designation
                        </td>
                        <td>
                            <asp:Label ID="lbl_des" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right" width="20%">
                            Mobile Number
                        </td>
                        <td width="20%">
                            <asp:Label ID="lbl_mob" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>--%>
    <%--   <tr>
                        
                    </tr>--%>
    <%-- <tr>
                        <td align="right">
                            Application Panding
                        </td>
                        <td>
                            <asp:Label ID="lbl_ver" runat="server" Font-Bold="True" ForeColor="#5D2832" Text="Label"></asp:Label>
                        </td>
                        <td align="right" width="20%">
                            Application Reconciled
                        </td>
                        <td width="20%">
                            <asp:Label ID="lbl_rec" runat="server" Font-Bold="True" ForeColor="#5D2832" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="right">
                            <asp:LinkButton ID="LinkButton1" runat="server">View report</asp:LinkButton>
                        </td>
                        <td align="right" width="20%">
                            &nbsp;</td>
                        <td width="20%">
                            &nbsp;</td>
                    </tr>
                    <tr align="center">
                        <td style="color: #5D2832" colspan="4">
                            <asp:Button ID="btn_getdata" runat="server" Text="Get Verified Application" BackColor="#561420"
                                BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </fieldset>
    </asp:Panel>--%>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <table cellpadding="2" cellspacing="2" align="center" width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        &nbsp; Select Application :
                    </td>
                    <td align="left" style="width: 25%;">
                        <%--<asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                            Width="492px" Style="margin-left: 64px">
                            <asp:ListItem Selected="True" Text="Fresh" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Renew" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>--%>
                        <asp:DropDownList ID="ddl_aap" runat="server" Height="25px" Width="341px">
                            <asp:ListItem Value="0"> Fresh Application</asp:ListItem>
                            <asp:ListItem Value="1"> Renewal Application</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        Select Hardware
                    </td>
                    <td style="width: 25%;" align="left">
                        <asp:RadioButtonList ID="rbl_hrd" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="1">Keyboard</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">Barcode Reader</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left">
                    <tr>
                        <td align="right" id="std" visible="true" class="style16">
                            Standard
                        </td>
                        <td id="std1" visible="true" class="style17">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1" class="style22">
                            &nbsp;HSC&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2" class="style18">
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
                        <td class="style17">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" class="style22">
                            Passing Year
                        </td>
                        <td class="style18">
                            <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="style16">
                        </td>
                        <td align="right" class="style17">
                            Seat No
                        </td>
                        <td align="left" class="style22">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                        </td>
                        <td class="style18">
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <%--   <tr>
                        
                    </tr>--%>
                    <%--  <tr>
                        <td class="style16">
                            &nbsp;</td>
                        <td align="right" class="style17">
                            &nbsp; Select Application :</td>
                        <td align="left" class="style22">
                            <asp:RadioButtonList ID="rbl_apptype" runat="server" 
                                RepeatDirection="Horizontal" Width="179px">
                                <asp:ListItem Selected="True" Text="Fresh" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Renew" Value="1"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td class="style18">
                            &nbsp;</td>
                    </tr>--%>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnl_barcode" runat="server" Visible="false">
                <table id="Table4" runat="server" cellpadding="2" cellspacing="2" align="center">
                    <tr>
                        <td align="right" class="style23">
                            Student Details
                        </td>
                        <td style="width: 25%;">
                            <asp:TextBox ID="txt_stid" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center">
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                            BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Panel1" runat="server">
        <div id="divDocVerification" runat="server" visible="false">
            <fieldset style="width: 90%">
                <legend>-:Document Verification:- </legend>
                <table width="100%" class="table" align="left">
                    <tr>
                        <td class="td-data">
                            <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="true" align="center"
                                BackColor="White" BorderColor="#561420" BorderStyle="None" BorderWidth="0px"
                                CellPadding="4" ForeColor="#561420" GridLines="None" Width="100%">
                                <%--    <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="false" align="center"
                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">--%>
                                <%--   <Columns>
                               
                                <asp:BoundField DataField="Office_Name" HeaderText="HelpCenter" />
                                      <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                <asp:BoundField DataField="Programe_Name" HeaderText="Programe_Name" />
                                <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
                                    <asp:BoundField DataField="Gender" HeaderText="Gender" />
                                     <asp:BoundField DataField="Category" HeaderText="Category" />
                                      <asp:BoundField DataField="DOB" HeaderText="DOB" />
                                      <asp:BoundField DataField="Stream" HeaderText="Stream" />
                                      <asp:BoundField DataField="HSCSeatNo" HeaderText="SeatNo" />
                                      <asp:BoundField DataField="Percentile" HeaderText="Percentile" />
                                      <asp:BoundField DataField="Yr_Tut_Fees" HeaderText="Yr_Tut_Fees" />
                                      <asp:BoundField DataField="hostel_type" HeaderText="hostel_type" />
                                       <asp:BoundField DataField="reconcile_flag" HeaderText="Reconciled" />--%>
                                <%--        <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                <%--               </Columns>--%>
                                <EditRowStyle ForeColor="#561420" BackColor="White" BorderColor="White" BorderStyle="None" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#561420" Font-Bold="true" />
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
    </asp:Panel>
    <div id="div_btn" runat="server" visible="false">
        <table style="text-align: center" align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSaveStatus" runat="server" Text="Change Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" BorderColor="#561420" BorderStyle="Groove"
                        ForeColor="White" />
                    <asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" BorderColor="#561420"
                        BorderStyle="Groove" ForeColor="White" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
