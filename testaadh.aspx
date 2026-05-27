<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="testaadh.aspx.vb" Inherits="CMScholarship.testaadh" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <table>
                <tr>
                <td>
                test sms with id on mobile number:<asp:TextBox ID="txt_mo" runat="server"></asp:TextBox>
                <asp:Button   ID="btn_sms" runat="server" Text="send sms" />
                </td>
                </tr>

                <tr>
                <td>
                    <asp:RadioButtonList ID="rbl_tid" runat="server">
                        <asp:ListItem Selected="True">1407161727699695063</asp:ListItem>
                        <asp:ListItem>1407160767062011899</asp:ListItem>
                        <asp:ListItem>1407160766992869606</asp:ListItem>
                        <asp:ListItem>1407173926580400440</asp:ListItem>
                        <asp:ListItem>1407160767070233465</asp:ListItem>
                        <asp:ListItem>1407161727688826716</asp:ListItem>
                        <asp:ListItem>1407160811979032867</asp:ListItem>
                        <asp:ListItem>1407160812032393897</asp:ListItem>
                        <asp:ListItem>1407160811961690298</asp:ListItem>

                    </asp:RadioButtonList>
                </td>
                </tr>
                <tr>
                <td>
                    <asp:Label ID="lbl_msg" runat="server" Text="Label"></asp:Label>
                </td>
                </tr>

       <%--         <tr>
                <td>
                    test sms without 
                    id on mobile number:<asp:TextBox ID="txt_mo1" runat="server"></asp:TextBox>
                    <asp:Button ID="Button1" runat="server" Text="send sms" />
                </td>
                </tr>--%>
    <tr>
    <td>Aadhaar no</td>
    <td>
        <asp:TextBox ID="txt_num" runat="server"></asp:TextBox></td>
    </tr>
     <tr>
    <td>Aadhaar name</td>
    <td>
        <asp:TextBox ID="txt_nam" runat="server"></asp:TextBox></td>
    </tr><tr>
    <td>Aadhaar Gender(M/F)</td>
    <td>
        <asp:TextBox ID="txt_G" runat="server"></asp:TextBox></td>
    </tr>
               <tr>
                    <td align="right" class="style22">Aadhaar status:
                    </td>
                    <td valign="middle" class="style20">
                        <asp:Label ID="lbl_status" runat="server" Text="Pending" Font-Bold="True" Font-Italic="True"></asp:Label>
                        &nbsp;
                        <asp:LinkButton ID="lbn_Aadhar" runat="server" ValidationGroup="a">Check Aadhaar Status</asp:LinkButton>
                    </td>
                </tr>
                    <asp:GridView ID="GridView1" runat="server">
                    </asp:GridView>
                         <asp:GridView ID="GridView2" runat="server">
                    </asp:GridView>
                
                
    </table>
    
    </div>
    </form>
</body>
</html>
