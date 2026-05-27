<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="PFMS_VerifyBill.aspx.vb" Inherits="CMScholarship.PFMS_VerifyBill" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" BackColor="#F6F0ED"
        Width="100%">
        <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1" BackColor="#F6F0ED">
            <HeaderTemplate>
            </HeaderTemplate>
            <ContentTemplate>
                <div>
                    <asp:Panel ID="Pnl_login" runat="server" Width="80%">
                        <fieldset style="width: 90%">
                            <legend>-:PFMS Bill History:-</legend>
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
                                            <asp:Button ID="btn_getdata" runat="server" Text="Get Data" BackColor="#561420" BorderColor="#561420"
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
                                        <legend>-:Generate XMl For Bills:- </legend>
                                        <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GVphase" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="Bill_id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="Bill_id" HeaderText="Bill ID" />
                                                    <asp:BoundField DataField="GenerateDate" HeaderText="Bill Created Date" />
                                                    <asp:BoundField DataField="Phase_id" HeaderText="Phase ID" />
                                                    <asp:BoundField DataField="Phase_name" HeaderText="Phase Name" />



                                                    <asp:TemplateField HeaderText="Total Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_attend_upload" Text='<%# Bind("Total_students")%>' OnClick="Totalbeni" CommandArgument='<%#Eval("Bill_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="Total_amount" HeaderText="Total Amount" />




                                                    <asp:TemplateField HeaderText="View & Verify Benificary List" Visible="False">
                                                        <ItemTemplate>
                                                            <asp:Button ID="btn_viewbeni" runat="server" Text="View Benificary" CommandName="Viewbeni" CommandArgument="<%# Container.DataItemIndex %>"
                                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Generate Bill XML">
                                                        <ItemTemplate>
                                                           
                                                            <asp:Button ID="btn_geneatexml" runat="server" Text="Generate Bill" CommandName="generatexml" CommandArgument="<%# Container.DataItemIndex %>"
                                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White"  Visible="true"/>
                                                             <asp:Label ID="lbl_generatexmldate" runat="server" Text='<%# Bind("CreatedDate")%>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:BoundField DataField="XmlFileName" HeaderText="Bill Request XML File" />

                                                    <asp:TemplateField HeaderText="Request XML Download">
                                                        <ItemTemplate>
                                                          
                                                            <asp:Button ID="btn_Downloadxml" runat="server" Text="Download XML" CommandName="downloadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" Visible="true" />
                                                               <asp:Label ID="lbl_downloaddatedate" runat="server" Text='<%# Bind("XmlReqFileDownloaddDate")%>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Request XML Upload">
                                                        <ItemTemplate>

                                                            <asp:FileUpload ID="FileUpload1" runat="server" Font-Bold="True"
                                                                ForeColor="#333333" Visible="true" />
                                                        
                                                            <asp:Button ID="btn_uploadxml" runat="server" Text="Upload XML" CommandName="Uploadxml" CommandArgument="<%# Container.DataItemIndex %>"
                                                                BackColor="#561420" BorderColor="#561420" BorderStyle="Groove" ForeColor="White" Visible="true" />
                                                                <asp:Label ID="lbl_uploadxmldate" runat="server" Text='<%# Bind("XmlReqFileUploadedDate")%>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="5%" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Left" />
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="Res_GrpSts_Ack" HeaderText="File Status" />
                                                    <asp:BoundField DataField="Res_GrpStsRsnInf_Rsn_Cd_Ack" HeaderText="File status Code" />
                                                    <asp:BoundField DataField="Res_GrpStsRsnInf_Rsn_AddtlInf_Ack" HeaderText="File Status Reason" />



                                                    <asp:TemplateField HeaderText="Payment Accepted Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_accp" Text='<%# Bind("Accepted")%>' OnClick="TotalAccp" CommandArgument='<%#Eval("Bill_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Payment Rejected Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_rjct" Text='<%# Bind("Rejected")%>' OnClick="TotalRJCT" CommandArgument='<%#Eval("Bill_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Payment Pending Benificary">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="tot_pend" Text='<%# Bind("Pending")%>' OnClick="TotalPend" CommandArgument='<%#Eval("Bill_id").ToString() + ";" + Eval("Phase_id").ToString()%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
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


                      <div id="div_bill" runat="server" visible="False">
                          
                        <table width="100%" class="table" align="center">
                          
                            <tr>

                                <td>
         <asp:Button ID="btn_back" runat="server" Text="Back" BackColor="#561420" BorderColor="#561420"
                                                BorderStyle="Groove" ForeColor="White" />
&nbsp;&nbsp;&nbsp;</td>
                                </td>
                            </tr>

                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:PYMT Beneficiary Detail:- </legend>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420"><Columns>


                                                      <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
<asp:BoundField DataField="Bill_Id" HeaderText="Bill ID" />
<asp:BoundField DataField="Phase_id" HeaderText="Phase ID" />

<asp:BoundField DataField="sch_year" HeaderText="Scholarship Year" />
<asp:BoundField DataField="Phase_Year" HeaderText="Phase Year" />
<asp:BoundField DataField="StudentId" HeaderText="Student ID" />
                                                    <asp:BoundField DataField="Student_Name" HeaderText="Benificiary Name" />
                                                    <asp:BoundField DataField="renewal_id" HeaderText="Renewal No" Visible="False" />
                                                    <asp:BoundField DataField="renewal_type" HeaderText="Renewal type" />
                                                    <asp:BoundField DataField="AadhVerfyLock" HeaderText="Aadhaar Lock" />
<asp:BoundField DataField="Applockdate" HeaderText="Student Application Lock Date" Visible="False" />

                                                    
                                                 
  <asp:BoundField DataField="AadhVerfyName" HeaderText="Name As per Aadhaar" />
                                                    <asp:BoundField DataField="Aadhaar_Number_SOSE" HeaderText="Aadhaar No" />
                                                    <asp:BoundField DataField="Bank_Name_BICFI" HeaderText="Bank Name" />
                                                    <asp:BoundField DataField="Branch_Id_BrnchId" HeaderText="IFSC Code" />
                                                    <asp:BoundField DataField="Bank_Account_Number_BBan" HeaderText="Bank Account No" />
                                                        <asp:BoundField DataField="Beni_Code_CPSMSId" HeaderText="Benificary Code" />
                                                   
                                                    <asp:BoundField DataField="benificaryName_as_per_bank" HeaderText="Benificiary Name As per Bank" />
                                                    <asp:BoundField DataField="totalamount" HeaderText="Scholarship Amount" />
                                                     <asp:BoundField DataField="Res_Payment_Credit_Status" HeaderText="Benificiary Status" />
                                                     <asp:BoundField DataField="Res_Rejection_Reason_Code" HeaderText="Rejection Code" />
                                                    <asp:BoundField DataField="Res_Rejection_Narration" HeaderText="Rejection Reason" />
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
            </ContentTemplate>
        </asp:TabPanel>
        <%--<asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel2" TabIndex="1" BackColor="#F6F0ED">
            <HeaderTemplate>
                Print Phase</HeaderTemplate>
            <ContentTemplate>
                <div>
                </div>
            </ContentTemplate>
        </asp:TabPanel>--%>
    </asp:TabContainer>
</asp:Content>

