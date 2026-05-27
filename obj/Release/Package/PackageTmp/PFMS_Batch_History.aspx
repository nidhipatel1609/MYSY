<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="PFMS_Batch_History.aspx.vb" Inherits="CMScholarship.PFMS_Batch_History" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <script type="text/javascript">
        function Confirm() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("Do you want to Approve?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>





    <div>
        <asp:Panel ID="Pnl_login" runat="server" Width="80%">
            <fieldset style="width: 90%">
                <legend>-:Generate Batch:-</legend>
                <table id="Table2" runat="server" cellpadding="2" cellspacing="2" align="center"
                    width="90%">

                    <tr id="Tr1" runat="server">
                        <td id="Td1" align="right" style="color: #5D2832;" runat="server"
                            class="style19">Commissionerate
                        </td>
                        <td id="Td2" style="width: 60%;" runat="server">
                            <asp:DropDownList ID="ddl_commi" runat="server" AutoPostBack="True" CssClass="dropdown"
                                Width="500px">
                            </asp:DropDownList>
                        </td>
                    </tr>


                    <tr id="tr_ren" runat="server">
                        <td id="Td5" align="right" style="color: #5D2832;" runat="server"
                            class="style19">Select Phase:
                        </td>
                        <td id="Td6" style="width: 75%;" runat="server">
                            <asp:DropDownList ID="ddl_phase" runat="server" AutoPostBack="True" CssClass="dropdown"
                                Width="500px">
                                <asp:ListItem Text="All" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>


                <asp:Panel ID="Panel_keybord" runat="server">
                    <table id="Table1" runat="server" cellpadding="2" cellspacing="2" align="left" width="90%">
                        <tr id="Tr3" align="center" runat="server">
                            <td id="Td7" style="color: #5D2832" colspan="4" runat="server">
                                <asp:Button ID="btn_getdata" runat="server" Text="Get data" BackColor="#561420" BorderColor="#561420"
                                    BorderStyle="Groove" ForeColor="White" />&#160;&nbsp;&nbsp;</td>
                        </tr>
                    </table>
                </asp:Panel>
            </fieldset>
        </asp:Panel>

        <div id="div_batchhistory" runat="server">
            <table width="100%" class="table" align="center">

                <tr>
                    <td class="style18" align="center">
                        <fieldset style="width: 90%">
                            <legend>-:Batch History:- </legend>
                            <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" align="center"
                                    DataKeyNames="Batch_id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                    BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No.">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Batch_id" HeaderText="Batch ID" />
                                        <asp:BoundField DataField="GenerateDate" HeaderText="Batch Created Date" />
                                        <asp:BoundField DataField="Phase_id" HeaderText="Phase ID" />
                                        <asp:BoundField DataField="Phase_name" HeaderText="Phase Name" />



                                        <asp:TemplateField HeaderText="Total Students">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="tot_attend_upload" Text='<%# Bind("Total_students")%>' OnClick="Totalbeni" CommandArgument='<%#Eval("Batch_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                        </asp:TemplateField>






                                        <asp:TemplateField Visible="false" HeaderText="View Benificiary" >
                                            <ItemTemplate>
                                                <asp:Button ID="btn_viewbeni" runat="server" Text="View Benificiary" CommandName="viewbeni" CommandArgument="<%# Container.DataItemIndex %>"
                                                    BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="false" HorizontalAlign="Left" Width="5%"  />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="XML Generate" Visible="false">
                                            <ItemTemplate>
                                                <asp:Button ID="btn_geneatexml" runat="server" Text="Generate XML" CommandName="generatexml" CommandArgument="<%# Container.DataItemIndex %>"
                                                    BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="XmlFileName" HeaderText="Request XML FileName" />
                                        <asp:BoundField DataField="CreatedDate" HeaderText="Request File Created Date" />
                                        <asp:BoundField DataField="XmlReqFileUploadedDate" HeaderText="Request File Uploaded Date" />

                                     
                                        <asp:BoundField DataField="XmlDoc" HeaderText="XML" Visible="false" />


                                        
                                                    <asp:TemplateField HeaderText=" Accepted Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_accp" Text='<%# Bind("Accepted")%>' OnClick="TotalAccp" CommandArgument='<%#Eval("Batch_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText=" Rejected Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_rjct" Text='<%# Bind("Rejected")%>' OnClick="TotalRJCT" CommandArgument='<%#Eval("Batch_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Pending Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_pend" Text='<%# Bind("Pending")%>' OnClick="TotalPend" CommandArgument='<%#Eval("Batch_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                     


                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Button ID="btn_Downloadxml" runat="server" Text="Download XML" CommandName="downloadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                    BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                        </asp:TemplateField>


                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>

                                                <asp:FileUpload ID="FileUpload1" runat="server" Font-Bold="True" 
                                                    ForeColor="#333333" />

                                                <asp:Button ID="btn_uploadxml" runat="server" Text="Upload XML" CommandName="Uploadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                    BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Download response" Visible="false">
                                            <ItemTemplate>


                                                <asp:Button ID="btn_Resxml" runat="server" Text="Download Response" CommandName="resxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                    BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                            </ItemTemplate>
                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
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
                                <br />
                            </asp:Panel>
                        </fieldset>
                    </td>


                </tr>
            </table>
        </div>

    </div>
    <%--</contenttemplate>--%>
    <%--</asp:TabPanel>--%>
</asp:Content>
