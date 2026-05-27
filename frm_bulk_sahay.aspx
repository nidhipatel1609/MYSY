<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_bulk_sahay.aspx.vb" Inherits="CMScholarship.frm_bulk_sahay" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
    <script type="text/javascript">
        function Confirm(button_id) {

            if (document.getElementById(button_id).value == "Disqualify") {

                if (confirm("These student-sahay will be zero and you can not modify it, are you sure?")) {

                    document.getElementById('hdn_txt').value = "Yes";
                } else {

                    document.getElementById('hdn_txt').value = "No";
                }
            }
        }

    </script>
    <style type="text/css">
        .style16
        {
            width: 171px;
        }
        .style17
        {
            width: 93px;
        }
        .style18
        {
            width: 199px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%">
        <tr align="center">
            <td>
                <asp:Label ID="Label1" runat="server" Text="Bulk Disqualify" Font-Bold="True" Font-Size="Large"
                    ForeColor="#5D2832"></asp:Label>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr align="center">
            <td class="style18" align="right">
                <strong>Institute type </strong>
            </td>
            <td class="style17" align="left">
                <asp:DropDownList ID="ddl_itype" runat="server">
                    <asp:ListItem Text="Government" Value="G" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Grant-in-Aid" Value="A"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="dropdown" align="right">
                <strong>Hostel type</strong>
            </td>
            <td class="style16" align="left">
                <asp:DropDownList ID="ddl_htype" runat="server">
                    <asp:ListItem Text="Not live in hostel" Value="N" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Live in Government hostel" Value="G"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td align="left">
                <asp:Button ID="btn_search" runat="server" Text="Search" BackColor="#561420" Font-Bold="True"
                    ForeColor="White" />
                <asp:HiddenField ID="hdn_txt" runat="server" ClientIDMode="Static" />
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" colspan="5">
                <asp:LinkButton ID="LinkButton1" runat="server">View report</asp:LinkButton>
            </td>
        </tr>
    </table>
    <asp:Panel ID="Pnl_login" runat="server" Visible="false">
        <fieldset style="width: 90%">
            <legend>-: Student Data :-</legend>
            <br />
            <div id="divStudentDetails" runat="server" visible="true">
                <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
                <table width="100%">
                    <tr align="center">
                        <td>
                            <asp:GridView ID="GVDocument" runat="server" BackColor="White" BorderColor="#561420"
                                BorderStyle="Solid" BorderWidth="1px" CellPadding="4" ForeColor="#561420" DataKeyNames="StudentId"
                                AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField DataField="HSCSeatNo" HeaderText="SeatNo" />
                                    <asp:BoundField DataField="Student" HeaderText="StudentName" />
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
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr id="tr_lbl" runat="server" visible="false">
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr id="tr_bnt" runat="server" visible="false">
                        <td>
                            <asp:Button ID="btn_save" runat="server" Text="Disqualify" BackColor="#561420" Font-Bold="True"
                                ForeColor="White" OnClientClick="Confirm(this.id)" />
                            <asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                                ForeColor="White" />
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </div>
        </fieldset>
    </asp:Panel>
    <div id="div1" runat="server" visible="false">
        <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>
    </div>
</asp:Content>
