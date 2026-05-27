<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="frm_stu_status.aspx.vb" Inherits="CMScholarship.frm_stu_status" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" width="100">
    <style type="text/css">
        .style16
        {
            width: 193px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server" width="100"
    height="500px">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" AutoPostBack="True"
            Width="100%" BackColor="#F6F0ED" Height="500px">
            <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1" Width="500">
                <HeaderTemplate>
                    Details</HeaderTemplate>
                <ContentTemplate>
                    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
                        <ContentTemplate>
                            <fieldset style="width: 90%">
                                <legend>-: Student Application Latest Details:- </legend>
                                <table style="width: 900px">
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold" width="35%">
                                            Latest Applicaion type:
                                        </td>
                                        <td class="style23">
                                            <asp:Label ID="lbl_apptype" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Student Name:
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_stuname" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Seat/ Enrollment Number:
                                        </td>
                                        <td class="style21">
                                            <asp:Label ID="lbl_hscseat" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Scholarship year:
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_schyear" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Department:
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_dep" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Help Center:
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_help" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator:
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_co" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <%--       <tr>
                                            <td align="left" style="color: #561420; font-weight: bold">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator Mobile:
                                            </td>
                                            <td class="style16">
                                                <asp:Label ID="lbl_mobile" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                            </td>
                                        </tr>--%>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Application locked by student?
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_locked" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Application verified by &amp; submitted at help center?
                                        </td>
                                        <td class="style17">
                                            <asp:Label ID="lbl_dockverlocked" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                          <%--          <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Application received at KCG?
                                        </td>
                                        <td class="style29">
                                            <asp:Label ID="lbl_kcg_rec" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Application sanctioned by commissionerate?
                                        </td>
                                        <td class="style17">
                                            <asp:Label ID="lbl_pen_reg" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr runat="server" id="rw_pen_reg" visible="false">
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label1" runat="server" Text="Reason"></asp:Label>
                                        </td>
                                        <td class="style16">
                                            <asp:Label ID="lbl_reas" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr runat="server" id="rw_remarks" visible="false">
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label3" runat="server" Text="Remarks"></asp:Label>
                                        </td>
                                        <td class="style17">
                                            <asp:Label ID="lbl_remarks" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Phase info
                                        </td>
                                        <td class="style17">
                                            <asp:Label ID="lbl_phase" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false" id="rw_sa">
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            Sahay disbursed to student?
                                        </td>
                                        <td class="style18">
                                            <asp:Label ID="lbl_sahay_disburshed" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="color: #561420; font-weight: bold">
                                            &nbsp;
                                        </td>
                                        <td class="style18">
                                            <asp:Button ID="btn_back" runat="server" BackColor="#561420" BorderColor="#561420"
                                                Font-Bold="True" ForeColor="White" Style="text-align: center; height: 31px;"
                                                Text="Back" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </ContentTemplate>
            </asp:TabPanel>
        </asp:TabContainer>
    </div>
</asp:Content>
