<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_add_master.aspx.vb" Inherits="CMScholarship.frm_add_master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="dvGrid" style="padding: 10px; width: 90%; height: 90%">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" height="100%">
            <ContentTemplate>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="False"
                    BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px"
                    CellPadding="4" ForeColor="#561420" AllowPaging="True" ShowFooter="True" OnPageIndexChanging="OnPaging"
                    OnRowEditing="EditCustomer" OnRowUpdating="UpdateCustomer" OnRowCancelingEdit="CancelEdit"
                    PageSize="15">
                    <Columns>
                        <asp:TemplateField ItemStyle-Width="40%" HeaderText="University Code">
                            <ItemTemplate>
                                <asp:Label ID="lblUniversity_Code" runat="server" Text='<%# Eval("University_Code")%>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtUniversity_Code" Width="50px" MaxLength="5" runat="server" BackColor="LightYellow"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="30%" />
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-Width="40%" HeaderText="University Name">
                            <ItemTemplate>
                                <asp:Label ID="lblUniversity_Name" Width="600px" runat="server" Text='<%# Eval("University_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtUniversity_Name" Width="600px" runat="server" BackColor="LightYellow"
                                    Text='<%# Eval("University_Name")%>'></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtUniversity_Name" Width="550px" runat="server" BackColor="LightYellow"></asp:TextBox>
                                <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="AddNewCustomer" BackColor="#561420"
                                    Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                            </FooterTemplate>
                            <ItemStyle Width="70%" />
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
                        <%--    <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkRemove" runat="server" CommandArgument='<%# Eval("University_Code")%>'
                                    OnClientClick="return confirm('Do you want to delete?')" Text="Delete" OnClick="DeleteCustomer"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                         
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
                <asp:Label ID="lbl_code" runat="server" Text="Label" Font-Bold="true" ForeColor="Red"></asp:Label>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="GridView1" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
