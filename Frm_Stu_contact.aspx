<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master"
    CodeBehind="Frm_Stu_contact.aspx.vb" Inherits="CMScholarship.Frm_Stu_contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        p.MsoNormal
        {
            margin-top: 0in;
            margin-right: 0in;
            margin-bottom: 10.0pt;
            margin-left: 0in;
            line-height: 115%;
            font-size: 11.0pt;
            font-family: "Calibri" , "sans-serif";
        }
        .style16
        {
            border-collapse: collapse;
            font-size: 11.0pt;
            font-family: Calibri, sans-serif;
            border: 1.0pt solid windowtext;
            width: 674px;
        }
        .style18
        {
        }
        .style19
        {
            width: 990px;
        }
        .style20
        {
            width: 616px;
        }
        .style21
        {
            color: #0563C1;
            text-decoration: underline;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table width="100%" style="border: solid 1px #561420; width: 100%; height: 458px;
        background-image: url('Images/vivek_jpg2blank.jpg'); background-position: 0px;">
        <%-- <tr align="right">
            <td>
                <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="#5D2832"
                    NavigateUrl="~/Frm_Stu_Login.aspx">New Registration / Login</asp:HyperLink>
            </td>
        </tr>--%>
        <tr>
            <td width="100%" height="100%">
                <table id="Table4" runat="server" cellpadding="2" cellspacing="2" style="border: solid 1px #561420;
                    width: 100%; height: 100%; background-position: 0px;">
                    <tr>
                        <td id="Td3" align="center" style="color: #ffffff; background-color: #561420" class="style16">
                            <asp:Label ID="Label3" runat="server" Width="100%">Contact Us</asp:Label>
                            <%-- <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" 
                            ForeColor="White" NavigateUrl="~/Frm_Stu_Login.aspx">Login</asp:HyperLink>   --%>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:HyperLink ID="hl_back" runat="server" NavigateUrl="~/frm_stu_notice.aspx" ForeColor="#561420"
                                Font-Bold="true">Back</asp:HyperLink>
                        </td>
                    </tr>
                  <%--  <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Label" Font-Bold="True" ForeColor="#561420"
                                Width="650px">--> • ધોરણ-૧૦ અથવા ધોરણ-૧૨ (સામાન્ય પ્રવાહ/વિજ્ઞાનપ્રવાહ) ની પરીક્ષામાં ૮૦ કે તેથી વધુ પર્સેન્ટાઈલ મેળવનાર પાત્રતા ધરાવતા વિદ્યાર્થીઓને ઓનલાઈન અરજી (registration) સંબંધિત કોઈ મુંઝવણ હોય તો તેમણે પોતાની ધોરણ-૧૦ અથવા ધોરણ-૧૨ ની માર્કશીટ Scan કરીને .pdf ફાઈલ નીચે જણાવેલ mysy-technical[at]gujgov[dot]edu[dot]in પર મોકલી આપવાની રહેશે. </asp:Label>
                        </td>
                    </tr>
                    <tr>--%>
                      <%--  <td>
                            <asp:Label ID="Label2" runat="server" Text="Label" Font-Bold="True" ForeColor="#561420"
                                Width="650px">--> • આ યોજના હેઠળ ઓનલાઈન અરજી કર્યા બાદ સહાય મંજુર થવા સંબંધિત તથા ખુટતા દસ્તાવેજોની પુર્તતા સંબંધિત તથા અન્ય કોઈ પણ પ્રકારની જાણકારી માટે અભ્યાસક્રમવાર નીચે જણાવેલ ઈ-મેલ પર અનેપોતાની Query મોકલી આપવાની રહેશે. જેથી આપની સમસ્યાનું ઝડપથી નિવારણ થઈ શકશે. વિદ્યાર્થીના પ્રશ્નનું નિરાકરણ સંબંધિત કચેરી દ્વારા થતું હોઈ વિદ્યાર્થીએ પોતાના અભ્યાસક્રમ માટે ફાળવવામાં આવેલ ઈ-મેલ નો જ ઉપયોગ કરે તે આવશ્યક છે. અને વધુમાં તેમના સંપર્કની વિગત નીચે જણાવેલ છે. </asp:Label>
                        </td>
                    </tr>--%>
                    <tr>
                        <td style="font-weight: bold; color: #561420">
                            <div align="left">
                                <table border="1" cellpadding="3" cellspacing="0"  >
                                    <tr>
                                        <td valign="top" class="style18" colspan="4">
                                            <b>
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">DEPARTMENT CONTACT DETAILS</span></b></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="style18">
                                            <p align="center" class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt;
                                                text-align: left; line-height: normal; tab-stops: 398.6pt">
                                                <b>
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Sr.No.</span></b></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p align="center" class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt;
                                                text-align: left; line-height: normal; tab-stops: 398.6pt">
                                                <b>
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Department Name</span></b></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <b>
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Address</span></b></td>
                                        <td valign="top" class="style20">
                                            <p align="center" class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt;
                                                text-align: left; line-height: normal; tab-stops: 398.6pt">
                                                <b>
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Email -Address</span></b></p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal;">
                                                <span lang="GU">&nbsp;1</span><span lang="EN-IN"><o:p></o:p></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Technical Degree</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">ACPC, Room 119 Admission Building, L. D.Engineering College Campus, 
                                            Navrangpura, Ahmedabad</span></td>
                                        <td valign="top" class="style20">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU"> mysy-acpc[at]gujgov[dot]edu[dot]in<a  
                                                >
                                          </a></span></td>
                                    </tr>

                                                          <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal;">
                                                <span lang="GU">&nbsp;2</span><span lang="EN-IN"><o:p></o:p></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Diploma</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">ACPDC, Room 125 Admission Building, L. D.Engineering College Campus, 
                                            Navrangpura, Ahmedabad</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-acpdc[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;<b>3</b></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Medical</span> </span><span lang="EN-IN">
                                                        <o:p></o:p>
                                                    </span>
                                            </p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">GMERS Medical College,

Civil Hospital
Campus, Near
Pathikasharam,Sector -12
Gandhinagar - 382 012</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-medical[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;4</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left ;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Ayurveda, Yoga and Naturopathy, Unani,Siddha and Homoeopathy</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">State Model Ayurved College SMIAS Campus, Admin Bhawan, Ground Floor 
                                            Kolavada, Gandhinagar, Gujarat, 382028</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-ayush[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;</span><span lang="EN-IN"><o:p><span lang="GU">5</span></o:p></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left ;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Higher Education</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Dr. Jivraj Mehta,<span style="mso-spacerun:yes">&nbsp; </span>2<sup>nd</sup> 
                                            Floor, Block No-12 Gandhinagar</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-higher[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;6</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Agriculture</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">KrishiBhavan, Sector-10/A, Podium Level, Gandhinagar-382010</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-agri[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;7</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Veterinary</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Directorate of Animal Husbandry, 2nd Floor, B- Wing, KrishiBhavan, 
                                            10/A<span style="mso-spacerun:yes">&nbsp; </span>Sector 10, Gandhinagar, Gujarat</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-veterinary[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                                                        <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;<b>8</b></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Nursing (ANM &amp; GNM)</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Dr. Jivraj Mehta, Block No:-5/1, Sector-10, Gandhinagar</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-nursing[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>
                                                                        <tr>
                                        <td valign="top" class="style18">
                                            9</td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Technical Education<span style="mso-spacerun:yes">&nbsp;&nbsp; </span>
                                            Department</span></td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">KarmyogiBhavan, Block No-2,6<sup>th</sup> Floor, Sector- 10-A, 
                                            Gandhinagar</span></td>
                                        <td valign="top" class="style20">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy- technical[at]gujgov[dot]edu[dot]in<a >
                                          </a></span></td>
                                    </tr>
                                     <tr>
                                        <td valign="top" class="style18">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span lang="GU">&nbsp;<b>10</b></span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; text-align: left;
                                                 line-height: normal; tab-stops: 398.6pt">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">KCG</span></p>
                                        </td>
                                        <td valign="top" class="style19">
                                            <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">Pragna Puram Campus, Opposite PRL Between Govt. Girls Polytechnic and L.D College of Engineering, Navrangpura, Ahmedabad, Gujarat 380015</span></td>
                                        <td valign="top" class="style20">
                                            <p class="MsoNormal" style="margin-bottom: 0in; margin-bottom: .0001pt; line-height: normal">
                                                <span style="font-size:11.0pt;line-height:107%;
font-family:&quot;Calibri&quot;,&quot;sans-serif&quot;;mso-ascii-theme-font:minor-latin;mso-fareast-font-family:
Calibri;mso-fareast-theme-font:minor-latin;mso-hansi-theme-font:minor-latin;
mso-bidi-font-family:Shruti;mso-bidi-theme-font:minor-bidi;mso-ansi-language:
EN-US;mso-fareast-language:EN-US;mso-bidi-language:GU">mysy-kcg[at]gujgov[dot]edu[dot]in</span></p>
                                        </td>
                                    </tr>


                                </table>
                            </div>
                        </td>
                    </tr>


                    

                    <tr>
                        <td style="font-weight: bold; color: #561420">
                            --> • યોજનાની વધુ માહિતિ હેલ્પલાઈન નં: ૦૭૯- ૨૬૫૬૬૦૦૦ / ૭૦૪૩૩૩૩૧૮૧ પરથી મળી શકશે.  
                        </td>
                    </tr>
                </table>
            </td>
    </table>
    <table align="center" style="border: thin solid #5D2832; width: 80%; vertical-align: middle;">
    </table>
</asp:Content>
