<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="Frm_home.aspx.vb" Inherits="CMScholarship.Frm_home" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%--<div class="clear hideSkiplink">--%>
<%--<asp:Menu ID="NavigationMenu" runat="server" CssClass="menu" EnableViewState="false"
        IncludeStyleBlock="false" Orientation="Horizontal" Width="100%">
        <Items>
            <asp:MenuItem NavigateUrl="~/frm_stu_Registration.aspx" Text="Application" />
            <asp:MenuItem NavigateUrl="~/Frm_Scan_document.aspx" Text="Scan Document" />
            <asp:MenuItem NavigateUrl="" Text="Report" >
             
                <asp:MenuItem Text="verify" Value="verify"></asp:MenuItem>
            </asp:MenuItem>
             
        </Items>
    </asp:Menu>--%>

    <%--</div>--%>
    <table>
        <tr>
            <td align="right">
                Welcome ....
                <asp:Label ID="lbl_name" runat="server" ></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
