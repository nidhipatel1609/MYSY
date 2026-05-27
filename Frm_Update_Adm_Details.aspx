<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="Frm_Update_Adm_Details.aspx.vb" Inherits="CMScholarship.Frm_Update_Adm_Details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .defInput
        {
        }
    </style>
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">






        function GetAlert() {
            if (document.getElementById('<%= txt_tut_fees.ClientID%>').value == '') {
                document.getElementById('<%= txt_tut_fees.ClientID%>').value = 0;
                var T = 0;

            }
            else {
                var T = parseInt(document.getElementById('<%= txt_tut_fees.ClientID%>').value)


            }
            //var T = parseInt(document.getElementById('<%= txt_tut_fees.ClientID%>').value)
            if (document.getElementById('<%= txt_oth_fees.ClientID%>').value == '') {
                var O = 0;
                document.getElementById('<%= txt_oth_fees.ClientID%>').value = 0;

            }
            else {
                var O = parseInt(document.getElementById('<%= txt_oth_fees.ClientID%>').value)


            }

            var sum = T + O;

            //  alert(sum);
            document.getElementById('<%= txt_Tot_fees.ClientID%>').value = sum;
            document.getElementById('<%=hdn_tot.ClientID%>').value = sum;
            var yr = parseInt(document.getElementById('<%= ddl_duration.ClientID%>').value)
            // var total = yr * sum


            //            if (total > 750000) {

            //                document.getElementById('rbl_amount_2').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'none';
            //                document.getElementById('tbl_7lac').style.display = 'inline-table';

            //            }

            //            else if (total <= 400000) {
            //                document.getElementById('rbl_amount_0').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'none';
            //                document.getElementById('tbl_7lac').style.display = 'none';
            //            }
            //            else if (total > 400000 || total <= 750000) {

            //                document.getElementById('rbl_amount_1').checked = true;
            //                document.getElementById('tbl_4lac').style.display = 'inline-table';
            //                document.getElementById('tbl_7lac').style.display = 'none';
            //            }


        }

        function isCharKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123)) || charCode == 32)

                return true;

            return false;
        }
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }



        function Confirm() {
            // var confirm_value = document.createElement("INPUT");
            //  confirm_value.type = "hidden";
            // confirm_value.name = "confirm_value";
            if (confirm("Your Admission Details Will Be Locked and You Can't Update it, Are You Sure?")) {
                // confirm_value.value = "Yes";
                document.getElementById('hdn_txt').value = "Yes";
            } else {
                // confirm_value.value = "No";
                document.getElementById('hdn_txt').value = "No";
            }
            //document.forms[0].appendChild(confirm_value);
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
            <ContentTemplate>
                <fieldset style="width: 90%">
                    <legend>-: Update Admission Details:- </legend>
                    <table width="100%">
                        <tr runat="server" id="hide" visible="false">
                            <td class="td-label">
                                Have you taken Admission within Gujarat or Other State?
                            </td>
                            <td class="td-data">
                                <%--<asp:DropDownList ID="ddl_state" runat="server" AutoPostBack="True">
                                    <asp:ListItem Value="-1">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">Gujarat</asp:ListItem>
                                    <asp:ListItem Value="0">Other</asp:ListItem>
                                </asp:DropDownList>--%>
                                <asp:RadioButtonList ID="rbl_state" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">
                                    <asp:ListItem Value="1" Selected="True">Gujarat</asp:ListItem>
                                    <asp:ListItem Value="0">Other</asp:ListItem>
                                </asp:RadioButtonList>
                                <asp:TextBox ID="txt_oth_state" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_oth_state"
                                    WatermarkText="Enter State " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                        </tr>

                         <tr>
                    <td>
                        Department
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" 
                            >
                        </asp:DropDownList>
                    </td>
                </tr>


                        <tr>
                            <td class="td-label">
                                Name Of the University&nbsp;
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="ddl_uni" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_othuni" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                    Height="27px" Width="279px"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_othuni"
                                    WatermarkText="Enter University " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of&nbsp; the Programme <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="ddl_programe" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_othprograme" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txt_othprograme"
                                    WatermarkText="Enter Programme " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of the Institute <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="ddl_institute" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="txt_oth_inst" runat="server" Visible="False" onkeypress="return isCharKey(event)"
                                    Height="24px" Width="282px"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txt_oth_inst"
                                    WatermarkText="Enter Institute " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Name of the Branch <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="ddl_course" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:TextBox ID="Txt_oth_course" runat="server" Visible="False" onkeypress="return isCharKey(event)"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="Txt_oth_course"
                                    WatermarkText="Enter Course " WatermarkCssClass="watermark">
                                </asp:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Type of Institute <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:RadioButtonList ID="rdl_Type_inst" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="G">Goverment </asp:ListItem>
                                    <asp:ListItem Value="A">Grant-in-Aid</asp:ListItem>
                                    <asp:ListItem Value="S">Self Financed</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Institute Address <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_inst_add" runat="server" TextMode="MultiLine" Width="45%"></asp:TextBox>
                            </td>
                        </tr>
                        <asp:Panel ID="pnl_dis_tal" runat="server">
                            <tr>
                                <td class="td-label">
                                    District <span class="mandotry">*</span>
                                </td>
                                <td class="td-data">
                                    <asp:DropDownList ID="ddl_dist" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-label">
                                    Taluka <span class="mandotry">*</span>
                                </td>
                                <td class="td-data">
                                    <asp:DropDownList ID="ddl_taluka" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </asp:Panel>
                        <asp:Panel ID="pnl_oth_dis_tal" runat="server" Visible="false">
                            <tr>
                                <td class="td-label">
                                    District
                                </td>
                                <td class="td-data">
                                    <asp:TextBox ID="txt_oth_dis" runat="server"></asp:TextBox>
                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txt_oth_dis"
                                        WatermarkText="Enter District " WatermarkCssClass="watermark">
                                    </asp:TextBoxWatermarkExtender>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-label">
                                    Taluka
                                </td>
                                <td class="td-data">
                                    <asp:TextBox ID="txt_oth_tal" runat="server"></asp:TextBox>
                                    <asp:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txt_oth_tal"
                                        WatermarkText="Enter Taluka " WatermarkCssClass="watermark">
                                    </asp:TextBoxWatermarkExtender>
                                </td>
                            </tr>
                        </asp:Panel>
                        <tr>
                            <td class="td-label">
                                Pincode <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_pincode" runat="server" onkeypress="return isNumberKey(event)"
                                    MaxLength="6"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Duration Of Programme <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:DropDownList ID="ddl_duration" runat="server" AutoPostBack="True">
                                    <asp:ListItem Value="0">--Select Year--</asp:ListItem>
                                    <asp:ListItem Value="2"> 2 Years</asp:ListItem>
                                    <asp:ListItem Value="3"> 3 Years</asp:ListItem>
                                    <asp:ListItem Value="4"> 4 Years</asp:ListItem>
                                    <asp:ListItem Value="5"> 5 Years</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Tution Fees (Fresh Year) (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_tut_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Other Fees&nbsp; (Fresh Year) (Rs.) <span class="mandotry">*</span>
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_oth_fees" runat="server" onblur="GetAlert()" onkeypress="return isNumberKey(event)">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="td-label">
                                Yearly Total Fees&nbsp; (Fresh Year) (Rs.)
                            </td>
                            <td class="td-data">
                                <asp:TextBox ID="txt_Tot_fees" runat="server" Enabled="False" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                <asp:HiddenField ID="hdn_tot" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style='width: 100%'>
                                <table id="tbl_4lac" runat="server" style='display: none; width: 100%' clientidmode="Static">
                                    <tr>
                                        <td class="td-label">
                                            Name of Guarantor
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_Guarantor" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            <span class="mandotry">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Address
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_address" runat="server"></asp:TextBox>
                                            <span class="mandotry">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            State
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_state" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            <span class="mandotry">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            City
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_city" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                            <span class="mandotry">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td-label">
                                            Pincode
                                        </td>
                                        <td class="td-data">
                                            <asp:TextBox ID="txt_pincde" runat="server" MaxLength="6" Text="0"></asp:TextBox>
                                            <span class="mandotry">*</span>
                                        </td>
                                    </tr>
                                </table>
                                <table id="tbl_7lac" runat="server" style='display: none; width: 100%' clientidmode="Static">
                                    <caption>
                                        &gt;
                                        <tr>
                                            <td class="td-label">
                                                Nature of Security
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_security" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                <span class="mandotry">*</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                Location
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_location" runat="server" onkeypress="return isCharKey(event)"></asp:TextBox>
                                                <span class="mandotry">*</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                Present Value
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_presentvlue" runat="server" onkeypress="return isNumberKey(event)"
                                                    Text="0"></asp:TextBox>
                                                <span class="mandotry">*</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="td-label">
                                                Original Value
                                            </td>
                                            <td class="td-data">
                                                <asp:TextBox ID="txt_originalvlue" runat="server" onkeypress="return isNumberKey(event)"
                                                    Text="0"></asp:TextBox>
                                                <span class="mandotry">*</span>
                                            </td>
                                        </tr>
                                    </caption>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <asp:Button ID="btn_save" runat="server" Text="Save" BackColor="#561420" Font-Bold="True"
                                    ForeColor="White" BorderColor="#561420" />
                                <asp:Button ID="btn_cancel" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                    BorderColor="#561420" Text="Back" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
