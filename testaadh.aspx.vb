Imports System.Data.SqlClient
Imports System.Data

Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports CMScholarship.SSO_WebService
Imports System.Security.Cryptography
Imports System.Net

Public Class testaadh
    Inherits System.Web.UI.Page
    Dim cms_sec As New CMS_Security
    Dim objdl As New Registration_DB
    Dim encw As New EncryDecry
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim da As New SqlDataAdapter
    'Dim irtn As Integer
    Dim irtn As Long
    Dim objent As New Registration
    Private verify As AadharVerifySJED
    Dim ds, ds1, dss As New DataSet
    Dim strupr As Integer
    Dim lock As String
    Dim IPAddress As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim encr As New EncryDecry
        SendSandeshMsg("1", "2", "9925548955", "biju cha pine ", "12", "65", "N")
        '  Dim strEncrypted As String = encr.Encrypt("P4AQU")
        '  strEncrypted = encr.Decrypt("+lbPBOlVmDICYvLKkQy2hA==")
        '   Dim original As String = "Here is some data to encrypt!"
        '   MessageBox.Show("Original:   " & original)

        'Using myRijndael As RijndaelManaged = New RijndaelManaged()
        '    myRijndael.GenerateKey()
        '    myRijndael.GenerateIV()
        '    Dim encrypted As Byte() = EncryptStringToBytes("Satyam", myRijndael.Key, myRijndael.IV)
        '    Dim s As StringBuilder = New StringBuilder()

        '    For Each item As Byte In encrypted
        '        s.Append(item.ToString("X2") & " ")
        '    Next

        '    '  MessageBox.Show("Encrypted:   " & s)
        '    Dim decrypted As String = DecryptStringFromBytes(encrypted, myRijndael.Key, myRijndael.IV)
        '    '   MessageBox.Show("Decrypted:    " & decrypted)
        'End Using



        ' Dim password As String = "JQH1867g5c6f1629f122fb108b111b1011f11111"
        ' Dim encrypt_response As String = Encrypt("Satyam")
        '  Console.WriteLine("encrypt_response = " & encrypt_response)
        '  Dim dencrypt_response As String = Decrypt(encrypt_response)
        ' Console.WriteLine("dencrypt_response = " & dencrypt_response)
        ' Console.ReadLine()





        'IPAddress = Request.UserHostAddress.ToString()
        'Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
        'Dim Fld As String = Nothing
        'Dim Tbl As String = Nothing
        'Dim Cnd As String = Nothing
        ''Fld = encrDecrpOBJ.Encrypt("distinct UserProfile.UserID,Email,Mob,User_Name,First_Name+' '+Middle_Name+' '+Last_Name as FullName,OfficeID,Office_Guj,Office_Eng,DesiID,Designation_Eng,Designation_Guj,RoleID,LocationID,LocationField,DCode,ODID,officedefi,UserProfile.AppID")
        'Fld = encrDecrpOBJ.Encrypt("distinct UserProfile.UserID as userid,First_Name+' '+Middle_Name+' '+Last_Name+' '+Office_Eng as Full_name")
        'Tbl = encrDecrpOBJ.Encrypt("UserProfile INNER JOIN APP_Roles ON UserProfile.AppID=APP_Roles.AppId INNER JOIN User_AppRole ON  App_Roles.RID=User_AppRole.RoleID and  UserProfile.UserID=User_AppRole.UserID")
        'Cnd = encrDecrpOBJ.Encrypt(" UserProfile.AppID ='127' and Status=1")
        ''                Cnd = encrDecrpOBJ.Encrypt("ODID='" + ddlOfficeCategory.SelectedValue.ToString() + "' and DesiID='" + ddlDesignation.SelectedValue.ToString() + "' and AppID in (" + ConfigurationManager.AppSettings["appid"].ToString() + "," + ConfigurationManager.AppSettings["appid"].ToString() + ") and Status=1");
        'Dim objadminservice As New SSOService()
        'Dim ds As New DataSet()
        'ds = objadminservice.getMData(Fld, Tbl, Cnd, Session("LiveTokan").ToString)
        'GridView1.DataSource = ds.Tables(0)
        'GridView1.DataBind()
        'GridView2.DataSource = CType(Session("desdetail"), DataSet)
        'GridView2.DataBind()

    End Sub

    'Public Shared Function DecryptLicense(ByVal cipherData As Byte(), ByVal passphrase As Byte()) As String
    '    Dim decrypted As String = Nothing

    '    Using ms = New MemoryStream(cipherData)
    '        Dim salt = New Byte(7) {}
    '        ms.Seek(8, SeekOrigin.Begin)
    '        ms.Read(salt, 0, 8)
    '        Dim pbkdf2 = New Rfc2898DeriveBytes(passphrase, salt, 10000, HashAlgorithmName.SHA256)
    '        Dim key As Byte() = pbkdf2.GetBytes(32)
    '        Dim iv As Byte() = pbkdf2.GetBytes(16)

    '        Using aes As Aes = Aes.Create()
    '        End Using

    '        aes.KeySize = 256
    '        aes.Padding = PaddingMode.PKCS7
    '        aes.Mode = CipherMode.CBC
    '        aes.Key = key
    '        aes.IV = iv
    '        Dim decipher As ICryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV)

    '        Using cs = New CryptoStream(ms, decipher, CryptoStreamMode.Read)
    '        End Using

    '        Using sr = New StreamReader(cs, Encoding.UTF8)
    '        End Using

    '        decrypted = sr.ReadToEnd()
    '    End Using

    '    Return decrypted
    'End Function

    'Private Shared Function EncryptStringToBytes(ByVal plainText As String, ByVal Key As Byte(), ByVal IV As Byte()) As Byte()
    '    If plainText Is Nothing OrElse plainText.Length <= 0 Then Throw New ArgumentNullException("plainText")
    '    If Key Is Nothing OrElse Key.Length <= 0 Then Throw New ArgumentNullException("Key")
    '    If IV Is Nothing OrElse IV.Length <= 0 Then Throw New ArgumentNullException("Key")
    '    Dim encrypted As Byte()

    '    Using rijAlg As RijndaelManaged = New RijndaelManaged()
    '        rijAlg.Key = Key
    '        rijAlg.IV = IV
    '        rijAlg.Mode = CipherMode.CBC
    '        rijAlg.Padding = PaddingMode.Zeros
    '        Dim encryptor As ICryptoTransform = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV)

    '        Using msEncrypt As MemoryStream = New MemoryStream()

    '            Using csEncrypt As CryptoStream = New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)

    '                Using swEncrypt As StreamWriter = New StreamWriter(csEncrypt)
    '                    swEncrypt.Write(plainText)
    '                End Using

    '                encrypted = msEncrypt.ToArray()
    '            End Using
    '        End Using
    '    End Using

    '    Return encrypted
    'End Function

    'Private Shared Function DecryptStringFromBytes(ByVal cipherText As Byte(), ByVal Key As Byte(), ByVal IV As Byte()) As String
    '    If cipherText Is Nothing OrElse cipherText.Length <= 0 Then Throw New ArgumentNullException("cipherText")
    '    If Key Is Nothing OrElse Key.Length <= 0 Then Throw New ArgumentNullException("Key")
    '    If IV Is Nothing OrElse IV.Length <= 0 Then Throw New ArgumentNullException("Key")
    '    Dim plaintext As String = Nothing

    '    Using rijAlg As RijndaelManaged = New RijndaelManaged()
    '        rijAlg.Key = Key
    '        rijAlg.IV = IV
    '        rijAlg.Mode = CipherMode.CBC
    '        rijAlg.Padding = PaddingMode.Zeros
    '        Dim decryptor As ICryptoTransform = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV)

    '        Using msDecrypt As MemoryStream = New MemoryStream(cipherText)

    '            Using csDecrypt As CryptoStream = New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)

    '                Using srDecrypt As StreamReader = New StreamReader(csDecrypt)
    '                    plaintext = srDecrypt.ReadToEnd()
    '                End Using
    '            End Using
    '        End Using
    '    End Using
    '    'Public Function encrypt(ByVal word As String, ByVal password As String) As String
    '    '    Try
    '    '        Dim ivBytes As Byte()
    '    '        Dim random As Random = New Random()
    '    '        Dim bytes As Byte() = New Byte(19) {}
    '    '        random.NextBytes(bytes)
    '    '        Dim saltBytes As Byte() = bytes
    '    '        Dim rijndaelManaged As RijndaelManaged = New RijndaelManaged()
    '    '        Dim keyGen = New Rfc2898DeriveBytes(password, saltBytes, 50)
    '    '        Dim rijndael As Rijndael = rijndael.Create()
    '    '        Dim key As Byte() = keyGen.GetBytes(rijndael.KeySize / 8)
    '    '        Dim AESIV As Byte() = keyGen.GetBytes(rijndael.BlockSize / 8)
    '    '        rijndaelManaged.Mode = CipherMode.CBC
    '    '        rijndaelManaged.Padding = PaddingMode.PKCS7
    '    '        rijndaelManaged.Key = key
    '    '        rijndaelManaged.IV = AESIV
    '    '        Dim plainBytes = Encoding.UTF8.GetBytes(word)
    '    '        Dim encryptedTextBytes As Byte() = rijndaelManaged.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length)
    '    '        Return Convert.ToBase64String(encryptedTextBytes)
    '    '    Catch ex As Exception
    '    '        Return "ER001" & ex.ToString()
    '    '    End Try
    '    'End Function

    '    'Public Function decrypt(ByVal encryptedText As String, ByVal password As String) As String
    '    '    Try
    '    '        Dim rijndaelManaged As RijndaelManaged = New RijndaelManaged()
    '    '        Dim saltBytes As Byte() = New Byte(19) {}
    '    '        Dim ivBytes1 As Byte() = New Byte(15) {}
    '    '        Dim stream As MemoryStream = New MemoryStream()

    '    '        Using writer As BinaryWriter = New BinaryWriter(stream)
    '    '            writer.Write(Convert.FromBase64String(encryptedText))
    '    '            writer.Write(saltBytes, 0, saltBytes.Length)
    '    '            writer.Write(ivBytes1, 0, ivBytes1.Length)
    '    '        End Using

    '    '        Dim buffer As Byte() = stream.ToArray()
    '    '        Dim encryptedTextBytes As Byte() = New Byte(15) {}
    '    '        Dim keyGen = New Rfc2898DeriveBytes(password, saltBytes, 50)
    '    '        Dim key As Byte() = keyGen.GetBytes(128 / 8)
    '    '        rijndaelManaged.Mode = CipherMode.CBC
    '    '        rijndaelManaged.Padding = PaddingMode.PKCS7
    '    '        rijndaelManaged.Key = key
    '    '        rijndaelManaged.IV = ivBytes1
    '    '        Dim decryptedTextBytes As Byte() = Nothing


    '    '        Try
    '    '            decryptedTextBytes = rijndaelManaged.CreateDecryptor().TransformFinalBlock(buffer, 0, buffer.Length)
    '    '            Convert.ToBase64String(decryptedTextBytes)
    '    '        Catch ex As Exception
    '    '            Return "ERROR 1" & ex.ToString()
    '    '        End Try

    '    '        Return Encoding.UTF8.GetString(decryptedTextBytes)
    '    '    Catch ex2 As Exception
    '    '        Return "ER001" & ex2.ToString()
    '    '    End Try
    '    'End Function

    '    'Private Shared Sub Main(ByVal args As String())
    '    '    Dim p As Program = New Program()

    '    'End Sub

    '    'Protected Sub Decrypt(sender As Object, e As EventArgs)
    '    '    lblDecryptedText.Text = Me.Decrypt(txtEncryptedText.Text.Trim())
    'End Function
    'Private Function Encrypt(clearText As String) As String
    '    Dim EncryptionKey As String = "U@M@A&N#G$-G#u%j&r@a-h1_t@r$r%y#"
    '    Dim clearBytes As Byte() = Encoding.Unicode.GetBytes(clearText)
    '    Using encryptor As Aes = Aes.Create()
    '        Dim pdb As New Rfc2898DeriveBytes(EncryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, _
    '         &H65, &H64, &H76, &H65, &H64, &H65, _
    '         &H76})
    '        encryptor.Key = pdb.GetBytes(32)
    '        encryptor.IV = pdb.GetBytes(16)
    '        Using ms As New MemoryStream()
    '            Using cs As New CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write)
    '                cs.Write(clearBytes, 0, clearBytes.Length)
    '                cs.Close()
    '            End Using
    '            clearText = Convert.ToBase64String(ms.ToArray())
    '        End Using
    '    End Using
    '    Return clearText
    'End Function
    'Private Function Decrypt(cipherText As String) As String
    '    Dim EncryptionKey As String = "U@M@A&N#G$-G#u%j&r@a-h1_t@r$r%y#"
    '    Dim cipherBytes As Byte() = Convert.FromBase64String(cipherText)
    '    Using encryptor As Aes = Aes.Create()
    '        Dim pdb As New Rfc2898DeriveBytes(EncryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, _
    '         &H65, &H64, &H76, &H65, &H64, &H65, _
    '         &H76})
    '        encryptor.Key = pdb.GetBytes(32)
    '        encryptor.IV = pdb.GetBytes(16)
    '        Using ms As New MemoryStream()
    '            Using cs As New CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write)
    '                cs.Write(cipherBytes, 0, cipherBytes.Length)
    '                cs.Close()
    '            End Using
    '            cipherText = Encoding.Unicode.GetString(ms.ToArray())
    '        End Using
    '    End Using
    '    Return cipherText
    'End Function

    Public Shared Sub SendSandeshMsg(ByVal stateid As String, ByVal DeptId As String, ByVal mobileNo As String, ByVal Unicodemessage As String, ByVal Empcd As String, ByVal CreatedBy As String, Optional ByVal Priority As String = "N")
        Dim query As String
        Dim query1 As String = ""
        Dim responseFromServer As String = String.Empty
        query = ("receiverid=" & (mobileNo.ToString() + ("&msg=" & HttpUtility.UrlEncode(Unicodemessage))))

        If Priority = "H" Then
            query1 = "&priority=high-volatile"
        End If
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim dbConnectionName As String
        If DeptId = "GJD0001" Then
            dbConnectionName = "DataBasePIMS"
        Else
            dbConnectionName = "DataBasePIMS"
        End If

        Try
            Dim request As WebRequest = WebRequest.Create(("http://localhost:8021/send?" & (query & query1)))
            Dim response As WebResponse = request.GetResponse()
            Dim dataStream As Stream = response.GetResponseStream()
            Dim reader As StreamReader = New StreamReader(dataStream)
            responseFromServer = reader.ReadToEnd()
        Catch ex As Exception
        End Try
    End Sub


    Protected Sub lbn_Aadhar_Click(sender As Object, e As EventArgs) Handles lbn_Aadhar.Click
        Dim aadhvery As String
        Try
            'If txt_aadhname.Text = "" Then
            '    objdl.VBShowMess("Please enter Name as Aadhaar.")
            '    txt_aadhname.Focus()
            '    Exit Sub
            'End If



            verify = New AadharVerifySJED
            lbl_status.Text = verify.verifyAadhar(txt_num.Text, txt_nam.Text, txt_G.Text)

            aadhvery = lbl_status.Text
            If lbl_status.Text = "y" Then
                lbl_status.Text = "Yes, Aadhaar Data is correct"
                lbl_status.ForeColor = Drawing.Color.Green
                aadhvery = "Y"
                Session("AadhVerfyLock") = "Y"
            ElseIf lbl_status.Text = "100" Then
                lbl_status.Text = "No, Aadhaar Data is incorrect"
                lbl_status.ForeColor = Drawing.Color.Red
                Session("AadhVerfyLock") = "N"
                Exit Sub
            ElseIf lbl_status.Text = "998" Then
                lbl_status.Text = "Invalid Aadhaar Number"
                lbl_status.ForeColor = Drawing.Color.Red
                Session("AadhVerfyLock") = "N"
                Exit Sub
            Else
                ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available Due TO Code:" + lbl_status.Text + " Please Contact to Administrator Departmennt.')</script>")
                Exit Sub
            End If





        Catch ex As Exception
            ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available')</script>")


        End Try
    End Sub

    Protected Sub btn_sms_Click(sender As Object, e As EventArgs) Handles btn_sms.Click
        Dim msgString As New StringBuilder
        Dim IPAddress As String
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        IPAddress = Request.UserHostAddress.ToString()

        If rbl_tid.SelectedValue = "1407161727699695063" Then
            msgString.Append("Your OTP for updating scholarship year for studentid : " + "10D31515CER6015" + " is :" + "PZFIR" + ".Please insert in module.(attempt no:" + "1" + ")")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407161727699695063", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()

        ElseIf rbl_tid.SelectedValue = "1407160767062011899" Then

            msgString.Append("Your Print-ID is " + "10D31515CER6015" + ".Your MYSY Application is locked successfully, please submit the application at nearby helpcenter along with supporting documents for verification within 7 days.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160767062011899", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()

        ElseIf rbl_tid.SelectedValue = "1407160766992869606" Then
            msgString.Append("Your seat no is successfully registered in MYSY yojana. Your seat no is" + "15CER6015" + " and password is: " + "LZRFT" + ".Please login and fill the form within 7 days.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160766992869606", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407173926580400440" Then
            msgString.Append("Your user-id is " + "10D31515CER6015" + " in Mukhya Mantri Yuva Swavalamban Yojana. To reset your password, please enter OTP: " + "PZFIR" + " and generate new password.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407173926580400440", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407160767070233465" Then
            msgString.Append("Your MYSY Application is submitted successfully. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160767070233465", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407161727688826716" Then
            msgString.Append("Your OTP is : " + "PZFUT" + ".Education Dept.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407161727688826716", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407160811979032867" Then
            msgString.Append("Your MYSY application is pending due to incomplete document. Please login into student status and upload required document within 7 days. Otherwise your application will get rejected automatically.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160811979032867", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407160812032393897" Then
            msgString.Append("Your MYSY application is rejected. Please login into student status and check your rejection reason.")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160812032393897", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        ElseIf rbl_tid.SelectedValue = "1407160811961690298" Then
            msgString.Append("Your MYSY Application is approved by the department and sent to KCG for the payment. ")
            cms_sec.sendersms_id(txt_mo.Text, msgString.ToString(), "1407160811961690298", IPAddress, path)
            lbl_msg.Text = msgString.ToString()
            msgString.Clear()
        End If











    End Sub


End Class