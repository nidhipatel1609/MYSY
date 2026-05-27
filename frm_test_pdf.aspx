<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="frm_test_pdf.aspx.vb" Inherits="CMScholarship.frm_test_pdf" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td>
                    
                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" Font-Names="Arial"
                        Caption="All Documents">
                        <Columns>

                          
                            <asp:TemplateField>
                                <ItemTemplate>
                                <table>
                                <tr>
                                <td>
                                  <asp:Label ID="Label1" runat="server" Text='<%# Eval("Doc_Name")%>'></asp:Label>
                                </td>
                                </tr>
                                <tr>
                                <td>
                                <%-- <asp:Image ID="Image1" runat="server" ImageUrl='' />--%>
                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%# GetImage(Eval("Document_data"))%>'  />
                                </td>
                                </tr>

                                </table>
                               
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
