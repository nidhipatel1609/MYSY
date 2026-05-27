<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master"
    CodeBehind="frm_activity.aspx.vb" Inherits="CMScholarship.frm_activity" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <style type="text/css">
        .auto-style1
        {
            width: 142px;
        }
    </style>
    <%--    <script src="Scripts/webtoolkit.sha1.js" type="text/javascript"></script>
        <script  type='text/javascript'>
            debugger;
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
            <legend>-:Bypass status:-</legend>
            <div  align="center">
             <asp:GridView ID="Grdacti" runat="server"  
                               CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
                               <AlternatingRowStyle BackColor="White" ForeColor="#561420" />
                                             <Columns>
                                   <asp:TemplateField HeaderText="Activity">
                                       <ItemTemplate>
                                           <asp:Label ID="lblsrno" runat="server" Text='<%# Eval("activity") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:TemplateField HeaderText="Bypass status">
                                       <ItemTemplate>
                                           <asp:Label ID="lblname" runat="server" Text='<%# Eval("bypass_status") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:TemplateField HeaderText="last updated" >
                                       <ItemTemplate>
                                           <asp:Label ID="lbldocid" runat="server" Text='<%# Eval("last_updated") %>'>'></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                          
                               </Columns>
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
            </div> 
                    </fieldset>
    </asp:Panel>

        <fieldset style="width: 90%">
            <legend>-:Bypass activity:-</legend>
            <div>
                <table width="100%" align="center">
                  
                  
                  
                    <tr align="center" valign="middle">
                        <td width="90%" align="center" valign="middle">
                            Select activity to Bypass&nbsp;
                            <asp:DropDownList ID="ddl_sch_year" runat="server">
                            </asp:DropDownList>
                            <asp:Button ID="btn_get" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Text="Select" />
                        </td>
                    </tr>
                    <tr id="rw_1" runat="server" visible="false" >
                        <td width="90%" align="center" valign="middle">
                            Update activity status (Bypass Yes or No?)&nbsp;
                            <asp:DropDownList ID="ddl_stat" runat="server">
                                <asp:ListItem Text="Yes" Value="Y"> </asp:ListItem>
                                <asp:ListItem Text="No" Value="N"> </asp:ListItem>
                            </asp:DropDownList>
                            </td>
                    </tr>
                    <tr id="rw_2" runat="server" visible="false" >
                        <td width="90%" align="center" valign="middle">
                            <asp:Button ID="btn_upd" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Text="Update" />
                            <asp:Button ID="btn_can" runat="server" BackColor="#561420" Font-Bold="True" ForeColor="White"
                                Text="Cancel" />
                        </td>
                    </tr>
                </table>
            </div>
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
