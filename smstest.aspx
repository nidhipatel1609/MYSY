<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="smstest.aspx.vb" Inherits="CMScholarship.smstest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl ="https://smsgw.sms.gov.in/failsafe/HttpLink?username=gujedu.auth&pin=Lu*ty$56&message=hi&mnumber=9624087172&signature=GUJEDU">HyperLink</asp:HyperLink>
        <asp:Button ID="Button1" runat="server" Text="Button" />
    </div>
    </form>
</body>
</html>
