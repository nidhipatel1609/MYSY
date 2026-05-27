Imports System
Imports System.Text
Imports javax.crypto.spec
Imports javax.crypto
Imports java.util
Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web
'Imports Microsoft.VisualStudio.TestTools.UnitTesting


Public Class EncryDecry
    Public Shared Sub Main(ByVal args As String())
        'Dim strEncrypted As String = Encrypt("Satyam")
        'strEncrypted = Encrypt("Anupam")
        'strEncrypted = Encrypt("580024951593")
        'strEncrypted = Encrypt("585037514501")
        'strEncrypted = Decrypt("0gUgRlJ3tMeRhSnAoPYCzg==")
        'strEncrypted = Decrypt("RKCyMHHZjppfJu5gVCNt1w==")
        'strEncrypted = Decrypt("+gFhOhpfDL8GHP5m5MEitA==")
        'strEncrypted = Decrypt("dO6xnsd6OezPfR4MdmahEw==")
    End Sub

    Public Function Encrypt(ByVal strToEncrypt As String) As String
        Dim SECRET_KEY As String = "U@M@A&N#G$-P#u%d&u@c-h1_e@r$r%y#"
        Dim SALT As String = "s@t#2y@5m6@8u0m-a#n$g"
        Dim saltByte As Byte() = Encoding.UTF8.GetBytes(SALT)
        Dim key As Byte() = Encoding.UTF8.GetBytes("suamtaynagmonorc")
        Dim strToEncrByte As Byte() = Encoding.UTF8.GetBytes(strToEncrypt)

        Try
            Dim ivspec As IvParameterSpec = New IvParameterSpec(key)
            Dim factory As SecretKeyFactory = SecretKeyFactory.getInstance("PBKDF2WithHmacSHA256")
            Dim spec As PBEKeySpec = New PBEKeySpec(SECRET_KEY.ToCharArray(), saltByte, 65536, 256)
            Dim tmp As SecretKey = factory.generateSecret(spec)
            Dim secretKey As SecretKeySpec = New SecretKeySpec(tmp.getEncoded(), "AES")
            Dim cipher As Cipher = cipher.getInstance("AES/CBC/PKCS5Padding")
            cipher.init(cipher.ENCRYPT_MODE, secretKey, ivspec)
            Return java.util.Base64.getEncoder().encodeToString(cipher.doFinal(strToEncrByte))
        Catch e As Exception
            ' Console.[Error].WriteLine("Error while encrypting: " & e.ToString())
            ' Return "Error while decrypting: " & e.ToString()
            Throw
        End Try

        Return Nothing
    End Function

    Public Function Decrypt(ByVal strToDecrypt As String) As String
        Dim SECRET_KEY As String = "U@M@A&N#G$-P#u%d&u@c-h1_e@r$r%y#"
        Dim SALT As String = "s@t#2y@5m6@8u0m-a#n$g"
        Dim saltByte As Byte() = Encoding.UTF8.GetBytes(SALT)
        Dim iv As Byte() = Encoding.UTF8.GetBytes("suamtaynagmonorc")

        Try
            Dim ivspec As IvParameterSpec = New IvParameterSpec(iv)
            Dim factory As SecretKeyFactory = SecretKeyFactory.getInstance("PBKDF2WithHmacSHA256")
            Dim spec As PBEKeySpec = New PBEKeySpec(SECRET_KEY.ToCharArray(), saltByte, 65536, 256)
            Dim tmp As SecretKey = factory.generateSecret(spec)
            Dim secretKey As SecretKeySpec = New SecretKeySpec(tmp.getEncoded(), "AES")
            Dim cipher As Cipher = cipher.getInstance("AES/CBC/PKCS5PADDING")
            cipher.init(cipher.DECRYPT_MODE, secretKey, ivspec)
            Dim dec As Byte() = cipher.doFinal(java.util.Base64.getDecoder().decode(strToDecrypt))
            Return Encoding.UTF8.GetString(dec)
        Catch e As Exception
            ' Console.[Error].WriteLine("Error while decrypting: " & e.ToString())
            ' Return "Error while decrypting: " & e.ToString()
            Throw
        End Try

        Return Nothing
    End Function
  
End Class


