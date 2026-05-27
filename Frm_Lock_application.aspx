<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="Frm_Lock_application.aspx.vb" Inherits="CMScholarship.Frm_Action" ViewStateEncryptionMode ="Always" EnableViewStateMac ="true"   %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        function Confirm() {

            if (confirm("Your Admission Details Will Be Locked and You Can't Update it, Are You Sure?")) {

                document.getElementById('hdn_txt').value = "Yes";
            } else {

                document.getElementById('hdn_txt').value = "No";
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset style="width: 90%">
        <legend>-: Application Status:- </legend>
        <table id="Table1" runat="server" class="login" cellpadding="2" cellspacing="2" align="center">
            <tr>
                <td align="right" colspan="2">
                    <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                        Width="20px" Visible="false" />
                    <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                        Width="21px" Visible="false" />
                    <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    Application Entry
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_apl_frm" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    Admission Entry
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_adm_frm" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    Uploading of Scanned Documents
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_scan_doc" runat="server" Text="lbl_scan_doc"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="td-label" colspan="2">
                    <asp:Panel ID="Panel1" runat="server" align="center">
                        <table id="Table2" runat="server" class="login" cellpadding="2" cellspacing="2" align="center">
                            <tr>
                                <td>
                                    <asp:GridView ID="grv_data" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                        ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                        <Columns>
                                            <asp:BoundField ControlStyle-Font-Bold="true" DataField="doc_name" HeaderText="Document">
                                                <ControlStyle Font-Bold="True" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Status" HeaderText="Status" />
                                        </Columns>
                                        <EditRowStyle BackColor="#999999" />
                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                    </asp:GridView>
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btn_lock" runat="server" Text="Lock" OnClientClick="Confirm()"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lbl_sms" runat="server" Text="After Uploading All the Document Successfully,You will be allowed to Lock."
                        ForeColor="#CC3300"></asp:Label>
                    <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                </td>
            </tr>
        </table>
    </fieldset>
    <%-- <fieldset style="width: 90%">
        <legend>-: Application Status:- </legend>
        <table width="100%">
            <tr>
                <td align="right" colspan="2">
                    <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                        Width="20px" Visible="false" />
                    <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                        Width="21px" Visible="false" />
                    <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" class="td-label">
                    <strong>Application Form status </strong>
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_apl_frm" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" class="td-label">
                    <strong>Admission Form status </strong>
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_adm_frm" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="font-weight: 700" class="td-label">
                    Scan Document status
                </td>
                <td class="td-data">
                    <asp:Label ID="lbl_scan_doc" runat="server" Text="lbl_scan_doc"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Panel ID="Panel1" runat="server" align="center">
                        <table width="90%" class="table">
                            <tr>
                                <td class="td-label">
                                    <asp:GridView ID="grv_data" runat="server" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:BoundField DataField="doc_name" HeaderText="Pending Document" ControlStyle-Font-Bold="true" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btn_lock" runat="server" Text="Lock" Enabled="false" OnClientClick="Confirm()" />
                    <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
                </td>
            </tr>
        </table>
    </fieldset>--%>
</asp:Content>
