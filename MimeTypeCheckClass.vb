Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.IO

Public Class MimeTypeCheckClass

    Private ReadOnly BMP As Byte() = {66, 77}

    Private ReadOnly DOC As Byte() = {208, 207, 17, 224, 161, 177, 26, 225}

    Private ReadOnly EXE_DLL As Byte() = {77, 90}

    Private ReadOnly GIF As Byte() = {71, 73, 70, 56}

    Private ReadOnly ICO As Byte() = {0, 0, 1, 0}

    Private ReadOnly JPG As Byte() = {255, 216, 255}

    Private ReadOnly MP3 As Byte() = {255, 251, 48}

    Private ReadOnly OGG As Byte() = {79, 103, 103, 83, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}

    Private ReadOnly PDF As Byte() = {37, 80, 68, 70, 45, 49, 46}

    Private ReadOnly PNG As Byte() = {137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 13, 73, 72, 68, 82}

    Private ReadOnly RAR As Byte() = {82, 97, 114, 33, 26, 7, 0}

    Private ReadOnly SWF As Byte() = {70, 87, 83}

    Private ReadOnly TIFF As Byte() = {73, 73, 42, 0}

    Private ReadOnly TORRENT As Byte() = {100, 56, 58, 97, 110, 110, 111, 117, 110, 99, 101}

    Private ReadOnly TTF As Byte() = {0, 1, 0, 0, 0}

    Private ReadOnly WAV_AVI As Byte() = {82, 73, 70, 70}

    Private ReadOnly WMV_WMA As Byte() = {48, 38, 178, 117, 142, 102, 207, 17, 166, 217, 0, 170, 0, 98, 206, 108}

    Private ReadOnly ZIP_DOCX As Byte() = {80, 75, 3, 4}

    Public Function GetMimeType(ByVal file As Byte()) As String

        Dim mime As String = "application/octet-stream"

        If file.Take(2).SequenceEqual(BMP) Then
            mime = "image/bmp"
        ElseIf file.Take(8).SequenceEqual(DOC) Then
            mime = "application/msword"
        ElseIf file.Take(2).SequenceEqual(EXE_DLL) Then
            mime = "application/x-msdownload"
        ElseIf file.Take(4).SequenceEqual(GIF) Then
            mime = "image/gif"
        ElseIf file.Take(4).SequenceEqual(ICO) Then
            mime = "image/x-icon"
        ElseIf file.Take(3).SequenceEqual(JPG) Then
            mime = "image/jpeg"
        ElseIf file.Take(3).SequenceEqual(MP3) Then
            mime = "audio/mpeg"
        ElseIf file.Take(7).SequenceEqual(PDF) Then
            mime = "application/pdf"
        ElseIf file.Take(16).SequenceEqual(PNG) Then
            mime = "image/png"
        ElseIf file.Take(7).SequenceEqual(RAR) Then
            mime = "application/x-rar-compressed"
        ElseIf file.Take(3).SequenceEqual(SWF) Then
            mime = "application/x-shockwave-flash"
        ElseIf file.Take(4).SequenceEqual(TIFF) Then
            mime = "image/tiff"
        ElseIf file.Take(11).SequenceEqual(TORRENT) Then
            mime = "application/x-bittorrent"
        ElseIf file.Take(5).SequenceEqual(TTF) Then
            mime = "application/x-font-ttf"
        End If

        Return mime

    End Function

    Public Function GetMimeType(ByVal file As Byte(), ByVal fileName As String) As String
        Dim mime As String = "application/octet-stream"
        If String.IsNullOrWhiteSpace(fileName) Then
            Return mime
        End If

        Dim extension As String = If(Path.GetExtension(fileName) Is Nothing, String.Empty, Path.GetExtension(fileName).ToUpper())
        If file.Take(2).SequenceEqual(BMP) Then
            mime = "image/bmp"
        ElseIf file.Take(8).SequenceEqual(DOC) Then
            mime = "application/msword"
        ElseIf file.Take(2).SequenceEqual(EXE_DLL) Then
            mime = "application/x-msdownload"
        ElseIf file.Take(4).SequenceEqual(GIF) Then
            mime = "image/gif"
        ElseIf file.Take(4).SequenceEqual(ICO) Then
            mime = "image/x-icon"
        ElseIf file.Take(3).SequenceEqual(JPG) Then
            mime = "image/jpeg"
        ElseIf file.Take(3).SequenceEqual(MP3) Then
            mime = "audio/mpeg"
        ElseIf file.Take(14).SequenceEqual(OGG) Then
            If extension = ".OGX" Then
                mime = "application/ogg"
            ElseIf extension = ".OGA" Then
                mime = "audio/ogg"
            Else
                mime = "video/ogg"
            End If
        ElseIf file.Take(7).SequenceEqual(PDF) Then
            mime = "application/pdf"
        ElseIf file.Take(16).SequenceEqual(PNG) Then
            mime = "image/png"
        ElseIf file.Take(7).SequenceEqual(RAR) Then
            mime = "application/x-rar-compressed"
        ElseIf file.Take(3).SequenceEqual(SWF) Then
            mime = "application/x-shockwave-flash"
        ElseIf file.Take(4).SequenceEqual(TIFF) Then
            mime = "image/tiff"
        ElseIf file.Take(11).SequenceEqual(TORRENT) Then
            mime = "application/x-bittorrent"
        ElseIf file.Take(5).SequenceEqual(TTF) Then
            mime = "application/x-font-ttf"
        ElseIf file.Take(4).SequenceEqual(WAV_AVI) Then
            mime = If(extension = ".AVI", "video/x-msvideo", "audio/x-wav")
        ElseIf file.Take(16).SequenceEqual(WMV_WMA) Then
            mime = If(extension = ".WMA", "audio/x-ms-wma", "video/x-ms-wmv")
        ElseIf file.Take(4).SequenceEqual(ZIP_DOCX) Then
            mime = If(extension = ".DOCX", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/x-zip-compressed")
        End If

        Return mime
    End Function

End Class

