<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Table_master.aspx.vb" Inherits="CMScholarship.Frm_Table_master"  ViewStateEncryptionMode ="Always" EnableViewStateMac ="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function Confirm() {

            if (confirm("This University Code is Not Found you have add this code?")) {

                document.getElementById('hdn_txt').value = "Yes";
            } else {

                document.getElementById('hdn_txt').value = "No";
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset style="width: 90%">
        <legend>-:Master Data:- </legend>
        <table width="100%" class="table">
            <tr>
                <td class="td-label">
                    University Code
                </td>
                <td class="td-data">
                    <asp:TextBox ID="txt_code" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: center">
                    <asp:Button ID="btn_search" runat="server" Text="Search" />
                                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />

                </td>
            </tr>
        </table>
        <asp:Panel ID="pnl_uni" runat="server" Visible="false">
            <table width="100%" class="table">
                <%--<tr>
                    <td class="td-label">
                        University Code
                    </td>
                    <td class="td-data">
                        <asp:TextBox ID="txt_ucode" runat="server"></asp:TextBox>
                    </td>
                </tr>--%>
                <tr>
                    <td class="td-label">
                        University Name
                    </td>
                    <td class="td-data">
                        <asp:TextBox ID="txt_uniname" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Button ID="btn_save" runat="server" Text="Save/Edit" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </fieldset>
    <fieldset style="width: 90%">
        <legend>-:Master Data:- </legend>
        <table width="100%" align="center">
            <tr>
                <td class="td-data">
                    <asp:GridView ID="grv_uni" runat="server" AllowPaging="True" DataKeyNames="University_Code">
                        <Columns>
                            <asp:CommandField ShowDeleteButton="True" />
                        </Columns>
                        <PagerSettings FirstPageText="First" LastPageText="Last" Mode="NextPreviousFirstLast" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
