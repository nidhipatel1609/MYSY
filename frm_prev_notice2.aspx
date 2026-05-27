<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="frm_prev_notice2.aspx.vb" Inherits="CMScholarship.frm_prev_notice2" %>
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
                                
                                <%--<asp:LinkButton ID="lb_ren" runat="server" Font-Bold="True" ForeColor="#5D2832" >Renewal of old application</asp:LinkButton>--%>
                                <%--  <asp:Button ID="btn_ren" runat="server" Text="Renewal of old application" Height="25px"
                                    Back-Color="F6F0ED" Font-Bold="True" ForeColor="#5D2832"/>--%>
                            </td>
                            <td align="right" valign="middle">
                                <asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" ForeColor="#561420" NavigateUrl="~/frm_stu_notice.aspx">Back</asp:HyperLink>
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
                                                         <%--      <li style="height: 20px"><a id="A2" href="~/Frm_stu_off.aspx"  target="_self" runat="server"  style="border-style: none; border-color: inherit; border-width: 0px; font-size: large;">For eligible students due to death of main earning member of the family<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a>

                                                                  </a></li>       
                                        
                                         <li><a id="A1" href="~/frm_stu_gr.aspx" target="_self" runat="server" style="text-decoration: none; color: #5D2832;">List of Education Department Resolutions for Mukhyamantri Yuva Swavalamban
                                            Yojana<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a>

                                                                  </a></li>--%>



                                        <%--      <li><a href="Noticeboard/Instructions to Students.pdf" target="_newtab"  style="text-decoration: none; 
                                            color: #5D2832;">Instructions for students<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a> </li>--%>
                                        <%--  <li>
                                            
                                            <a href="Noticeboard/Affidavit for MYSY.pdf" target="_newtab" style="text-decoration: none;
                                                color: #5D2832;">
                                                
                                                Format for Affidavit</a><a href="Noticeboard/Instructions to Students.pdf" target="_newtab"
                                                    style="text-decoration: none; color: #5D2832;"><img alt="" src="image/nunew_e0.gif"
                                                        style="height: 10px; width: 20px; vertical-align: middle" /></a></li>--%>
                                        <%--      <li><a href="Noticeboard/Sample Income_Certificate.pdf" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;">Format for Income Certificate</a><a href="Noticeboard/Instructions to Students.pdf"
                                                target="_newtab" style="text-decoration: none; color: #5D2832;"><img alt="" src="image/nunew_e0.gif"
                                                        style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                        <li><a href="Noticeboard/prevAdvertisement for year 2016-17.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Advertisement for year 2016-17
                                        </a></li>--%>
                                        
                               
                                           <li><a 
                                            style="text-decoration: none; color: #5D2832; font-weight: bold;">શૈક્ષણિક વર્ષ 
                                               2018-2019 માં પ્રવેશ મેળવેલ વિદ્યાર્થીઓ કે જેઓ યુનિવર્સીટી પરીક્ષાના પરિણામો 
                                               મોડા આવવાના કારણે ઓનલાઈન અરજી ન કરી શકનાર વિદ્યાર્થીઓએ mysykcg@gmail.com પર (૧) 
                                               ધોરણ ૧૨ની માર્કશીટ (૨) એડમિશન ઓર્ડર (૩) જન્મ તારીખનો પુરાવો (૪) કારણ દર્શાવતી 
                                               અરજી તથા એને લગતા જરૂરી પુરાવા સ્કેન કરી ઈ-મેઈલ કરવાનો રહેશે. વિદ્યાર્થીઓ રુબરુ 
                                               પણ પોતાની આ વિગતો નીચે જણાવેલ એડ્રેસ પર આપી શકશે. જે વિદ્યાર્થીઓએ અરજી કરેલ હશે 
                                               તેમને ઉચ્ચ ક્ક્ષાએથી મંજુરી મળ્યા બાદ તેઓ જ વર્ષ 2018-2019 માટે અરજી કરી શકશે. 
                                        </a></li>
                                        
                                                 <li><a 
                                            style="text-decoration: none; color: #5D2832; font-weight: bold;">“Knowledge Consortium of Gujarat Pragna Puram Campus, Opposite PRL, Between Govt. Girls Polytechnic and L.D College of Engineering, Navrangpura, Ahmedabad, Gujarat 380015.”
                                        </a></li>
                                                          <li><a href="Noticeboard/Instructions to Student 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Instructions to Student 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>

                                               <li><a href="Noticeboard/Income_Certificate.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Income Certificate 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>

                                         <li><a href="Noticeboard/Certificate from Institute for New Student 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Certificate from Institute for New Students 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>
                                            
                                             <li><a href="Noticeboard/Self Declaration 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Format of Self declaration form 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>

                                        <li><a href="Noticeboard/Renewal Certificate form Institute- English 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from Institute (English) 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>

                                             <li><a href="Noticeboard/Renewal Certificate form Institute- Gujarati 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from Institute (Gujarati) 2018-19
                                        </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>
                                         <li><a href="Noticeboard/Self Declaration for Non IT Returns 2018-19.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Self declaration for Non IT Returns 2018-19 </a><a href="Noticeboard/mysy-23-4-18.PDF" target="_newtab" style="text-decoration: none;
                                            color: #5D2832;"><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" /></a></li>



                                        <li>
                                            <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Prev_Login.aspx?p=1">Click here for new Application (Note:only for admission year 2018-19)</asp:HyperLink>

                                        </li>
                                        <li>
                                            <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="#561420"
                                    NavigateUrl="~/Frm_Prev_Login.aspx?p=3">Click here for renewal Application (Note:only for renewal year 2018-19)</asp:HyperLink>

                                        </li>
                                 

                                             <%--<marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                                                scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />This registration is only for scholarship year 2016-2017(i.e. student's admission year must be 2016-2017 for Fresh applications and student's renewal year must be 2016-17 for Renewal application.)</marquee>--%>
                                            
                                        </li>
                                            <%--<a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                        <li><a href="Noticeboard/Instructions to Students 2017-18.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Instructions to Students 2017-18
                                        </a><a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>

                                        <li><a href="Noticeboard/Income_Certificate.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Income Certificate
                                        </a><a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>

                                        <li><a href="Noticeboard/Format of Self declaration form 2017-18.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Format of Self declaration form 2017-18
                                        </a><a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>

                                        <li><a href="Noticeboard/certificate from Institute for  New student-2017-18.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Certificate from Institute for new student 2017-18
                                        </a><a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                        <li><a href="Noticeboard/Courses List 2017-18.pdf" target="_newtab" style="text-decoration: none; color: #5D2832;">List of courses--%><%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                                width: 20px; vertical-align: middle" />--%><%--</a> <a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                                    style="text-decoration: none; color: #5D2832;">
                                                    <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                        <li>

                                            <a style="text-decoration: none; color: #5D2832;">List of Help Centres </a>
                                            <ul style="padding: 0px 0px 0px 20px; margin: 0px 0px 0px 20px; list-style-type: circle; text-decoration: none; color: #5D2832; top: 0px; clip: rect(0px, auto, auto, auto);">
                                                <li><a href="Noticeboard/MYSY_HC_HIGHER_310817.pdf" target="_newtab"
                                                    style="text-decoration: none; color: #5D2832;">List of Help Centers for Higher
                                                    Education (BA, BCom, B.Sc, BBA, BCA etc)<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                                <li><a href="Noticeboard/MYSY_HC_MEDICAL_310817.pdf" target="_newtab"
                                                    style="text-decoration: none; color: #5D2832;">List of Help Centers for Medical,
                                                    Dental, Paramedical, Ayurvedic, Nursing etc. Courses<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a><a href="Noticeboard/Instructions to Students.pdf"
                                                        target="_newtab" style="text-decoration: none; color: #5D2832;"></a></li>
                                                <li><a href="Noticeboard/MYSY_HC_TECH_310817.pdf" target="_newtab" style="text-decoration: none; color: #5D2832;">List of Help Centers for Engineering , Pharmacy and Architecture
                                                    etc. Courses<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
                                                <li><a href="Noticeboard/MYSY_HC_AGRI_310817.pdf" target="_newtab"
                                                    style="text-decoration: none; color: #5D2832;">List of Help Centers for Agriculture,Veterinary,Animal
                                                    Husbandary and Fisheries etc. courses<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></a></li>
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









                                        <%--<li><a href="Noticeboard/certificate from Inst.pdf" target="_newtab" style="text-decoration: none; color: #5D2832;">Institute Certificate for Renewal Application </a>--%>
                                        <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%></a>
                                 <%--       </li>--%>
                                        <%--  <li><a href="Noticeboard/certificate form institute_IIT_NIT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Institute Certificate for Renewal
                                            Application - Page two </a>
                                            </a>
                                        </li>--%>
                                    <%--    <li><a href="Noticeboard/Instruction for Children of Martyr.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Instruction for Children of Martyr</a>--%>
                                            <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%>
                                       <%-- </li>

                                        <li><a href="Noticeboard/Renewal certificate from Institute.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from Institute (Gujarati)
                                        </a>
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></li>


                                        <li><a href="Noticeboard/Renewal_certificate form institute_IIT_NIT.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Renewal certificate from institute (English)
                                        </a>
                                            <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></li>
                                        <li><a href="Noticeboard/Important Instruction for returning sahay.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Important Instruction for returning
                                            sahay </a></li>
                                        <li><a href="Noticeboard/Self declaration for Non IT Returns.pdf" target="_newtab"
                                            style="text-decoration: none; color: #5D2832;">Self declaration for Non IT Returns </a><img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" /></li>
                                       
                                        <p>
                                            &nbsp;
                                        </p>
                            <li>
                                            <marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                                                scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />Date will be extended for 2nd year MBBS student for renewal application.</marquee>
                                        </li>

                                                     <li>
                                            <marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                                                scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />Last date for all course is extended till 30-12-2017.</marquee>
                                        </li>--%>
                                        <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />--%><%--</a>
                                            </div>--%>
                               <%-- </div>--%>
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
