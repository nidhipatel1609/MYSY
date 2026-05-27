<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master" CodeBehind="Frm_Scan_document_oth.aspx.vb" Inherits="CMScholarship.Frm_Scan_document_oth" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1 {
            text-align: center;
            color: #FF0000;
        }
    </style>
    <%-- <script lang="JavaScript" type="text/javascript">
        function click() {
            if (event.button == 2) { alert('Sorry, right click is not allowed...') }
        }
        document.onmousedown = click
    </script>--%>
    <script type="text/javascript">
        function openInNewTab() {
            window.document.forms[0].target = '_blank';
            setTimeout(function () { window.document.forms[0].target = ''; }, 0);
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <%--  <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">

                <tr>

                    <td align="right" style="width: 25%;">Select Hardware
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_hrd" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="1">Keyboard</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">Barcode Reader</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="100%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style17">Standard
                        </td>
                        <td id="std1" visible="true" width="26%">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" Width="237px">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1">&nbsp;&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2">
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left" Width="70%">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" class="style17">Board
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" style="width: 25%;">Passing Year
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="style17"></td>
                        <td align="right">Seat No
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                
                </table>
            </asp:Panel>--%>
    <%--            <asp:Panel ID="pnl_barcode" runat="server" Visible="false">
                <table id="Table4" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="right" style="width: 25%;">Student Details
                        </td>
                        <td style="width: 25%;">
                            <asp:TextBox ID="txt_stid" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                 
                    </td>
                </tr>
            </table>--%>
       <%-- </fieldset>
    </asp:Panel>--%>
       <asp:Panel ID="pnl_oth" runat="server" Visible="true">
         <%--  <fieldset style="width: 90%">
               <legend>-: Student Application Latest Details:- </legend>
               <table style="width: 900px">
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold" width="35%">Latest Applicaion type:
                       </td>
                       <td class="style23">
                           <asp:Label ID="lbl_apptype" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Student Name:
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_stuname" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Seat/ Enrollment Number:
                       </td>
                       <td class="style21">
                           <asp:Label ID="lbl_hscseat" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Scholarship year:
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_schyear" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Department:
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_dep" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Help Center:
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_help" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *Co-ordinator:
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_co" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                  
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Application locked by student?
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_locked" runat="server" Style="font-weight: 700" Text="Label"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Application verified by &amp; submitted at help center?
                       </td>
                       <td class="style17">
                           <asp:Label ID="lbl_dockverlocked" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Application sanctioned by commissionerate?
                       </td>
                       <td class="style17">
                           <asp:Label ID="lbl_pen_reg" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   <tr runat="server" id="rw_pen_reg" visible="false">
                       <td align="left" style="color: #561420; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label1" runat="server" Text="Reason"></asp:Label>
                       </td>
                       <td class="style16">
                           <asp:Label ID="lbl_reas" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   <tr runat="server" id="rw_remarks" visible="false">
                       <td align="left" style="color: #561420; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *<asp:Label ID="Label3" runat="server" Text="Remarks"></asp:Label>
                       </td>
                       <td class="style17">
                           <asp:Label ID="lbl_remarks" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">Phase info
                       </td>
                       <td class="style17">
                           <asp:Label ID="lbl_phase" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   <tr runat="server" visible="false" id="rw_sa">
                       <td align="left" style="color: #561420; font-weight: bold">Sahay disbursed to student?
                       </td>
                       <td class="style18">
                           <asp:Label ID="lbl_sahay_disburshed" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td align="left" style="color: #561420; font-weight: bold">&nbsp;
                       </td>
                       <td class="style18">&nbsp;</td>
                   </tr>
               </table>
           </fieldset>--%>
           <div runat ="server" id ="div_upload">
           <fieldset class="fieldset" style="width: 90%">
               <legend class="Legend">-: Other documents(Max size upto 500KB for JPEG/JPG and 3MB 
                   for PDF Document) :- </legend>
               <table width="100%" class="table">
                   <%-- <tr>
                <td colspan="4" class="style1">
                    ઉપર જણાવેલ તમામ ડોક્યુમેન્ટ પૈકી કોઈ ડોક્યુમેન્ટમાં એક થી વધારે ફાઈલ અપલોડ કરવી જરુરી જણાય તો જ આ ડોક્યુમેન્ટ
અપલોડ કરવા
                </td>
            </tr>--%>
             <%--               <tr>
                <td  colspan="4" align ="center" style="color: #FF0000">
                    You can upload maximum 8 documents
                </td>
            </tr>--%>
                    <tr>
                       <td  colspan="4" align ="center" style="color: #FF0000;font-size :xx-large">
                    After properly uploading pending documents please get it verified at 
                    helpcenter.You can upload maximum 8 documents.Upload only those documents which 
                    has to be ask in your &quot;status page&quot;.Your application can get rejected if asked 
                    document is not uploaded properly.


                    <br />
                    પેન્ડિંગ દસ્તાવેજોને યોગ્ય રીતે અપલોડ કર્યા પછી કૃપા કરીને તેને હેલ્પસેંટર પર 
                    ચકાસી લો.આપની પાસેથી &quot;status page&quot;મા જેટલા ખૂટતા ડૉક્યુમેન્ટ માંગ્યા હોય એટલા જ 
                    ડૉક્યુમેન્ટ અપલોડ કરવા. આઠથી વધારે ડૉક્યુમેન્ટ અપલોડ કરી શકાસે નહી.ખોટા 
                    ડોક્યુમેન્ટ અપલોડ કરવાથી તમારી અરજી રદ કરી શકાય છે.  
                           <br />
                         
                </td>
            </tr>
                   <tr>
                       <td class="td-label">Select Your Document
                       </td>
                       <td class="td-data">
                           <asp:DropDownList ID="ddl_Doc0" runat="server" AutoPostBack="True">
                           </asp:DropDownList>
                       </td>
                       <td class="td-data">
                           <asp:FileUpload ID="FileUpload2" runat="server" Font-Bold="True"
                               ForeColor="#333333" />
                       </td>
                       <td class="td-data">
                           <asp:Button ID="btn_updl_2" runat="server" Text="Upload" BackColor="#561420" Font-Bold="True"
                               ForeColor="White" BorderColor="#561420" style="height: 26px" />
                       </td>
                   </tr>
                   <tr>
                       <td class="td-label">&nbsp;</td>
                       <td class="td-data">
                           <%--<asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_certiNo"
                        WatermarkText="Enter Your Certificate No">
                    </asp:TextBoxWatermarkExtender>--%>
                       </td>
                   </tr>

                   <tr>
                       <td colspan="4" class="style1"> Scanned Documents must be in JPEG/JPG/PDF Format 
                   </tr>
               </table>
           </fieldset>
           </div>
           <fieldset class="fieldset" style="width: 90%">
               <legend class="Legend">-: Uploaded Document:- </legend>
               <table width="100%" class="table">
                   <tr align="center">
                       <td colspan="4">
                           <asp:GridView ID="GrdUpdl" runat="server" AutoGenerateColumns="False" DataKeyNames="Doc_id"
                               CellPadding="4" ForeColor="#333333" GridLines="None">
                               <AlternatingRowStyle BackColor="White" ForeColor="#561420" />
                               <Columns>
                                   <asp:TemplateField HeaderText="No">
                                       <ItemTemplate>
                                           <asp:Label ID="lblsrno" runat="server" Text='<%# Eval("NoRow") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:TemplateField HeaderText="Document Name">
                                       <ItemTemplate>
                                           <asp:Label ID="lblname" runat="server" Text='<%# Eval("Doc_Name") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:TemplateField HeaderText="Document Name" Visible="false">
                                       <ItemTemplate>
                                           <asp:Label ID="lbldocid" runat="server" Text='<%# Eval("Doc_id") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                            <%--       <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />--%>
                                   <asp:TemplateField>
                                       <ItemTemplate>
                                           <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_id") %>'
                                               runat="server" OnClick="DownloadFile" OnClientClick="openInNewTab();"></asp:LinkButton>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                               </Columns>
                               <EditRowStyle BackColor="#999999" />
                               <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                               <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                               <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                               <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                               <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                               <SortedAscendingCellStyle BackColor="#E9E7E2" />
                               <SortedAscendingHeaderStyle BackColor="#506C8C" />
                               <SortedDescendingCellStyle BackColor="#FFFDF8" />
                               <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                           </asp:GridView>
                       </td>
                   </tr>
                   <tr id="tr" runat="server" visible="false">
                   
                   <td style="text-align: center">
            <%--<asp:Button ID="btnLock" runat="server" Text="Auto Verify all" Width="181px" Style="text-align: center"
                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                        ValidationGroup="a" />--%>
                </td>
                </tr>
               </table>
           </fieldset>
       </asp:Panel>
</asp:Content>
