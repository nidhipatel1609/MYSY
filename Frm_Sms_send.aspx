<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Sms_send.aspx.vb" Inherits="CMScholarship.Frm_Sms_send" ViewStateEncryptionMode ="Always" EnableViewStateMac ="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 <script type="text/javascript">
 function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode = 46 && charCode > 31 && charCode != 44
            && (charCode < 48 || charCode > 57)) {
                alert("Only ,(comma) allowed between two number.");    
                return false;
            }

            return true;
           
        }
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Pnl_login" runat="server" Width="100%">
        <fieldset style="width: 90%">
            <legend>-:Send SMS :-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        SMS Send Type
                    </td>
                    <td align="left">
                        <asp:RadioButtonList ID="rbl_sms" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                            <asp:ListItem Value="S" Selected="True">Manually</asp:ListItem>
                            <asp:ListItem Value="M">Auto</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr id="action" visible="false">
                    <td align="right" style="width: 25%;">
                        Select Action
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="ddl_action" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 25%;">
                        Mobile No.
                    </td>
                    <td>
                        <asp:TextBox ID="txt_mob" runat="server" Height="66px" Width="305px" onkeypress="return isNumberKey(event)"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 25%;">
                        Text Message
                    </td>
                    <td style="width: 25%;">
                        <asp:TextBox ID="txt_Msg" runat="server" TextMode="MultiLine" Height="95px" Width="308px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btn_send" runat="server" Text="Send SMS" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
