<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SqltoCouchdbdoctransfer.aspx.vb" Inherits="CMScholarship.SqltoCouchdbdoctransfer" %>

<!DOCTYPE html>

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
                <asp:DropDownList ID="ddl_year" runat="server">

                    <asp:ListItem Value="2016" Text="2016"></asp:ListItem>

                </asp:DropDownList>

            </td>
            
            <td>
                <asp:TextBox ID="TextBox1" runat="server" Visible="false"></asp:TextBox>
            </td>

            
              </tr>
          <tr>
            <td>
               
                FROM:
                <asp:TextBox ID="txt_from" runat="server"></asp:TextBox>
            </td>
             <td>
                 TO:
                <asp:TextBox ID="txt_to" runat="server"></asp:TextBox>
            </td>

             <td>
                
                 <asp:Button ID="Transfer" runat="server" Text="view" />
            </td>
        </tr>
        <tr>

            <td>
                <asp:Button ID="Button1" runat="server" Text="view" />
            </td>
        </tr>
    </table>
    </div>
    </form>
</body>
</html>
