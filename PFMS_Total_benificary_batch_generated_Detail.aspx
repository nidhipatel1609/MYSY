<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="PFMS_Total_benificary_batch_generated_Detail.aspx.vb" Inherits="CMScholarship.PFMS_Total_benificary_batch_generated_Detail" %>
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
               
      
                 
                    <div id="div_batchhistory" runat="server">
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
                                        <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" align="center"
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

