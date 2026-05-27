<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master"
    CodeBehind="Frm_Renewal_Scan_document_oth.aspx.vb" Inherits="CMScholarship.Frm_Renewal_Scan_document_oth" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
    <asp:Panel ID="pnl_oth" runat="server" Visible="true">
        <div runat="server" id="dv_upload">
            <fieldset class="fieldset" style="width: 90%">
                <legend class="Legend">-: Other documents(Max size upto 500KB for JPEG/JPG and 3MB for
                    PDF Document) :- </legend>
                <table width="100%" class="table">
                    <%-- <tr>
                <td colspan="4" class="style1">
                    ઉપર જણાવેલ તમામ ડોક્યુમેન્ટ પૈકી કોઈ ડોક્યુમેન્ટમાં એક થી વધારે ફાઈલ અપલોડ કરવી જરુરી જણાય તો જ આ ડોક્યુમેન્ટ
અપલોડ કરવા
                </td>
            </tr>--%>
                    <tr>
                        <%--

                <td  colspan="4" align ="center" style="color: #FF0000">
                    You can upload maximum 8 documents
                </td>--%>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="color: #FF0000; font-size: xx-large">
                            <asp:Label ID="Label1" runat="server" Text=" After properly uploading pending documents please get it verified at 
                    helpcenter.You can upload maximum 8 documents.Upload only those documents which 
                    has to be ask in your status page.Your application can get rejected if asked 
                    document is not uploaded properly.After properly uploading pending documents please get it verified at 
                    helpcenter.You can upload maximum 8 documents.Upload only those documents which 
                    has to be ask in your status page.Your application can get rejected if asked 
                    document is not uploaded properly.પેન્ડિંગ દસ્તાવેજોને યોગ્ય રીતે અપલોડ કર્યા પછી કૃપા કરીને તેને હેલ્પસેંટર પર 
                    ચકાસી લો.આપની પાસેથી status pageમા જેટલા ખૂટતા ડૉક્યુમેન્ટ માંગ્યા હોય એટલા જ 
                    ડૉક્યુમેન્ટ અપલોડ કરવા. આઠથી વધારે ડૉક્યુમેન્ટ અપલોડ કરી શકાસે નહી.ખોટા 
                    ડોક્યુમેન્ટ અપલોડ કરવાથી તમારી અરજી રદ કરી શકાય છે."></asp:Label>
                        </td>
                    </tr>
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
                            <asp:DropDownList ID="ddl_Doc0" runat="server" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                        <td class="td-data">
                            <asp:FileUpload ID="FileUpload2" runat="server" Font-Bold="True" ForeColor="#333333" />
                        </td>
                        <td class="td-data">
                            <asp:Button ID="btn_updl_2" runat="server" Text="Upload" BackColor="#561420" Font-Bold="True"
                                ForeColor="White" BorderColor="#561420" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="color: #FF0000">
                            Scanned Documents must be in JPEG/JPG/PDF Format 
                        </td>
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
    </asp:Panel>
</asp:Content>
