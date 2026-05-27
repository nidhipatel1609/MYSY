<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
    CodeBehind="Frm_aadhar_insert.aspx.vb" Inherits="CMScholarship.Frm_aadhar_insert" EnableViewStateMac="true"  ViewStateEncryptionMode ="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .defInput
        {
        }
        </style>
    <link href="Styles/Manualy_site/cms.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">





        //        }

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
            if (confirm("Your application will be locked and you will not be able to update it, Are you sure?")) {
                // confirm_value.value = "Yes";
                document.getElementById('hdn_txt').value = "Yes";
            } else {
                // confirm_value.value = "No";
                document.getElementById('hdn_txt').value = "No";
            }
            //document.forms[0].appendChild(confirm_value);
        }
        function Confirm2(button_id) {

            if (document.getElementById(button_id).value == 'Save') {

            }
            else if (document.getElementById(button_id).value == "Update") {

                if (confirm("Your details will be updated and You need to upload all your documents again, are you sure?")) {

                    document.getElementById('hdn_txt').value = "Yes";
                } else {

                    document.getElementById('hdn_txt').value = "No";
                }
            }
        }

        //        function Confirm3() {
        //            // var confirm_value = document.createElement("INPUT");
        //            //  confirm_value.type = "hidden";
        //            // confirm_value.name = "confirm_value";
        //            if (confirm("Please fill your Admission Details first....")) {
        //                // confirm_value.value = "Yes";
        //                document.getElementById('hdn_txt').value = "Yes";
        //            } else {
        //                // confirm_value.value = "No";
        //                document.getElementById('hdn_txt').value = "No";
        //            }
        //            //document.forms[0].appendChild(confirm_value);
        //        }




    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" AutoPostBack="True"
            BackColor="#F6F0ED">
            <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" TabIndex="1">
                <HeaderTemplate>
                    Aadhaarcard Details</HeaderTemplate>
                <ContentTemplate>
                    <asp:UpdatePanel ID="EmployeeInfoUpdatePanel" runat="server">
                        <ContentTemplate>
                            <fieldset style="width: 90%">
                                <legend>-: Aadhaarcard Details:- </legend>
                                <asp:Panel ID="Panel1" runat="server">
                                    <table width="100%">
                                        <tr align="center">
                                            <td style="color: #FF3300">
                                                આધાર કાર્ડ નંબર બદલવા/સુધારવા edit પર ક્લિક કરો.
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="Panel2" runat="server" Width="100%">
                                    <table align="center">
                                        <tr>
                                            <td align="right" style="color: #561420; font-weight: bold">
                                                Name:
                                            </td>
                                            <td width="70%">
                                                <asp:Label ID="lbl_Name" runat="server" Text="--------------"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="color: #561420; font-weight: bold">
                                                Your Aadhaar Number:
                                            </td>
                                            <td width="70%">
                                                <asp:Label ID="lbl_aadh" runat="server" Text="--------------"></asp:Label>
                                                <asp:LinkButton ID="lnk_btn" runat="server">edit</asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr id="rw_edit" runat="server" visible="false" style="color: Lime">
                                            <td align="right">
                                                <asp:Label ID="lbl_aadhar" runat="server" Text="Enter Aadhaar Number:" Font-Bold="True"
                                                    ForeColor="#561420"></asp:Label>
                                            </td>
                                            <td width="70%">
                                                <asp:TextBox ID="txtAadhar" runat="server" MaxLength="12" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                <asp:Button ID="btn_update" runat="server" Text="Update" BackColor="#561420" Font-Bold="True"
                                                    ForeColor="White" BorderColor="#561420"  />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <%--   <asp:Panel ID="pnl_edit" runat="server" Visible="false" Width="100%">
                                    <table width="100%">
                                      
                                    </table>
                                </asp:Panel>--%>
                            </fieldset>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </ContentTemplate>
            </asp:TabPanel>
        </asp:TabContainer>
    </div>
</asp:Content>
