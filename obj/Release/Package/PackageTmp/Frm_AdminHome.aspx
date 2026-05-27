<%@ Page Title="" Language="vb" AutoEventWireup="false"  CodeBehind="Frm_AdminHome.aspx.vb" Inherits="CMScholarship.Frm_AdminHome" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
            margin-left: 0px;
        }
        a:link, a:visited
        {
            color: #034af3;
        }
        .style1
        {
        }
        .style2
        {
            width: 19%;
        }
        .style3
        {
            width: 50%;
        }
    </style>
</head>
<body style="height: 480px">
    <form id="form1" runat="server">
    <div>
        <table width="100%" align="center" height="100%">

          
            <tr align="center" valign="middle">
                <td align="right" class="style2">
                    User Role:</td>
                <td align="right" class="style3">
                    <asp:DropDownList ID="ddl_designation" runat="server" Width="400px">
                    </asp:DropDownList>
                </td>
                <td width="90%" align="left">
                    <asp:Button ID="btn_get" runat="server" Text="Select" CssClass="style1"
                        Font-Bold="True" Font-Overline="False" Font-Size="Small" Font-Strikeout="False"
                        ForeColor="Black" Width="99px" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
