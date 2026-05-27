<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_Excel_upload.aspx.vb" Inherits="CMScholarship.Frm_Excel_upload" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<asp:GridView ID="GridView2" runat="server">
        </asp:GridView>
        <asp:Button ID="btnExport" runat="server" Text="Export To Excel" OnClick = "ExportToExcel" />
        <asp:Button ID="Button1" runat="server" Text="Export"  />
            <tr>
                <td>
                    <br />
                    <asp:Button ID="Button2" runat="server" Text="Button" />
                    <asp:Button ID="Button3" runat="server" Text="new" />
                    <br />
                </td>
            </tr>
        </table>
        <asp:FileUpload ID="FileUpload1" runat="server" />
        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
        <br />
<%--        <asp:Label ID="Label1" runat="server" Text="Has Header ?"/>
        <asp:RadioButtonList ID="rbHDR" runat="server">
            <asp:ListItem Text = "Yes" Value = "Yes" Selected = "True" ></asp:ListItem>
            <asp:ListItem Text = "No" Value = "No"></asp:ListItem>
        </asp:RadioButtonList>--%>
        <asp:GridView ID="GridView1" runat="server" OnPageIndexChanging = "PageIndexChanging" AllowPaging = "true"  >
        </asp:GridView>
        <br />
        <asp:Button ID="btn_save" runat="server" Text="Save" />
        <br />
    </div>
    </form>
</asp:Content>
