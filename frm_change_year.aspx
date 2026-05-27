<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_change_year.aspx.vb" Inherits="CMScholarship.frm_change_year" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <script type="text/javascript">


        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
    <script type="text/javascript">
        function confirmation() {
            if (confirm('You cannot modify data after lock, are you sure you want to Lock?')) {
                return true;
            } else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Tab
        specialKeys.push(46); //Delete
        specialKeys.push(36); //Home
        specialKeys.push(35); //End
        specialKeys.push(37); //Left
        specialKeys.push(39); //Right
        function IsAlphaNumeric(e) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
            document.getElementById("error").style.display = ret ? "none" : "inline";
            return ret;
        }
    </script>
    <style type="text/css">
        .Login
        {
            width: 77%;
        }
        .style22
        {
            width: 19%;
        }
        .style25
        {
            width: 28%;
        }
        .style26
        {
            width: 13%;
        }
        .auto-style1
        {
            height: 33px;
        }
        .style28
        {
            width: 202px;
        }
    </style>
    <style type="text/css">
        .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 300px;
            height: 140px;
        }
        .style29
        {
            height: 19px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters:-</legend>
            <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="right" style="width: 25%;">
                        Select Hardware
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_hrd" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="1">Keyboard</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">Barcode Reader</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr runat="server" id="rw_renn" visible="false">
                    <td align="right" style="width: 25%;">
                        Select Application
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="0" Selected="True">Fresh</asp:ListItem>
                            <asp:ListItem Value="1">Renewal</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr runat="server" id="rw_ren" visible="false">
                    <td align="right" style="width: 25%;">
                        Select Renewal
                    </td>
                    <td style="width: 25%;">
                        <asp:DropDownList ID="ddl_ren" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                            TextAlign="Left">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="Panel_keybord" runat="server" Visible="false">
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style22">
                            Standard
                        </td>
                        <td id="std1" visible="true" class="style25">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1" class="style26">
                            &nbsp;HSC&nbsp; Stream
                        </td>
                        <td align="left" runat="server" id="td_s2">
                            <asp:RadioButtonList ID="rbl_stream" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                TextAlign="Left">
                                <asp:ListItem Value="1">Science</asp:ListItem>
                                <asp:ListItem Value="2">General</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" class="style22">
                            Board
                        </td>
                        <td class="style25">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" class="style26">
                            Passing Year
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_yr" runat="server" AutoPostBack="True" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLYear" runat="server" ControlToValidate="ddl_yr"
                                ErrorMessage="Select Year" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="style22">
                        </td>
                        <td align="right" class="style25">
                            Seat No
                        </td>
                        <td align="left" class="style26">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnl_barcode" runat="server" Visible="false">
                <table id="Table4" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">
                    <tr>
                        <td align="right" style="width: 25%;">
                            Student Details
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
                            BackColor="#561420" Font-Bold="True" ForeColor="White" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div runat="server" visible="false" id="dv_studata">
        <fieldset style="width: 90%">
            <legend>-:Change student Scholarship Year:- </legend>
            <table style="border: thin solid #5D2832; background-color: white; width: 836px;
                font-style: normal; color: #5D2832; font-weight: normal;" visible="false" id="tbl_info"
                runat="server">
                <tr>
                    <td align="right">
                    Studentid
                    </td>
                    <td align="left">
                        :<asp:Label ID="lbl_su" runat="server" ></asp:Label>
                    </td>
                    <td align="right">
                    Student Name
                    </td>
                    <td align="left">
                        :<asp:Label ID="lbl_stu_name" runat="server" ></asp:Label>
                    </td>
                </tr>
                            <tr>
                    <td align="right" class="style29">
                    Passing Year
                    </td>
                    <td align="left" class="style29">
                        :<asp:Label ID="lbl_pas_yr" runat="server" ></asp:Label>
                    </td>
                    <td align="right" class="style29">
                  
                        Admission Year:</td>
                    <td align="left" class="style29">
                   
                        <asp:Label ID="lbl_adm" runat="server" ></asp:Label>
                   
                    </td>
                </tr>
            </table>
            <table>
                <tr runat="server" id="rw_F">
                    <td colspan="2">
                        <asp:GridView ID="GVFresh" runat="server" AutoGenerateColumns="False" 
                         
                            PageSize="15" Width="833px">
                            <Columns>

                                <asp:TemplateField ItemStyle-Width="10%" HeaderText="Application">
                                    <ItemTemplate>
                                        <asp:Label ID="lblapp" runat="server" Text='<%# Eval("App")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10%" HeaderText="sch_year">
                                    <ItemTemplate>
                                        <asp:Label ID="lblsch_year"  runat="server" Text='<%# Eval("sch_year")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10%" HeaderText="kcg_status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblkcg_status" runat="server" Text='<%# Eval("kcg_status")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="40%" HeaderText="Phase_name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPhase_name" runat="server" Text='<%# Eval("Phase_name")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10%" HeaderText="Tution Sahay">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltutionfee"  runat="server" Text='<%# Eval("tution_fee_sahay")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Width="10%" HeaderText="Hostel Sahay">
                                    <ItemTemplate>
                                        <asp:Label ID="lblhostel"  runat="server" Text='<%# Eval("hostel_sahay")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-Width="10%" HeaderText="Book Sahay">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbook" runat="server" Text='<%# Eval("book_sahay")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-Width="5%"  >
                                   <HeaderTemplate  >
                                   </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload"   DataField="renewal_id" Text="select" CommandArgument='<%# Eval("sch_year").ToString()%>'
                                            runat="server" OnClick="select_student"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--  <asp:CommandField ShowSelectButton ="True"  />--%>
                                <%-- <asp:CommandField ShowEditButton="True"  />--%>
                            </Columns>
                            <FooterStyle BackColor="White" ForeColor="#003399" />
                            <HeaderStyle  BackColor="White"
                             ForeColor="#561420"/>
                            <PagerStyle BackColor="White" ForeColor="#003399" HorizontalAlign="center" />
                            <RowStyle BackColor="White" ForeColor="#003399"    HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>
                    </td>
                </tr>
                <%--      <EditItemTemplate>
                                    <asp:Label ID="lblstudentid" Width="20%" runat="server" Text='<%# Eval("studentid")%>'></asp:Label>
                                </EditItemTemplate>--%>
            </table>
            <%--             <FooterTemplate>
                                        <asp:Label ID="lblstudentid" Width="20%" runat="server" Text='<%# Eval("studentid")%>'></asp:Label>
                                    </FooterTemplate>--%>
            <table style="border: thin solid #5D2832; background-color: white; width: 836px;
                font-style: normal; color: #5D2832; font-weight: bold;" visible="false" id="stable"
                runat="server">
                <tr>
                    <td align="right" class="style28">
                        Old scholarship Year:<asp:Label ID="lbl_passyr" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        Actual scholarship Year:
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="DDL_sch" runat="server" CssClass="dropdown">
                        </asp:DropDownList>
                        <td align="center">
                            <asp:Button ID="Button1" runat="server" Text="Preview" Style="text-align: center"
                                BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <asp:HiddenField ID="hdn_fld" runat="server" />
                            <cc1:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panel1" TargetControlID="hdn_fld"
                                CancelControlID="btnClose" BackgroundCssClass="modalBackground">
                            </cc1:ModalPopupExtender>
                            <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" align="center" 
                                Style="" BorderColor="#54141B">
                            <asp:Label ID="Label1" runat="server" ForeColor ="#54141B" ></asp:Label>
                                <asp:TextBox ID="TXT_otp" runat="server"></asp:TextBox>
                                <asp:Button ID="upload2" runat="server" Text="Yes" Style="text-align: center"
                                    BackColor="#561420" Font-Bold="True" ForeColor="White" />
                                <asp:Button ID="btnClose" runat="server" Text="Cancel" Style="text-align: center"
                                    BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            </asp:Panel>
                        </td>
                    </td>
                </tr></table>
                <table>
                <tr>
                    <td colspan="4" align="center">
                        <asp:Panel ID="pnl_prev" runat="server" align="center" Visible="false" Width ="100%">
                             <asp:GridView ID="gdpop" runat="server" Width="836px" 
                                 RowStyle-HorizontalAlign ="Center" Font-Bold="False" >
                            
                            <HeaderStyle  BackColor="White"
                             ForeColor="#561420"/>
                            <PagerStyle BackColor="White" ForeColor="#003399" HorizontalAlign="center" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                              
                                </asp:GridView>
                            <asp:Button ID="Button2" runat="server" Text="Update" Style="text-align: center"
                                BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <asp:Button ID="Button3" runat="server" Text="Close" Style="text-align: center" BackColor="#561420"
                                Font-Bold="True" ForeColor="White" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
</asp:Content>
