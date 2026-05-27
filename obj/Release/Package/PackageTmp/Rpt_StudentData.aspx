<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Rpt_StudentData.aspx.vb" Inherits="CMScholarship.Rpt_StudentData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ register assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
        namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset style="width: 90%">
        <legend>-:Show Data:-</legend>
        <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="center"
            width="90%">
            <tr>
                <td align="right" style="width: 25%;">
                    Board
                </td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                        ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                </td>
                <td align="right">
                    &nbsp;HSC&nbsp; Stream
                </td>
                <td align="left">
                    <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                        TextAlign="Left">
                        <asp:ListItem Value="1">Science</asp:ListItem>
                        <asp:ListItem Value="2">General</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td align="right" style="width: 25%;">
                    Passing Year
                </td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                        ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                </td>
                <td align="right">
                    HSC Seat No
                </td>
                <td align="left">
                    <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                        ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right" id="std" visible="false">
                    Standard
                </td>
                <td id="std1" visible="false">
                    <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                        <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                        <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <asp:Button ID="btn_show" runat="server" Text="Show" />
                </td>
            </tr>
        </table>
        &nbsp;&nbsp;&nbsp;
    </fieldset>
    <asp:Panel ID="Pnl_data" runat="server" Visible="false" Width="90%">
        <fieldset style="width: 90%">
            <legend>-:Show Data:-</legend>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="101%" Font-Names="Verdana"
                Font-Size="8pt" WaitMessageFont-Size="14pt" InteractiveDeviceInfos="(Collection)"
                WaitMessageFont-Names="Verdana" Height="318px">
                <LocalReport ReportPath="Rpt_Studentdata.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DS_StudentData" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.studentdataTableAdapters.Y_Rpt_StudentdataTableAdapter">
            </asp:ObjectDataSource>
        </fieldset>
    </asp:Panel>
</asp:Content>
