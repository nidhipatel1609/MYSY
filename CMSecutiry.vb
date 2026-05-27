Imports Microsoft.VisualBasic
Public Class CMSecutiry
    Private _StudentId As String
    Public Property StudentId() As String
        Get
            Return _StudentId
        End Get
        Set(ByVal value As String)
            _StudentId = value
        End Set
    End Property
    Private _UserName As String
    Public Property UserName() As String
        Get
            Return _UserName
        End Get
        Set(ByVal value As String)
            _UserName = value
        End Set
    End Property
    Private _Designation As String
    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(ByVal value As String)
            _Designation = value
        End Set
    End Property
   
    Private _FullName As String
    Public Property FullName() As String
        Get
            Return _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
        End Set
    End Property
    Private _Old_pwd As String
    Public Property Old_pwd() As String
        Get
            Return _Old_pwd
        End Get
        Set(ByVal value As String)
            _Old_pwd = value
        End Set
    End Property
    Private _New_Pwd As String
    Public Property New_Pwd() As String
        Get
            Return _New_Pwd
        End Get
        Set(ByVal value As String)
            _New_Pwd = value
        End Set
    End Property
    Private _Reset_date As Date
    Public Property Reset_date() As Date
        Get
            Return _Reset_date
        End Get
        Set(ByVal value As Date)
            _Reset_date = value
        End Set
    End Property
End Class
