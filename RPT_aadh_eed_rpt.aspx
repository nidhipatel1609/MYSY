<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RPT_aadh_eed_rpt.aspx.vb"
    Inherits="CMScholarship.RPT_aadh_eed_rpt" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        h2
        {
            font-size: 1.5em;
            font-weight: 600;
        }
        
        h1, h2, h3, h4, h5, h6
        {
            font-size: 1.5em;
            color: #666666;
            font-variant: small-caps;
            text-transform: none;
            font-weight: 200;
            margin-bottom: 0px;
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
        
        
        input, select, textarea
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
        }
        a:link, a:visited
        {
            color: #034af3;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    </div>
    <table >
        <tr >
            <td>
                Scholarship Year:
            </td>
            <td>
                <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
        </tr>
    </table>
    <br />
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Style="margin-bottom: 0px"
        Width="928px">
    </rsweb:ReportViewer>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    </form>
</body>
</html>
