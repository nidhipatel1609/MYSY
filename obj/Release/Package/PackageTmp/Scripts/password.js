document.write("<script src='Scripts/webtoolkit.sha1.js' type='text/javascript'></script>");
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

//function validateform() {
//    var txtpass = document.getElementById('txt_passwrd').value;

//    if (chkbadcharpwd(txtpass) == false) {
//        document.getElementById('txt_passwrd').focus();
//        return false;
//    }
//    var enc;

//    enc = Encpt(txtpass);

//    document.getElementById('txt_passwrd').value = enc;
//    return true;

//}

//- Add this line after Gandhinagar New Sha Encription 

//function validateChngPasswd() {
//      var txtpass = document.getElementById('TxtNewPass1').value;
//    if (chkbadcharpwd(txtpass) == false) {
//        document.getElementById('TxtNewPass1').focus();
//        return false;
//    }
//    document.getElementById('TxtOldPass').value = SHA1(document.getElementById('TxtOldPass').value);
//    document.getElementById('TxtNewPass1').value = SHA1(document.getElementById('TxtNewPass1').value);
//    document.getElementById('TxtNewPass2').value = SHA1(document.getElementById('TxtNewPass2').value);
//    return true;

//}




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
}