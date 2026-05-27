<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/university.Master" CodeBehind="uni_gv_update.aspx.vb" Inherits="CMScholarship.uni_gv_update" %>


<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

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
     <table width="100%">
     <tr align="center">
     <td>
         <asp:Label ID="Label1" runat="server" Text="Update Enrollment Numbers" 
             Font-Bold="True" Font-Size="Large" ForeColor="#5D2832"></asp:Label>
     &nbsp;<asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
         <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
     </td>
     </tr>
     
     </table>

    <asp:Panel ID="Pnl_login" runat="server">
   <%-- <fieldset style="width: 90%">--%>
  <%--  <legend>-: Update Enroll Numbers :-</legend>--%>
          
                       <%-- </fieldset>--%>

            






        <fieldset style="width: 90%">
            <legend>-: Select Student Data :-</legend>
            
            
            
            
            
            
            
            <table width="100%">
               <%-- <tr>
                    <td>
                        Year
                    </td>
                    <td>
                        &nbsp;<asp:DropDownList ID="DDLYear" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>--%>

     
                <tr>
                    <td>
                        Student
                    </td>
                    <td>
                        <asp:DropDownList ID="DDLstu" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                <td>
                <asp:GridView ID="GrdUpdl" runat="server" AutoGenerateColumns="False" DataKeyNames="studentid"
                        CellPadding="4" ForeColor="#333333" GridLines="None">
                        <AlternatingRowStyle BackColor="White" ForeColor="#561420" />
                        <Columns>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblsrno" runat="server" Text='<%# Eval("StudentId") %>'>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Student Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblname" runat="server" Text='<%# Eval("Student") %>'>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Passing Year" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lbldocid" runat="server" Text='<%# Eval("HSCYear") %>'>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           <%-- <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />--%>
                            <asp:TemplateField HeaderText="Enroll">
                                <ItemTemplate>
                                
                                    <asp:TextBox ID="txt_enroll" runat="server" ></asp:TextBox>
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
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
        <fieldset style="width: 90%">
            <legend>-: Student Details:- </legend>
            <table style="width: 100%">
                <tr width="100%">
                    <td>
                        <table align="right" style="height: 13px; width: 170%;">
                            <tr>
                               <%-- <td colspan="3" style="margin-left: 40px" class="style26">
                                    <asp:Label ID="lbl_ren_yr" runat="server" Text="Label" ForeColor="Red" Font-Bold="True"></asp:Label><br />--%>
                                    <%-- </asp:RadioButtonList>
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
                           
                --%>
                                </td>
                                <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                            </tr>
                            <tr>
                                <td align="right" class="style1">
                                    &nbsp;
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td align="right">
                                    <asp:Image ID="ing_lock" runat="server" Height="16px" ImageUrl="~/image/lock.png"
                                        Width="20px" Visible="false" />
                                    <asp:Image ID="img_unlock" runat="server" Height="16px" ImageUrl="~/image/unlock.png"
                                        Width="21px" Visible="false" />
                                    <asp:Label ID="lbl_lock_status" runat="server" ForeColor="#000099" Style="font-weight: 700"
                                        Width="200px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr width="100%">
                    <td>
                        <table width="100%">
                            <tr>
                                <td colspan="2">
                                </td>
                            </tr>
                            <u>
                                <tr>
                                    <td class="style32">
                                        Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lbl_name" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                    </td>
                                </tr>
                            </u>
                            <tr>
                                <td class="style32">
                                    Gender:
                                </td>
                                <td>
                                    <asp:Label ID="lbl_hscyr" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Name Of the University&nbsp;
                                </td>
                                <td class="td-data">
                                    <%-- </asp:RadioButtonList>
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
                           
                --%>
                                    <asp:Label ID="lbl_uni" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Name of the Programme
                                </td>
                                <td class="td-data">
                                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                                    <asp:Label ID="lbl_programe" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Name of the Institute
                                </td>
                                <td class="td-data">
                                    <%-- </asp:RadioButtonList>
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
                           
                --%>
                                    <asp:Label ID="lbl_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Name of the Branch
                                </td>
                                <td>
                                    <asp:Label ID="lbl_course" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Type of Institute
                                </td>
                                <td>
                                    <asp:Label ID="lbl_Type_inst" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="style32">
                                    Yearly Tution Fees (Rs.)
                                </td>
                                <td class="td-data">
                                    <asp:Label ID="lbl_pre_fees" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                            <tr>
                                <%-- </asp:RadioButtonList>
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
                           
                --%>
                                <tr visible="false">
                                    <td class="style32" >
                                        Enrollment number
                                    </td>
                                    <td class="td-data">
                                        <asp:Label ID="lbl_en_no" runat="server" Text="Label" Font-Bold="True"></asp:Label>
                                    </td>
                                </tr>
                        </table>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </fieldset>
        <fieldset style="width: 90%">
            <legend>-: Student Details to be varified by university:-</legend>
            <table id="studetailuni" runat="server" cellpadding="2" cellspacing="2" align="center">
                <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%><%-- </asp:RadioButtonList>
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
                           
                --%>
                
              
             
                <tr>

                    <td class="style32">
                        Student's Enrollment number <span class="mandotry">*</span>
                    </td>
                    <td class="td-data">
                        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                        <asp:TextBox ID="txt_enroll" runat="server"></asp:TextBox>
                        <asp:Button ID="btn_save" runat="server" Text="Save" />
                        <asp:Button ID="btn_cancel" runat="server" ForeColor="#0066FF" Text="Cancel" />
                    </td>
                </tr>
                <%-- </asp:RadioButtonList>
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
                           
                --%><%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%><%-- </asp:RadioButtonList>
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
                           
                --%><%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%><%-- </asp:RadioButtonList>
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
                           
                --%><%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                <%-- </asp:RadioButtonList>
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
                           
                --%>
                <tr>
                <td>
                
                </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="div1" runat="server" visible="false">
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
    </div>

    <div>
      <fieldset style="width: 90%">
            <legend>-: Student Data :-</legend>
            <rsweb:ReportViewer ID="RV_Enrollment" runat="server" Height="172px" 
        Width="100%" ShowBackButton="False" ShowCredentialPrompts="False" 
                    ShowDocumentMapButton="False" ShowExportControls="False" 
                    ShowFindControls="False" 
                    ShowParameterPrompts="False" ShowPrintButton="False" 
                    ShowPromptAreaButton="False" ShowToolBar="False" 
                    ShowWaitControlCancelLink="False" ShowZoomControl="False">
    </rsweb:ReportViewer>
                <br />
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server">
            </asp:ObjectDataSource>
                <br />
            </fieldset>
    
    </div>
  
  
    
    
    
    
    
    
  



</asp:Content>
