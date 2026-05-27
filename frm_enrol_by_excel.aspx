<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="frm_enrol_by_excel.aspx.vb" Inherits="CMScholarship.frm_enrol_by_excel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <style type="text/css">
        .style16
        {
            height: 19px;
        }
        .style17
        {
            width: 33%;
            height: 19px;
        }
        .style18
        {
            width: 33%;
            margin-left: 80px;
        }
        .style19
        {
            width: 33%;
            margin-left: 80px;
            height: 19px;
        }
        .style20
        {
            width: 60%;
            margin-left: 80px;
            height: 19px;
        }
        .Login
        {
            width: 77%;
        }
        .style21
        {
            height: 19px;
            width: 19%;
        }
        .style22
        {
            width: 19%;
        }
        .style23
        {
            height: 19px;
            width: 20%;
        }
        .style24
        {
            width: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Both">
        <div id="Unidetails" runat="server" visible="true">
            <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
            <fieldset style="width: 90%">
                <legend>-: Student enrolment upload:- </legend>
                <table>
                    <tr>
                        <td>
                            <div style="padding: 5px;">
                                <a href="Noticeboard/enrolment_insert.xlsx" target="_newtab" style="text-decoration: none;
                                    color: #5D2832;">Format for enrolment excel sheet</a></div>
                        </td>
                        <td rowspan="4">
                        <tr>
                        <td> 
                            <asp:Label ID="lbl_yel" runat="server" Visible="False" 
                                Text="Some values are not appropriate according to the database.These highlighted (yellow) values needs to be removed frm Excel sheet." 
                                BackColor="Black" Font-Bold="True" ForeColor="Yellow"></asp:Label></td>
                        </tr>
                        <tr>
                        <td><asp:Label ID="lbl_red" runat="server" Visible="False" 
                                Text="Selected (red) student are already locked please remove them from excel sheet." 
                                BackColor="White" Font-Bold="True" ForeColor="Red"></asp:Label>
                            <br />
                            <asp:Label ID="lbl_green" runat="server" BackColor="White" Font-Bold="True" 
                                ForeColor="#336600" 
                                Text="Selected (Green) student are not verified at help-center please remove them from excel sheet." 
                                Visible="False"></asp:Label>
                            </td>
                        </tr>
                           
                            
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                            <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="GridView1" runat="server"  BackColor="White" BorderColor="#561420"
                            BorderStyle="Solid" BorderWidth="1px" CellPadding="4" ForeColor="#561420">
                            
                          
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btn_save" runat="server" Text="Save" Visible="False" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </asp:Panel>
</asp:Content>
