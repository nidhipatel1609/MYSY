function encryptPassword() {
    var password = document.getElementById('<%= hnpw.ClientID %>').value;
    var key = CryptoJS.enc.Utf8.parse('1234567890123456');  // 16-byte key
    var iv = CryptoJS.lib.WordArray.random(16);            // Generate random 16-byte IV

    var encrypted = CryptoJS.AES.encrypt(password, key, {
        iv: iv,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });

    var encryptedPassword = iv.toString(CryptoJS.enc.Hex) + ":" + encrypted.ciphertext.toString(CryptoJS.enc.Hex);

    document.getElementById('<%= hnpw.ClientID %>').value = encryptedPassword;
    return true;
}
