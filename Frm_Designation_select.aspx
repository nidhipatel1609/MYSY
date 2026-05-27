<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Frm_Designation_select.aspx.vb"
    Inherits="CMScholarship.Frm_Designation_select"  MasterPageFile="~/Admin.Master" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Designation:-</legend>

    <div  >
        <table width="100%" align="center">
            <tr align="center" valign="middle">
                <td width="90%" align="center">
                    <asp:DropDownList ID="ddl_designation" runat="server">
                    </asp:DropDownList>
                </td>
                <td width="10%" align="left">
                    <asp:Button ID="btn_get" runat="server" Text="Select"  BackColor="#561420" Font-Bold="True"
                                ForeColor="White" />
                </td>
            </tr>
        </table>
    </div>
   </fieldset>
   </asp:Panel>

</asp:Content>


