<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Login_role.aspx.vb" Inherits="CMScholarship.Login_role" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
 <table id="Table1" style="width: 100%; text-align: center;">
        
        <tr>
            <td style="text-align: center;">
                <table style="width: 100%; background-color: White; text-align: center;">
                    <tr>
                        <td>
                            <asp:Label ID="lblTitle" runat="server" CssClass="labelTitle" Text=" :: LOGIN ROLE :: "></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%; text-align: center;">
                            <!-- DESIGN WILL GOES HERE -->
                            <table style="width: 100%; height: 300px; text-align: center;">
                                <tr>
                                    <td style="vertical-align: middle;">
                                        <fieldset class="fieldset" style="width: 70%">
                                            <legend class="Legend">-: SELECT YOUR ROLE IN APPLICATION :- </legend>
                                            <table style="width: 90%;">
                                                <tr>
                                                    <td style="width: 30%; text-align: left;">
                                                        <asp:Label ID="lblRole" runat="server" Text="Select Role in Application:"></asp:Label>
                                                    </td>
                                                    <td style="width: 70%; text-align: left;">
                                                        <asp:DropDownList ID="ddlRoleOffice" CssClass="defInput" runat="server" ToolTip="Select appropriate application role.">
                                                            <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlRoleOffice"
                                                            ErrorMessage=" Select Your Role in Application" ValidationGroup="Submit" InitialValue="0">*</asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%; text-align: right;">
                                                        <asp:Button ID="btnLogin" runat="server" Text="Submit" CssClass="MainBtn" ValidationGroup="Submit" />
                                                    </td>
                                                    <td style="width: 70%; text-align: right;">
                                                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="MainBtn" CausesValidation="False">
                                                        </asp:Button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:ValidationSummary ID="VSGO" runat="server" ValidationGroup="Submit" ShowMessageBox="True"
                    ShowSummary="False" />
            </td>
        </tr>
        
    </table>
</asp:Content>
