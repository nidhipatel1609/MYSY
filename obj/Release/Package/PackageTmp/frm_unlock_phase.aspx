<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="frm_unlock_phase.aspx.vb" Inherits="CMScholarship.frm_unlock_phase" %>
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
                                                      <tr id="Tr1" runat="server">
                    <td id="Td1" runat="server">
                        Scholarship Year:
                    </td>
                    <td id="Td2" runat="server">
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                                <tr runat="server" ID="Tr2">
                                    <td align="right" style="color: #5D2832;" runat="server" ID="Td3" 
                                        class="style16">
                                        &nbsp;Commissionerate
                                    </td>
                                    <td style="width: 75%;" runat="server" ID="Td4">
                                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px" >
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr id="Tr3" runat="server">
                                    <td id="Td5" runat="server">
                                        &nbsp;
                                    </td>
                                </tr>
                                 <tr id="Tr4" runat="server">
                                    <td id="Td6" runat="server">
                                        Select Application &#160;
                                    </td>
                                    <td id="Td7" runat="server">
                                        <asp:RadioButtonList ID="rbl_app" runat="server" RepeatDirection="Horizontal" 
                                            AutoPostBack="True">
                                            <asp:ListItem Selected="True" Text="Fresh" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Renewal" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                  <tr id="tr_ren" runat="server" visible="False">
                                    <td id="Td8" align="right" style="color: #5D2832;" runat="server"
                                        class="style19">Select Renewal
                                    </td>
                                    <td id="Td9" style="width: 75%;" runat="server">
                                        <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px">
                                            <asp:ListItem Text="All" Value ="0" ></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>

                            </table>
                            <asp:Panel ID="Panel_keybord" runat="server">
                                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                                    <tr id="Tr5" align="center" runat="server">
                                        <td id="Td10" style="color: #5D2832" colspan="4" runat="server">
                                            <asp:Button ID="btn_getdata" runat="server" Text="Get sent Phases" BackColor="#561420"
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
                                <asp:Button runat="server" Text="Unlock phase" BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" Width="181px" ID="btnSaveforkcg" Style="text-align: center"></asp:Button>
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

