<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SQLTopdf.aspx.vb" Inherits="CMScholarship.SQLTopdf" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table style="width: 100%;">
            <tr>
                <td>
                     <asp:DropDownList ID="ddl_year" runat="server">

                         <asp:ListItem Value="2015" Text="2015"></asp:ListItem>
                          <asp:ListItem Value="2016" Text="2016"></asp:ListItem>
                          <asp:ListItem Value="2017" Text="2017"></asp:ListItem>
                          <asp:ListItem Value="2018" Text="2018"></asp:ListItem>
                          <asp:ListItem Value="2019" Text="2019"></asp:ListItem>
                     </asp:DropDownList>

                </td>
            </tr>
            <tr>

                <td>
                    <asp:Button ID="btn_generate" runat="server" Text="Generate PDF" />
                </td>
            </tr>
        </table>
        

    </div>
    </form>
</body>
</html>
