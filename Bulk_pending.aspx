<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Bulk_pending.aspx.vb" Inherits="CMScholarship.Bulk_pending" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <table>

             <tr>
            <td>
            Scholarship Year:
            
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">

                </asp:DropDownList>
            </td>
            </tr>
             <tr>
                        <td >
                            
                      
                       Select Application :     &nbsp;&nbsp;&nbsp;&nbsp;<asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left" Width="203px">
                                <asp:ListItem Value="0" Selected="True">Fresh</asp:ListItem>
                                <asp:ListItem Value="1">Renewal</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        
                    </tr>
     
             <tr runat="server" id="rw_ren" visible="false">
                        <td >
                            Select Renewal
                     
                            <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                                <asp:ListItem Value="5">5</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>

                   <tr>
                <td> Bulk Remarks:
                    <asp:TextBox ID="txt_remarksforall" runat="server" TextMode="MultiLine"></asp:TextBox>
                </td>

            </tr>

            <tr>
                <td>


                    <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                DataKeyNames="Studentid" BackColor="White" BorderColor="#4B6D9D" BorderStyle="Solid"
                                BorderWidth="1px" CellPadding="4" ForeColor="#4B6D9D">
                                <Columns>

                                        <asp:TemplateField HeaderText="Select">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged"  />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Studentid" HeaderText="Student ID" />
                                     <asp:BoundField DataField="Student" HeaderText="Student Name" />
                                    <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                    <%--<asp:BoundField DataField="STudent" HeaderText="Student Name" />--%>
                              
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>

                                            <asp:TextBox ID="txt_remarks" runat="server" Text='<%# Eval("remarks") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                  
                                </Columns>
                                <EditRowStyle ForeColor="#4B6D9D" />
                                <FooterStyle BackColor="#561420" ForeColor="Red" />
                                            <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="White" ForeColor="Red" HorizontalAlign="Right" />
                                            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#561420" />
                                            <SortedAscendingHeaderStyle BackColor="#561420" />
                                            <SortedDescendingCellStyle BackColor="#561420" />
                            </asp:GridView>
                    <asp:Button ID="btn_pending" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White" Text="Pending" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
