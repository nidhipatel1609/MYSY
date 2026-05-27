<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Rpt_reconcile_btn_date.aspx.vb" Inherits="CMScholarship.Rpt_reconcile_btn_date" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        h2
        {
            font-size: 1.5em;
            color: #666666;
            font-variant: small-caps;
            text-transform: none;
            font-weight: 200;
            margin-bottom: 0px;
        }
        
        h2
        {
            font-size: 1.5em;
            font-weight: 600;
        }
        
        *
        {
            font-family: Arial;
            font-size: 12px;
        }
        
        p
        {
            margin-bottom: 10px;
            line-height: 1.6em;
        }
        
        
        input
        {
            font-family: Arial;
            font-size: 12px;
            border: 1px solid #cccccc;
            color: #4E5255;
            padding: 4px;
        }
        select
        {
            min-width: 100px;
            height: 25px;
        }
        
        
        select
        {
            font-family: Arial;
            font-size: 12px;
            border: 1px solid #cccccc;
            color: #4E5255;
            padding: 4px;
        }
        a:link
        {
            color: #034af3;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width: auto">
        <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Style="margin-bottom: 0px"
                Width="500px"></rsweb:ReportViewer>
            
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
