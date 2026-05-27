<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="uni_lock.aspx.vb" Inherits="CMScholarship.uni_lock" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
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
         <asp:Label ID="Label1" runat="server" Text="Lock Enrollment Numbers" 
             Font-Bold="True" Font-Size="Large" ForeColor="#5D2832"></asp:Label>
     </td>
     </tr>
     
     </table>

    <asp:Panel ID="Pnl_login" runat="server">

            <fieldset style="width: 90%">
            <legend>-: Student Data :-</legend>
                
                <br />

                   <div id="divStudentDetails" runat="server" visible="true">
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                    <table width="100%">
                    <tr align="center"><td><asp:GridView ID="GVDocument" runat="server" HeaderStyle-Height="30px" Width="100%" DataKeyNames="StudentId">
                                                            <Columns>
                                  <%--  <asp:BoundField DataField="StudentId" HeaderText="StudentId" />
                                    <asp:BoundField DataField="SeatNo" HeaderText="SeatNo" />
                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
                                  <asp:BoundField DataField="Enroll_no" HeaderText="StudentName" />--%>
                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_SelectedIndexChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox1_SelectedIndexChanged" />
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
                     
                </asp:GridView></td></tr>
                    <tr  id="tr_lbl" runat ="server" visible="false">
                    <td>Nothing pending to lock or No Enrollement Numbers are entered. </td>
                    </tr>
                    <tr id="tr_bnt" runat ="server" visible="false">
                    <td>
                    <asp:Button ID="btn_save" runat="server" Text="Lock" />
                    <asp:Button ID="btn_cancel" runat="server" ForeColor="#0066FF" Text="Cancel" />
                    </td>
                    <td>  </td>
                    </tr>
                    </table>
                    
                        
                        
    </div>
            </fieldset>

            






        
    </asp:Panel>
 
    <div id="div1" runat="server" visible="false">
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
    </div>


  
  
    
    
    
    
    
    
  



</asp:Content>
