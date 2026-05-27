<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="frm_add_cmaster.aspx.vb" Inherits="CMScholarship.frm_add_cmaster" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                    <td Width="20%">
                        Select Programme
                    </td>
                    <td>
                    <asp:DropDownList ID="ddlprog" Width="80%" runat="server" AutoPostBack="True" 
                            >
                                </asp:DropDownList>
                    </td>
                    </tr>
                    <tr>
                    
                        <td Width="20%">
                            Select Commissionarate
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlcomm" runat="server" AutoPostBack="True" Width="80%">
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
                            --%><asp:TemplateField ItemStyle-Width="100%" HeaderText="Course Code">
                                <ItemTemplate>
                                    <asp:Label ID="lblCourse_Code" Width="100%" runat="server" Text='<%# Eval("CourseID")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                     <asp:Label ID="lblCourse_Code" Width="100%" runat="server" Text='<%# Eval("CourseID")%>'></asp:Label>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtCourse_Code" Width="90%"  runat="server" BackColor="LightYellow" Enabled="false"  ></asp:TextBox>
                                </FooterTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="100%" HeaderText="Course Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblCourse_Name" Width="100%" runat="server" Text='<%# Eval("Course_Name")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtCourse_Name" Width="90%" runat="server" Text='<%# Eval("Course_Name")%>'  BackColor="LightYellow"></asp:TextBox>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtCourse_Name" Width="80%" runat="server" BackColor="LightYellow"></asp:TextBox>
                                     <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="AddNewCustomer" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </FooterTemplate>
                                <ItemStyle Width="60%" />
                            </asp:TemplateField>
                             <asp:TemplateField ItemStyle-Width="100%" HeaderText="duration">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_duration" Width="100%" runat="server" Text='<%# Eval("duration")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txt_duration" Width="90%" runat="server" Text='<%# Eval("duration")%>'  BackColor="LightYellow"></asp:TextBox>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txt_duration" Width="30%" runat="server" BackColor="LightYellow"></asp:TextBox>
                                 <%--       <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="AddNewCustomer" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />--%>
                                </FooterTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>

                           <%-- <asp:TemplateField ItemStyle-Width="100%" HeaderText="Annual">
                                <ItemTemplate>
                                    <asp:Label ID="lblAnnual_Fees" Width="100%" runat="server" Text='<%# Eval("Annual_Fees")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtAnnual_Fees" Width="90%" runat="server" Text='<%# Eval("Annual_Fees")%>'  BackColor="LightYellow"></asp:TextBox>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtAnnual_Fees" Width="30%" runat="server" BackColor="LightYellow"></asp:TextBox>
                                        <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="AddNewCustomer" BackColor="#561420"
                                        Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                                </FooterTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                           --%> <%--       <asp:TemplateField ItemStyle-Width="150px" HeaderText="SSO_OfficeId">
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
                            <asp:CommandField  ShowEditButton="True" />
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
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="GridView1" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
