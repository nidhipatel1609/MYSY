<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Add_students_bill.aspx.vb" Inherits="CMScholarship.Add_students_bill" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
     <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            width: 31%;
        }
        .style17
        {
            width: 47%;
        }
        .style18
        {
            width: 47%;
            margin-left: 80px;
        }
        .style19
        {
            width: 37%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" BackColor="#F6F0ED"
        Width="100%">
        <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1" BackColor="#F6F0ED">
            <HeaderTemplate>
                Create Phase</HeaderTemplate>
            <ContentTemplate>
                <div>
                    <asp:Panel ID="Pnl_login" runat="server" Width="80%">
                        <fieldset style="width: 90%">
                            <legend>-:Commissionerate-Phase Modification:-</legend>
                            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                                width="90%">
                                         <tr runat="server">
                    <td runat="server">
                        Scholarship Year:
                    </td>
                    <td runat="server">
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>

                                <tr id="Tr1" runat="server">
                                    <td id="Td1" align="right" style="color: #5D2832;" runat="server" 
                                        class="style19">
                                        Commissionerate
                                    </td>
                                    <td id="Td2" style="width: 60%;" runat="server">
                                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr id="Tr2" runat="server">
                                    <td id="Td3" align="right" style="color: #5D2832;" runat="server" 
                                        class="style19">
                                        Select Bill
                                    </td>
                                    <td id="Td4" style="width: 75%;" runat="server">
                                        <asp:DropDownList ID="ddl_phase" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr runat="server">
                                    <td runat="server" class="style19">
                                        Select Application &#160;
                                    </td>
                                    <td runat="server">
                                        <asp:RadioButtonList ID="rbl_app" runat="server" RepeatDirection="Horizontal" 
                                            AutoPostBack="True">
                                            <asp:ListItem Selected="True" Text="Fresh" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Renewal" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                         <tr id="tr_ren" runat="server" visible="False">
                                    <td id="Td5" align="right" style="color: #5D2832;" runat="server"
                                        class="style19">Select Renewal
                                    </td>
                                    <td id="Td6" style="width: 75%;" runat="server">
                                        <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px">
                                            <asp:ListItem Text="All" Value ="0" ></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>


                            <asp:Panel ID="Panel_keybord" runat="server" >
                                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                                    <tr id="Tr3" align="center" runat="server">
                                        <td id="Td7" style="color: #5D2832" colspan="4" runat="server">
                                            <asp:Button ID="btn_getdata" runat="server" Text="Get data" BackColor="#561420" BorderColor="#561420"
                                                BorderStyle="Groove" ForeColor="White" />&#160;&nbsp;<asp:Label ID="lbl_phase" runat="server" Font-Bold="True"
                                                        ForeColor="#561420" Text="Label" Visible="False"></asp:Label>&nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>
                    </asp:Panel>
                    <div id="divDocVerification" runat="server" visible="False">
                        <table width="100%" class="table" align="center">
                            <tr>
                                <td class="style17">
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; (Order by Studentid)
                                </td>
                            </tr>
                            <tr>
                                <td class="style18">
                                    <fieldset style="width: 90%">
                                        <legend>-:Students without Bill:- </legend>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" /></HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CheckBox1" runat="server" /></ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                                     <asp:BoundField DataField="renewal_id" HeaderText="Renewal No" />
                                                     <asp:BoundField DataField="AadhVerfyLock" HeaderText="Aadhaar Lock" />
                                                    <asp:BoundField DataField="Totoalamount" HeaderText="Total Amount" />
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
                                            <br />
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                                <td valign="middle" align="center">
                                    <asp:Button ID="btnSavephase" runat="server" BackColor="#561420" BorderColor="#561420"
                                        BorderStyle="Groove" ForeColor="White" Style="text-align: center" Text="&gt;&gt;"
                                        Width="30px" /><br />
                                    <br />
                                    <asp:Button ID="btn_remove" runat="server" BackColor="#561420" BorderColor="#561420"
                                        BorderStyle="Groove" ForeColor="White" Text="&lt;&lt;" Width="30px" />
                                </td>
                                <td>
                                    <fieldset style="width: 90%">
                                        <legend runat="server" id="le">-:Selected Bill data:- </legend>
                                        <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GVDocumentphase" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader2_SelectedIndexChanged" /></HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CheckBox1" runat="server" /></ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                                     <asp:BoundField DataField="renewal_id" HeaderText="Renewal No" />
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
                                            <br />
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_btn" runat="server" visible="False">
                        <table style="text-align: center" align="center">
                            <tr>
                                <td align="center">
                                    &nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420"
                                        BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </ContentTemplate>
        </asp:TabPanel>
        <%--<asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel2" TabIndex="1" BackColor="#F6F0ED">
            <HeaderTemplate>
                Print Phase</HeaderTemplate>
            <ContentTemplate>
                <div>
                </div>
            </ContentTemplate>
        </asp:TabPanel>--%>
    </asp:TabContainer>
</asp:Content>
