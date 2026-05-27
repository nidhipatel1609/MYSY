<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_Dynamic_report.aspx.vb" Inherits="CMScholarship.Rpt_Dynamic_report" EnableViewStateMac="true" ViewStateEncryptionMode ="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Pnl_BankAC" runat="server">
                <fieldset style="width: 90%">
                    <legend>-:Report :- </legend>
                    <table width="100%" class="table">
                        <tr>
                            <td class="td-label" align="right" valign="bottom">
                                <asp:Label ID="Label7" runat="server" Text="Select Report" Style="vertical-align: text-bottom;"></asp:Label>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="DDL_List" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_rpt_name" runat="server" Visible="false"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_rpt_name"
                                    WatermarkText="Enter New Report Name " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                            <td class="td-data">
                                <asp:Button ID="btn_new" runat="server" Text="Create Report" Visible="False" />
                            </td>
                            <td class="td-data">
                                <asp:Button ID="btn_show" runat="server" Text="View Report" />
                            </td>
                            <td class="td-data">
                                <asp:Button ID="btn_configure" runat="server" Text="Configure" />
                            </td>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="Pnl_tab" runat="server" Visible="false" Width="90%" Height="300px">
                <asp:TabContainer runat="server" ID="Tabs" Height="300px" ActiveTabIndex="1" Width="600px"
                    AutoPostBack="True">
                    <asp:TabPanel runat="server" ID="TabPanel1" HeaderText="Selection of Field">
                        <ContentTemplate>
                            <asp:UpdatePanel ID="updatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="Pnl_configr" runat="server" Width="90%" ScrollBars="Vertical" Height="300px">
                                        <fieldset style="width: 90%">
                                            <legend>-:Check Field If you Want Data:-</legend>
                                            <asp:GridView ID="grv_data" runat="server" AutoGenerateColumns="False" DataKeyNames="id">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-Width="40px">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkboxSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkboxSelectAll_CheckedChanged" />
                                                        </HeaderTemplate>
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Visible") %>' Visible="false" />
                                                            <asp:CheckBox ID="chk_visible" runat="server"></asp:CheckBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:TemplateField HeaderText="Check">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Visible") %>' Visible="false" />
                                                            <asp:CheckBox ID="chk_visible" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>
                                                    <asp:BoundField HeaderText="Field_name" DataField="Field_name" />
                                                </Columns>
                                            </asp:GridView>
                                            <asp:Button ID="btn_field" runat="server" Text="Save" />
                                        </fieldset>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Selection of criteria">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button ID="txt_add" runat="server" Text="Add" />
                                    </td>
                                </tr>
                            </table>
                            <asp:GridView ID="Gridview1" runat="server" ShowFooter="True" AutoGenerateColumns="False"
                                DataKeyNames="RowNumber">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                    <asp:TemplateField HeaderText="Field">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddl_field" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_field_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Operator">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddl_operator" runat="server">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Value">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddl_value" runat="server">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ShowDeleteButton="True" />
                                </Columns>
                            </asp:GridView>
                            <asp:Button ID="btn_save_cond" runat="server" Text="save" />
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="Report Property">
                        <ContentTemplate>
                            Enter Report Header:<asp:TextBox ID="txt_hdr" runat="server"></asp:TextBox>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <asp:Button ID="btn_hdr" runat="server" Text="Ok" />
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Ordering of report">
                        <ContentTemplate>
                            <fieldset style="width: 90%">
                                <legend>-:Check Field If you Want Order by:-</legend>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Button ID="txt_add_order" runat="server" Text="Add" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="Grv_order" runat="server" AutoGenerateColumns="False" DataKeyNames="RowNumber"
                                    ShowFooter="True">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                        <asp:TemplateField HeaderText="Field">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddl_ord_field" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Order By">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddl_orderby" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowDeleteButton="True" />
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btn_save_order" runat="server" Text="save" />
                            </fieldset>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Back">
                    </asp:TabPanel>
                </asp:TabContainer>
            </asp:Panel>
            <fieldset id="fldset" style="width: 90%" visible="false" runat="server">
                <legend>-:Show Data:-</legend>
                <asp:Panel ID="Pnl_data" runat="server" Visible="false" ScrollBars="Both" Width="90%">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="70%" Font-Names="Verdana"
                        Font-Size="8pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Style="margin-right: 0px">
                    </rsweb:ReportViewer>
                </asp:Panel>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
