Imports System.ServiceModel.Channels

'Namespace Site.Api
Public Class JsonContentTypeMapper
    Inherits WebContentTypeMapper

    Public Overrides Function GetMessageFormatForContentType(ByVal contentType As String) As WebContentFormat
        If contentType = "text/plain; charset=utf-8" Then
            Return WebContentFormat.Json
        Else
            Return WebContentFormat.[Default]
        End If
    End Function
End Class