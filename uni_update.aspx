<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/university.Master" CodeBehind="uni_update.aspx.vb" Inherits="CMScholarship.uni_update" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-: Student ID :-</legend>
            <table width="100%">
            <tr><td>Year</td>
            <td>
                &nbsp;<asp:DropDownList ID="DDLYear" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            </tr>

            <tr>
            <td>University</td>
            <td>
                <asp:DropDownList ID="DDLUni" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            </tr>

            <tr>
            <td>Institude</td>
            <td>
                <asp:DropDownList ID="DDLInstitute" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            </tr>
            
            <tr>
            <td>Student</td>
            <td>
                <asp:DropDownList ID="DDLstu" runat="server">
                </asp:DropDownList>
            </td>
            </tr>
            
            </table>
       
            <table id="Table3" runat="server" cellpadding="2" cellspacing="2" align="center"
                width="90%">
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />
                        <%--<asp:Button ID="btn_ok" runat="server" Style="text-align: center" Text="GET Student Details" />--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <div id="divStudentDetails" runat="server" visible="false">
        <%--    <tr>
                            <td class="style16">
                                Renewal for Academic year 
                            </td>
                            <td class="td-data">
                                &nbsp;</td>
                        </tr>--%>
       
        
        <fieldset style="width: 90%">
                    <legend>-: Student Details:- </legend>
                    <table style="width:100%">
                    <tr width="100%">
                    <td>
                    <table align="right" style="height: 13px; width: 170%;" >
                                    <tr>
                                        <td colspan="3" style="margin-left: 40px" class="style26">
                                            <asp:Label ID="lbl_ren_yr" runat="server" Text="Label"
                                                ForeColor="Red" Font-Bold="True"></asp:Label><br />
                                            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                        </td>
                                        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                    </tr>
                                    <tr>
                                        <td align="right" class="style1" >
                                            &nbsp;</td>
                                        <td >
                                            &nbsp;</td>
                                        <td align="right">
                                            <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                                                Width="20px" Visible="false" />
                                            <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                                Width="21px" Visible="false" />
                                            <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" 
                                                Style="font-weight: 700" Width="200px"></asp:Label>
                                        </td>
                                    </tr>
                                </table></td></tr><tr width="100%"><td>
                    <table width="100%"   >
                        <tr >
                            <td colspan="2">
                                
                            </td>
                        </tr>
                        <u>
                          <tr  >
                            <td class="style32" >
                                Name:</td>
                            <td >
                                <asp:Label ID="lbl_name" runat="server" Text="Label" Font-Bold="True"></asp:Label>

                            </td>
                        </tr>
                        </u>
                         <tr  >
                            <td class="style32" >
                                Gender:  
                            </td>
                            <td >
                                <asp:Label ID="lbl_hscyr" runat="server" Text="Label" Font-Bold="True"></asp:Label>

                            </td>
                        </tr>





                <tr  >
                            <td class="style32" >
                                Name Of the University&nbsp;
                            </td>
                            <td class="td-data" >
                                <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                  <asp:Label ID="lbl_uni" runat="server" Text="Label" Font-Bold="True"></asp:Label>

                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" >
                                Name of the Programme 
                            </td>
                            <td class="td-data" >
                                <%--          <tr  >
                            <td class="style32" >
                                Scholarship Amount received for previous year (Rs.)  
                            </td >
                            <td class="td-data" >
                                <asp:Label ID="lbl_pre_eli_amt" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr> --%>
                                <asp:Label ID="lbl_programe" runat="server" Text="Label" Font-Bold="True"></asp:Label>

                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" >
                                Name of the Institute 
                            </td>
                            <td class="td-data" >
                                <%--  <td class="style32" >
                               Bank information 
                            </td>
                            <td class="td-data" >
                               <asp:Label ID="lbl_bank_info" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr> 

                             <tr  >
                            <td class="style32" >
                               Bank IFSC code 
                            </td>
                            <td class="td-data" >
                               <asp:Label ID="lbl_bnk_ifsc" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr> 
                           
                             <tr  >
                            <td class="style32" >
                               Bank account number  
                            </td>
                            <td class="td-data" >
                               <asp:Label ID="lbl_bnk_act" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr> --%>
                                 <asp:Label ID="lbl_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>

                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" >
                                Name of the Branch 
                            </td>
                         
                            <td >
                            <asp:Label ID="lbl_course" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" >
                                Type of Institute 
                            </td>
                            <td >
                            <asp:Label ID="lbl_Type_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" >
                                Yearly Tution Fees (Rs.)
                            </td >
                            <td class="td-data" >
                              <asp:Label ID="lbl_pre_fees" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr> 
                        <%--<tr  >
                            <td class="style32" >
                              Aadhar card number   
                            </td>

                            <td>
                            <table>
                                <tr>
                                    
                                    <td>
                                        <asp:TextBox ID="txt_aadhar" runat="server" MaxLength="12" 
                                            onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                            </td>

                            </tr> 



                            <tr  >
                            <td class="style32" >
                              Ration card number   
                            </td>
                            <td>
                            <table>
                                <tr>
                                    
                                    <td>
                                        <asp:TextBox ID="txt_ration" runat="server" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                            </td>
                            </tr> --%>
                              <tr  >
                                  <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>

                                     <tr >
                            <td class="style32" >
                               Enrollment number
                            </td>
                            <td class="td-data" >
                               <asp:Label ID="lbl_en_no" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                            </td>
                            </tr>

                            </table>
                        
                        </td><td>

                          <asp:GridView ID="GVDocument" runat="server" AutoGenerateColumns="False" align="center"
                            OnRowDataBound="OnRowDataBound" DataKeyNames="Doc_Id" BackColor="White" BorderColor="#3366CC"
                            BorderStyle="Solid" BorderWidth="1px" CellPadding="4">
                            <Columns>
                                <asp:BoundField DataField="Doc_Id" HeaderText="DocID" />
                                <asp:BoundField DataField="Doc_Name" HeaderText="Document" />
                              
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" Text="Show" CommandArgument='<%# Eval("Doc_ID") %>'
                                            runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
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
                             
                               <fieldset style="width: 90%">
                               <legend>-: Student Details to be varified by university:-</legend>
            <table id="studetailuni" runat="server" cellpadding="2" cellspacing="2" align="center">

                              <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>



                     
                           


                    
                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                         <tr  >
                            <td class="style32" 
                                 >
                                Exam System <span class="mandotry">*</span>
                            </td>
                            <td class="td-data" 
                                 >
                               <asp:RadioButtonList ID="rbl_sys" runat="server" RepeatDirection="Horizontal" 
                                    AutoPostBack="True" Height="20px" Width="250px" RepeatLayout="Flow">
                                    <asp:ListItem Value="1">Yearly </asp:ListItem>   
                                    <asp:ListItem Value="0">Semester</asp:ListItem>
                                   
                                </asp:RadioButtonList>


                            </td>
                        </tr>
                        
                            <tr  >
                                <td class="style32" 
                                    >
                                    Result System <span class="mandotry">*</span>
                                </td>
                                <td class="td-data" 
                                     >
                                    <asp:RadioButtonList ID="rbl_result" runat="server" AutoPostBack="True" 
                                        RepeatDirection="Horizontal" Width="250px" Height="20px" 
                                        RepeatLayout="Flow">
                                        <asp:ListItem Value="1">Mark </asp:ListItem>
                                        <asp:ListItem Value="0">Grade</asp:ListItem>
                                        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                    </asp:RadioButtonList>
                                </td>
                                </tr>

                                <tr>
                                <td></td>
                                <td>&nbsp;</td></tr>

                                  <tr runat="server" id ="ma_row" visible="false"  >
                                      <td class="style17" >
                                         Marks obtained <span class="mandotry">*</span> 
                                          <br />
                                          <asp:Label ID="Label2" runat="server" ForeColor="Red" 
                                              Text="(Please enter total marks obtained for all subjects )"></asp:Label>
                                      </td>
                                      <td class="style18" >

                                      <table width="100%">
                                   
                                      <tr runat="server" id="m1" visible="false" >
                                      <td width="70%">
                                          For
                                          <asp:Label ID="sem1" runat="server" align="right" Text="Semester" ></asp:Label>
                                          &nbsp;total marks obtained</td><td width="10%">
                                              <asp:TextBox ID="m_1_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)" AutoPostBack="True"></asp:TextBox>
                                          </td><td width="10%">out of</td><td class="style33">
                                          <asp:TextBox ID="m_1_2" runat="server" Width="40px" 
                                              onkeypress="return isNumberKey(event)" OnTextChanged="m_1_2_TextChanged" AutoPostBack="True"></asp:TextBox>
                                          </td>
                                          <td>=</td><td width="10%">
                                              <asp:TextBox ID="m_1_3" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                              </td><td>%</td>
                                      </tr>
                                       <tr runat="server" id="m2" visible="false">
                                      <td width="70%">
                                          &nbsp;For
                                          <asp:Label ID="sem2" runat="server" align="right" Text="Semester" ></asp:Label>
                                           &nbsp;total marks obtained</td><td width="10%">
                                               <asp:TextBox ID="m_2_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)" AutoPostBack="True"></asp:TextBox>
                                           </td><td width="10%">out of</td><td class="style33">
                                           <asp:TextBox ID="m_2_2" runat="server" Width="40px" onkeypress="return isNumberKey(event)" OnTextChanged="m_2_2_TextChanged" AutoPostBack="True"></asp:TextBox>
                                           </td>
                                           <td>=</td><td width="10%">
                                               <asp:TextBox ID="m_2_3" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                              </td><td> %</td>
                                      </tr>
                                      

                               

                                      
                                      </table>
                                      </td>
                                        </tr>

                    <tr id ="gr_row" runat="server" visible="false"   >
                               
                                    <td  class="style32"  >
                                        Grade(SPI)
                                    <span class="mandotry">*<br /> </span>
                                    &nbsp;<asp:Label ID="Label3" runat="server" ForeColor="Red" 
                                            Text="(Please enter total marks obtained for all subjects )"></asp:Label>
                                    </td>
                                    <td >
                                    <table>
                                                <tr runat="server" id="gr1" visible="false">
                                      <td width="20%">
                                          <asp:Label ID="sp1" runat="server" align="right" Text="Semester"></asp:Label>
                                           </td><td class="style24">
                                               <asp:TextBox ID="g_1" runat="server" Width="40px" onkeypress="return isNumberKey(event)" 
                                                            AutoPostBack="True"></asp:TextBox>
                                           </td><td>SPI out of</td><td>
                                           <asp:DropDownList ID="ddl_g_1" runat="server" AutoPostBack="True">
                                               <asp:ListItem Selected="True">5</asp:ListItem>
                                               <asp:ListItem>10</asp:ListItem>
                                           </asp:DropDownList>
                                           </td>
                                           <td>Equivalent percentage</td><td class="style25">
                                                    <asp:TextBox ID="g_1_1" runat="server" AutoPostBack="True" 
                                                        onkeypress="return isNumberKey(event)" Width="40px"></asp:TextBox>
                                                    </td>
                                      </tr>
                                      
                                       <tr runat="server" id="gr2" visible="false">
                                      <td width="20%">
                                          <asp:Label ID="sp2" runat="server" align="right" Text="Semester"></asp:Label>
                                           </td><td class="style24">
                                               <asp:TextBox ID="g_2" runat="server" Width="40px" 
                                                   onkeypress="return isNumberKey(event)" AutoPostBack="True"></asp:TextBox>
                                           </td><td>SPI out of</td><td>
                                              <asp:DropDownList ID="ddl_g_2" runat="server" AutoPostBack="True">
                                                  <asp:ListItem Selected="True">5</asp:ListItem>
                                                  <asp:ListItem>10</asp:ListItem>
                                              </asp:DropDownList>
                                           </td>
                                           <td>Equivalent percentage</td><td class="style25">
                                               <asp:TextBox ID="g_2_1" runat="server" AutoPostBack="True" 
                                                   onkeypress="return isNumberKey(event)" Width="40px"></asp:TextBox>
                                           </td>
                                      </tr>

                                   


                                      
                                      </table>
                                    
                                    
                                    </td>
                               
                               </tr>

                             <tr  >
                            <td class="style32" >
                                Is your attendance more than 75%?<span class="mandotry">*</span>
                            </td>
                            <td class="td-data" >
                                <asp:RadioButtonList ID="rdl_attendance" runat="server" 
                                        RepeatDirection="Horizontal" Width="250px" Height="20px" 
                                    RepeatLayout="Flow">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                    </asp:RadioButtonList>
                            </td>
                        </tr>

                         <tr  >
                            <td class="style32" >
                                Is any disciplinary action has been taken by institute against you? <span class="mandotry">*</span>
                            </td>
                            <td class="td-data" >
                                <asp:RadioButtonList ID="rdl_discipline" runat="server" AutoPostBack="True" 
                                        RepeatDirection="Horizontal" Width="250px" Height="20px" 
                                    RepeatLayout="Flow">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                    </asp:RadioButtonList>
                            </td>
                        </tr>

                         <tr runat="server" id="dis1" visible="false" >
                                      
                                      
                                      <td class="style32">Please enter details<span class="mandotry">*</span></td>
                                      <td>
                                          <asp:TextBox ID="txt_desp_det" runat="server" Width ="56%"></asp:TextBox>
                                      
                                      </td>
                                      </tr>

                                     
                       
                        <tr  >
                            <td class="style32" >
                                Yearly Tution Fees (Rs.)<span class="mandotry">*</span>
                            </td>
                            <td class="td-data" >
                                <asp:TextBox ID="txt_tut_fees" runat="server" onblur="GetAlert()" 
                                    onkeypress="return isNumberKey(event)" AutoPostBack="True"></asp:TextBox>
                            </td>
                        </tr>
                        <tr  >
                            <td class="style32" 
                                >
                                Yearly Other Fees (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="style31"  >
                                <asp:TextBox ID="txt_oth_fees" runat="server" onblur="GetAlert()" 
                                    onkeypress="return isNumberKey(event)" AutoPostBack="True"></asp:TextBox>
                            </td>
                        </tr>
                        <tr   >
                            <td class="style32" >
                                Yearly Total Fees (Rs.)</td>
                            <td class="td-data" >
                                <asp:TextBox ID="txt_Tot_fees" runat="server" Enabled="False" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                <asp:HiddenField ID="hdn_tot" runat="server" />
                            </td>
                        </tr>
                         
                            

                        <tr  >
                            <td align="center" colspan="2" >
                                <asp:Button ID="btn_save" runat="server" Text="Save" />
                    <asp:Button ID="btnLock" runat="server" Text="Lock" Width="47px" 
                                    Style="text-align: center; margin-top: 0px;" 
                                    OnClientClick="return confirmation();" Height="30px"  />
                                <asp:Button ID="btn_cancel" runat="server" ForeColor="#0066FF" Text="Cancel" />
                            </td>
                           
                        </tr>

                    </table>
                 
                </fieldset>
    </div>
    <div id="div1" runat="server" visible="false">
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
    </div>
</asp:Content>
