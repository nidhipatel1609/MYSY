<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="frm_add_phase.aspx.vb"
    Inherits="CMScholarship.frm_add_phase" EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            height: 36px;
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
                            <legend>-:Commissionerate Selection:-</legend>
                            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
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
                                <tr runat="server" ID="Tr1">
                                    <td align="right" style="color: #5D2832;" runat="server" ID="Td1" 
                                        class="style16">
                                        &nbsp;Commissionerate
                                    </td>
                                    <td style="width: 75%;" runat="server" ID="Td2">
                                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px" Enabled="False">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr runat="server">
                                    <td runat="server">
                                        &nbsp;
                                    </td>
                                </tr>
                                 <tr id="Tr2" runat="server">
                                    <td id="Td3" runat="server">
                                        Select Application &#160;
                                    </td>
                                    <td id="Td4" runat="server">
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
                            <asp:Panel ID="Panel_keybord" runat="server">
                                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                                    <tr align="center" runat="server">
                                        <td style="color: #5D2832" colspan="4" runat="server">
                                            <asp:Button ID="btn_getdata" runat="server" Text="Get Verified Phases" BackColor="#561420"
                                                BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>
                    </asp:Panel>
                    <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                        <div id="divDocVerification" runat="server" visible="False">
                            <fieldset style="width: 90%">
                                <legend>-:Send phase to KCG:- </legend>
                                <table width="100%" class="table" align="center">
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-data">
                                            <asp:GridView ID="GVDocument1" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="phase_id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chek" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                   
                                                    <asp:BoundField DataField="phase_name" HeaderText="Phase Name" />
                                                    <asp:BoundField DataField="total_stu_count" HeaderText="Total Students" />
                                              <asp:BoundField DataField="Amount" HeaderText="Total Amount" />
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
                                    <tr align ="center" >
                                        <td>
                                                                                <asp:Button runat="server" Text="Send to kcg" BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" Width="181px" ID="btnSaveforkcg" Style="text-align: center"></asp:Button>

                                    

                                        </td>

                                    </tr>

                                </table>
                            </fieldset>
                        </div>
                    </asp:Panel>
                    <div id="div_btn" runat="server" visible="False">
                        <table style="text-align: center" align="center">
                            <tr>
                                <td align="center">
                                    &nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" BorderColor="#561420"
                                        BorderStyle="Groove" ForeColor="White" />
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
