<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master" CodeBehind="frm_stu_gr.aspx.vb" Inherits="CMScholarship.frm_stu_gr" %>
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
                        <%-- background-color : #561420"--%>
                        <tr valign="middle">
                            <td align="left" valign="middle">
                                &nbsp;
                               <%-- <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Stu_Login.aspx?p=2">Renewal Application</asp:HyperLink>--%>
                                <%--<asp:LinkButton ID="lb_ren" runat="server" Font-Bold="True" ForeColor="#5D2832" >Renewal of old application</asp:LinkButton>--%>
                                <%--  <asp:Button ID="btn_ren" runat="server" Text="Renewal of old application" Height="25px"
                                    Back-Color="F6F0ED" Font-Bold="True" ForeColor="#5D2832"/>--%>
                            </td>
                            <td align="right" valign="middle">
                               <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" 
                            ForeColor="#5D2832" NavigateUrl="~/frm_stu_notice.aspx">Back</asp:HyperLink>&nbsp;
                                <%--<asp:LinkButton ID="lb_reg" runat="server" Font-Bold="True" ForeColor="#5D2832" >New Registration / Login</asp:LinkButton>--%>
                            </td>
                        </tr>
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
                                <%-- <marquee style='border-style:none; border-color: #561420; border-width: 0px; font-size: large;color: "Red";' direction="up" behavior="scroll"
                             scrollamount='2'>--%><%--<div style="min-height: 417px; font-size: small">--%>
                                <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg');
                                    background-position: 0px;">
                                    <%--<asp:Panel runat="server" >--%>
                                    <ul style="line-height: 20px;">
                                           <li><a href="Noticeboard/MYSY-EDU-GR-07-10-15.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana</a> </li>
                                        <%--<li>
                                            <a href="Noticeboard/DBT GAD Circular dated 09-05-2016.pdf" target="_newtab" style="text-decoration: none;
                                                color: #5D2832;"> GAD Circular Dated:09/05/2016 regarding Direct Benefit transfer(DBT)
                                                <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>--%>
                                        <li><a href="Noticeboard/MYSY Education Department GR dated 04-06-2016.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">MYSY - EDU. DEPT.GR. Dated:04/06/2016
                                            regarding Income and Percentile Norms Relaxation
                                            <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%></a>
                                        </li>
                                        <li><a href="Noticeboard/D2D_GR.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana for D2D students<%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" />--%></a> </li>
                                        <li><a href="Noticeboard/29dec_gr.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana for Children of Martyr<%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" />--%></a> </li>
                                                 <li><a href="Noticeboard/MYSY_GR_15_07_2017.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana Dated:15/07/2017</a> </li>
                                                          <li><a href="Noticeboard/MYSY_GR_19_07_2017.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana Dated:19/07/2017</a> </li>
                                         <li><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana Dated:23/04/2018<%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" />--%></a> </li>
                                              <li><a href="Noticeboard/MYSY_GR_03082018.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana Dated:03/08/2018</a> </li>
                                                     <li><a href="Noticeboard/MYSY_GR_30052019.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Education Department Resolution for Mukhyamantri Yuva Swavalamban
                                            Yojana Dated:30/05/2019</a> </li>
                                                 <li><a href="Noticeboard/MYSY_Rs20_lakh bond_GR.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Health and Family Welfare Department Resolution For Rs. 20 Lakh Bond Dated: 14/08/2019<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                                      <li><a href="Noticeboard/MYSY GR 15_09_2020FORCORONAWARRIORS.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">MYSY GR for Corona Warriors dated: 15/09/2020 
                                        </a></li>
                                         <li><a href="Noticeboard/New Government Resolution of Education department date - 28102022 (1).pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">MYSY GR 28_10_2022 FOR ITR<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /> 
                                        </a></li>
                                                  
                                                  
                                                   <li><a href="Noticeboard/Important_instructions_other_scholarship.pdf"" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Important Instructions for Universities & Colleges regarding MYSY and other scholarship
                                        </a></li>

                                            <li><a href="Noticeboard/General Administration Department Resolution For Self-Declaration process Dated 25122021.pdf" target="_newtab" style="text-decoration: none;
                                color: #5D2832;">General Administration Department Resolution For Self-Declaration process Dated: 25/12/2021</a><img alt="" src="image/nunew_e0.gif"
                                        style="height: 10px; width: 20px; vertical-align: middle" /></a></li>

                                    </ul>
                                    <p>
                                        &nbsp;</p>
                                
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                    <ul style="line-height: 20px;">
     <%--                                   <li valign="bottom">
                                            <marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large;
                                                color: "Red";' behavior="scroll" scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />Registration for Year 2017-18 will start from July/August.</marquee>
                                        </li>--%>
                                        <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />--%><%--</a>
                                            </div>--%>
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
