Public Class table_master
    Private _university_name As String
    Public Property University_Name() As String
        Get
            Return _university_name
        End Get
        Set(ByVal value As String)
            _university_name = value
        End Set
    End Property

    Private _University_Code As Integer
    Public Property University_Code() As Integer
        Get
            Return _University_Code
        End Get
        Set(ByVal value As Integer)
            _University_Code = value
        End Set
    End Property
End Class
