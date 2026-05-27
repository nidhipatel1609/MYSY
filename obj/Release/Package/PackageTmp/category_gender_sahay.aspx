<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="category_gender_sahay.aspx.vb" Inherits="CMScholarship.category_gender_sahay" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <table>
            <tr>
            <td>
            Scholarship Year:
            </td>
            <td>
                <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">

                </asp:DropDownList>
            </td>
                  <td>
            Application Type:
            </td>
            <td>
                <asp:DropDownList ID="ddl_app_type" runat="server" AutoPostBack="True">
                     <asp:ListItem Value ="0" Text ="All"></asp:ListItem>
                    <asp:ListItem Value ="F" Text ="Fresh"></asp:ListItem>
                    <asp:ListItem Value ="R" Text ="Renewal"></asp:ListItem>
                    
                </asp:DropDownList>
            </td>
                          <td>
            Category Type:
            </td>
            <td>
                <asp:DropDownList ID="DDl_cat" runat="server" AutoPostBack="True">
                     <asp:ListItem Value ="0" Text ="All"></asp:ListItem>
                    <asp:ListItem Value ="General" Text ="General"></asp:ListItem>
                    <asp:ListItem Value ="SEBC" Text ="SEBC"></asp:ListItem>
                     <asp:ListItem Value ="SC" Text ="SC"></asp:ListItem>
                      <asp:ListItem Value ="ST" Text ="ST"></asp:ListItem>
                   
                </asp:DropDownList>
            </td>
                                      <td>
            Gender Type:
            </td>
            <td>
                <asp:DropDownList ID="DDl_gen" runat="server" AutoPostBack="True">
                     <asp:ListItem Value ="0" Text ="All"></asp:ListItem>
                    <asp:ListItem Value ="Male" Text ="Male"></asp:ListItem>
                    <asp:ListItem Value ="Female" Text ="Female"></asp:ListItem>
                    
                </asp:DropDownList>
            </td>

            </tr>

                </table>
    <asp:Panel ID="Pnl_data" runat="server" Visible="false" Style="width: 100%" ScrollBars="Vertical">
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
