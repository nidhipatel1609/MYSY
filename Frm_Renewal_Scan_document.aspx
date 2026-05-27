<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/renewalmaster.Master" CodeBehind="Frm_Renewal_Scan_document.aspx.vb" Inherits="CMScholarship.Frm_Renewal_Scan_document" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            text-align: center;
            color: #FF0000;
        }
    </style>
    <script lang="JavaScript" type="text/javascript">
        function click() {
            if (event.button == 2) { alert('Sorry, right click is not allowed...') }
        }
        document.onmousedown = click
    </script>
    <script type="text/javascript">
        function openInNewTab() {
            window.document.forms[0].target = '_blank';
            setTimeout(function () { window.document.forms[0].target = ''; }, 0);
        }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <br />
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset class="fieldset" style="width: 90%">
        <legend class="Legend">-: Scanned Documents to be Uploaded (Max size upto 500KB for JPEG/JPG
            Document):- </legend>
        <table width="100%" class="table">
            <tr>
                <td align="right" colspan="4">
                    <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                        Width="20px" Visible="false" />
                    <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                        Width="21px" Visible="false" />
                    <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"></asp:Label>
                </td>
            </tr>

            <tr>
                <td class="td-label">
                    Select Your Document
                </td>
                <td class="td-data">
                    <asp:DropDownList ID="ddl_Doc" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ReqValidDoc" runat="server" ControlToValidate="ddl_Doc"
                        ErrorMessage="Select Document" ForeColor="Red" Font-Bold="True"></asp:RequiredFieldValidator>
                </td>
                <td class="td-data">
                    <asp:FileUpload ID="FileUpload1" runat="server" />
                </td>
                <td class="td-data">
                    <asp:Button ID="btn_updl" runat="server" Text="Upload" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"/>
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    <asp:Label ID="lbl_no" runat="server" Visible="false" Text="Enter Your Certificate No"></asp:Label>
                </td>
                <td class="td-data">
                    <asp:TextBox ID="txt_certiNo" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_certiNo"
                        WatermarkText="Enter Your Certificate No">
                    </asp:TextBoxWatermarkExtender>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="style1">
                    Scanned Documents must be in&nbsp; JPEG/JPG?PDF Format
                </td>
            </tr>
        </table>
    </fieldset>

            <%--<fieldset class="fieldset" style="width: 90%">
        <legend class="Legend">-: Other documents(Max size upto 500KB for JPEG/JPG and 3MB 
            for PDF
            Document) :- </legend>
        <table width="100%" class="table">
                <tr>
                <td colspan="4" class="style1">
                    ઉપર જણાવેલ તમામ ડોક્યુમેન્ટ પૈકી કોઈ ડોક્યુમેન્ટમાં એક થી વધારે ફાઈલ અપલોડ કરવી જરુરી જણાય તો જ આ ડોક્યુમેન્ટ
અપલોડ કરવા
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    Select Your Document
                </td>
                <td class="td-data">
                    <asp:DropDownList ID="ddl_Doc0" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                </td>
                <td class="td-data">
                    <asp:FileUpload ID="FileUpload2" runat="server" Font-Bold="True" 
                        ForeColor="#333333"  />
                </td>
                <td class="td-data">
                    <asp:Button ID="btn_updl_2" runat="server" Text="Upload"  BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"/>
                </td>
            </tr>
            <tr>
                <td class="td-label">
                    &nbsp;</td>
                <td class="td-data">
                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_certiNo"
                        WatermarkText="Enter Your Certificate No">
                    </asp:TextBoxWatermarkExtender>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="style1">
                 Scanned Documents must be in JPEG/JPG Format (IT return form can be uploaded in PDF)
                </td>
            </tr>
        </table>
    </fieldset>--%>


    <fieldset class="fieldset" style="width: 90%">
        <legend class="Legend">-: Uploaded Document:- </legend>
        <table width="100%" class="table">
          

            <tr align="center">
                <td colspan="4">
                    <asp:GridView ID="GrdUpdl" runat="server" AutoGenerateColumns="False" DataKeyNames="student_id"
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
                            <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />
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
            <tr>
            <td> 
           
           
            
            </td><td></td>
            </tr>
        
          
            
        </table>
<%--        <table>
        <tr>
        <td>  <asp:Button ID="btn_back" runat="server" Text="Back" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
            <asp:Button ID="btn_next" runat="server" Text="Next" BackColor="#561420" Font-Bold="True" ForeColor="White" BorderColor="#561420" />
        </td>

        
        </tr>
        
        </table>--%>


    </fieldset>
</asp:Content>
