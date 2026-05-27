Public Class bank
    Private _BANK_CD As String
    Public Property BANK_CD() As String
        Get
            Return _BANK_CD
        End Get
        Set(ByVal value As String)
            _BANK_CD = value
        End Set
    End Property

    Private _BANK_IFSC_CD As String
    Public Property BANK_IFSC_CD() As String
        Get
            Return _BANK_IFSC_CD
        End Get
        Set(ByVal value As String)
            _BANK_IFSC_CD = value
        End Set
    End Property

    Private _MICR_CD As String
    Public Property MICR_CD() As String
        Get
            Return _MICR_CD
        End Get
        Set(ByVal value As String)
            _MICR_CD = value
        End Set
    End Property

    Private _BANK_NM As String
    Public Property BANK_NM() As String
        Get
            Return _BANK_NM
        End Get
        Set(ByVal value As String)
            _BANK_NM = value
        End Set
    End Property


    Private _ADDRESS As String
    Public Property ADDRESS() As String
        Get
            Return _ADDRESS
        End Get
        Set(ByVal value As String)
            _ADDRESS = value
        End Set
    End Property


    Private _CONTACT As String
    Public Property CONTACT() As String
        Get
            Return _CONTACT
        End Get
        Set(ByVal value As String)
            _CONTACT = value
        End Set
    End Property

    Private _CITY_NM As String
    Public Property CITY_NM() As String
        Get
            Return _CITY_NM
        End Get
        Set(ByVal value As String)
            _CITY_NM = value
        End Set
    End Property

    Private _DISTRICT_NM As String
    Public Property DISTRICT_NM() As String
        Get
            Return _DISTRICT_NM
        End Get
        Set(ByVal value As String)
            _DISTRICT_NM = value
        End Set
    End Property

    Private _STATE_NM As String
    Public Property STATE_NM() As String
        Get
            Return _STATE_NM
        End Get
        Set(ByVal value As String)
            _STATE_NM = value
        End Set
    End Property

    Private _DISTRICT_CD As Integer
    Public Property DISTRICT_CD() As Integer
        Get
            Return _DISTRICT_CD
        End Get
        Set(ByVal value As Integer)
            _DISTRICT_CD = value
        End Set
    End Property

    Private _STATE_CD As Integer
    Public Property STATE_CD() As Integer
        Get
            Return _STATE_CD
        End Get
        Set(ByVal value As Integer)
            _STATE_CD = value
        End Set
    End Property
End Class
