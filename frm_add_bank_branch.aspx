<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_add_bank_branch.aspx.vb" Inherits="CMScholarship.frm_add_bank_branch"
    EnableViewStateMac="true" ViewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
            <ContentTemplate>
                <fieldset style="width: 90%">
                    <legend>-: Bank Details:- </legend>
                    <table width="100%" runat="server" id="studetal" visible="true" cellspacing="7" cellpadding="2">
                            <tr>
                            <td class="style16">
                                Bank IFS Code
                            </td>
                            <td>
                                <asp:TextBox ID="txt_ifsc" runat="server" Width="428px"></asp:TextBox>
                                <asp:Button ID="btn_search" runat="server" BackColor="#561420" BorderColor="#561420"
                                    Font-Bold="True" ForeColor="White" Style="text-align: center" Text="Search" />
                            </td>
                        </tr>
                        
                        <tr>
                            <td class="style16">
                                Bank name
                            </td>
                            <td>
                                <asp:DropDownList ID="ddl_bank" runat="server" Width="432px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    
                        <tr>
                            <td class="style16">
                                MICR code
                            </td>
                            <td>
                                <asp:TextBox ID="txt_micr" runat="server" Width="427px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style16">
                                Bank branch name
                            </td>
                            <td>
                                <asp:TextBox ID="txt_branch" runat="server" Width="427px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style16" valign="top">
                                Bank branch address
                            </td>
                            <td>
                                <asp:TextBox ID="txt_address" runat="server" Height="45px" TextMode="MultiLine" Width="426px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style16">
                                Bank contact
                            </td>
                            <td>
                                <asp:TextBox ID="txt_contact" runat="server" Width="425px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style16">
                                Bank state
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbl_state" runat="server" RepeatDirection="Horizontal" Width="244px"
                                    AutoPostBack="True">
                                    <asp:ListItem Selected="True" Value="0">Gujarat</asp:ListItem>
                                    <asp:ListItem Value="1">Out of Gujarat</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                       
                         <tr>
                            <td class="style16">
                                Bank state name
                            </td>
                            <td>
                                <asp:DropDownList ID="DDLState" runat="server" Width="224px" Enabled="False">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_state" runat="server" Width="140px" Visible="False"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="rw_state" runat="server" visible="false">
                            <td class="style17">
                                Bank state code
                            </td>
                            <td class="style18">
                                <asp:TextBox ID="txt_statecode" runat="server" Width="141px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style16">
                                Bank district name
                            </td>
                            <td>
                                <asp:DropDownList ID="DDLDistrict" runat="server" Width="223px" 
                                    AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_district" runat="server" Width="141px" Visible="False"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="rw_district" runat="server" visible="false">
                            <td class="style17">
                                Bank district code
                            </td>
                            <td class="style18">
                                <asp:TextBox ID="txt_distcode" runat="server" Width="141px"></asp:TextBox>
                            </td>
                        </tr>
                        
                        <tr>
                            <td class="style17">
                                Bank city/village name
                            </td>
                            <td class="style18">
                                <asp:TextBox ID="txt_city" runat="server" Width="141px"></asp:TextBox>
                            </td>
                        </tr>
                       
                        <tr>
                            <td align="right" class="style16">
                                <asp:Button ID="btn_save" runat="server" Text="Insert" BackColor="#561420" BorderColor="#561420"
                                    Font-Bold="True" ForeColor="White" Style="text-align: center" />
                            </td>
                            <td align="left">
                                <asp:Button ID="Button2" runat="server" Text="Cancel" BackColor="#561420" BorderColor="#561420"
                                    Font-Bold="True" ForeColor="White" Style="text-align: center" />
                            </td>
                        </tr>
                       
                    </table>
                </fieldset>
            </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
