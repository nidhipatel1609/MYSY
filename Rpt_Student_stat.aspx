<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_Student_stat.aspx.vb" Inherits="CMScholarship.Rpt_Student_stat" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 122px;
        }
        .style17
        {
            width: 138px;
        }
        .style18
        {
            width: 122px;
            height: 19px;
        }
        .style19
        {
            width: 138px;
            height: 19px;
        }
        .style20
        {
            width: 122px;
            height: 29px;
        }
        .style21
        {
            width: 138px;
            height: 29px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_data" runat="server" ScrollBars="Auto" Height="500px" Width="900px">
        <fieldset style="width: 90%">
            <legend>-:Show Data:-</legend>
            <%--<meta http-equiv="refresh" content="60" />--%>
            <table>
                <tr>
                    <td class="style18">
                        Select department:
                    </td>
                    <td class="style19">
                        <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" Width="203px">
                        </asp:DropDownList>
                    </td>
                    <td class="style16">
                        Pending/Rejected:
                    </td>
                    <td class="style17">
                        <asp:DropDownList ID="ddl_stat" runat="server" AutoPostBack="True" Width="203px">
                            <asp:ListItem Text="Pending" Value="1" Selected="true"> </asp:ListItem>
                            <asp:ListItem Text="Rejected" Value="2"> </asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style20">
                        Application type:
                    </td>
                    <td class="style21">
                        <asp:DropDownList ID="ddl_apptype" runat="server" AutoPostBack="True" Width="203px">
                            <asp:ListItem Selected="True" Text="All" Value="0011"></asp:ListItem>
                            <asp:ListItem  Text="Fresh Application" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Renewal Application" Value="1"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="style20">
                        Application Year:
                    </td>
                    <td class="style21">
                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True" Width="203px">
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>

                        From date:
                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TextBox1"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>

                    </td>


                     <td>

                        End date:
                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="TextBox2"
                        Format="dd/MM/yyyy">
                    </asp:CalendarExtender>

                    </td>
                </tr>
                <%--
                <tr>
                    <td class="style16">
                        Select Reason:</td>
                    <td class="style17">
                        <asp:DropDownList ID="ddl_reason" runat="server" AutoPostBack="True" 
                            Height="39px" Width="600px">
                        </asp:DropDownList>
                    </td>
                </tr>--%>
                <tr>
                    <td class="style20">
                        &nbsp;
                    </td>
                    <td class="style21">
                        &nbsp;
                    </td>
                    <td class="style20">
                        <asp:Button ID="btn_save" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                            Text="Report" />
                    </td>
                    <td class="style21">
                        &nbsp;
                    </td>
                </tr>
            </table>
            <br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Font-Names="Verdana"
                Font-Size="8pt" WaitMessageFont-Size="14pt" InteractiveDeviceInfos="(Collection)"
                WaitMessageFont-Names="Verdana" Height="100%" Visible="false">
                <LocalReport ReportPath="Rpt_Total_Application.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="Total_Application" />
                        <rsweb:ReportDataSource DataSourceId="Y_summary_Application" Name="DS_Applcation_summary" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
            <%--<asp:Label ID="lbl_count" runat="server"
                Width="200px" ForeColor="#CC3300" style="font-weight: 700"></asp:Label>--%>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.total_Appli_countTableAdapters.Y_Bank_infoDeleteTableAdapter">
            </asp:ObjectDataSource>
        </fieldset>
    </asp:Panel>
</asp:Content>
