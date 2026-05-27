<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_add_Pmaster.aspx.vb" Inherits="CMScholarship.frm_add_Pmaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 90px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="dvGrid" style="padding: 10px; width: 90%; height: 90%">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" height="100%">
            <ContentTemplate>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:Panel ID="Panel1" runat="server">
                    <table>
                        <tr>
                            <td width="20%">
                                Select University
                            </td>
                            <td>
                                <asp:DropDownList ID="ddluni" Width="80%" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnl_grd" runat="server" Visible="false">
                    <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="False"
                        BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px"
                        CellPadding="4" ForeColor="#561420" AllowPaging="True" ShowFooter="True" OnPageIndexChanging="OnPaging"
                        OnRowEditing="EditCustomer" OnRowUpdating="UpdateCustomer" OnRowCancelingEdit="CancelEdit"
                        PageSize="15">
                        <Columns>
                            <%--<asp:TemplateField ItemStyle-Width="100%" HeaderText="University Name">
                            <ItemTemplate>
                                <asp:Label ID="lblUniversity_Name" Width="100%" runat="server" Text='<%# Eval("University_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddluni" Width="100%" runat="server" DataTextField='<%# Eval("University_Name")%>'
                                    DataValueField='<%# Eval("University_Code")%>'>
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:DropDownList ID="ddluni" Width="100%" runat="server" >
                                </asp:DropDownList>
                            </FooterTemplate>
                            <ItemStyle Width="30%" />
                        </asp:TemplateField>
                            --%><asp:TemplateField ItemStyle-Width="100%" HeaderText="Programe Code">
                                <ItemTemplate>
                                    <asp:Label ID="lblPrograme_Code" Width="100%" runat="server" Text='<%# Eval("Programe_Code")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:Label ID="lblPrograme_Code" Width="100%" runat="server" Text='<%# Eval("Programe_Code")%>'></asp:Label>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <%--<asp:TextBox ID="txtPrograme_Code" Width="90%" runat="server" BackColor="LightYellow"></asp:TextBox>--%>
                                    <asp:Label ID="lblPrograme_Code" Width="100%" runat="server" Text='<%# Eval("Programe_Code")%>'></asp:Label>
                                </FooterTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="100%" HeaderText="Programe Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblPrograme_Name" Width="100%" runat="server" Text='<%# Eval("Programe_Name")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtPrograme_Name" Width="90%" runat="server" Text='<%# Eval("Programe_Name")%>'
                                        BackColor="LightYellow"></asp:TextBox>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <%--<asp:TextBox ID="txtPrograme_Name" Width="90%" runat="server" BackColor="LightYellow"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddlPrograme_Name" Width="90%" runat="server" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddp_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </FooterTemplate>
                                <ItemStyle Width="70%" />
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="100%" HeaderText="Std">
                                <ItemTemplate>
                                    <asp:Label ID="lblEduStd" Width="100%" runat="server" Text='<%# Eval("EduStd")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlEduStd" Width="100%" runat="server">
                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                    </asp:DropDownList>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:DropDownList ID="ddlEduStd" Width="50%" runat="server">
                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="AddNewCustomer" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </FooterTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <%--       <asp:TemplateField ItemStyle-Width="150px" HeaderText="SSO_OfficeId">
                            <ItemTemplate>
                                <asp:Label ID="lblSSO_OfficeId" runat="server" Text='<%# Eval("SSO_OfficeId")%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtSSO_OfficeId" runat="server" Text='<%# Eval("SSO_OfficeId")%>'></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtSSO_OfficeId" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="150px" />
                        </asp:TemplateField>--%>
                            <%--      <asp:TemplateField>--%>
                            <%--          <ItemTemplate>
                                    <asp:LinkButton ID="lnkRemove" runat="server" CommandArgument='<%# Eval("University_Code")%>'
                                        OnClientClick="return confirm('Do you want to delete?')" Text="Delete" OnClick="DeleteCustomer"></asp:LinkButton>
                                </ItemTemplate>--%>
                            <%--                <FooterTemplate>
                                
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                            <asp:CommandField ShowEditButton="True" />
                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="#003399" />
                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#003399" HorizontalAlign="Left" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <SortedAscendingCellStyle BackColor="#EDF6F6" />
                        <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                        <SortedDescendingCellStyle BackColor="#D6DFDF" />
                        <SortedDescendingHeaderStyle BackColor="#002876" />
                    </asp:GridView>
                    <asp:Label ID="Label1" runat="server" ForeColor="red" Font-Bold="true" Text="If you can not find your programme in list then add new programme through 'Add Programme' Page"></asp:Label>
                    <%--<table>
                    </tr>
                    <tr>
                        <td Width="20%">
                            Select existing Programme
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlprog" runat="server" AutoPostBack="True" Width="80%">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    </table>--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="GridView1" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
