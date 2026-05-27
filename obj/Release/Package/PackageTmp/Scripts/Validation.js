//function chkbadcharpwd(str) {

//    badch = new Array("select", "drop", "update", "insert", "grant", "alter", "revoke", "union", "truncate", "delete", "xp_", "<", ">", ";", "*", "#", "%", "^", "|", "$", "'", ":", "?", "(", ")", "+", ",", "!", "~", "\\", "/Script");
//    for (var k = 0; k < 32; k++) {
//        if (str.toLowerCase().indexOf(badch[k]) != -1) {
//            alert("Invalid characters found, Please Re-Enter ");
//            return false;
//        }
//    }
//    return true;
//}



function validateform() {
    var txtpass = document.getElementById('<%=txt_passwrd.ClientId %>').value;

    if (chkbadcharpwd(txtpass) == false) {
        document.getElementById('<%=txt_passwrd.ClientId %>').focus();
        return false;
    }
    var enc;
    enc = Encpt(txtpass);
    document.getElementById('<%=txt_passwrd.ClientId %>').value = enc;
    return true;
}

//- Add this line after Gandhinagar New Sha Encription 

//function validateChngPasswd() {
//    //            var txtpass = document.getElementById("MainContent_TxtNewPass1").value;
//    //            if (chkbadcharpwd(txtpass) == false) {
//    //                document.getElementById("MainContent_TxtNewPass1").focus();
//    //                return false;
//    //            }
//    //            enc = Encpt(document.getElementById("MainContent_TxtOldPass").value);
//    //            document.getElementById("MainContent_TxtOldPass").value = enc;

//    //            document.getElementById("MainContent_TxtNewPass1").value = SHA1(document.getElementById("MainContent_TxtNewPass1").value);
//    //            document.getElementById("MainContent_TxtNewPass2").value = SHA1(document.getElementById("MainContent_TxtNewPass2").value);
//    //            return true;


//    var txtpass = document.getElementById('<%=TxtNewPass1.ClientId %>').value;
//    if (chkbadcharpwd(txtpass) == false) {
//        document.getElementById('<%=TxtNewPass1.ClientId %>').focus();
//        return false;
//    }
//    enc = Encpt(document.getElementById('<%=TxtOldPass.ClientId %>').value);
//    document.getElementById('<%=TxtOldPass.ClientId %>').value = enc;

//    document.getElementById('<%=TxtNewPass1.ClientId %>').value = SHA1(document.getElementById('<%=TxtNewPass1.ClientId %>').value);
//    document.getElementById('<%=TxtNewPass2.ClientId %>').value = SHA1(document.getElementById('<%=TxtNewPass2.ClientId %>').value);
//    return true;

//}

//- Add this line For Student Password After OTP checked
function StudentRegisteredPasswd() {
    var txtpass = document.getElementById('<%=txt_otp.ClientId %>').value;
    if (chkbadcharpwd(txtpass) == false) {
        document.getElementById('<%=txt_otp.ClientId %>').focus();
        return false;
    }

    document.getElementById('<%=hdn_otp.ClientId %>').value = SHA1(document.getElementById('<%=txt_otp.ClientId %>').value);
    alert(document.getElementById('<%=hdn_otp.ClientId %>').value);
    // document.getElementById("MainContent_txt_pass").value = SHA1(document.getElementById("MainContent_txt_pass").value);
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
    document.getElementById('<%=st.ClientId %>').value = TmpS;
    return str;
}