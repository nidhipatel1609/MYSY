<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Bill_details.aspx.vb" Inherits="CMScholarship.Bill_details" %>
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
                Create Phase
            </HeaderTemplate>
            <ContentTemplate>
                <div>
                    <asp:Panel ID="Pnl_login" runat="server" Width="80%">
                        <fieldset style="width: 90%">
                            <legend>-:- Bill Details :-</legend>
                            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                                width="90%">
                                <tr runat="server">
                                    <td runat="server">Scholarship Year:
                                    </td>
                                    <td runat="server">
                                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>

                                <tr id="Tr1" runat="server">
                                    <td id="Td1" align="right" style="color: #5D2832;" runat="server"
                                        class="style19">Commissionerate
                                    </td>
                                    <td id="Td2" style="width: 60%;" runat="server">
                                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            Width="500px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr runat="server">
                                    <td runat="server" class="style19">Select Application &#160;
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
                                        <td id="Td7" style="color: #5D2832" colspan="4" runat="server">&#160;&nbsp;<asp:Button ID="btn_new" runat="server"
                                            BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White"
                                            Text="Get bills" />
                                            <asp:Label ID="lbl_phase" runat="server" Font-Bold="True" ForeColor="#561420" Text="Label" Visible="False"></asp:Label>
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>
                    </asp:Panel>
                   
                    <div id="divDocVerification" runat="server" >
                        <table width="100%" class="table" align="center">
                            <tr>
                                <td class="style17">&nbsp;&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td class="style18">
                                    <fieldset style="width: 90%">
                                        <legend>-:Bill List  :- </legend>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GVphase" runat="server" align="center"
                                                BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420"  AutoGenerateColumns="False" DataKeyNames="billno" >
                                                <Columns>   
                                                      <asp:BoundField DataField="bill_id" HeaderText="Bill ID" />
                                                 <asp:BoundField DataField="billno" HeaderText="Bill number" />
                                                    <asp:BoundField DataField="sch_year" HeaderText="Year" />
                                                     <asp:BoundField DataField="renid" HeaderText="Renewal No" />
                                                    <asp:BoundField DataField="total_stu_count" HeaderText="Total students" />
                                                    <asp:BoundField DataField="Amount" HeaderText="Total amount" />
                                                     <asp:BoundField DataField="bill_genearte_date" HeaderText="Bill Generated date" />
                                                    
                                                     <asp:BoundField DataField="XMLFiilename" HeaderText="XMLFilename"  />
                                                     <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Button ID="btn_geneatexml" runat="server" Text="Generate XML" CommandName="generatexml" CommandArgument="<%# Container.DataItemIndex %>"
                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White"   />
                                        </ItemTemplate>
                                                         <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                                         <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                    </asp:TemplateField>


                                                      <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Button ID="btn_downloadxml" runat="server" Text="Download XML" CommandName="downloadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White"  />
                                        </ItemTemplate>
                                                         <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                                         <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                    </asp:TemplateField>


                                                        <asp:TemplateField>
                                        <ItemTemplate>

                                            <asp:FileUpload ID="FileUpload1" runat="server" Font-Bold="True" 
                        ForeColor="#333333"  />

                                            <asp:Button ID="btn_uploadxml" runat="server" Text="Upload XML" CommandName="Uploadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White"  />
                                        </ItemTemplate>
                                                         <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                                         <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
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
                                <td align="center">&nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420"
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
