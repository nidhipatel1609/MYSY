<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master" CodeBehind="frm_it_docs.aspx.vb" Inherits="CMScholarship.frm_it_docs" %>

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
          
                            </td>
                        </tr>
                        <tr valign="top">
                            <td width="100%">
                     
                           <%--     <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg'); background-position: 0px;">
                                  
                                    <ul style="line-height: 20px;">

                                           
                                                                              <li>


                                                                                  <a style="text-decoration: none; color: #5D2832;">List of documents formats </a>
                                            <ul style="padding: 0px 0px 0px 20px; margin: 0px 0px 0px 20px; list-style-type: circle; text-decoration: none; color: #5D2832; top: 0px; clip: rect(0px, auto, auto, auto);">
                                                   <li><a href="Noticeboard/Income_Certificate1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Income Certificate
                                        </a></li>
                                                                                      <li><a href="Noticeboard/Format of Self declaration form 1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Format of Self declaration form 2020-21
                                        </a></li>
                                                          <li><a href="Noticeboard/Certificate from Institute for new student 1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Certificate from Institute for new student 2020-21
                                        </a></li>

                                                <li><a href="Noticeboard/Renewal certificate from Institute Gujarati1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from Institute (Gujarati)
                                        </a>
                                                   </li>

                                                 <li><a href="Noticeboard/Renewal certificate from institute English 1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from institute (English)
                                        </a>
                                                   </li>
                                                  <li><a href="Noticeboard/Self declaration for Non IT Returns1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Self declaration for Non IT Returns </a></li>



                                                    
                                           <li><a href="Noticeboard/Instructions to Student1920.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Instructions to Students 2020-21. </a></li>
                                              </li>

                                            </ul>
                                  
                                           </div>--%>

                                                <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg'); background-position: 0px;">
                                  
                                    <ul style="line-height: 20px;">

                                           
                                                                              <li>


                                                                                  <a style="text-decoration: none; color: #5D2832;">These formats are for reference purpose only</a>
                                            <ul style="padding: 0px 0px 0px 20px; margin: 0px 0px 0px 20px; list-style-type: circle; text-decoration: none; color: #5D2832; top: 0px; clip: rect(0px, auto, auto, auto);">
                                                 
                                                  <li><a href="Noticeboard/ITR ACKNOWLEDGEMENT FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR Acknowledgement Format 
                                        </a></li>
                                                 
                                                  <li><a href="Noticeboard/ITR-1 (SAHAJ) FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-1 (SAHAJ) Form Format 
                                        </a></li>
                                                 
                                                  <li><a href="Noticeboard/ITR-2 FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-2 Form Format 
                                        </a></li>
                                                                                      <li><a href="Noticeboard/ITR-3 FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-3 Form Format
                                        </a></li>
                                                          <li><a href="Noticeboard/ITR-4 (SUGAM) FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-4 (SUGAM) Form Format
                                        </a></li>
                                              

                                                <%--<li><a href="Noticeboard/ITR-5 FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-5 Form Format
                                        </a>
                                                   </li>

                                                 <li><a href="Noticeboard/ITR-6 FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-6 Form Format 
                                        </a>
                                                   </li>
                                                  <li><a href="Noticeboard/ITR-7 FORM FORMAT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">ITR-7 Form Format  </a></li>

--%>

                                                    
                                    

                                            </ul>
                                  
                                           </div>

                             
                                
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
