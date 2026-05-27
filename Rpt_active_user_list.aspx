<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Rpt_active_user_list.aspx.vb" Inherits="CMScholarship.Rpt_active_user_list" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
  <div>
               <%--  <table>
                <tr>
                    <td>
                        Scholarship Year:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                  <tr>
                   <td>
                        Application type:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddl_apptype" runat="server" AutoPostBack="True">
                            <asp:ListItem Text="Fresh Application" Selected="True" Value="0"></asp:ListItem>
                             <asp:ListItem Text="Renewal Application"  Value="1"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    </tr>
            </table>--%>

  </div>
    
      <asp:Panel ID="Pnl_data" runat="server" Visible="false"  ScrollBars="Auto" height="500px" width="900px">
        <fieldset style="width: 90%">
            <legend>-:Show Data:-</legend>
            <%--   <meta http-equiv="refresh" content="60" />--%>
 
            <table style="width: 923px">
                <tr>
                    <td style="width: 100%">
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%">
                        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Font-Names="Verdana"
                            Font-Size="8pt" WaitMessageFont-Size="14pt" InteractiveDeviceInfos="(Collection)"
                            WaitMessageFont-Names="Verdana" Height="100%">
                            <LocalReport ReportPath="Rpt_Total_Application.rdlc">
                                <DataSources>
                                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="Total_Application" />
                                    <rsweb:ReportDataSource DataSourceId="Y_summary_Application" Name="DS_Applcation_summary" />
                                </DataSources>
                            </LocalReport>
                        </rsweb:ReportViewer>
                    </td>
                </tr>
            </table>
            <br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <%--<asp:Label ID="lbl_count" runat="server"
                Width="200px" ForeColor="#CC3300" style="font-weight: 700"></asp:Label>--%>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.total_Appli_countTableAdapters.Y_Bank_infoDeleteTableAdapter">
            </asp:ObjectDataSource>
        </fieldset>
    </asp:Panel>
</asp:Content>

