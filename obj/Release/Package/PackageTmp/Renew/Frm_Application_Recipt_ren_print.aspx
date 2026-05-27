<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Frm_Application_Recipt_ren_print.aspx.vb" Inherits="CMScholarship.Frm_Application_Recipt_ren_print" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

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
    font-family:Arial;
    font-size:12px;
        
}

p
{
    margin-bottom: 10px;
    line-height: 1.6em;
}


input,select,textarea
{
    font-family:Arial;
    font-size:12px;
    border:1px solid #cccccc;
    color: #4E5255;
    padding: 4px;
    }
select
{
    min-width:100px;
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
    
        <rsweb:ReportViewer ID="ReportViewer1" runat="server">
        </rsweb:ReportViewer>
     
    </div>
    </form>
</body>
</html>
