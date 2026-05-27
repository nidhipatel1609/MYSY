<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Update_bank_detail.aspx.vb" Inherits="CMScholarship.Update_bank_detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
     <style type="text/css">
        .defInput {
        }

        .style1 {
            padding: 0px 0px 0px 60px;
            vertical-align: top;
            width: 40%;
            height: 14px;
        }

        .style2 {
            width: 60%;
            height: 14px;
        }

        .style16 {
            vertical-align: top;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
        }

        .style17 {
            margin-left: 80px;
        }

        .style18 {
            vertical-align: top;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
            height: 29px;
        }

        .style19 {
            margin-left: 80px;
            height: 29px;
        }

        .style20 {
            height: 4px;
        }

        .style21 {
            vertical-align: top;
            width: 40%;
            height: 40px;
            padding-left: 60px;
            padding-right: 0px;
            padding-top: 0px;
            padding-bottom: 0px;
        }

        .style22 {
            width: 60%;
            height: 40px;
            margin-left: 80px;
        }

         .auto-style3 {
             height: 25px;
         }
    </style>
     <script type="text/javascript">
         function noCopyMouse(e) {
             var isRight = (e.button) ? (e.button == 2) : (e.which == 3);


             if (isRight) {
                 alert('Copy/Paste is not allowed kindly type.');
                 return false;
             }
             return true;
         }


         function noCopyKey(e) {
             var forbiddenKeys = new Array('c', 'x', 'v');
             var keyCode = (e.keyCode) ? e.keyCode : e.which;
             var isCtrl;


             if (window.event)
                 isCtrl = e.ctrlKey
             else
                 isCtrl = (window.Event) ? ((e.modifiers & Event.CTRL_MASK) == Event.CTRL_MASK) : false;


             if (isCtrl) {
                 for (i = 0; i < forbiddenKeys.length; i++) {
                     if (forbiddenKeys[i] == String.fromCharCode(keyCode).toLowerCase()) {
                         alert('Copy/Paste is not allowed kindly type.');
                         return false;
                     }
                 }
             }
             return true;
         }

         function noCopyMouse(e) {
             var isRight = (e.button) ? (e.button == 2) : (e.which == 3);


             if (isRight) {
                 alert('Copy/Paste is not allowed kindly type.');
                 return false;
             }
             return true;
         }


         function noCopyKey(e) {
             var forbiddenKeys = new Array('c', 'x', 'v');
             var keyCode = (e.keyCode) ? e.keyCode : e.which;
             var isCtrl;


             if (window.event)
                 isCtrl = e.ctrlKey
             else
                 isCtrl = (window.Event) ? ((e.modifiers & Event.CTRL_MASK) == Event.CTRL_MASK) : false;


             if (isCtrl) {
                 for (i = 0; i < forbiddenKeys.length; i++) {
                     if (forbiddenKeys[i] == String.fromCharCode(keyCode).toLowerCase()) {
                         alert('Copy/Paste is not allowed kindly type.');
                         return false;
                     }
                 }
             }
             return true;
         }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
                 <asp:Panel ID="Pnl_BankAC" runat="server">

                     <fieldset style="width: 90%">
                        <legend>-: Candidate's OLD Bank A/C Information:- </legend>
                        <table width="100%" class="table">
                            <tr>
                                <td colspan="2" class="auto-style3">
                                    <%--                                        <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="સહાય વિદ્યાર્થી ના બેંક ખાતામાં જમા કરવામા આવનાર હોઈ, વિધાર્થી નુ રાષ્ટ્રીયકૃત બેંકમાં ખાતુ હોવુ ફરજીયાત છે. આ બેંક ખાતાની માહિતી નીચે આપવી. વિધાર્થીએ પોતનો આધાર નંબર આ બેંક ખાતા સાથે જોડવાનો રહેશે. જે માટે પોતાની બેંક બ્રાન્ચનો સમ્પર્ક કરવાનો રહૅશે.  "></asp:Label>--%>
                                    <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="હું જાણું છું કે હું ખોટો બેન્ક એકાઉન્ટ નંબર કે IFS કોડ લખીશ તો સહાયની રકમ મારા બદલે અન્ય વ્યક્તિને થઇ શકે છે, જે અંગેની જવાબદારી મારી રહેશે એ અંગે હું હક્ક દાવો કરી શકીશ નહિ"></asp:Label>
                                </td>
                            </tr>
                            <%-- <tr>
                                        <td >
                                            Search IFC Code</td>
                                        <td class="style17">
                                            <asp:TextBox  autocomplete="off" ID="txt_ifs" runat="server"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btn_search" runat="server" BackColor="#561420" 
                                                BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                                                Style="text-align: center" Text="Search" />
                                        </td>
                                    </tr>--%>
                       
                          
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Bank name" Enabled="false"></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <%--<asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                    <asp:TextBox autocomplete="off" ID="TextBox1" runat="server" Width="100%" Enabled="false" style="margin-left: 0px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label5" runat="server" Text="Branch name" Enabled="false"></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <%--<asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                    <asp:TextBox  ID="TextBox2" runat="server" Width="100%" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="Tr2" runat="server">
                                <td runat="server">Bank IFS Code<span class="mandotry">*</span>
                                </td>
                                <td class="style17" runat="server">
                                    <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                    <asp:TextBox  ID="TextBox3" runat="server"  Enabled="false"
                                        Width="100%" ></asp:TextBox>
                                </td>
                            </tr>
                           

                            <tr>
                                <td>
                                    <asp:Label ID="Label7" runat="server" Text="Saving Account No."></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <asp:TextBox  ID="TextBox5" runat="server" MaxLength="20"  Enabled="false"
                                        Width="100%" ></asp:TextBox>

                                </td>
                            </tr>

                           
                      
                        </table>
                    </fieldset>


                    <fieldset style="width: 90%">
                        <legend>-: Candidate's Bank A/C Information:- </legend>
                        <table width="100%" class="table">
                            <tr>
                                <td colspan="2" class="auto-style3">
                                    <%--                                        <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="સહાય વિદ્યાર્થી ના બેંક ખાતામાં જમા કરવામા આવનાર હોઈ, વિધાર્થી નુ રાષ્ટ્રીયકૃત બેંકમાં ખાતુ હોવુ ફરજીયાત છે. આ બેંક ખાતાની માહિતી નીચે આપવી. વિધાર્થીએ પોતનો આધાર નંબર આ બેંક ખાતા સાથે જોડવાનો રહેશે. જે માટે પોતાની બેંક બ્રાન્ચનો સમ્પર્ક કરવાનો રહૅશે.  "></asp:Label>--%>
                                    <asp:Label ID="Label15" runat="server" ForeColor="Red" Text="હું જાણું છું કે હું ખોટો બેન્ક એકાઉન્ટ નંબર કે IFS કોડ લખીશ તો સહાયની રકમ મારા બદલે અન્ય વ્યક્તિને થઇ શકે છે, જે અંગેની જવાબદારી મારી રહેશે એ અંગે હું હક્ક દાવો કરી શકીશ નહિ"></asp:Label>
                                </td>
                            </tr>
                            <%-- <tr>
                                        <td >
                                            Search IFC Code</td>
                                        <td class="style17">
                                            <asp:TextBox  autocomplete="off" ID="txt_ifs" runat="server"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btn_search" runat="server" BackColor="#561420" 
                                                BorderColor="#561420" Font-Bold="True" ForeColor="White" 
                                                Style="text-align: center" Text="Search" />
                                        </td>
                                    </tr>--%>
                            <tr>
                                <td>State<span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <asp:DropDownList ID="DDLState" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label6" runat="server" Text="District"></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style19">
                                    <asp:DropDownList ID="DDLDistrict" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label17" runat="server" Text="Bank name"></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <%--<asp:DropDownList ID="DDLBank" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                    <asp:TextBox autocomplete="off" ID="Txt_bank" runat="server" Width="100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label18" runat="server" Text="Branch name"></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <%--<asp:DropDownList ID="DDLBranch" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>--%>
                                    <asp:TextBox autocomplete="off" ID="txt_branch" runat="server" Width="100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="ifsc" runat="server">
                                <td runat="server">Bank IFSC Code<span class="mandotry">*</span>
                                </td>
                                <td class="style17" runat="server">
                                    <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                    <asp:TextBox autocomplete="off" ID="txt_ifsc" runat="server" MaxLength="11"
                                        Width="100%" TextMode="Password"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="Tr1" runat="server">
                                <td id="Td1" runat="server">Confirm Bank IFSC Code<span class="mandotry">*</span>
                                </td>
                                <td id="Td2" class="style17" runat="server">
                                    <%--<asp:Label ID="lbl_ifsc" runat="server" Text="ifsc"></asp:Label>
                                        <asp:Label ID="Label19" runat="server" ForeColor="Red" Text=" (Please verify your bank branch IFS code.)  "></asp:Label>--%>
                                    <asp:TextBox autocomplete="off" ID="txt_ifsc_conf" runat="server" MaxLength="11" Width="100%"></asp:TextBox>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="Label20" runat="server" Text="Saving Account No."></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <asp:TextBox autocomplete="off" ID="TxtBankAC" runat="server" MaxLength="20" onkeypress="return isNumberKey(event)"
                                        Width="100%" TextMode="Password"></asp:TextBox>

                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Confirm Saving Account No."></asp:Label>
                                    <span class="mandotry">*</span>
                                </td>
                                <td class="style17">
                                    <asp:TextBox autocomplete="off" ID="TxtBankAC_conf" runat="server" MaxLength="20" onkeypress="return isNumberKey(event)"
                                        Width="100%"></asp:TextBox>

                                </td>
                            </tr>
                      
                        </table>
                    </fieldset>
                </asp:Panel>

    <table>

    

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
        </table>


      <fieldset class="fieldset" style="width: 90%">
            <legend class="Legend">-: Uploaded Document:- </legend>
            <table width="100%" class="table">
                <tr align="center">
                    <td colspan="4">
                        <asp:GridView ID="GrdUpdl" runat="server" AutoGenerateColumns="False" DataKeyNames="Doc_id"
                            CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" ForeColor="#561420" />
                            <Columns>
                               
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
                                <%--            <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />--%>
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
                        <br />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr id="tr" runat="server" visible="false">
                    <%--        <td style="text-align: center">
                    <asp:Button ID="btnSaveStatus" runat="server" Text="Save Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                        BorderColor="#561420" ValidationGroup="a" />
                </td>--%>
                    <td style="text-align: center">
                        <%--<asp:Button ID="btnLock" runat="server" Text="Auto Verify all" Width="181px" Style="text-align: center"
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                            ValidationGroup="a" />--%>
                    </td>
                    <%--                      <td style="text-align: center" class="auto-style1">
                    <asp:Button ID="btn_prnt" runat="server" Text="Print Receipt" Width="181px" Style="text-align: center"
                        BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420"
                        ValidationGroup="a" />
                </td>--%>
                    <td>
                        <%--<asp:Button ID="btn_cancel" runat="server" Text="Back" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />--%>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </fieldset>
      <table style="vertical-align: top" width="100%">




                    <tr>
                        <td align="center" class="restd">
                            <asp:Button ID="btn_save" runat="server" BackColor="#561420" BorderColor="#561420"
                                Font-Bold="True" ForeColor="White" OnClientClick="Confirm(this.id)" Text="Update" />
                        </td>
                     
                    </tr>
                </table>
     
</asp:Content>
