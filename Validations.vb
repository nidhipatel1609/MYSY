Public Class validations
    Dim objdl As New Registration_DB
    Public Function IsValidValue(ByVal N As Integer, ByVal str As String, ByVal Msg As String, ByVal FrmValue As Integer, ByVal ToValue As Integer, ByVal webPageInstance As System.Web.UI.Page) As Boolean
        Dim B As Boolean = True
        'String blank check
        If N = 1 Then
            If String.IsNullOrEmpty(str.Trim()) Then
                B = False
            End If
            'Integer check
        ElseIf N = 2 Then
            Dim Tmp As Integer = 0
            If Integer.TryParse(str, Tmp) = False Then
                B = False
            End If
            'Date check
        ElseIf N = 3 Then
            Dim D As System.DateTime = Nothing
            Try
                D = DateTime.ParseExact(str, "MM/dd/yyyy", Nothing)
            Catch ex As Exception
                Dim O As [Object] = ex
                O = InlineAssignHelper(ex, Nothing)
                B = False
            End Try
            If DateTime.TryParse(str, D) = False Then
                B = False
                'if (Convert.ToDateTime(str) > DateTime.Today)
                '    B = false;
            End If
            'Value range check
        ElseIf N = 4 Then
            Dim Tmp As Long = 0
            If Long.TryParse(str, Tmp) = False Then
                B = False
            End If
            If Not (Tmp >= FrmValue AndAlso Tmp <= ToValue) OrElse String.IsNullOrEmpty(str) Then
                B = False
            End If
            'Combobox  check
        ElseIf N = 5 Then
            If str = "0" OrElse str = "00" OrElse String.IsNullOrEmpty(str) Then
                B = False
            End If
            'Decimal check/float
        ElseIf N = 6 Then
            Dim Tmp As Double = 0
            If Double.TryParse(str, Tmp) = False Then
                B = False
            End If
            'Numeric check with min and max length values
        ElseIf N = 7 Then
            Dim Tmp As Long = 0
            If Long.TryParse(str, Tmp) = False Then
                B = False
            End If
            If Not (Tmp.ToString().Length >= FrmValue And Tmp.ToString().Length <= ToValue) Then
                B = False
            End If
            ' for email address validation
        ElseIf N = 8 Then
            Dim pattern As String = "^[a-zA-Z][\w\.-_]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"
            Dim emailAddressMatch As Match = Regex.Match(str, pattern)
            If emailAddressMatch.Success = False Then
                B = False
            End If
            'Combobox  check not for 0
        ElseIf N = 9 Then
            If str = "00" OrElse String.IsNullOrEmpty(str) Then
                B = False
            End If
        End If

        If B = False Then
            ' webPageInstance.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('" & Msg & "')</script>")
            objdl.VBShowMess(Msg)
        End If
        Return B
    End Function

    Public Function CheckBadCharacters(ByVal value As Object, ByVal Msg As String, ByVal webPageInstance As System.Web.UI.Page) As Boolean
        If value Is Nothing OrElse String.IsNullOrEmpty(Convert.ToString(value).Trim()) Then
            Return True
        Else
            Dim s As String = Convert.ToString(value).ToString()
            Dim badchar As String() = {"select", "drop", "update", "insert", "grant", "alter", _
             "revoke", "union", "truncate", "delete", "xp_", "-", _
             "<", ">", ";", "*", "#", _
             "%", "^", "&", "|", "$", "'", _
             ":", "?", "(", ")", "+", _
             "_", "!", "~", "\", "/Script"}
            For Each chr As String In badchar
                If s.ToLower().IndexOf(chr) <> -1 Then
                    webPageInstance.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('" & Msg & "')</script>")
                    Return False
                End If
            Next
            Return True
        End If
    End Function
    Public Function CheckBadCharactersNew(ByVal value As Object, ByVal Msg As String, ByVal webPageInstance As System.Web.UI.Page) As Boolean
        If value Is Nothing OrElse String.IsNullOrEmpty(Convert.ToString(value).Trim()) Then
            Return True
        Else
            Dim s As String = Convert.ToString(value).ToString()
            Dim badchar As String() = {"select", "drop", "update", "insert", "alter", "revoke", _
             "union", "truncate", "delete", "xp_", ".", "<", _
             ">", ";", "*", "#", "%", "^", _
             "&", "|", "$", "'", "@", ":", _
             "?", "+", ",", "_", "!", "~", _
             "\", "Script"}
            For Each chr As String In badchar
                If s.ToLower().IndexOf(chr) <> -1 Then
                    webPageInstance.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('" & Msg & "')</script>")
                    Return False
                End If
            Next
            Return True
        End If
    End Function
    Private Shared Function InlineAssignHelper(Of T)(ByRef target As T, ByVal value As T) As T
        target = value
        Return value
    End Function
End Class
