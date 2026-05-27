<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/delay.Master"
    CodeBehind="Frm_Del_notice.aspx.vb" Inherits="CMScholarship.Frm_Del_notice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/scroll.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16
        {
            height: 17px;
            width: 58%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <table width="100%" cellpadding="0" cellspacing="0">
            <tr style="height: 5px">
                <td>
                    <table width="100%" style="height: 25px;" cellpadding="0" cellspacing="0">
                        <tr valign="middle">
                        <%--    <td align="left" valign="middle">
                                &nbsp;
                                <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Del_Login.aspx?p=3">Renewal Application for delayed students</asp:HyperLink>
                            </td>--%>
                            <%--         <td align="right" valign="middle">
                                <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx?p=1">New Application</asp:HyperLink>&nbsp;
                               
                            </td>--%>
                            <%--         <td align="left" valign="middle">&nbsp;
                                <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login_ren.aspx">Renewal Application</asp:HyperLink>
                               
                            </td>
                            <td align="right" valign="middle">
                                <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx">New Application</asp:HyperLink>&nbsp;
                               
                            </td>--%>
                        </tr>
                        <%--                        <tr valign="middle">
                            <td align="left" valign="middle">&nbsp;
                                <asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx?p=2">Renewal Application</asp:HyperLink>
                               
                            </td>
                            <td align="right" valign="middle">
                                <asp:HyperLink ID="HyperLink4" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx?p=3">Forgot Password</asp:HyperLink>&nbsp;
                               
                            </td>
                        </tr>--%>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="100%">
                    <table id="Table4" runat="server" cellpadding="1" cellspacing="1" style="border: solid 1px #561420;
                        width: 100%; background-position: 0px;">
                        <tr>
                            <td id="Td3" align="center" style="color: #ffffff; background-color: #561420" class="style16"
                                colspan="2">
                                <asp:Label ID="Label3" runat="server" Width="100%">Notice Board</asp:Label>
                                <%-- <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" 
                            ForeColor="White" NavigateUrl="~/Frm_Stu_Login.aspx">Login</asp:HyperLink>   --%>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td width="100%">
                                <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg');
                                    background-position: 0px;">
                                    <ul style="line-height: 20px;">
                                      <%--  <li style="line-height: 40px;">--%>
                                            <asp:HyperLink ID="HyperLink4" runat="server" Font-Bold="True" ForeColor="#561420"
                                                Font-Size="X-Large" style="line-height: 40px;" >   મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના શૈક્ષણિક વર્ષ ૨૦૨૫-૨૬ માટે રીન્યુઅલ સહાયની અરજી અંગે વિદ્યાર્થીઓ માટે અગત્યની સુચના
</asp:HyperLink>
                                        <%--</li>--%>
                                        <li>
                                            <asp:HyperLink ID="HyperLink8" runat="server" Font-Bold="True" ForeColor="#561420">
	જે વિદ્યાર્થીઓ અભ્યાસક્રમના પ્રવેશના પ્રથમ વર્ષે શરતચૂકથી અરજી કરી ન શક્યા હોય અને તેઓ પછીનાં વર્ષે પાત્રતાનાં ધોરણો સંતોષતા હોય તો અભ્યાસક્રમના બાકીના સમયગાળા માટે યોજનાનો લાભ મેળવવા માટે "DELAYED APPLICATION" લિંક પર અરજી કરવાની રહેશે.
                                            </asp:HyperLink></li><li>
                                                <asp:HyperLink ID="HyperLink5" runat="server" Font-Bold="True" ForeColor="#561420">
	રીન્યુઅલ સહાય માટે અરજી કરવા માટે ઠરાવની પાયાની લાયકાત ધ્યાને લેવામાં આવશે. આ લિંક માત્ર "DELAYED APPLICATION" માટે શૈક્ષણિક વર્ષ ૨૦૨૫-૨૬ની માત્ર રીન્યુઅલ સહાયની અરજી માટે છે. જેથી વિદ્યાર્થીઓને અગાઉની સહાય મળવાપાત્ર રહેશે નહી.
                                                </asp:HyperLink></li><li>
                                                    <asp:HyperLink ID="HyperLink6" runat="server" Font-Bold="True" ForeColor="#561420">
	રીન્યુઅલની અરજી સાથે ઉક્ત લિંકમાં દર્શાવેલ List of Documents for Renewal Application અને તે ઉપરાંત ધો-૧૨(ડીપ્લોમાંનાં કેસમાં ધો-૧૦ અને ડી ટુ ડી કેસમાં ડીગ્રી/ પ્રોવિઝનલ સર્ટીફીકેટ)ની માર્કશીટ અને એડ્મિશન લેટર જોડવાના રેહશે.
                                                    </asp:HyperLink></li><li>
                                                        <asp:HyperLink ID="HyperLink9" runat="server" Font-Bold="True" ForeColor="#561420">
	જે વિદ્યાર્થીઓએ અગાઉ એકપણ વાર આ યોજના હેઠળ લાભ લીધેલ હોય તો તેઓએ "RENEWAL LINK" માં અરજી કરવાની રહેશે.તેઓએ "DELAYED APPLICATION" લિંક પર અરજી કરવાની રહેશે નહિ.
                                                        </asp:HyperLink></li>
                                     <li>
                                            <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Del_Login.aspx">Renewal Application for delayed students who have never applied for MYSY. .</asp:HyperLink>

                                                                    <img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></li>

                                   
                                    </ul>
                                    <p>
                                        &nbsp;</p>
                            </td>
                        </tr>
                    </table>
    </div>
    </div>
    </div>
    </div>
    </div>
    </div>
    </div>
</asp:Content>
