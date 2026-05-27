 <%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Rpt_datewise_lock.aspx.vb" Inherits="CMScholarship.Rpt_datewise_lock" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset style="width: 90%">
        <legend>-:Date Wise Lock Application Report:-</legend>
        <table align="center">
            <tr>
                <td>
                    Select start date
                </td>
                      <td>
                    <asp:Label ID="Label1" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_sdate" runat="server" CausesValidation="True" ></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_sdate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                </td>
                <td>
                    Select End date
                </td>
                      <td>
                    <asp:Label ID="Label2" runat="server" ForeColor="red">(dd/mm/yyyy) </asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_edate" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_edate"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>
                    

                        <asp:CompareValidator ID="CompareValidator2" ValidationGroup = "Date" ForeColor = "Red"
                         runat="server" ControlToValidate = "txt_edate" ControlToCompare = "txt_sdate" 
                         Operator = "GreaterThanEqual" Type = "Date" 
                        ErrorMessage="Start date must be less than End date." 
                        CultureInvariantValues="True" Display="Dynamic"></asp:CompareValidator>
                </td>
           

             
            </tr>
            <tr>
                              <td>
            Application Type:
            </td>
            <td>
                <asp:DropDownList ID="ddl_app_type" runat="server" AutoPostBack="True">
                     <asp:ListItem Value ="0" Text ="--all--"></asp:ListItem>
                    <asp:ListItem Value ="F" Text ="Fresh"></asp:ListItem>
                    <asp:ListItem Value ="R" Text ="Renewal"></asp:ListItem>
                    
                </asp:DropDownList>
            </td>
            
            </tr>
                      <tr>
                              <td>
            Application Year:
            </td>
            <td>
                <asp:DropDownList ID="DDL_year" runat="server" AutoPostBack="True">
 
                    
                </asp:DropDownList>
            </td>
            
            </tr>
            <tr>
                              <td>
                                  District Type
            </td>
            <td>
                <asp:DropDownList ID="ddlCDistrict" runat="server" AutoPostBack="True">
               
                </asp:DropDownList></td>
            
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="btn_Show" runat="server" Text="Get" Style="height: 26px"  ValidationGroup="Date"  Enabled="true" BackColor="#561420" Font-Bold="True" ForeColor="White" />
                </td>
            </tr>
        </table>
    </fieldset>
  
        <asp:Panel ID="Pnl_data" runat="server" Visible="false">
            <legend>-:Show Data:-</legend>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="80%" Font-Names="Verdana"
                Font-Size="8pt" InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana"
                WaitMessageFont-Size="14pt">
            </rsweb:ReportViewer>
        </asp:Panel>
  
</asp:Content>
