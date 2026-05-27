<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Scheme_on_off.aspx.vb" Inherits="CMScholarship.Scheme_on_off" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <div>
               <fieldset style="width: 90%">
                <legend>-: KCG Activity:- </legend>
                <table width="100%" class="table" cellpadding="2">
                    <tr align="left" style="width: 1053px">
                        <td style="width: 50%" align="center" colspan="3">
                            <asp:Label ID="lbl_appyear" runat="server" Text="Application Year      :"></asp:Label>
                            <asp:DropDownList ID="ddl_appyear" runat="server" Width="5%" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>

                    <tr>
                        <td colspan="3" align="center">
                             <asp:Label ID="Label1" runat="server" Text="Commitionarate:"></asp:Label>
                            <asp:DropDownList ID="ddl_ctdt" runat="server" Width="25%" AutoPostBack="true">
                            </asp:DropDownList>

                        </td>

                    </tr>

                    <tr align="left" style="width: 50%">
                        <td style="width: 25%" align="center">
                            <asp:Label ID="Label4" runat="server" Text="Activity:"></asp:Label>
                            <asp:DropDownList ID="ddl_param" runat="server" Width="25%" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>

                        <td style="width: 25%" align="center">

                            Start Date:<asp:TextBox ID="txt_startdate" runat="server"></asp:TextBox>
                                 <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_startdate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                        </td>

                        <td style="width: 25%" align="center">

                            End date:<asp:TextBox ID="txt_enddate" runat="server"></asp:TextBox>
                             <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_enddate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                        </td>
                      
                        <%--<td style="width: 25%" align="center">
                            <asp:Label ID="Label1" runat="server" Text="Action To be Taken:"></asp:Label>
                            <asp:DropDownList ID="ddl_action" runat="server" Width="25%" AutoPostBack="true">
                                <asp:ListItem Text="--Select--" Value="S" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="On" Value="Y"></asp:ListItem>
                                <asp:ListItem Text="Off" Value="N"></asp:ListItem>
                            </asp:DropDownList>
                        </td>--%>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <asp:Button ID="btn_save" runat="server" Text="Save" BackColor="#561420" Font-Bold="True"
                                            ForeColor="White" BorderColor="#561420" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                </table>
                <table class="center"  >
                    <tr align="center">
                        <td align="center">
                            <asp:GridView ID="GrdUpdl" runat="server" AutoGenerateColumns="False" CellPadding="4"  BackColor="#561420"
                                ForeColor="White" BorderColor="#561420" GridLines="None" Width="1053px" ShowHeaderWhenEmpty="true"
                              BorderStyle="Solid" BorderWidth="1px" AllowPaging="false"
                                >
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:TemplateField HeaderText="No." HeaderStyle-Width="5%" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="false"
                                        HeaderStyle-Font-Bold="true">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Year" DataField="Sch_year" ItemStyle-ForeColor="Black"
                                        Visible="false" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"
                                        ItemStyle-Font-Bold="false" HeaderStyle-Width="10%" HeaderStyle-Font-Bold="true" />
                                    <asp:BoundField HeaderText="Activity" DataField="Activity_name" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="false"
                                        HeaderStyle-Width="15%" HeaderStyle-Font-Bold="true" />
                                    <asp:BoundField HeaderText="Start Date" DataField="Start_date" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="false"
                                        HeaderStyle-Width="10%" HeaderStyle-Font-Bold="true" />
                                    <asp:BoundField HeaderText="End Date" DataField="End_date" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="false"
                                        HeaderStyle-Width="10%" HeaderStyle-Font-Bold="true" />

                                    <asp:BoundField HeaderText="Commitionrate" DataField="Ct_dt" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="false"
                                        HeaderStyle-Width="10%" HeaderStyle-Font-Bold="true" />

                                </Columns>
                                <EmptyDataTemplate>
                                    <div align="center">
                                        No records found.</div>
                                </EmptyDataTemplate>
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#020879" BorderColor="#020879" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True"
                                            ForeColor="White" BorderColor="#561420" />
                                <PagerStyle BackColor="#020879" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </fieldset>

     </div>
</asp:Content>
