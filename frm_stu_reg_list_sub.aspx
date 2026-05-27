<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="frm_stu_reg_list_sub.aspx.vb" Inherits="CMScholarship.frm_stu_reg_list_sub" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
 
    <div style="width: auto">
  
        <asp:Panel ID="Panel1" runat="server"  ScrollBars="Auto"  height="500px" width="900px">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Style="margin-bottom: 0px"
                Width="928px">
            </rsweb:ReportViewer>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
        </asp:Panel>
    </div>
   
    </form>
</body>
</html>
