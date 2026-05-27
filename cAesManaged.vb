Imports System
Imports System.IO
'Imports System.Security.Cryptography


Imports System.Security.Cryptography
Imports Org.BouncyCastle.Crypto.Paddings
Imports Org.BouncyCastle.Crypto.Engines
Imports Org.BouncyCastle.Crypto.Parameters
Imports Org.BouncyCastle.Security
Imports Org.BouncyCastle.Crypto.Modes
Imports Org.BouncyCastle.Utilities

'Imports Org.BouncyCastle.Crypto
'Imports Org.BouncyCastle.Crypto.Engines
'Imports Org.BouncyCastle.Crypto.Paddings

'Imports Org.BouncyCastle.Crypto.Parame
'Imports Org.BouncyCastle.jce.provider.BouncyCastleProvider
'Imports Org.BouncyCastle.Crypto.Digests

Public Class cAesManaged

    Public Shared Sub Main()
        Try

            Dim original As String = "Here is some data to encrypt!"

            ' Create a new instance of the AesManaged
            ' class.  This generates a new key and initialization 
            ' vector (IV).
            Using myAes As New AesManaged()

                ' Encrypt the string to an array of bytes.
                Dim encrypted As Byte() = EncryptStringToBytes_Aes(original, myAes.Key, myAes.IV)

                ' Decrypt the bytes to a string.
                Dim roundtrip As String = DecryptStringFromBytes_Aes(encrypted, myAes.Key, myAes.IV)

                'Display the original data and the decrypted data.
                Console.WriteLine("Original:   {0}", original)
                Console.WriteLine("Round Trip: {0}", roundtrip)
            End Using
        Catch e As Exception
            Console.WriteLine("Error: {0}", e.Message)
        End Try

    End Sub 'Main

    Shared Function EncryptStringToBytes_Aes(ByVal plainText As String, ByVal Key() As Byte, ByVal IV() As Byte) As Byte()
        ' Check arguments.
        If plainText Is Nothing OrElse plainText.Length <= 0 Then
            Throw New ArgumentNullException("plainText")
        End If
        If Key Is Nothing OrElse Key.Length <= 0 Then
            Throw New ArgumentNullException("Key")
        End If
        If IV Is Nothing OrElse IV.Length <= 0 Then
            Throw New ArgumentNullException("IV")
        End If
        Dim encrypted() As Byte
        ' Create an AesManaged object
        ' with the specified key and IV.
        Using aesAlg As New AesManaged()

            aesAlg.Key = Key
            aesAlg.IV = IV

            ' Create a decrytor to perform the stream transform.
            Dim encryptor As ICryptoTransform = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV)
            ' Create the streams used for encryption.
            Using msEncrypt As New MemoryStream()
                Using csEncrypt As New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)
                    Using swEncrypt As New StreamWriter(csEncrypt)

                        'Write all data to the stream.
                        swEncrypt.Write(plainText)
                    End Using
                    encrypted = msEncrypt.ToArray()
                End Using
            End Using
        End Using

        ' Return the encrypted bytes from the memory stream.
        Return encrypted

    End Function 'EncryptStringToBytes_Aes

    Shared Function DecryptStringFromBytes_Aes(ByVal cipherText() As Byte, ByVal Key() As Byte, ByVal IV() As Byte) As String
        ' Check arguments.
        If cipherText Is Nothing OrElse cipherText.Length <= 0 Then
            Throw New ArgumentNullException("cipherText")
        End If
        If Key Is Nothing OrElse Key.Length <= 0 Then
            Throw New ArgumentNullException("Key")
        End If
        If IV Is Nothing OrElse IV.Length <= 0 Then
            Throw New ArgumentNullException("IV")
        End If
        ' Declare the string used to hold
        ' the decrypted text.
        Dim plaintext As String = Nothing

        ' Create an AesManaged object
        ' with the specified key and IV.
        Using aesAlg As New AesManaged
            aesAlg.Key = Key
            aesAlg.IV = IV

            ' Create a decrytor to perform the stream transform.
            Dim decryptor As ICryptoTransform = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV)

            ' Create the streams used for decryption.
            Using msDecrypt As New MemoryStream(cipherText)

                Using csDecrypt As New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)

                    Using srDecrypt As New StreamReader(csDecrypt)


                        ' Read the decrypted bytes from the decrypting stream
                        ' and place them in a string.
                        plaintext = srDecrypt.ReadToEnd()
                    End Using
                End Using
            End Using
        End Using

        Return plaintext

    End Function 'DecryptStringFromBytes_Aes 

    Shared Function GeneratedSessionKey() As Byte()

        'Dim Random As SecureRandom = New SecureRandom()
        'Dim key(31) As Byte
        'Random.NextBytes(key)



        'Dim kp As KeyParameter = ParameterUtilities.CreateKeyParameter("AES", key)
        'Return kp.GetKey()


        Dim myAes As Aes = Aes.Create("AES")

        myAes.KeySize = 256
        myAes.GenerateKey()
        Return myAes.Key



        'Dim s As New AesEngine()

        'Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())



        'Dim aesAlg As New RijndaelManaged()
        'aesAlg.KeySize = 256
        'aesAlg.GenerateKey()
        'Return aesAlg.Key


        'Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())



    End Function
    'Shared Function encryptUsingSessionKey(ByVal skey As Byte(), ByVal data As Byte()) As Byte()
    '    'Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())

    '    'cipher.Init(True, New KeyParameter(skey))

    '    'Dim outputSize As Int64 = cipher.GetOutputSize(data.Length)

    '    'Dim tempOP(outputSize) As Byte
    '    'Dim processLen As Int64 = cipher.ProcessBytes(data, 0, data.Length, tempOP, 0)
    '    'Dim outputLen As Int64 = cipher.DoFinal(tempOP, processLen)
    '    'Return tempOP

    '    Dim rDel As RijndaelManaged = New RijndaelManaged()
    '    rDel.Key = skey
    '    rDel.Mode = CipherMode.ECB 'http://msdn.microsoft.com/en-us/library/system.security.cryptography.ciphermode.aspx
    '    rDel.Padding = PaddingMode.PKCS7 'better lang support
    '    Dim cTransform As ICryptoTransform = rDel.CreateEncryptor()
    '    Return cTransform.TransformFinalBlock(data, 0, data.Length)





    'End Function
 

    'Shared Function getTest() As Byte()
    '    ' 	public byte[] generateSessionKey() throws NoSuchAlgorithmException, NoSuchProviderException {
    '    'KeyGenerator kgen = KeyGenerator.getInstance("AES", JCE_PROVIDER);
    '    Dim kgen As KeyGenerator = KeyGenerator.getInstance("AES", JCE_PROVIDER)
    '    kgen.init(256)
    '    Dim key As SecretKey = kgen.generateKey()
    '    'byte[] symmKey = key.getEncoded();
    '    'return symmKey;


    'End Function


    Shared Function GetPublicKey(fileName As String) As Byte()
        Dim cert As New X509Certificates.X509Certificate2
        cert.Import(fileName)

        Return cert.GetPublicKey()

    End Function

    Shared Function GetCertificateExpiaryDate(fileName As String) As String
        Dim cert As New X509Certificates.X509Certificate2
        cert.Import(fileName)

        Return cert.GetExpirationDateString()

    End Function

    Shared Function EncryptUsingPublicKey(a As Byte(), fileName As String) As Byte()

        Dim cert As New X509Certificates.X509Certificate2
        cert.Import(fileName)
        Dim key As Byte() = cert.GetPublicKey
        'Dim b As Byte() = RSAEncryption(a, key)
        Dim b As Byte() = RSAEncryption(a, cert)
        Return b

    End Function

    Public Shared Function encryptUsingSessionKey_HMAC(ByVal skey As Byte(), ByVal data As Byte(), ByVal timeStr As String) As Byte()

        Try

            'AES-GCM-256-NOPADDING...........................

            Dim IV As Byte() = New Byte(11) {}

            Dim AuthTag As Byte() = New Byte(15) {}

            Dim tmpStmpByytes As Byte() = System.Text.Encoding.UTF8.GetBytes(timeStr)

            Array.Copy(tmpStmpByytes, tmpStmpByytes.Length - 12, IV, 0, IV.Length)

            Array.Copy(tmpStmpByytes, tmpStmpByytes.Length - 16, AuthTag, 0, AuthTag.Length)

            Dim cipher = New GcmBlockCipher(New AesFastEngine())

            Dim parameters = New AeadParameters(New KeyParameter(skey), 128, IV, AuthTag)

            cipher.Init(True, parameters)

            Dim output As Byte() = New Byte(cipher.GetOutputSize(data.Length) - 1) {}

            Dim len As Integer = cipher.ProcessBytes(data, 0, data.Length, output, 0)

            cipher.DoFinal(output, len)

            'var tag = Convert.ToBase64String(cipher.GetMac());

            'Dim Final As Byte() = New Byte(output.Length + (tmpStmpByytes.Length - 1)) {}

            'Array.Copy(tmpStmpByytes, 0, Final, 0, tmpStmpByytes.Length)

            'Array.Copy(output, 0, Final, tmpStmpByytes.Length, output.Length)


            Return output

        Catch ex As Exception

        End Try

        Return Nothing

    End Function
    Shared Function encryptUsingSessionKey(ByVal skey As Byte(), ByVal data As Byte()) As Byte()
        '--=============================== old class====================================
        'Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())

        'cipher.Init(True, New KeyParameter(skey))

        'Dim outputSize As Int64 = cipher.GetOutputSize(data.Length)

        'Dim tempOP(outputSize) As Byte
        'Dim processLen As Int64 = cipher.ProcessBytes(data, 0, data.Length, tempOP, 0)
        'Dim outputLen As Int64 = cipher.DoFinal(tempOP, processLen)
        'Return tempOP

        Dim rDel As RijndaelManaged = New RijndaelManaged()
        rDel.Key = skey
        rDel.Mode = CipherMode.ECB 'http://msdn.microsoft.com/en-us/library/system.security.cryptography.ciphermode.aspx
        rDel.Padding = PaddingMode.PKCS7 'better lang support
        Dim cTransform As ICryptoTransform = rDel.CreateEncryptor()
        Return cTransform.TransformFinalBlock(data, 0, data.Length)
        '--=============================== old class====================================

    End Function
    Shared Function encryptUsingSessionKey(ByVal skey As Byte(), ByVal data As Byte(), ByVal timeStr As String) As Byte()
        '--=============================== old class====================================
        ''Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())

        ''cipher.Init(True, New KeyParameter(skey))

        ''Dim outputSize As Int64 = cipher.GetOutputSize(data.Length)

        ''Dim tempOP(outputSize) As Byte
        ''Dim processLen As Int64 = cipher.ProcessBytes(data, 0, data.Length, tempOP, 0)
        ''Dim outputLen As Int64 = cipher.DoFinal(tempOP, processLen)
        ''Return tempOP

        'Dim rDel As RijndaelManaged = New RijndaelManaged()
        'rDel.Key = skey
        'rDel.Mode = CipherMode.ECB 'http://msdn.microsoft.com/en-us/library/system.security.cryptography.ciphermode.aspx
        'rDel.Padding = PaddingMode.PKCS7 'better lang support
        'Dim cTransform As ICryptoTransform = rDel.CreateEncryptor()
        'Return cTransform.TransformFinalBlock(data, 0, data.Length)
        '--=============================== old class====================================

        Try

            'AES-GCM-256-NOPADDING...........................

            Dim IV As Byte() = New Byte(11) {}

            Dim AuthTag As Byte() = New Byte(15) {}

            Dim tmpStmpByytes As Byte() = System.Text.Encoding.UTF8.GetBytes(timeStr)

            Array.Copy(tmpStmpByytes, tmpStmpByytes.Length - 12, IV, 0, IV.Length)

            Array.Copy(tmpStmpByytes, tmpStmpByytes.Length - 16, AuthTag, 0, AuthTag.Length)

            Dim cipher = New GcmBlockCipher(New AesFastEngine())

            Dim parameters = New AeadParameters(New KeyParameter(skey), 128, IV, AuthTag)

            cipher.Init(True, parameters)

            Dim output As Byte() = New Byte(cipher.GetOutputSize(data.Length) - 1) {}

            Dim len As Integer = cipher.ProcessBytes(data, 0, data.Length, output, 0)

            cipher.DoFinal(output, len)

            'var tag = Convert.ToBase64String(cipher.GetMac());

            Dim Final As Byte() = New Byte(output.Length + (tmpStmpByytes.Length - 1)) {}

            Array.Copy(tmpStmpByytes, 0, Final, 0, tmpStmpByytes.Length)

            Array.Copy(output, 0, Final, tmpStmpByytes.Length, output.Length)


            Return Final

        Catch ex As Exception

        End Try

        Return Nothing


    End Function


    Public Shared Function RSAEncryption(ByVal a As Byte(), ByVal key As Byte()) As Byte()
        'Dim data(strEdata.Length) As Byte
        'Dim obj As New System.IO.StringReader(strEdata)


        'Dim shaM As New SHA256Managed()
        'result = shaM.ComputeHash(CType(obj, IO.Stream))
        'Return shaM.ComputeHash(a)

        Dim alg As New RSACryptoServiceProvider()
        Dim RSAKeyInfo As RSAParameters = alg.ExportParameters(False)



        RSAKeyInfo.Modulus = key

        alg.ImportParameters(RSAKeyInfo)


        Dim c As Byte() = alg.Encrypt(a, False)
        Return c

    End Function

    Public Shared Function RSAEncryption(ByVal a As Byte(), ByVal cert As X509Certificates.X509Certificate2) As Byte()


        Dim alg As RSACryptoServiceProvider = CType(cert.PublicKey.Key, RSACryptoServiceProvider)
        'Dim RSAKeyInfo As RSAParameters = alg.ExportParameters(False)



        'RSAKeyInfo.Modulus = key

        'alg.ImportParameters(RSAKeyInfo)


        Dim c As Byte() = alg.Encrypt(a, False)
        Return c

    End Function

    Public Shared Function RSADecryption(ByVal a As Byte(), ByVal key As Byte()) As Byte()


        Dim alg As New RSACryptoServiceProvider()
        Dim RSAKeyInfo As RSAParameters = alg.ExportParameters(False)

        RSAKeyInfo.Modulus = key


        alg.ImportParameters(RSAKeyInfo)

        Dim c As Byte() = alg.Decrypt(a, False)
        Return c

    End Function

    Public Shared Function SHA256(ByVal a As Byte()) As Byte()
        'Dim data(strEdata.Length) As Byte
        'Dim obj As New System.IO.StringReader(strEdata)


        Dim shaM As New SHA256Managed()
        'result = shaM.ComputeHash(CType(obj, IO.Stream))
        Return shaM.ComputeHash(a)

    End Function


    Shared Function DecryptUsingSessionKey(skey As Byte(), data As Byte()) As Byte()
        ' Dim cipher As PaddedBufferedBlockCipher = New PaddedBufferedBlockCipher(New AesEngine(), New Pkcs7Padding())

        'cipher.Init(True, New KeyParameter(skey))

        'Dim outputSize As Int64 = cipher.GetOutputSize(data.Length)

        'Dim tempOP(outputSize) As Byte
        'Dim processLen As Int64 = cipher.ProcessBytes(data, 0, data.Length, tempOP, 0)
        'Dim outputLen As Int64 = cipher.DoFinal(tempOP, processLen)
        'Return tempOP

    End Function

End Class 'AesExample
