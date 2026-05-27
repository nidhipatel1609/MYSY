<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_bank_reconcile.aspx.vb" Inherits="CMScholarship.Frm_bank_reconcile"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            height: 30px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <%--  <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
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
            </table>--%>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="true">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <%--  <tr>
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
                    </tr>--%>
                    <%--<tr>
                        <td align="right" style="width: 25%; color: #5D2832;">
                            Start date<asp:Label ID="Label1" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txt_sdate" runat="server" ValidationGroup="a"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                                Format="dd/MM/yyyy">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_sdate"
                                ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="a"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" style="width: 25%; color: #5D2832;">
                            End date<asp:Label ID="Label2" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txt_edate" runat="server" ValidationGroup="a"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_edate"
                                Format="dd/MM/yyyy">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_edate"
                                ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="a"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    --%><tr>
                        <td align="right" style="width: 25%; color: #5D2832;" colspan="1">
                            Select commissionerate
                        </td>
                        <td style="width: 75%;" colspan="3">
                            <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                Width="500px">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 25%; color: #5D2832;">
                            Select Phase
                        </td>
                        <td style="width: 75%;">
                            <asp:DropDownList ID="ddl_phase" runat="server" AutoPostBack="True" CssClass="dropdown"
                                Width="500px">
                            </asp:DropDownList>
                        </td>
                    </tr>

                     <tr id="Tr2" runat="server">
                    <td id="Td3" runat="server" align="right">
                        Select Application
                    </td>
                    <td id="Td4" runat="server" align="left">
                        <asp:RadioButtonList ID="rbl_app" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                            <asp:ListItem Selected="True" Text="Fresh" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Renewal" Value="2"></asp:ListItem>
                        </asp:RadioButtonList>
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
    <div id="divDocVerification2" runat="server" visible="false">
        <%--<table width="100%" class="table" align="center">
            <tr align="center">
                <td class="style16">
                    <asp:RadioButtonList ID="rbl_sel" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                        <asp:ListItem Text="Pending" Value="0" Selected="true"></asp:ListItem>
                        <asp:ListItem Text="Completed" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>--%>
    </div>
    <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
        <div id="divDocVerification" runat="server" visible="false">
            <fieldset style="width: 90%">
                <legend>-:Document Verification:- </legend>
                <table width="100%" class="table" align="center">
                    <tr>
                        <td runat="server" visible="false" id="gv1">
                            <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                BorderWidth="1px" CellPadding="4" ForeColor="#561420" 
                                style="margin-left: 0px">
                                <Columns>
                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="SeatNo" />
                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                    <%--            <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:RadioButtonList ID="rbl_tran" runat="server" Width="100" RepeatDirection="Horizontal"
                                                Enabled="false">
                                                <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Transaction No">
                                        <%-- <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>--%>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_tran" runat="server" Enabled="false" Text='<%# Eval("bank_tr_no") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select" >
                                        <HeaderTemplate>
                                            Status
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddl_status" runat="server" Width="20px" AutoPostBack="true" SelectedValue='<%# Bind("tran_status") %>' 
                                                Enabled="false" OnSelectedIndexChanged="ddl_status_SelectedIndexChanged">
                                                <asp:ListItem Value="S">Success</asp:ListItem>
                                                <asp:ListItem Value="F">Failed</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:DropDownList ID="ddl_reason" runat="server" Width="100px"  SelectedValue='<%# Bind("tran_fail_res") %>' >
                                            <asp:ListItem Value="0">N/A</asp:ListItem>
                                                <asp:ListItem Value="1">1. Aadhaar number not mapped to any bank account.</asp:ListItem>
                                                <asp:ListItem Value="2">2. Aadhaar number not mapped to account Number</asp:ListItem>
                                                <asp:ListItem Value="3">3. Account reached maximum limit due to Minor/Jan Dhan account</asp:ListItem>
                                                <asp:ListItem Value="4">4. Invalid Aadhaar number</asp:ListItem>
                                                <asp:ListItem Value="5">5. Bank account inactive/blocked/frozen</asp:ListItem>
                                                <asp:ListItem Value="6">6. Account closed</asp:ListItem>
 <%-- 
                                                <asp:ListItem Value="1">1. Account Does Not Exist</asp:ListItem>
                                                <asp:ListItem Value="2">2. Account Suspended</asp:ListItem>
                                                <asp:ListItem Value="3">3. Invalid A/C Number And A/C Type</asp:ListItem>
                                                <asp:ListItem Value="4">4. No Such Account Type</asp:ListItem>
                                                <asp:ListItem Value="5">5. Account Closed</asp:ListItem>
                                                <asp:ListItem Value="6">6. Amount Cannot Exceed 50000 For Minor Account</asp:ListItem>
                                                <asp:ListItem Value="7">7. Beneficiary Name Diff</asp:ListItem>
                                                <asp:ListItem Value="8">8. Above Max Balance</asp:ListItem>
                                                <asp:ListItem Value="9">9. Account Unavailable</asp:ListItem>
                                                <asp:ListItem Value="10">10. Operations Suspended</asp:ListItem>
                                                <asp:ListItem Value="11">11. Account Transferred</asp:ListItem>
                                                <asp:ListItem Value="12">12. Any Other Resons account Freeze</asp:ListItem>
                                                <asp:ListItem Value="13">13. Inoperative Account</asp:ListItem>
                                                <asp:ListItem Value="14">14. Invalid Ifsc Code</asp:ListItem>
                                                <asp:ListItem Value="15">15. Customer Advises Not Authorized</asp:ListItem>
                                                <asp:ListItem Value="16">16. Aadhaar mapping does not exist</asp:ListItem>
                                                <asp:ListItem Value="17">17. Invalid Aadhaar</asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox1_SelectedIndexChanged" />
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
                        <td runat="server" visible="false" id="gv2">
                            <%--   <asp:GridView ID="GVDocument2" runat="server" AutoGenerateColumns="False" align="center"
                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="SeatNo" />
                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                               
                                    <asp:TemplateField HeaderText="Transaction No">
                                    
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_tran2" runat="server" Enabled="false" Text='<%# Eval("bank_tr_no") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select">
                              
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox12" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox12_SelectedIndexChanged" />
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
                            </asp:GridView>--%>
                        </td>
                    </tr>
                </table>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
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
                    &nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420"
                        BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
