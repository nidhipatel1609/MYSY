<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/delay.Master" CodeBehind="Frm_unlock_bystu_del.aspx.vb" Inherits="CMScholarship.Frm_unlock_bystu_del" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            height: 23px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="divStudentDetails" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Candidate Details :-</legend>
            <table align="center" class="Login" width="100%">
                              <tr>
                    <td colspan="4">
                        <asp:Label ID="Label1" runat="server" Text="આપની અરજી અનલોક કરવાથી તમે અપલોડ કરેલ તમામ ડોક્યુમેન્ટ રીમુવડ થઈ જશે અને અરજી હેલ્પસેન્ટર ખાતે વેરીફાય થઈ શકશે નહી. તેથી અનલોક કર્યા બાદ જરૂરી સુધારો કરી  અરજી લોક કરવી ફરજીયાત છે. એકવખત હેલ્પસેન્ટર પર વેરીફાય કરાવી અરજી લોક થઈ ગયા બાદ કોઈપણ હાલમાં અરજી અનલોક થઈ શકશે નહી." Font-Bold="True" Font-Italic="False" Font-Size="Large" ForeColor="Red"></asp:Label>
                        
                    </td>
                </tr>
                   <tr>
                    <td colspan="4">
                        
                        <asp:Label ID="Label4" runat="server" 
                            Text="Unlocking your application will remove all the documents you have uploaded and cannot be verified at help Centre.  Once the application has been locked out by helpcentre, no one will be able to unlock the application at any time." 
                            Font-Bold="True" Font-Italic="False" Font-Size="Large" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                        Name
                    </td>
                    <td width="55%">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lblCategory" runat="server" Text="Category"></asp:Label>
                    </td>
                    <td width="15%">
                        <asp:Label ID="lbl_cat" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Martyr/Disable
                    </td>
                    <td>
                        <asp:Label ID="lbl_maryr" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_gen" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                   <%-- <td align="left">
                        Differently Abled(PH)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_ph" runat="server"></asp:Label>
                    </td>--%>
                    <td align="left">
                        <asp:Label ID="lblStuDOB" runat="server" Text="Date of Birth"></asp:Label>
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_dob" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style16">
                        Percentage
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_per" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                  <%--  <td align="left" class="style16">
                        School&nbsp; Taluka
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_sch_loc" runat="server" Text="Label"></asp:Label>
                    </td>--%>
                    
                </tr>
                <tr>
                    <td align="left" class="style1">
                        Admitted Institute
                    </td>
                    <td class="style1">
                        <asp:Label ID="lbl_inst" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" class="style1">
                        Percentile
                    </td>
                    <td class="style1">
                        <asp:Label ID="lbl_pertile" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Course
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_course" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left" width="20%">
                        Yearly Total&nbsp; Fee(Rs.)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Help Center Verified</td>
                    <td class="td-data">
                        <asp:Label ID="lbl_verify" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td align="left">
                        Yearly Tuition Fee(Rs.)
                    </td>
                    <td class="td-data">
                        <asp:Label ID="lbl_yrly_tution" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style16">
                        Renewal
                        Application<strong> </strong>Print Id
                    </td>
                    <td class="style16">
                        <asp:Label ID="lbl_printid" runat="server"></asp:Label>
                    </td>
                    <td align="left" class="style16">
                        Saving Account No
                    </td>
                    <td class="style17">
                        <asp:Label ID="lbl_acno" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                 <tr>
                    <td>
                        Email Id</td>
                    <td>
                        <asp:Label ID="lbl_email" runat="server"></asp:Label>
                    </td>
                    <td align="left">
                        Mobile no</td>
                    <td class="td-data">
                        <asp:Label ID="lbl_mob" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr  runat="server" id="stu_un" visible="false">
                    <td colspan="4" valign="middle">
                        <strong>Remarks For Unlock</strong>
                        <asp:TextBox ID="txt_remark" runat="server" Width="640px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <asp:Button ID="btn_unlock" runat="server" Text="Unlock"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>

</asp:Content>
