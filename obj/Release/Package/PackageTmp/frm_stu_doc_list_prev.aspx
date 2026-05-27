<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="frm_stu_doc_list_prev.aspx.vb" Inherits="CMScholarship.frm_stu_doc_list_prev" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/scroll.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style16 {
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
                        <%-- background-color : #561420"--%>
                        <tr valign="middle">
                            <td align="left" valign="middle">&nbsp;
                                <%--<asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx?p=2">Renewal Application</asp:HyperLink>--%>
                                <%--<asp:LinkButton ID="lb_ren" runat="server" Font-Bold="True" ForeColor="#5D2832" >Renewal of old application</asp:LinkButton>--%>
                                <%--  <asp:Button ID="btn_ren" runat="server" Text="Renewal of old application" Height="25px"
                                    Back-Color="F6F0ED" Font-Bold="True" ForeColor="#5D2832"/>--%>
                            </td>
                            <td align="right" valign="middle">
                                <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/frm_stu_notice.aspx">Back</asp:HyperLink>&nbsp;
                                <%--<asp:LinkButton ID="lb_reg" runat="server" Font-Bold="True" ForeColor="#5D2832" >New Registration / Login</asp:LinkButton>--%>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="100%">
                    <table id="Table4" runat="server" cellpadding="1" cellspacing="1" style="border: solid 1px #561420; width: 100%; background-position: 0px;">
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
                                <%-- <marquee style='border-style:none; border-color: #561420; border-width: 0px; font-size: large;color: "Red";' direction="up" behavior="scroll"
                             scrollamount='2'>--%><%--<div style="min-height: 417px; font-size: small">--%>
                                <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg'); background-position: 0px;">
                                    <%--<asp:Panel runat="server" >--%>
                                    <ul style="line-height: 20px;">

                                        <%--   <li><a id="A4" href="~/Frm_stu_off.aspx" target="_self" runat="server" style="border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;"> વર્ષ ૨૦૧૫-૧૬ મા પ્રવેશ મેળવેલ વિદ્યાર્થીઑ પાસેથી ઓફ-લાઈન અરજી મંગાવવા બાબત.<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a>--%>

                                        <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%></li>
                  <%--                       <li><a id="A2" href="~/Frm_stu_off.aspx" target="_self" runat="server"  style="border-style: none; border-color: inherit; border-width: 0px; font-size: large;">For eligible students due to death of main earning member of the family<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a>

                                                                  </a></li>       --%>               
                                                                              <li>


                                                                                  <a style="text-decoration: none; color: #5D2832;">List of documents formats </a>
                                            <ul style="padding: 0px 0px 0px 20px; margin: 0px 0px 0px 20px; list-style-type: circle; text-decoration: none; color: #5D2832; top: 0px; clip: rect(0px, auto, auto, auto);">
                                                   <li><a href="Noticeboard/Income_Certificate.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Income Certificate
                                        </a></li>
                                                                             <%--         <li><a href="Noticeboard/Self Declaration 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Format of Self declaration form 2018-19
                                        </a></li>--%>
                                                         <%-- <li><a href="Noticeboard/Certificate from Institute for New Student 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Certificate from Institute for new student 2018-19
                                        </a></li>--%>

                                                <li><a href="Noticeboard/Renewal Certificate form Institute- Gujarati 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from Institute (Gujarati)
                                        </a>
                                                   </li>

                                                 <li><a href="Noticeboard/Renewal Certificate form Institute- English 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from institute (English)
                                        </a>
                                                   </li>
                                                  <li><a href="Noticeboard/Self Declaration for Non IT Returns 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Self declaration for Non IT Returns </a></li>

                                            
                                        </li>
                                         <%--  <li><a href="Noticeboard/Advertisement for year 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Advertisement for year 2018-19. </a></li>

                                                      </li>
                                           <li><a href="Noticeboard/Instructions to Student 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Instructions to Students 2018-19. </a></li>
                                            </ul>
                                        </li>--%>

                                        <%--   <a href="Noticeboard/Instructions to Students.pdf" target="_newtab" style="text-decoration: none;
                                                color: #5D2832;">
                                                <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>--%>
                                        <%--                                            <li>
                                                <a href="Noticeboard/Advertisement.pdf" target="_newtab" style="text-decoration: none;
                                                    color: #5D2832;"> Advertisement(Gujarati)</a>
                                            </li>--%>
                                        <%--          <li>
                                                <a href="Noticeboard/MYSY.pdf" target="_newtab" style="text-decoration: none; color: #5D2832;">
                                                     New Notification</a>
                                            </li>--%>
                                        <%--    <li><a href="Noticeboard/MYSY Ayurved Stream Totally Rejected List.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">MYSY- Ayurved Stream Totally Rejected
                                            List</a> <a href="Noticeboard/Instructions to Students.pdf" target="_newtab" style="text-decoration: none;
                                                color: #5D2832;">
                                                <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>--%>
                                        <%--      <li><a id="A1" href="~/Frm_stu_rej.aspx" target="_self" runat="server" style="text-decoration: none;
                                            color: #5D2832;">Higher Education- MYSY Pending Rejected Application List (Missing
                                            Documents) & Totally Rejected Application List.--%>
                                        <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%><%--</a><br />--%>
                                        <%--  </li>--%>

                                        <%--    <li>
                                            <a href="Noticeboard/Totally Rejected Higher(year-2015-16).pdf" target="_newtab"
                                                style="text-decoration: none; color: #5D2832;">MYSY totally rejected list - Higher Education(Admission Year-2015-16)<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a>

                                        </li>--%>

                                        <%--  <li><a id="A3" href="~/Frm_stu_tot_rej.aspx" target="_self" runat="server" style="text-decoration: none; color: #5D2832;">MYSY totally rejected list - Ayurved,Homoeopathy, Medical and Agricultural Education
                                        </a>
                                          </a></li>--%>
                                        <%--  <li><a id="A2" href="~/Frm_stu_tot_rej_tech.aspx" target="_self" runat="server" style="text-decoration: none; color: #5D2832;">Technical Education - MYSY pending-rejected application list</a>
                                            <a href="Noticeboard/Instructions to Students.pdf" target="_newtab" style="text-decoration: none; color: #5D2832;">
                                               </a></li>--%>









                                           </div>
                                <%--   </asp:Panel>--%>
                                
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                    <%--  <table width="100%">
            <tr>
            
             <td align="right" valign="bottom" width="100%">
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/vivek_png.png" Width="500px" />
                    
            
            </td>
            
            </tr>
            
            </table>--%>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
