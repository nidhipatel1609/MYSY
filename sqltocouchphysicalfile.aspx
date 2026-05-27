<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="sqltocouchphysicalfile.aspx.vb" Inherits="CMScholarship.sqltocouchphysicalfile" %>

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

                    <asp:ListItem Value="2015" Text="2015"></asp:ListItem>
                     <asp:ListItem Value="2016" Text="2016"></asp:ListItem>
                     <asp:ListItem Value="2017" Text="2017"></asp:ListItem>
                     <asp:ListItem Value="2018" Text="2018"></asp:ListItem>
                     <asp:ListItem Value="2019" Text="2019"></asp:ListItem>
                     <asp:ListItem Value="2020" Text="2020"></asp:ListItem>
                     <asp:ListItem Value="2021" Text="2021"></asp:ListItem>
                     <asp:ListItem Value="2022" Text="2022"></asp:ListItem>
                     <asp:ListItem Value="2023" Text="2023"></asp:ListItem>
                     <asp:ListItem Value="2024" Text="2024"></asp:ListItem>
                </asp:DropDownList>

            </td>

            <td>
                Folder Name:
                <asp:TextBox ID="txt_foldername" runat="server"></asp:TextBox>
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

         </tr>
      
        <tr>

            <td>
               
                <asp:Button ID="Button1" runat="server" Text="view" />
            </td>
        </tr>
    </table>
    </div>
    </form>
</body></html>
