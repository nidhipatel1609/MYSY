<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Recansile_tag.aspx.vb" Inherits="CMScholarship.Frm_Recansile_tag"  EnableViewStateMac="true" ViewStateEncryptionMode ="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="Scripts/JScript1.js"></script>
    <script type="text/javascript">
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=GridView1] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_data" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Recansile Tag-</legend>
            <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        Seelct Date wise Slot
                    </td>
                    <td style="width: 25%;">
                        <asp:DropDownList ID="ddl_date" runat="server" CssClass="dropdown" AutoPostBack="True">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_date"
                            ErrorMessage="Select date" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btn_show" runat="server" Text="Show" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <table width="100%">
        <%-- <tr>
            <td width="50%" colspan="2">
                <span class="style16">Search Studentid/Student Name:</span><asp:TextBox ID="txtSearch"
                    runat="server" />
                <asp:Button ID="btnSearch" runat="server" Text="Search" />
                <asp:Button ID="btn_clear" runat="server" Text="Clear" />
            </td>
        </tr>--%>
        <tr>
            <td valign="top">
                <div id="GridviewDiv" runat="server" height="80%" style="overflow: scroll; width: 450px;">
                    <asp:Panel ID="Panel1" runat="server">
                        <fieldset style="width: 100%; height: 300px">
                            <legend>-: Data From BankList:- </legend>
                            <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None"
                                Style="overflow: scroll" ClientIDMode="Static" DataKeyNames="StudentId" AutoGenerateColumns="False"
                                OnDataBound="OnDataBound">
                                <AlternatingRowStyle BackColor="White" />
                                <EmptyDataTemplate>
                                    Record not Found!!</EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" Checked="true" ClientIDMode="Static"
                                                AutoPostBack="True" OnCheckedChanged="chkSelect_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <%--asp:TemplateField HeaderText="StudentId">
                            <ItemTemplate>
                                <asp:Label ID="lblStudentId" Text='<%# HighlightText(Eval("StudentId").ToString()) %>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" SortExpression="StudentId" />
                                    <asp:BoundField DataField="Bank_Name" HeaderText="Bank Name" SortExpression="Bank_Name" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Branch_Name" SortExpression="Branch_Name" />
                                    <%-- <asp:TemplateField HeaderText="Account_No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAccount_No" Text='<%# HighlightText(Eval("Account_No").ToString()) %>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:BoundField DataField="Account_No" HeaderText="Account_No" SortExpression="Account_No" />
                                    <asp:BoundField DataField="Scholarship_Amount" HeaderText="Scholarship_Amount" SortExpression="Scholarship_Amount" />
                                    <asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" />
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerSettings Mode="NumericFirstLast" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                            <asp:Label ID="lblmsg" runat="server" Style="font-weight: 700; color: #CC3300" />
                        </fieldset>
                    </asp:Panel>
                </div>
            </td>
            <td valign="top">
                <div id="Div_cncl" runat="server" height="80%" style="overflow: scroll; width: 450px;">
                    <asp:Panel ID="pnl_cncl" runat="server">
                        <fieldset style="width: 100%; height: 300px">
                            <legend>-: Cancel Record:- </legend>
                            <asp:GridView ID="GridView_cncl" runat="server" CellPadding="4" ForeColor="#333333"
                                GridLines="None" Style="overflow: scroll" ClientIDMode="Static" DataKeyNames="StudentId" >
                                <EmptyDataTemplate>
                                    Record not Found!!</EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_uncked" runat="server" Checked="false" ClientIDMode="Static"
                                                AutoPostBack="True" OnCheckedChanged="chk_uncked_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <AlternatingRowStyle BackColor="White" />
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerSettings Mode="NumericFirstLast" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                            <br />
                            <asp:Label ID="lbl_unselect" runat="server" Style="font-weight: 700; color: #CC3300" />
                        </fieldset>
                    </asp:Panel>
                </div>
                <%--<asp:GridView ID="GridView1" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                    runat="server" AutoGenerateColumns="false" OnDataBound="OnDataBound">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="Id" ItemStyle-Width="30" />
                        <asp:BoundField DataField="Name" HeaderText="Name" ItemStyle-Width="100" />
                        <asp:BoundField DataField="Country" HeaderText="Country" ItemStyle-Width="100" />
                    </Columns>
                </asp:GridView>--%>
            </td>
        </tr>
        <%--  <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:CMScholarshipConnectionString %>"
                    SelectCommand="Y_bind_data_Recnsile_Tag" FilterExpression="(Account_No LIKE '%{0}%') or (StudentId LIKE '%{1}%')"
                    SelectCommandType="StoredProcedure" >
                    <FilterParameters>
                        <asp:ControlParameter Name="Account_No" ControlID="txtSearch" PropertyName="Text" />
                        <asp:ControlParameter Name="StudentId" ControlID="txtSearch" PropertyName="Text" />
                    </FilterParameters>
                </asp:SqlDataSource>--%>
        <tr>
            <td colspan="2" align="center">
                <asp:Button ID="btn_final" runat="server" Text="Final" />
            </td>
        </tr>
</asp:Content>
