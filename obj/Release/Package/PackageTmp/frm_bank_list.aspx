<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_bank_list.aspx.vb" Inherits="CMScholarship.frm_bank_list" Culture="en-GB" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <%--        <td align="right" style="width: 25%; color: #5D2832;">
                        Select Help Center
                    </td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_HCenter" runat="server" CssClass="dropdown" AutoPostBack="True"
                            Width="500px">
                        </asp:DropDownList>
                    </td>--%>
                </tr>
               <%-- <tr>
                    <td align="right" style="width: 25%; color: #5D2832;">
                        Data upto last date<asp:Label ID="Label1" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                    </td>
                    <td style="width: 75%;">
                        <asp:TextBox ID="txt_sdate" runat="server" ValidationGroup="a"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                            Format="dd/MM/yyyy">
                        </asp:CalendarExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_sdate"
                            ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationGroup="a"></asp:RequiredFieldValidator>
                    </td>
                </tr>


               --%>
                
                  <tr runat="server">
                    <td runat="server" align="right" style="width: 25%; color: #5D2832;">
                        Scholarship Year:
                    </td>
                    <td runat="server">
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                   <tr>
                    <td align="right" style="width: 25%; color: #5D2832;">
                       Select commissionerate</td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" 
                            CssClass="dropdown" Width="500px">
                        </asp:DropDownList>
                    </td>
                </tr>
                 <tr>
                    <td align="right" style="width: 25%; color: #5D2832;">
                       Select Phase</td>
                    <td style="width: 75%;">
                        <asp:DropDownList ID="ddl_phase" runat="server" AutoPostBack="True" 
                            CssClass="dropdown" Width="500px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="Tr2" runat="server">
                    <td id="Td3" runat="server" align="right">
                        Select Application
                    </td>
                    <td id="Td4" runat="server" align="left">
                        <asp:RadioButtonList ID="rbl_app" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                            <asp:ListItem Selected="True" Text="Fresh" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Renewal" Value="2"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                        <tr id="Tr5" runat="server">
                                    <td id="Td8" runat="server" colspan ="2">
                                        Select bank format &#160;
                                  
                                        <asp:DropDownList ID="ddl_bank" runat="server" AutoPostBack="True" 
                                            CssClass="dropdown" Width="500px">
                                            <asp:ListItem Text="ALL" Value ="ALL" SELECTEd ="true"></asp:ListItem>
                                             <asp:ListItem Text="CANARA NEFT" Value ="CN" ></asp:ListItem>
                                              <asp:ListItem Text="AXIS NEFT" Value ="AN" ></asp:ListItem>
                                               <asp:ListItem Text="AXIS DBT" Value ="AD" ></asp:ListItem>
                                               <asp:ListItem Text="HDFC NEFT" Value ="HN" ></asp:ListItem>
                                               <asp:ListItem Text="HDFC DBT" Value ="HD" ></asp:ListItem>
                                                   <asp:ListItem Text="ICICI NEFT" Value ="IN" ></asp:ListItem>
                                               <asp:ListItem Text="ICICI DBT" Value ="ID" ></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <%--<tr>
                        <td align="right" id="std" visible="true">
                            Name
                        </td>
                        <td id="std1" visible="true" width="40%">
                            <asp:Label ID="lbl_name" runat="server" Font-Bold="True" Text="Label" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right">
                            Login Name
                        </td>
                        <td id="Td1" runat="server" align="left" width="20%">
                            <asp:Label ID="lbl_uid" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Designation
                        </td>
                        <td>
                            <asp:Label ID="lbl_des" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                        <td align="right" width="20%">
                            Mobile Number
                        </td>
                        <td width="20%">
                            <asp:Label ID="lbl_mob" runat="server" Text="Label" Font-Bold="True" ForeColor="#5D2832"></asp:Label>
                        </td>
                    </tr>
                    --%><%--   <tr>
                        
                    </tr>--%>
                    <%--  <tr>
                        <td align="right">
                            Application Panding
                        </td>
                        <td>
                            <asp:Label ID="lbl_ver" runat="server" Font-Bold="True" ForeColor="#5D2832" Text="Label"></asp:Label>
                        </td>
                        <td align="right" width="20%">
                            Application Reconciled
                        </td>
                        <td width="20%">
                            <asp:Label ID="lbl_rec" runat="server" Font-Bold="True" ForeColor="#5D2832" Text="Label"></asp:Label>
                        </td>
                    </tr>--%>
                    <tr align="center">
                        <td style="color: #5D2832" colspan="4">
                            <asp:Button ID="btn_getdata" runat="server" Text="Get Verified Application" BackColor="#561420"
                                BorderColor="#561420" BorderStyle="Groove" ForeColor="White" ValidationGroup="a" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Pnl_data" runat="server" Height="300px" ScrollBars="Vertical" Visible="false">
        <div id="divDocVerification" runat="server">
            <fieldset style="width: 90%">
                <legend>-:Report:- </legend>
                <table width="100%" class="table" align="center">
                    <tr>
                        <td class="td-data">
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="217px" Width="778px">
                            </rsweb:ReportViewer>
                            <br />
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </asp:Panel>
</asp:Content>
