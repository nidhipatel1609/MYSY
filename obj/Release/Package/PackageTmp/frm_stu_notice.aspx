<%@ Page Title="MYSY" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.master"
    CodeBehind="frm_stu_notice.aspx.vb" Inherits="CMScholarship.frm_stu_notice" ViewStateEncryptionMode="Always"
    EnableViewStateMac="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <link href="Styles/scroll.css" rel="stylesheet" type="text/css" />
    <link href="js/bootstrap.min.css" rel="stylesheet" />

   
    <script src="js/jquery.min.js"></script>
   <script src="js/bootstrap.min.js"></script>
     <%--<script type="text/javascript">
         $(window).load(function () {
             $('#myModal').modal('show');
         });
    </script>--%>

    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <table width="100%" cellpadding="0" cellspacing="0">
            <tr>
                <td id="Td3" class="noticetitle" align="center" colspan="2">
                    <asp:Label ID="Label3" runat="server" Width="100%" Font-Bold="True" Height="16px">Notice Board</asp:Label>
                </td>
            </tr>
            <tr valign="top" >
                <td  valign="middle" style="border: 1px solid black; width:2%" align="center" id="td1" runat="server" visible="false">





            
                </td>
                <td style="border: 1px solid black;  width:98%">

     

                    <div >



                        <ul>


                                 <li><a href="Noticeboard/Important instruction 2025-26.pdf" target="_newtab" style="text-decoration: none;
                                color: #561420;">Instructions to Students 2025-26. (વિદ્યાર્થીઓ માટેની સૂચનાઓ) </a></li>


                             <li><a href="Noticeboard/Documents Formates 2025-26.pdf" target="_newtab" style="text-decoration: none;
                                color: #561420;">Document formats. (2025-26). ( દસ્તાવેજોના ફોરમેટ) </a></li>




                             <li><a id="A3" href="~/frm_stu_gr.aspx" 
                                 
                                 target="_self" runat="server" style="text-decoration: none;
                                color: #561420;">Government G.R. (ગુજરાત સરકાર દ્વારા  રજૂ કરેલ ઠરાવોની યાદી)</a>
                               <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%></li>

                               <li><a id="A4" href="~/Frm_stu_tot_rej.aspx" target="_self" runat="server" style="text-decoration: none;
                                border-style: none; border-color: inherit; border-width: 0px; color: #561420;">List of Help Centres (દસ્તાવેજો વેરીફાઈ કરાવવા માટેના હેલ્પ સેન્ટરની યાદી) </a></li>

                         

                               <li><a href="Noticeboard/Department list new_latest.pdf" target="_newtab" style="text-decoration: none;
                                color: #561420;">List of Departments. (અરજી મંજૂર/નામંજૂર કરતા વિવિધ ખાતાની યાદી)</a></li>


                                <li><a href="Noticeboard/Important instrucations for Aadhaar linking.pdf" target="_newtab"
                                style="text-decoration: none; color: #561420;">Important instrucations for Aadhaar linking (આધાર કાર્ડ નંબર બેંક ખાતા સાથે લિંક કેવી રીતે કરાવવું તેની સૂચનાઓ) </a></li>

                            
                                    <li><a href="Noticeboard/Department wise all courses.pdf" target="_newtab" style="text-decoration: none;
                                color: #561420;">Department wise course list (દરેક વિદ્યાર્થીએ પોતાના કોર્ષ અનુસાર ડીપાર્ટમેન્ટ પસંદ કરવાનું રહેશે.)</a></li>


  <li><a href="Noticeboard/sso_user_manual.pdf" target="_newtab" style="text-decoration: none;
                                color: #561420;">મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના(MYSY) અંતર્ગત  ડોકયુમેન્ટ વેરિફિકેશન કરાવવા  માટે કોલેજ/યુનિવર્સીટી ખાતે  હેલ્પ-સેન્ટર ચાલુ કરવા માટેની પ્રક્રિયા.</a></li>


                            

  <li><a href="Noticeboard/E-KYC MYSY 19-10-24.pdf" target="_newtab" style="text-decoration: none;
                                color: Red ;"> મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના (MYSY) અંતર્ગત સહાય મેળવવા Aadhar Biometric e- KYC કરાવવા બાબતની જાણકારી</a>


</li>

  <li><a href="Noticeboard/E-gram centre list.pdf" target="_newtab" style="text-decoration: none;
                                color: Red; ">મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના(MYSY) ઈ-ગ્રામ કેન્દ્રોની યાદી (e- KYC માટે) </a>

</li>


  <li><a href="Noticeboard/Video clip for adhar E-KYC.mp4" target="_newtab" style="text-decoration: none;
                                color: Red; ">આધાર E-KYC  કેવી રીતે કરવું તેની સમજુતી અંગેનો વિડીયો</a>


</li>

                            



  <li><a href="Noticeboard/Password policy-CMSS.pdf" target="_newtab" style="text-decoration: none;     color: Red; font-size: large; font-weight: bold;" >Important instructions regarding password</a>


</li>

 <li><a href="Noticeboard/MYSY Video.MP4" target="_newtab" style="text-decoration: none;     color: Red; font-size: large; font-weight: bold;" >MYSY યોજનાની માહિતી અંગેનો વિડીયો</a>


</li>





                           


                             


                            <p>
                                &nbsp;</p>
                        </ul>
                    </div>
                </td>
            </tr>
            <tr>
                <td id="Td1" class="noticetitle" align="center" colspan="2">
                    <asp:Label ID="Label1" runat="server" Width="100%" Font-Bold="True" Height="16px">Instructions</asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <div style="border: 1px solid black;">
                           <%--<div>
                            <a   style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                             ખાસ સૂચના :- </a><a href="Noticeboard/Important instruction for Students 2023-24.pdf" target="_newtab"  style="color: red; font-family: &quot;@Arial Unicode MS&quot;; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; letter-spacing: normal; orphans: 2; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255); text-decoration-thickness: initial; text-decoration-style: initial; text-decoration-color: initial; font-size: large; font-weight: bold;"> રજીસ્ટ્રેશન કરતા પહેલા અને રિન્યુઅલ અરજી કરતા પહેલા દરેક વિદ્યાર્થીએ Instructions to Students 2023-24 (વિદ્યાર્થીઓ માટેની સૂચનાઓ)ની બધી સૂચનાઓ અચૂક
વાંચી લેવી. ત્યારબાદ જ ઓનલાઈન અરજી કરવી. .&nbsp;</a></div>--%>








                           <%--<div>
                            <a  style='color: darkblue; font-size:x-large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                              હાલમાં શૈક્ષણિક વર્ષ ૨૦૨૩-૨૪માં ઓનલાઈન અરજી કરવાની પ્રકિયા શરુ કરેલ છે. પરંતુ મેડીકલના વિદ્યાર્થીઓ માટે Renewal અને Delayedની લીંક થોડાક સમય માટે સ્થગિત કરવામાં આવે છે. મેડીકલના વિદ્યાર્થીઓએ Renewal અને Delayed લીંક જયારે લીંક શરુ કરવામાં આવશે ત્યારે ઓનલાઈન અરજી કરવાની રહેશે. ઉક્ત બાબતે અંગે વાલીઓ/વિદ્યાર્થીઓને કોઈ મુશ્કેલી જણાય તો mysy-kcg@gujgov.edu.in કાંતો 7043333181 પર સંપકૅ કરવાનો રહેશે. </a>
                        </div>

                        <div>
                            <a href="Noticeboard/Important instruction for Students 2023-24.pdf" style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                            (1) રજીસ્ટ્રેશન કરતા પહેલા અને રિન્યુઅલ અરજી કરતા પહેલા દરેક વિદ્યાર્થીએ Instructions to Students 2023-24 (વિદ્યાર્થીઓ માટેની સૂચનાઓ)ની બધી સૂચનાઓ અચૂક વાંચી લેવી. ત્યારબાદ જ ઓનલાઈન અરજી કરવી. </a>
                        </div>
                         <div>
                            <a style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                          (2) વિદ્યાર્થીઓએ પરિણામ ન આવેલ હોય કે વિલંબ થાય તેમ હોય તો પણ એનેક્ષર-૯ ભરીને સમયમર્યાદામાં અચૂક અરજી કરવી. દરેક વિદ્યાર્થીએ ઓરીજીનલ માર્કશીટ આવ્યા બાદ તે અચૂક અપલોડ કરવાની રહેશે. ઓનલાઈન માર્કશીટ માન્ય રાખવામાં આવશે નહિ. </a>
                        </div>

                                                   <div>
                            <a    style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                           (3) શૈક્ષણિક વર્ષ ૨૦૨૩-૨૪માં ફ્રેશ અને રીન્યુઅલ ઓનલાઇન અરજી કરવાની છેલ્લી તારીખ ૩૧/૦૧/૨૦૨૪ છે અને હેલ્પ સેન્ટરમાં ડોકયુમેન્ટ વેરિફિકેશન કરવાની છેલ્લી તારીખ ૦૮/૦૨/૨૦૨૪ છે. જેની ખાસ નોંધ લેવી. હવે પછી તારીખ લંબાવવામાં આવશે નહિ જેની દરેક વિદ્યાર્થીએ નોંધ લેવી. (મેડીકલ ડીપાર્ટમેન્ટના રીન્યુઅલના વિદ્યાર્થીઓ માટે આ સૂચના લાગુ પડતી નથી.) </a>  
                                                     

                                                   </div>--%>
<div>

    <div>
         <a style='color: Red; font-size: large; font-weight: bold;'>

                                મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના અંતર્ગત શૈક્ષણિક વર્ષ ૨૦૨૫-૨૬માં B.Sc., B. Com, B.A., B.C.A., B.B.A., જેવા ઉચ્ચ શિક્ષણના અભ્યાસક્રમો માટે Fresh, Renewal અને Delayed માં ઓનલાઇન અરજી કરવાની છેલ્લી તા.૩૧/૧૦/૨૦૨૫ (સાંજે ૬ વાગ્યા સુધી) છે અને હેલ્પ સેન્ટરમાં ડોકયુમેન્ટ વેરિફિકેશન કરવાની છેલ્લી તા.૦૭/૧૧/૨૦૨૫ રહેશે. ત્યારબાદ કોઈપણ અરજી સ્વીકારવામાં આવશે નહિ, જેની દરેક વિદ્યાર્થીઓએ ખાસ નોંધ લેવી.
             <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                                </a>
    </div>
</br>

      <div>
         <a style='color: Red; font-size: large; font-weight: bold;'>

                               મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના અંતર્ગત શૈક્ષણિક વર્ષ ૨૦૨૫-૨૬માં ટેકનિકલ ડિગ્રી અને ડીપ્લોમાના અભ્યાસક્રમો માટે Fresh, Renewal અને Delayed માં ઓનલાઇન અરજી કરવાની છેલ્લી તા.૩૦/૧૧/૨૦૨૫ (સાંજે ૬ વાગ્યા સુધી) છે અને હેલ્પ સેન્ટરમાં ડોકયુમેન્ટ વેરિફિકેશન કરવાની છેલ્લી તા.૦૭/૧૨/૨૦૨૫ રહેશે. ત્યારબાદ કોઈપણ અરજી સ્વીકારવામાં આવશે નહિ, જેની દરેક વિદ્યાર્થીઓએ ખાસ નોંધ લેવી
             <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                                </a>
    </div>
    <br />
      <div>
         <a style='color: Red; font-size: large; font-weight: bold;'>

                               Medical/ Paramedical, Nursing, Agriculture, Veterinary ના અભ્યાસક્રમો માટે ટૂંક સમયમાં ઓનલાઈન અરજી માટે લિંક શરૂ કરવામાં આવશે, જે માટે વેબસાઈટ જોતા રહેવું.
             <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                                </a>
    </div>
 
    <br />


    <br />

<div>



                            <a style='text-decoration: none; color: #561420;'>

                                .રજીસ્ટ્રેશન કરતા પહેલા અને રિન્યુઅલ અરજી કરતા પહેલા દરેક વિદ્યાર્થીએ નોટીસબોર્ડ પરની બધી વિગતોની ખાસ સૂચનાઓ અચૂક વાંચી લેવી. ત્યારબાદ જ ઓનલાઈન રજીસ્ટ્રેશન કરી અરજી માટે ફોર્મ ભરવું. 
                                </a>


                        </div>

                       <%--  <div>
                            <a style='text-decoration: none; color: #561420;'>

                                .ગુજરાત રાજ્યની કેન્દ્રીયકૃત પ્રવેશ સમિતિ દ્વારા પ્રવેશ કાર્યવાહી ચાલુ હોય અને તેમાં રીશફ્લીંગ કરવા માંગતા વિદ્યાર્થીઓએ તેઓનો પ્રવેશ કન્ફર્મ થાય અને તેઓ રીશફલીંગમાં જવા ન માંગતા હોય ત્યારે જ ઓનલાઈન અરજી કરવી. એડમીશનના રાઉન્ડ ચાલતા રહેશે ત્યાં સુધી તારીખ લંબાવવામાં આવશે જેની દરેક વિદ્યાર્થીઓએ નોંધ લેવી 
                                </a>


                        </div>--%>


                   <%--     <div>
                            <a style='text-decoration: none; color: #561420;'>

                                .Diploma to Degreeના વિદ્યાર્થીઓની ફ્રેશ અરજીની પ્રક્રિયા ટુંક સમયમાં શરૂ કરવામાં આવશે. 

                                </a>


                        </div>--%>

                        <div>
                            <a style='text-decoration: none; color: #561420;'>
                               <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%>
                                <asp:HyperLink ID="HyperLink1" ForeColor="#561420" runat="server" NavigateUrl="https://kcg.gujarat.gov.in/interest-subsidy-scheme-education-loan">Interest Subsidy Scheme on Education Loan યોજનાનો પણ લાભ મેળવવા માટે અહી ક્લિક કરો..</asp:HyperLink>
                        </div>
                        <div>
                            <a style='text-decoration: none; color: #561420;'>
                               <%--<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />--%>
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="https://scholarships.gujarat.gov.in"
                                    ForeColor="#561420">CMSS યોજનાનો પણ લાભ મેળવવા માટે અહી ક્લિક કરો..</asp:HyperLink>
                        </div>
                       <%-- <div>
                            <a style='text-decoration: none; color: #561420;'>
                               
                                નોંધ: Auto Verify બંધ કરેલ છે જેથી દરેક વિદ્યાર્થીઓએ એપ્લીકેશન લોક કર્યા બાદ હેલ્પસેન્ટરમાં
                                જઈને ડોકયુમેન્ટસ વેરિફિકેશન કરવાના રહેશે. </a>
                        </div>--%>
                  
                      <%--  <div>
                            <a style='text-decoration: none; color: #561420;'>
                             નોંધ:
                                ગુજરાત રાજ્યની કેન્દ્રીયકૃત પ્રવેશ સમિતિ દ્વારા પ્રવેશ કાર્યવાહી ચાલુ હોય અને તેમાં
                                રીશફ્લીંગ કરવા માંગતા વિદ્યાર્થીઓએ તેઓનો પ્રવેશ કન્ફર્મ થાય અને તેઓ રીશફલીંગમાં
                                જવા ન માંગતા હોય ત્યારે જ ઓનલાઈન અરજી કરવી. એડમીશનના રાઉન્ડ ચાલતા રહેશે ત્યાં સુધી
                                તારીખ લંબાવવામાં આવશે જેની દરેક વિદ્યાર્થીઓએ નોંધ લેવી. </a>
                        </div>--%>
                    <%--    <div>





                            <a style='text-decoration: none; color: #561420;'>
                           
                               નોંધ: જે વિદ્યાર્થીનું ધારણા મુજબ પરિણામ ન આવતા રીચેકિંગ/રિએસેસમેન્ટ માટે અરજી કરેલ હોય તો તેઓ મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના અંતર્ગત અરજી કરવાથી વંચિત ન રહે તે માટે તેઓએ છેલ્લી તારીખ પહેલા અરજી કરવાની રહેશે. ત્યારબાદ વિદ્યાર્થીઓએ રીચેકિંગ/રિએસેસમેન્ટમાં જે પરિણામ આવે તે તાત્કાલિક ધોરણે દિન-૧૫માં ઓનલાઈન અપલોડ કરવાનું રહેશે. આમ, ૧) પરિણામ મોડા આવવાના કારણે ૨) રીચેકિંગ/રિએસેસમેન્ટ માટે અરજી કરેલ હોવાથી મુખ્યમંત્રી યુવા સ્વાવલંબન યોજનામાં સમય મર્યાદામાં અરજી કરેલ નહિ હોય તો તેવા વિદ્યાર્થીઓની કોઈ રજૂઆત ધ્યાને લેવામાં આવશે નહિ. જેની દરેક  વિદ્યાર્થીઓએ ખાસ નોંધ લેવી.  </a>






                        </div>--%>
                               <%--<div>
                            <a style='color: Red; font-size: large; font-weight: bold;'>
                               <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                            મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના અંતર્ગત મેડીકલ અભ્યાસક્રમના વર્ષ ૨૦૨૦-૨૧ના વિદ્યાર્થીઓ કે જેઓના રીચેકિંગ/રીએસેસમેન્ટના પરિણામ મોડા આવવાને કારણે મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના અંતર્ગત અરજી કરવાનું ચુકી ગયા હોય તેવા વિદ્યાર્થીઓએ વર્ષ ૨૦૨૦-૨૧ની લીંકમાં રિન્યુઅલ અરજી કરવાની રહેશે. જેની છેલ્લી તારીખ ૦૬/૦૬/૨૦૨૨ છે.  </a>




                        </div>--%>

                       <%-- <div>
                            <a style='color: Red; font-size: large; font-weight: bold;'>
                                <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />નોંધ:
                               તા. ૦૪/૦૭/૨૦૨૨થી ૧૧ વાગ્યા પછીથી શૈક્ષણિક વર્ષ ૨૦૨૧-૨૨ માટેના ફ્રેશ અને રીન્યુઅલના ફોર્મ ભરી શકાશે. </a>

                        </div>--%>

                       <%--   <div>
                            <a style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                             ખાસ સુચના : તા. ૦૬/૧૦/૨૦૨૨ના રોજ  સવારે ૧૧ વાગ્યા પછીથી શૈક્ષણિક વર્ષ ૨૦૨૧-૨૨ માટેના ફ્રેશ અને રીન્યુઅલના ફોર્મ ભરી શકાશે.</a>
                        </div>--%>

                     
                      <%--  <div>
                            <a style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                             નોંધ: શૈક્ષણિક વર્ષ ૨૦૨૧-૨૨માં ઓનલાઈન અરજી કરવાની છેલ્લી તારીખ ૨૦/૧૦/૨૦૨૨ છે અને હેલ્પ સેન્ટરમાં ડોકયુમેન્ટ વેરિફિકેશન કરવાની છેલ્લી તારીખ ૨૦/૧૦/૨૦૨૨ છે. </a>
                        </div>--%>

                      
                    </div>



                </td>
            </tr>

             <tr>
                <td id="Tdinst" class="noticetitle" align="center" colspan="2">
                    <asp:Label ID="Label2" runat="server" Width="100%" Font-Bold="True" Height="16px">Important Instructions</asp:Label>

                </td>
            </tr>
		 <tr>
                <td colspan="2">
<%-- <div>
 <a  href="Noticeboard/E-KYCNOTIFICATIONMYSY.pdf" target="_newtab" style='color: Red; font-size: large; font-weight: bold;'> &nbsp; <img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
                  (1)મુખ્યમંત્રી યુવા સ્વાવલંબન યોજના (MYSY) અંતર્ગત સહાય મેળવવા Aadhar Biometric e- KYC કરાવવા બાબતની જાણકારી. 
  
</a>
</div>


<div>
 <a href="Noticeboard/E-gramcentrelist.pdf" target="_newtab" style='color: Red; font-size: large; font-weight: bold;'>&nbsp;<img alt="" src="image/nunew_e0.gif" style="height: 10px; width: 20px; vertical-align: middle" />
              
      (2) ઈ-ગ્રામ કેન્દ્રોની યાદી (e- KYC માટે) 
</a>
</div> --%>
                </td>
            </tr>
              
        </table>
    </div>

     <div id="myModal" class="modal fade" role="dialog">
            <div class="modal-dialog" style="width: 827px!important;Height:271px">
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
             
                    </div>
                    <div class="modal-body">
                        <a target="_blank">
                            <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/G20 Logo_VK-01.jpg" Height="271px"
                                Width="800px" />
                        </a>
                    </div>
            
                </div>

            </div>
        </div>


     
</asp:Content>
