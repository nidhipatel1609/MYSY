<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Aadhar_vault.aspx.vb" Inherits="CMScholarship.Aadhar_vault" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Aadhaar Vault Test Page</h2>

        <asp:TextBox ID="txtAadhaar" runat="server" />
<asp:TextBox ID="txtRefNum" runat="server" />
<br /><br />

<asp:Button ID="btnEncrypt" runat="server" Text="Encrypt Aadhaar" OnClick="btnEncrypt_Click" />
<asp:Button ID="btnSave" runat="server" Text="Save Aadhaar (STRUID)" />
<asp:Button ID="btnGet" runat="server" Text="Fetch Aadhaar (GETUID)" />
<asp:Button ID="btnRef" runat="server" Text="Get RefNum (GETREFNUM)" />
<br /><br />

<asp:Label ID="lblEncrypted" runat="server" Text="" />
<br />
<asp:Label ID="lblResult" runat="server" Text="" />
    </form>
</body>
</html>
