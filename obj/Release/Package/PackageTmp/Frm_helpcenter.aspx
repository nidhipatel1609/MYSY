<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_helpcenter.aspx.vb" Inherits="CMScholarship.Frm_helpcenter" EnableViewStateMac="true"
    ViewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            height: 21px;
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
                        Select commissionerate
                    </td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                            Width="500px">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <tr runat="server" id="tr_name">
                        <td align="right" id="std" visible="true">
                            Name
                        </td>
                        <td id="std1" visible="true" width="40%">
                            <asp:Label ID="lbl_name" runat="server" Font-Bold="True" Text="Label" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right">
                            Login Name
                        </td>
                        <td runat="server" align="left" width="20%">
                            <asp:Label ID="lbl_uid" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="tr_des">
                        <td align="right" class="style16">
                            Designation
                        </td>
                        <td class="style16">
                            <asp:Label ID="lbl_des" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right" width="20%" class="style16">
                            Mobile Number
                        </td>
                        <td width="20%" class="style16">
                            <asp:Label ID="lbl_mob" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>
                    <%--   <tr>
                        
                    </tr>--%>
                    <tr>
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
                            &nbsp;
                        </td>
                        <td align="right">
                            <asp:LinkButton ID="LinkButton1" runat="server">View report</asp:LinkButton>
                        </td>
                        <td align="right" width="20%">
                            &nbsp;
                        </td>
                        <td width="20%">
                            &nbsp;
                        </td>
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
    </asp:Panel>
    <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
        <div id="divDocVerification" runat="server" visible="false">
            <fieldset style="width: 90%">
                <legend>-:Document Verification:- </legend>
                <table width="100%" class="table" align="center">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td class="td-data">
                            <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Office_Name" HeaderText="HelpCenter" ItemStyle-Width="20%" />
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
    </asp:Panel>
    <div id="div_btn" runat="server" visible="false">
        <table style="text-align: center" align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSaveStatus" runat="server" Text="Save Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" BorderColor="#561420" BorderStyle="Groove"
                        ForeColor="White" />
                    <asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" BorderColor="#561420"
                        BorderStyle="Groove" ForeColor="White" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
