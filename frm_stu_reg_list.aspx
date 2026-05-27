<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="frm_stu_reg_list.aspx.vb" Inherits="CMScholarship.frm_stu_reg_list" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style16
        {
            height: 17px;
            width: 58%;
        }
        .style17
        {
            width: 58%;
        }
        .style18
        {
            width: 50%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <table width="100%">
            <tr align="right">
                <td>
                    <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#5D2832"
                        NavigateUrl="~/frm_stu_notice.aspx">Back</asp:HyperLink>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="Table4" runat="server" class="login_middel_main" cellpadding="2" cellspacing="2"
                        style="border: solid 1px #561420; width: 100%; background-position: 0px;">
                        <tr>
                            <td id="Td3" align="center" style="color: #ffffff; background-color: #561420" class="style16"
                                colspan="2">
                                <asp:Label ID="Label3" runat="server" Width="100%">Notice Board</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            
                                    <td valign="middle">
                                        Scholarship Year:
                                        <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                                        <asp:ListItem Text ="2016" Value=2016></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                
                        </tr>
                        <tr>
                            <td valign="top" class="style18">
                                <ul style="line-height: 20px;">
                                    <li>Technical (Degree)
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_tec_deg_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_tec_deg_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        
                                                       
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_tec_deg_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_tec_deg_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                            <td valign="top" class="style17">
                                <ul style="line-height: 20px;">
                                    <li>Technical (Diploma)
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_tec_dip_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_tec_dip_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_tec_dip_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_tec_dip_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" class="style18">
                                <ul style="line-height: 20px;">
                                    <li>Medical
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_med_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_med_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_med_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_med_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                            <td valign="top" class="style17">
                                <ul style="line-height: 20px;">
                                    <li>Higher
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_high_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_high_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_high_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_high_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" class="style18">
                                <ul style="line-height: 20px;">
                                    <li>Agriculture
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_agr_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_agr_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_agr_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_agr_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                            <td valign="top" class="style17">
                                <ul style="line-height: 20px;">
                                    <li>Veterinary
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_vet_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_vet_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_vet_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_vet_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" class="style18">
                                <ul style="line-height: 20px;">
                                    <li>Ayurved
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_ayu_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_ayu_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_ayu_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_ayu_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                            <td valign="top" class="style17">
                                <ul style="line-height: 20px;">
                                    <li>Nursing
                                        <ul>
                                            <li>List Of Students of Pending Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_nur_pen_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_nur_pen_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                        <ul>
                                            <li>List Of Students of Totally Rejected Application
                                                <ul>
                                                    <li><asp:LinkButton ID="lb_nur_rej_fresh" runat="server" Font-Bold="True" ForeColor="#5D2832">Fresh Application</asp:LinkButton>
                                                        </li>
                                                    <li><asp:LinkButton ID="lb_nur_rej_ren" runat="server" Font-Bold="True" ForeColor="#5D2832">Renewal Application</asp:LinkButton>
                                                        </li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
