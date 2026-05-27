<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="PFMS_Generate_bill.aspx.vb" Inherits="CMScholarship.PFMS_Generate_bill" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" BackColor="#F6F0ED"
        Width="100%">
        <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1" BackColor="#F6F0ED">
            
            <ContentTemplate>
                <div>
                    <asp:Panel ID="Pnl_login" runat="server" Width="80%">
                        <fieldset style="width: 90%">
                            <legend>-:PFMS PYMT Bill Preparation:-</legend>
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
                                <tr runat="server" id="trradio">
                                    <td runat="server" id="Tdrd" align="right" style="color: #5D2832;" 
                                        class="style19">
                                        Payemnt Mode:
                                    </td>

                                    <td runat="server" id="tdrsdio"   style="width: 75%;"  align="left">
                                        <asp:RadioButtonList ID="rbl_paymentmode" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                        >
                                        <asp:ListItem Value="A" Selected="True">Aadhar Based</asp:ListItem>
                                        <asp:ListItem Value="U">Acoount Based</asp:ListItem>
                                    </asp:RadioButtonList>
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
                    <div id="divDocVerification" runat="server" visible="False">
                        <table width="100%" class="table" align="center">
                            <tr>
                                <td class="style17">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                </td>
                            </tr>
                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:Students Availabel For Bill Creation:- </legend>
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
                                                            <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                            <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                                
                                                     <asp:BoundField DataField="sch_year" HeaderText="Scholarship Year" />
                                                      <asp:BoundField DataField="renewal_type" HeaderText="Renewal type" />
                                                     <asp:BoundField DataField="psch_year" HeaderText="Phase Year" />
                                                     <asp:BoundField DataField="Benificiary_Id" HeaderText="CPSMS ID" />
                                                        <asp:BoundField DataField="StudentId" HeaderText="Student ID" />
                                                     <asp:BoundField DataField="Applockdate" HeaderText="Application Lock Date" />
                                                    <asp:BoundField DataField="Student" HeaderText="Student Name" />                                                                                                     
                                                   
                                                    <asp:BoundField DataField="aadhar_no" HeaderText="Aadhar No" />
                                                     <asp:BoundField DataField="AadhVerfyLock" HeaderText="Aadhaar Lock" />
                                                    <asp:BoundField DataField="AadhVerfyName" HeaderText="Name as per Aadhaar" />
                                                      <asp:BoundField DataField="Benificiary_Name_As_Per_PFMS" HeaderText="Name as per Bank Acount" />
                                                    <asp:BoundField DataField="Bank_name" HeaderText="Bank Name" />
                                                    <asp:BoundField DataField="Bank_ifsc_code" HeaderText="IFSC Code" />
                                                    <asp:BoundField DataField="Bank_AC" HeaderText="Bank Account No" />
                                                   <asp:TemplateField HeaderText="Scholarship Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lbltotal_amount"  runat="server" 
                                                Text='<%# Eval("total_amount")%>'  />
                                        </ItemTemplate> 
                                                       <ItemStyle HorizontalAlign="Center" />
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
                     <div id="div_btn" runat="server" visible="False">
                        <table style="text-align: center" align="center">
                            <tr>
                                <td align="center">&nbsp;<asp:Button ID="btn_cancel" runat="server" Text="Create New Bill" BackColor="#561420"
                                    BorderColor="#561420" BorderStyle="Groove" ForeColor="White" />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_batchhistory" runat="server" >
                        <table width="100%" class="table" align="center">
                           
                            <tr>
                                <td class="style18" align="center">
                                    <fieldset style="width: 90%">
                                        <legend>-:Bill History:- </legend>
                                        <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" align="center"
                                                DataKeyNames="bill_id" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                                                BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                                                <Columns>
                                                   
                                                    <asp:BoundField DataField="bill_id" HeaderText="Bill ID" />
                                                    <asp:BoundField DataField="GenerateDate" HeaderText="Bill Ceated Date" />
                                                    <asp:BoundField DataField="Phase_id" HeaderText="Phase ID" />
                                                    <asp:BoundField DataField="Phase_name" HeaderText="Bill Description" />


                                                    <asp:TemplateField HeaderText="Total Benificary" >
        <ItemTemplate>
       <asp:LinkButton runat="server" ID="tot_attend_upload" Text='<%# Bind("Total_students")%>' OnClick="Totalbeni"  CommandArgument='<%#Eval("bill_id").ToString() + ";" + Eval("Phase_id").ToString()%>'   ></asp:LinkButton>
         </ItemTemplate>
                                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                                        <ItemStyle Font-Bold="False" ForeColor="Black" HorizontalAlign="Center" />
       </asp:TemplateField>
                                                    
                                                    
                                                     <asp:BoundField DataField="XmlFileName" HeaderText="Request XML File" Visible="False" />
                                                     <asp:BoundField DataField="CreatedDate" HeaderText="Request Created Date" Visible="False" />
                                                       <asp:BoundField DataField="XmlReqFileDownloaddDate" HeaderText="Request Download Date" Visible="False" />
                                                     <asp:BoundField DataField="XmlReqFileUploadedDate" HeaderText="Request Uplod Date" Visible="False" />
                                                  
                                                     <asp:BoundField DataField="Group_Status_FileLevel_Status" HeaderText="File status" Visible="False" />
                                                     <asp:BoundField DataField="XmlResFileName" HeaderText="XML Response File Name" Visible="False" />
                                                    <asp:BoundField DataField="Accepted" HeaderText="Accepted" Visible="False" />
                                                     <asp:BoundField DataField="Rejected" HeaderText="Rejected" Visible="False" />
                                                    <asp:BoundField DataField="pemding" HeaderText="Pending" Visible="False" />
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
