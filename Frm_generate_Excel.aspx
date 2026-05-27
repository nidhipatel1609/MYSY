<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_generate_Excel.aspx.vb" Inherits="CMScholarship.Frm_generate_Excel"
    EnableEventValidation="false" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function Confirm() {
            var count = document.getElementById('Hdn_grd1').value;
            var count_cncl = document.getElementById('Hdn_grd2').value;
            if (confirm("Excel Sheet will be Prepared for Selected '" + count + "' Student and Rejected '" + count_cncl + "' Student\nAre You Sure?")) {

                document.getElementById('hdn_txt').value = "Generate Excel Sheet";
            } else {

                document.getElementById('hdn_txt').value = "Cancel";
            }

        }

       
      
    </script>
    <style type="text/css">
        .style16
        {
            font-size: medium;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table width="100%">
        <tr>
            <td width="50%" colspan="4">
                <span class="style16">Search Studentid/Student Name:</span><asp:TextBox ID="txtSearch"
                    runat="server" />
                <asp:Button ID="btnSearch" runat="server" Text="Search" />
                <asp:Button ID="btn_clear" runat="server" Text="Clear" />
            </td>
        </tr>
        <tr>
            <td valign="top">
                <div id="GridviewDiv" runat="server" height="80%" style="overflow: scroll; width: 450px;">
                    <asp:Panel ID="Panel1" runat="server">
                        <fieldset style="width: 100%; height: 300px">
                            <legend>-: Generate Excel Sheet:- </legend>
                            <asp:GridView ID="gvdetails" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None"
                                Style="overflow: scroll" ClientIDMode="Static" DataSourceID="SqlDataSource1"
                                DataKeyNames="StudentId" AutoGenerateColumns="False" CssClass="highlight">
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
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="StudentId">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStudentId" Text='<%# HighlightText(Eval("StudentId").ToString()) %>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="StudentId" HeaderText="StudentId" SortExpression="StudentId" />--%>
                                    <%-- <asp:BoundField DataField="Student" HeaderText="Student" SortExpression="Student" />--%>
                                    <asp:TemplateField HeaderText="Student">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFirstname" Text='<%# HighlightText(Eval("student").ToString()) %>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Bank_AC" HeaderText="Account_No" SortExpression="Bank_AC" />
                                    <asp:BoundField DataField="Enroll_no" HeaderText="Enroll_no" SortExpression="Enroll_no" />
                                    <asp:BoundField DataField="Eligible_amt_scholarship" HeaderText="Eligible_amt_scholarship"
                                        SortExpression="Eligible_amt_scholarship" />
                                    <asp:BoundField DataField="Final_tuition_fee" HeaderText="Final_tuition_fee" SortExpression="Final_tuition_fee" />
                                    <asp:BoundField DataField="Other_Scholarship" HeaderText="Other_Scholarship" SortExpression="Other_Scholarship" />
                                    <asp:BoundField DataField="Tuition_fee_wiever" HeaderText="Tuition_fee_wiever" SortExpression="Tuition_fee_wiever" />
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
                            <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None"
                                Style="overflow: scroll" ClientIDMode="Static" DataKeyNames="StudentId">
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
            </td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="Hdn_grd1" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="Hdn_grd2" runat="server" ClientIDMode="Static" />
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:CMConn %>"
                    SelectCommand="Y_Generate_Excel_Sheet" FilterExpression="(student LIKE '%{0}%') or (StudentId LIKE '%{1}%')"
                    SelectCommandType="StoredProcedure">
                    <FilterParameters>
                        <asp:ControlParameter Name="student" ControlID="txtSearch" PropertyName="Text" />
                        <asp:ControlParameter Name="StudentId" ControlID="txtSearch" PropertyName="Text" />
                    </FilterParameters>
                </asp:SqlDataSource>
                <asp:Button ID="btnExcel" runat="server" Font-Bold="true" Text="Export to Excel "
                    OnClientClick="Confirm()" />
                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                <br />
            </td>
        </tr>
    </table>
    <%--<asp:Button ID="btnExcel" runat="server" Text="Button" />
    <asp:GridView ID="gvdetails" runat="server" AllowPaging="True" AllowSorting="true"
        Width="540px" PageSize="2" 
        OnPageIndexChanging="gvdetails_PageIndexChanging"  DataKeyNames="studentid">
        <HeaderStyle BackColor="#df5015" />
        <Columns>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelect" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>--%>
</asp:Content>
