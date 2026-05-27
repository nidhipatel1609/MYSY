<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master" CodeBehind="frm_admin_inst.aspx.vb" Inherits="CMScholarship.frm_admin_inst" %>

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
        &nbsp;<table width="100%" cellpadding="0" cellspacing="0">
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
                        </tr>s
                        <tr valign="top">
                            <td width="100%">
                                <%-- <marquee style='border-style:none; border-color: #561420; border-width: 0px; font-size: large;color: "Red";' direction="up" behavior="scroll"
                             scrollamount='2'>--%><%--<div style="min-height: 417px; font-size: small">--%>
                                <div style="border: solid 1px #561420; width: 100%; height: 458px; background-image: url('Images/vivek_jpg2.jpg');
                                    background-position: 0px;">
                                    <%--<asp:Panel runat="server" >--%>
                                    <ul style="line-height: 20px;">
                                        <li><a href="Noticeboard/sso_user_manual.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">User Manual for HelpCenter / Institute user. Process to create new SSO User (SSO ફોર્મ કેવી રીતે ઓનલાઇન ભરીને અપલોડ કરવું)<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a> </li>
                                       
                                          <li><a href="Noticeboard/SSOMobileChange.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">User Manual - For Mobile number Change Process<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a> </li>
                                       
                                          <li>
                                            <asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/frm_admin.aspx">Click here for helpcenter login.(https://mysy.guj.nic.in/frm_admin.aspx)</asp:HyperLink>

                                                                    <img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></li>
                                        <%--<li>
                                            <a href="Noticeboard/DBT GAD Circular dated 09-05-2016.pdf" target="_newtab" style="text-decoration: none;
                                                color: #5D2832;"> GAD Circular Dated:09/05/2016 regarding Direct Benefit transfer(DBT)
                                                <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>--%>
                 <%--                       <li><a href="Noticeboard/MYSY EDU offline GR 2015 16 17 07 2017.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">MYSY education offline GR 2015-16 dated 17-07-2017
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a>
                                        </li>
                                        <li><a href="Noticeboard/Format Income_Certificate.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Format Income Certificate<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                        <li><a href="Noticeboard/Format - certificate from INSTITUTE.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Format - certificate from institute<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                                       <li><a href="Noticeboard/Affidavit format MYSY.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Affidavit format MYSY<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                                       <li><a href="Noticeboard/OFFLINE FORM Diploma Courses Year-2015-16.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">OFFLINE FORM Diploma Courses Year-2015-16<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                                       <li><a href="Noticeboard/OFFLINE FORM Degree Courses Year-2015-16.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">OFFLINE FORM Degree Courses Year-2015-16<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>
                                                       <li><a href="Noticeboard/OFFLINE FORM D2D Courses Year-2015-16.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">OFFLINE FORM D2D Courses Year-2015-16<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>--%>

                                    </ul>
                                    <p>
                                        &nbsp;</p>
                                
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                          <p>
                                        &nbsp;</p>
                                
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                                  <p>
                                        &nbsp;</p>
                                
                                    <p>
                                        &nbsp;</p>
                                    <p>
                                        &nbsp;</p>
                                  
                                    <ul style="line-height: 30px;">
                                        <li valign="bottom">
                                            <marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large;
                                                color: "Red";' behavior="scroll" scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />આ સુચનાઓ ફક્ત હેલ્પ સેંટર માટે છે. વિદ્યાર્થીઓએ આ સુચનાઓ અનુલક્ષવી નહી.</marquee>
                                        </li></ul>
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
