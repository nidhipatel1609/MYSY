<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Frm_stu_block.aspx.vb" Inherits="CMScholarship.Frm_stu_block" ViewStateEncryptionMode ="Always" EnableViewStateMac ="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style16
        {
            width: 25%;
            height: 38px;
        }
        .style17
        {
            width: 6%;
        }
        .style18
        {
            width: 6%;
            height: 6px;
        }
        .style19
        {
            width: 25%;
            height: 6px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


 <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="color: #5D2832;" class="style18">
                        Studentid
                    </td>
                    <td style="width: 25%;">
                        <asp:TextBox ID="txt_stu" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rqfv_stuid" runat="server" 
                            ControlToValidate="txt_stu" ErrorMessage="* Required" Font-Bold="True" 
                            ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                  <tr>
                    <td align="right" style="color: #5D2832;" class="style18"  >
                        Reason to block
                    </td>
                    <td class="style19" valign="middle">
                        <asp:TextBox ID="txt_det" runat="server" Height="34px" TextMode="MultiLine" 
                            Width="509px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rqfv_studet" runat="server" 
                            ControlToValidate="txt_det" ErrorMessage="* Required" Font-Bold="True" 
                            ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td align="right" class="style17">
                        &nbsp;</td>
                    <td class="style16">
                        <asp:Button ID="Button1" runat="server" Text="Insert" ForeColor="White" 
                            BackColor="#5D2832"/>
                    </td>
                </tr>

            </table>
          
        </fieldset>
    </asp:Panel>


</asp:Content>
