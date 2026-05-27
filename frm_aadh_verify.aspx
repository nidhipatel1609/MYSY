<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_aadh_verify.aspx.vb" Inherits="CMScholarship.frm_aadh_verify" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Styles/Manualy_site/style.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style17
        {
            width: 8%;
        }
        
        .style20
        {
            width: 168px;
        }
        
        .style21
        {
            width: 79%;
            margin-left: 80px;
        }
        
        .style22
        {
            width: 235px;
        }
        
        .auto-style1
        {
            height: 35px;
        }
        .style23
        {
            height: 23px;
        }
    </style>
    <script type="text/javascript">
        function openInNewTab() {
            window.document.forms[0].target = '_blank';
            setTimeout(function () { window.document.forms[0].target = ''; }, 0);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Student Parameters for Physical Verification:-</legend>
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
                <tr>
                    <td align="right" style="width: 25%;">
                
                    </td>
                    <td style="width: 25%;">
                        <asp:RadioButtonList ID="rbl_app" runat="server" AutoPostBack="True" Visible="false"
                            RepeatDirection="Horizontal" TextAlign="Left" Enabled="False">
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
                <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="100%">
                    <tr>
                        <td align="right" id="std" visible="true" class="style17">
                            Standard
                        </td>
                        <td id="std1" visible="true" width="26%">
                            <asp:RadioButtonList ID="rbl_std" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="S">10th(SSC)</asp:ListItem>
                                <asp:ListItem Value="H" Selected="True">12th(HSC)</asp:ListItem>
                                <asp:ListItem Value="D">DtoD</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td align="right" runat="server" id="td_s1">
                            &nbsp;&nbsp; Stream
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
                        <td align="right" class="style17">
                            Board
                        </td>
                        <td style="width: 25%;">
                            <asp:DropDownList ID="ddl_board" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="ReqValidDDLBoard" runat="server" ControlToValidate="ddl_board"
                                ErrorMessage="Select Board" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right" style="width: 25%;">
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
                        <td class="style17">
                        </td>
                        <td align="right">
                            Seat No
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_seatno" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="ReqValidSeatNo" runat="server" ControlToValidate="txt_seatno"
                                ErrorMessage="Enter Your SeatNo" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                        </td>
                    </tr>
                    <%--   <tr>
                        
                    </tr>--%>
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
                            BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                        <asp:HiddenField ID="stu_hdn" runat="server" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div id="divStudentDetails" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Candidate Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td colspan="4" align="right">
                        <strong>Application Print Id:</strong>
                        <asp:Label ID="lbl_print" runat="server" Text="Label" Style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="right">
                        Studentid
                    </td>
                </tr>
                <tr>
                    <td width="20%" class="style23">
                        Name
                    </td>
                    <td width="55%" class="style23">
                        <asp:Label ID="lbl_name" runat="server" Text="Label"></asp:Label>
                    </td>
                    <td width="15%" class="style23">
                        
                    </td>
                    <td width="15%" class="style23">
                    
                    </td>
                </tr>

            </table>
        </fieldset>
    </div>
    <div id="divAadhdata" runat="server" visible="false">
        <fieldset style="width: 90%">
            <legend>-:Candidate's Aadhaar Details :-</legend>
            <table align="center" class="Login" width="100%">
                <tr>
                    <td align="right" class="style22">
                        Student Name as Aadhaar Card
                    </td>
                    <td class="style21">
                        <asp:TextBox ID="txt_aadhname" runat="server" Width="385px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValidtxtaadh" runat="server" ControlToValidate="txt_aadhname"
                            ErrorMessage="Insert student name as Aadhaar" ForeColor="Red" Font-Bold="True"
                            ValidationGroup="a"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="style21" colspan="2" align="center">
                        <asp:Label ID="Label1" runat="server" Text="કૃપા કરીને, ઉપરોક્ત બૉક્સમા જો આધારકાર્ડ પ્રમાણે નામ ન હોય તો સુધારવુ, તો જ આધાર વેરિફિકેશન શક્ય થશે."
                            Font-Bold="True" ForeColor="Red"></asp:Label>&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style22">
                        Aadhaar Card Number
                    </td>
                    <td class="style21">
                        <asp:Label ID="lbl_Aadhnum" runat="server" Text="Label"></asp:Label>
                        <%--                        <asp:TextBox ID="txt_Aadhnum" runat="server" Width="157px" MaxLength="12" Enabled="False"></asp:TextBox>
                        &nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="reqvalidtxtaadhnum" runat="server" ControlToValidate="txt_Aadhnum"
                            ErrorMessage="Insert Aadhaar number" ForeColor="Red" Font-Bold="True" ValidationGroup="a"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style22">
                        Gender as Aadhaar Card
                    </td>
                    <td class="style21">
                        <asp:Label ID="lbl_gender" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style22">
                        Aadhaar status:
                    </td>
                    <td valign="middle" class="style20">
                        <asp:Label ID="lbl_status" runat="server" Text="Pending" Font-Bold="True" Font-Italic="True"></asp:Label>
                        &nbsp;
                        <asp:LinkButton ID="lbn_Aadhar" runat="server" ValidationGroup="a">Check Aadhaar Status</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <%--<marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                            scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" /> Aadhaar service will not work on 22th September 2017 (Friday) from 11:00 to 18:00.</marquee>--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="divDocVerification" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Document Verification:- </legend>
            <table width="100%" class="table" align="center">
                <tr>
                    <td>
                        <%--<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/frm_stu_docs.aspx">view all documents</asp:HyperLink>--%>
                        <asp:LinkButton ID="LinkButton1" runat="server" Visible="false">View all documents</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td class="td-data">
                        <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                            DataKeyNames="Doc_Id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                            BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                            <Columns>
                                <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" Text="Show Document" CommandArgument='<%# Eval("Doc_ID") %>'
                                            runat="server" OnClick="DownloadFile" OnClientClick="openInNewTab();"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EditRowStyle ForeColor="#561420" />
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="div_btn" runat="server">
        <table style="text-align: center" align="center">
            <tr>
                <td style="text-align: center" class="auto-style1">
                    <%--<asp:Button ID="btnSaveStatus" runat="server" Text="Save Verification Status" Width="181px"
                        Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                        BorderColor="#561420" ValidationGroup="a" />--%>
                </td>
                <td style="text-align: center" class="auto-style1">
                </td>
                <td style="text-align: center" class="auto-style1">
                </td>
                <td class="auto-style1">
                    <asp:Button ID="btn_cancel" runat="server" Text="Back" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
