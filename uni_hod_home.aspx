<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="uni_hod_home.aspx.vb" Inherits="CMScholarship.uni_hod_home" %>

<%@ MasterType VirtualPath="~/Admin.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 142px;
        }
    </style>

<%--    <script src="Scripts/webtoolkit.sha1.js" type="text/javascript"></script>
        <script  type='text/javascript'>
           
function chkbadcharpwd(str) {

    badch = new Array("select", "drop", "update", "insert", "grant", "alter", "revoke", "union", "truncate", "delete", "xp_", "<", ">", ";", "*", "#", "%", "^", "|", "$", "'", ":", "?", "(", ")", "+", ",", "!", "~", "\\", "/Script");
    for (var k = 0; k < 32; k++) {
        if (str.toLowerCase().indexOf(badch[k]) != -1) {
            alert("Invalid characters found, Please Re-Enter ");
            return false;
        }
    }
    return true;
}

function validateform() {
    var txtpass = document.getElementById('MainContent_txt_Apass').value;

    if (chkbadcharpwd(txtpass) == false) {
        document.getElementById('MainContent_txt_Apass').focus();
        return false;
    }
    var enc;

    enc = Encpt(txtpass);

    document.getElementById('MainContent_txt_Apass').value = enc;
    return true;

}

//- Add this line after Gandhinagar New Sha Encription 

function validateChngPasswd() {
      var txtpass = document.getElementById('TxtNewPass1').value;
    if (chkbadcharpwd(txtpass) == false) {
        document.getElementById('TxtNewPass1').focus();
        return false;
    }
    document.getElementById('TxtOldPass').value = SHA1(document.getElementById('TxtOldPass').value);
    document.getElementById('TxtNewPass1').value = SHA1(document.getElementById('TxtNewPass1').value);
    document.getElementById('TxtNewPass2').value = SHA1(document.getElementById('TxtNewPass2').value);
    return true;

}




function Encpt(s) {
    s = SHA1(s);
    var str = "";
    var n;
    var TmpS = "";
    var rand_no = Math.random();
    rand_no = rand_no * 1000;
    rand_no = Math.ceil(rand_no);
    TmpS = SHA1(rand_no.toString());
    if (s.length <= TmpS.length) {
        for (i = 0; i < s.length; i++)
            str = str + s.charAt(i) + TmpS.charAt(i);
    }
    else {
        for (i = 0; i < TmpS.length; i++)
            str = str + s.charAt(i) + TmpS.charAt(i); s
    }
    str = SHA1(str);

    //document.aspnetForm.ctl00_ContentPlaceHolder1_st.value = TmpS;
    document.getElementById('st').value = TmpS;
    return str;
}--%>

<%--    </script>--%>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">





    <asp:Panel ID="Pnl_login" runat="server">
        <fieldset style="width: 90%">
            <legend>-:Home Page:-</legend>

            <div>
                <table width="100%">
                    <tr>
                        <td align="left">Welcome ....
                <asp:Label ID="lbl_name" runat="server"></asp:Label>

                        </td>
                    </tr>





                    <%--         <tr>
                    <td >
<marquee style='border-style: none; border-color: #561420; border-width: 0px; font-size: large; color: "Red";' behavior="scroll"
                                                scrollamount='4'>

                                        <a style='border-style: none; border-color: inherit; border-width: 0px; font-size: large;
                                            color: #0000FF;'><img alt="" src="image/nunew_e0.gif" style="height: 10px;
                                    width: 20px; vertical-align: middle" />Last date for all course is extended till 20-01-2018.</marquee>

                    </td>
</tr> --%>
                </table>
                <table width="100%" align="center">
                    <tr align="center" valign="middle">

                        <td width="90%" align="center" valign="middle">Select Scholarship Year
                    <asp:DropDownList ID="ddl_sch_year" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                            <asp:Button ID="btn_get" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White" Text="Select" Visible="False" />
                        </td>

                    </tr>
                </table>

            </div>

            <table>

               <%-- <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>--%>
            </table>
                      <%--      <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_Auser" runat="server">Enter Mobile number:</asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_Auser" runat="server"></asp:TextBox>

                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_Apass" runat="server">Enter Password:</asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_Apass" runat="server"></asp:TextBox>

                                    </td>



                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="Btn_Alogin" runat="server" Text="Login" Style="text-align: center" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                            BorderColor="#561420" />
                                        <input id="st" runat="server" style="width: 77px" clientidmode="Static" type="hidden" />
                                    </td>

                                </tr>

                            </table>--%>



                       
        </fieldset>
    </asp:Panel>






</asp:Content>
