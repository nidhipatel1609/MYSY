Public Class master

    Private _University_Code As String
    Public Property University_Code() As String
        Get
            Return _University_Code
        End Get
        Set(ByVal value As String)
            _University_Code = value
        End Set
    End Property

    Private _University_Name As String
    Public Property University_Name() As String
        Get
            Return _University_Name
        End Get
        Set(ByVal value As String)
            _University_Name = value
        End Set
    End Property

    Private _SSO_OfficeId As String
    Public Property SSO_OfficeId() As String
        Get
            Return _SSO_OfficeId
        End Get
        Set(ByVal value As String)
            _SSO_OfficeId = value
        End Set
    End Property


End Class
