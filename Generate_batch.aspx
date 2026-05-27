<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Generate_batch.aspx.vb" Inherits="CMScholarship.Generate_batch" %>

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
                Generate Batch (Benificiary Verification)
            </HeaderTemplate>
            <ContentTemplate>
                <div id="divmain" runat="server">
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
                                            <asp:Button ID="btn_getdata" runat="server" Text="Get Data for Benificiary Registration" BackColor="#561420" BorderColor="#561420"
                                                BorderStyle="Groove" ForeColor="White" />&#160;&nbsp;&nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>
                    </asp:Panel>
                    <div id="divDocVerification" runat="server" visible="False">
                        <table width="100%" class="table" align="center">
                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:Students For Benificiary Registration:- </legend>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                                    <asp:BoundField DataField="renewal_id" HeaderText="Renewal No" Visible="False" />
                                                    <asp:BoundField DataField="renewal_type" HeaderText="Renewal Type" />
                                                    <asp:BoundField DataField="AadhVerfyLock" HeaderText="Aadhaar Lock" />
                                                    <asp:BoundField DataField="AadhVerfyName" HeaderText="Name As per Aadhaar" />
                                                    <asp:BoundField DataField="aadhar_no" HeaderText="Aadhaar No" />
                                                    <asp:BoundField DataField="Bank_name" HeaderText="Bank Name" />
                                                    <asp:BoundField DataField="Bank_ifsc_code" HeaderText="IFSC Code" />
                                                    <asp:BoundField DataField="Bank_AC" HeaderText="Bank Account No" />

                                                    <asp:BoundField DataField="benificaryName_as_per_bank" HeaderText="Benificiary Name As per Bank" />
                                                    <asp:BoundField DataField="totalamount" HeaderText="Scholarship Amount" />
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
                    <div id="div_btn" runat="server" visible="False">
                        <table style="text-align: center" align="center">
                            <tr>
                                <td align="center">&nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Create New Batch" BackColor="#561420"
                                    BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_batchhistory" runat="server">
                        <table width="100%" class="table" align="center">

                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:Created Batch History:- </legend>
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



                                                 
                                                    <asp:BoundField DataField="Accepted" HeaderText="Total Accepted" Visible="False" />
                                                    <asp:BoundField DataField="Rejected" HeaderText="Total Rejected" Visible="False" />
                                                    <asp:BoundField DataField="Pending" HeaderText="Total Pending" Visible="False" />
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




                       <div id="div1" runat="server" visible="False">
                        <table width="100%" class="table" align="center">
                            <tr>

                                <td>
         <asp:Button ID="btn_back" runat="server" Text="Back" BackColor="#561420" BorderColor="#561420"
                                                BorderStyle="Groove" ForeColor="White" />&#160;&nbsp;&nbsp;</td>
                                </td>
                            </tr>

                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:Total Benificary Detail:- </legend>
                                        <asp:Panel ID="Panel3" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="StudentId" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                    
                                                    <asp:TemplateField HeaderText="Sr No.">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                                           
                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                                    <asp:BoundField DataField="Student_Name" HeaderText="StudentName" />
                                                    <asp:BoundField DataField="renewal_id" HeaderText="Renewal No" Visible="False" />
                                                    <asp:BoundField DataField="renewal_type" HeaderText="Renewal type" />
                                                    <asp:BoundField DataField="AadhVerfyLock" HeaderText="Aadhaar Lock" />
                                                      <asp:BoundField DataField="AadhVerfyName" HeaderText="Name As per Aadhaar" />
                                                    <asp:BoundField DataField="Aadhaar_Number_SOSE" HeaderText="Aadhaar No" />
                                                    <asp:BoundField DataField="Bank_Name_BICFI" HeaderText="Bank Name" />
                                                    <asp:BoundField DataField="Branch_Id_BrnchId" HeaderText="IFSC Code" />
                                                    <asp:BoundField DataField="Bank_Account_Number_BBan" HeaderText="Bank Account No" />
                                                   
                                                    <asp:BoundField DataField="benificaryName_as_per_bank" HeaderText="Benificiary Name As per Bank" />
                                                    <asp:BoundField DataField="totalamount" HeaderText="Scholarship Amount" />
                                                    <asp:BoundField DataField="Res_Beneficiary_Status_CstmrSts" HeaderText="Benificiary Status" />
                                                     <asp:BoundField DataField="Res_RejectionReason_Code_Cd" HeaderText="Rejection Code" />
                                                    <asp:BoundField DataField="Res_RejectionReason_Narration_AddtlInf" HeaderText="Rejection Reason" />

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

            </ContentTemplate>
        </asp:TabPanel>

        

    </asp:TabContainer>
</asp:Content>
