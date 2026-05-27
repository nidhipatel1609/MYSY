<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Verification2.aspx.vb" Inherits="CMScholarship.Verification2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <script type="text/javascript">
        function Confirm1() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("Do you want to Assign?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>

    <script type="text/javascript">
        function Confirm2() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("Do you want to Un-Assign?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div>

        <br />
        <br />
        <asp:ScriptManager ID="ScriptManager2" runat="server">
        </asp:ScriptManager>
        <table style="width: 1384px">
            <tr>



                <td align="center">


                    <asp:Label ID="lbl_ctdt" runat="server" Text="commissionerate:"></asp:Label>
                    <%--  <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>--%>
                    <asp:DropDownList ID="ddl_ctdt" runat="server" AutoPostBack="true">
                    </asp:DropDownList>
                </td>



                <td align="center">


                    <asp:Label ID="Label2" runat="server" Text="Institute:"></asp:Label>
                    <%--  <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>--%>
                    <asp:DropDownList ID="ddl_course" runat="server" AutoPostBack="true"></asp:DropDownList>
                </td>


                <td>
                    <asp:Label ID="Label3" runat="server" Text="Application Type:"></asp:Label>

                    <asp:DropDownList ID="ddl_apptype" runat="server" AutoPostBack="true">
                        <asp:ListItem Text="--Select--" Value="All"></asp:ListItem>
                        <asp:ListItem Text="Fresh" Value="F"></asp:ListItem>
                        <asp:ListItem Text="Renewal" Value="R"></asp:ListItem>

                    </asp:DropDownList>

                </td>


                <tr>

                    <td colspan="4"></td>
                </tr>




            </tr>

            <tr>

                <td colspan="4"></td>
            </tr>

        <%--    <tr>


                <td align="center" colspan="4">

                    <asp:Button ID="btn_allocate" runat="server" Text="Allocate" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" />

                    <asp:Button ID="btn_Viewstatus" runat="server" Text="View Status" BackColor="#561420" Font-Bold="True" Style="float: right; vertical-align: top;" ForeColor="White" />
                </td>
                <%-- style="position:relative; float:right;"--%>


                <%--  <td align="right" colspan="2">

                </td>--%>
          <%--  </tr>--%>

            <tr>

                <td colspan="4"></td>
            </tr>

           <%-- <tr>
                <td>
                     <asp:Label ID="Label6" runat="server" ></asp:Label>
                    <asp:Label ID="Label5" runat="server" ></asp:Label>
                    <asp:Label ID="Label7" runat="server" ></asp:Label>
                      <asp:Label ID="Label8" runat="server" ></asp:Label>

                </td>

            </tr>--%>

            <tr runat="server">
                <td align="center" colspan="2" runat="server" id="tr_activeuser" visible="true">
                   Assign To:
                    <asp:DropDownList ID="ddl_activeuser" runat="server" AutoPostBack="true" Height="16px" Width="250px"></asp:DropDownList>
                </td>



                <%-- <td align="center" colspan="2" runat="server" id="Td1" visible="true">
                   Role:
                    <asp:DropDownList ID="ddl_role" runat="server" AutoPostBack="true" Height="16px" Width="250px"></asp:DropDownList>
                </td>--%>

                <td align="center" colspan="2" runat="server" id="tr_view" visible="true">
                    <asp:Label ID="Label1" runat="server" Text="View Status:"></asp:Label>
                    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" style="height: 22px">
                          <asp:ListItem Text="--Select--" Value="select"></asp:ListItem>
                        <asp:ListItem Text="All" Value="all"></asp:ListItem>
                        <asp:ListItem Text="Pending" Value="P"></asp:ListItem>
                         <asp:ListItem Text="Action Taken" Value="Ac"></asp:ListItem>

                    </asp:DropDownList>
                </td>


            </tr>

            <tr>
                <td colspan="3"></td>

            </tr>

            <%--   <tr id="tr_view" runat="server" visible="false">
                

            </tr>--%>
        </table>

        <div id="divStudentDetails" runat="server" visible="false">
            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
            <fieldset style="width: 90%">
                <legend>-: Student Detail:- </legend>

                <table align="center">
                    <tr>

                        <td align="center">

                            <asp:Label ID="lbl_totalstu" runat="server"></asp:Label>
                        </td>
                    </tr>



                    <tr align="left" style="width: 1053px">
                        <td colspan="4" align="center">
                            <asp:TextBox ID="txt_search" runat="server" placeholder="    type search text" Width="30%"></asp:TextBox>
                            <%--                            <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" onfocus="this.setSelectionRange(this.value.length, this.value.length);"
                                placeholder="    type search text" Width="30%"></asp:TextBox>--%>
                            <%--     <asp:TextBox ID="txtSearch" 
                runat="server" OnTextChanged="txtSearch_TextChanged" Height="20px" 
                Width="208px"  />--%>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Button ID="btn_search" runat="server" Text="Search" BackColor="#561420" Font-Bold="True"
                                ForeColor="White" />
                        </td>
                    </tr>




                    <tr>


                        <td>
                            <asp:GridView ID="GVstu" runat="server" AutoGenerateColumns="False" align="center" DataKeyNames="StudentId"
                                BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px" PageSize="10" AllowPaging="true"
                                CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="table_04" HorizontalAlign="Left"></HeaderStyle>
                                        <ItemStyle CssClass="table_02" HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="app_tpe" HeaderText="Attempt No" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="Seatno" />
                                    <asp:BoundField DataField="Student" HeaderText="Name" />
                                    <asp:BoundField DataField="Tutionsahay" HeaderText="Tution_fee_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Hostelsahay" HeaderText="Hostel_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Booksahay" HeaderText="Book_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Doc_Lock_date" HeaderText="Verified_date" />
                                    <asp:BoundField DataField="University_Name" HeaderText="University" />
                                    <asp:BoundField DataField="Programe_Name" HeaderText="Programe" />
                                    <asp:BoundField DataField="Instute_Name" HeaderText="Institute" />
                                    <asp:BoundField DataField="Course_Name" HeaderText="Course" />
                                    <asp:BoundField DataField="Studentlock" HeaderText="Student lock" />
                                    <asp:BoundField DataField="Helpcenterlock" HeaderText="Helpcenter lock" />
                                    <asp:BoundField DataField="Enrollconfirmed" HeaderText="Enroll confirmed" />
                                    <asp:BoundField DataField="Sahay_Pending" HeaderText="Sahay Pending" ItemStyle-ForeColor="Red" />

                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    No Record Available
                                </EmptyDataTemplate>
                                <EditRowStyle ForeColor="#561420" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#561420" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr align="center">
                        <td>
                            <asp:Button ID="btn_assign" runat="server" Text="Assign" BackColor="#561420" Font-Bold="True" OnClick="OnConfirm"
                                OnClientClick="Confirm1()"
                                ForeColor="White" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>



        <div id="div_allassigned" runat="server" visible="false">
            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
            <fieldset style="width: 90%">
                <legend>-: All Assigned Students:- </legend>

                <table align="center">
                    <tr>

                        <td align="center">
                            <asp:Label ID="lbl_allassigned" runat="server"></asp:Label>

                        </td>
                    </tr>

                    <tr>

                        <td>
                            <asp:GridView ID="gv_allassigned" runat="server" AutoGenerateColumns="False" align="center" DataKeyNames="StudentId"
                                BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px" 
                                CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="table_04" HorizontalAlign="Left"></HeaderStyle>
                                        <ItemStyle CssClass="table_02" HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="app_tpe" HeaderText="Attempt No" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="Seatno" />
                                    <asp:BoundField DataField="Student" HeaderText="Name" />
                                    <asp:BoundField DataField="Tutionsahay" HeaderText="Tution_fee_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Hostelsahay" HeaderText="Hostel_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Booksahay" HeaderText="Book_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Doc_Lock_date" HeaderText="Verified_date" />
                                    <asp:BoundField DataField="University_Name" HeaderText="University" />
                                    <asp:BoundField DataField="Programe_Name" HeaderText="Programe" />
                                    <asp:BoundField DataField="Instute_Name" HeaderText="Institute" />
                                    <asp:BoundField DataField="Course_Name" HeaderText="Course" />
                                    <asp:BoundField DataField="Studentlock" HeaderText="Student lock" />
                                    <asp:BoundField DataField="Helpcenterlock" HeaderText="Helpcenter lock" />
                                    <asp:BoundField DataField="Enrollconfirmed" HeaderText="Enroll confirmed" />
                                    <asp:BoundField DataField="Sahay_Pending" HeaderText="Sahay Pending" ItemStyle-ForeColor="Red" />


                                </Columns>
                                <EmptyDataTemplate>
                                    No Record Available
                                </EmptyDataTemplate>
                                <EditRowStyle ForeColor="#561420" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#561420" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr align="center">
                        <td></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div id="div_assignpending" runat="server" visible="false">
            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
            <fieldset style="width: 90%">
                <legend>-: Assigend Pending Students:- </legend>

                <table align="center">
                    <tr>
                        <td align="center">
                            <asp:Label ID="lbl_assignpending" runat="server"></asp:Label>

                        </td>

                    </tr>

                    <tr>

                        <td>
                            <asp:GridView ID="gv_assignpending" runat="server" AutoGenerateColumns="False" align="center" DataKeyNames="StudentId"
                                BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px" PageSize="10" AllowPaging="true"
                                CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="table_04" HorizontalAlign="Left"></HeaderStyle>
                                        <ItemStyle CssClass="table_02" HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="app_tpe" HeaderText="Attempt No" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="Seatno" />
                                    <asp:BoundField DataField="Student" HeaderText="Name" />
                                    <asp:BoundField DataField="Tutionsahay" HeaderText="Tution_fee_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Hostelsahay" HeaderText="Hostel_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Booksahay" HeaderText="Book_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Doc_Lock_date" HeaderText="Verified_date" />
                                    <asp:BoundField DataField="University_Name" HeaderText="University" />
                                    <asp:BoundField DataField="Programe_Name" HeaderText="Programe" />
                                    <asp:BoundField DataField="Instute_Name" HeaderText="Institute" />
                                    <asp:BoundField DataField="Course_Name" HeaderText="Course" />
                                    <asp:BoundField DataField="Studentlock" HeaderText="Student lock" />
                                    <asp:BoundField DataField="Helpcenterlock" HeaderText="Helpcenter lock" />
                                    <asp:BoundField DataField="Enrollconfirmed" HeaderText="Enroll confirmed" />
                                    <asp:BoundField DataField="Sahay_Pending" HeaderText="Sahay Pending" ItemStyle-ForeColor="Red" />

                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader1" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader1_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox2" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    No Record Available
                                </EmptyDataTemplate>
                                <EditRowStyle ForeColor="#561420" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#561420" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr align="center">
                        <td>
                            <asp:Button ID="Button1" runat="server" Text="Un Assign" BackColor="#561420" Font-Bold="True" OnClick="OnConfirm1"
                                OnClientClick="Confirm2()"
                                ForeColor="White" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>



          <div id="div_actiontaken" runat="server" visible="false">
            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
            <fieldset style="width: 90%">
                <legend>-: Action Taken Students:- </legend>

                <table align="center">
                    <tr>
                        <td align="center">
                            <asp:Label ID="Label4" runat="server"></asp:Label>

                        </td>

                    </tr>

                    <tr>

                        <td>
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" align="center" DataKeyNames="StudentId"
                                BackColor="White" BorderColor="#561420" BorderStyle="Solid" BorderWidth="1px" PageSize="10" AllowPaging="true"
                                CellPadding="4" ForeColor="#561420">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="table_04" HorizontalAlign="Left"></HeaderStyle>
                                        <ItemStyle CssClass="table_02" HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="app_tpe" HeaderText="Attempt No" />
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="Seatno" />
                                    <asp:BoundField DataField="Student" HeaderText="Name" />
                                    <asp:BoundField DataField="Tutionsahay" HeaderText="Tution_fee_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Hostelsahay" HeaderText="Hostel_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Booksahay" HeaderText="Book_sahay" ItemStyle-ForeColor="Red" />
                                    <asp:BoundField DataField="Doc_Lock_date" HeaderText="Verified_date" />
                                    <asp:BoundField DataField="University_Name" HeaderText="University" />
                                    <asp:BoundField DataField="Programe_Name" HeaderText="Programe" />
                                    <asp:BoundField DataField="Instute_Name" HeaderText="Institute" />
                                    <asp:BoundField DataField="Course_Name" HeaderText="Course" />
                                    <asp:BoundField DataField="Studentlock" HeaderText="Student lock" />
                                    <asp:BoundField DataField="Helpcenterlock" HeaderText="Helpcenter lock" />
                                    <asp:BoundField DataField="Enrollconfirmed" HeaderText="Enroll confirmed" />
                                    <asp:BoundField DataField="Sahay_Pending" HeaderText="Sahay Pending" ItemStyle-ForeColor="Red" />

                              
                                </Columns>
                                <EmptyDataTemplate>
                                    No Record Available
                                </EmptyDataTemplate>
                                <EditRowStyle ForeColor="#561420" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#561420" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                    </tr>
                    
                </table>
            </fieldset>
        </div>
    </div>
</asp:Content>
