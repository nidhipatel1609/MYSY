Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
Imports System.ServiceModel.Activation

' NOTE: You can use the "Rename" command on the context menu to change the interface name "Ium_mast" in both code and config file together.
<ServiceContract()>
Public Interface Ium_mast

    '
    <OperationContract()>
    <WebInvoke(Method:="POST", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="Getmast")>
    Function Getmast(ByVal timetsamp As String, ByVal apiid As String) As um_ma
End Interface

<DataContract()>
Public Class um_ma
    Public Sub New()
        '  Me.CustomersTable = New DataTable("CustomersData")
        ' Me.CustomersTable = New DataTable("CustomersData")
        '?timetsamp={timetsamp}&apiid={apiid}
        ' Me.STR = New String("STR")


    End Sub

    '<DataMember()>
    'Public Property STR() As obj
    '    Get
    '        Return m_STR
    '    End Get
    '    Set(value As obj)
    '        m_STR = value
    '    End Set
    'End Property
    'Public m_STR As obj

    <DataMember()>
       Public Property application_typ() As List(Of um_ma.twoobj)
       

    <DataMember()>
     Public Property Renewal() As List(Of um_ma.twoobj)
      

    <DataMember()>
    Public Property Standard() As List(Of um_ma.twoobj)
       

    <DataMember()>
    Public Property board() As List(Of um_ma.treeobj)
       

    <DataMember()>
    Public Property Passing_Year() As List(Of um_ma.twoobj)
      


    <DataMember()>
    Public Property Stream() As List(Of um_ma.treeobj)
       




    'Dim _application_typ As List(Of um_ma.twoobj)

    'Public Property application_typ() As List(Of um_ma.twoobj)
    '    Get
    '        Return _application_typ
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.twoobj))

    '        _application_typ = Value

    '    End Set
    'End Property


    'Dim _Renewal As List(Of um_ma.twoobj)
    '<DataMember()>
    'Public Property Renewal() As List(Of um_ma.twoobj)
    '    Get
    '        Return _Renewal
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.twoobj))

    '        _Renewal = Value

    '    End Set
    'End Property

    'Dim _Standard As List(Of um_ma.twoobj)
    '<DataMember()>
    'Public Property Standard() As List(Of um_ma.twoobj)
    '    Get
    '        Return _Standard
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.twoobj))

    '        _Standard = Value

    '    End Set
    'End Property


    'Dim _board As List(Of um_ma.treeobj)
    '<DataMember()>
    'Public Property board() As List(Of um_ma.treeobj)
    '    Get
    '        Return _board
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.treeobj))

    '        _board = Value

    '    End Set
    'End Property

    'Dim _Passing_Year As List(Of um_ma.twoobj)
    '<DataMember()>
    'Public Property Passing_Year() As List(Of um_ma.twoobj)
    '    Get
    '        Return _Passing_Year
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.twoobj))

    '        _Passing_Year = Value

    '    End Set
    'End Property

    'Dim _Stream As List(Of um_ma.treeobj)
    '<DataMember()>
    'Public Property Stream() As List(Of um_ma.treeobj)
    '    Get
    '        Return _Stream
    '    End Get
    '    Set(ByVal Value As List(Of um_ma.treeobj))

    '        _Stream = Value

    '    End Set
    'End Property



    'Private _oneobj As String
    '<DataMember()>
    'Public Property oneobj() As String
    '    Get
    '        Return _oneobj
    '    End Get
    '    Set(ByVal Value As String)

    '        _oneobj = Value

    '    End Set
    'End Property


    Public Class twoobj
        Private _text As String
        Private _value As String
        <DataMember()>
         Public Property text() As String
            Get
                Return _text
            End Get
            Set(ByVal Value As String)

                _text = Value

            End Set
        End Property
        <DataMember()>
        Public Property value() As String
            Get
                Return _value
            End Get
            Set(ByVal Value As String)

                _value = Value

            End Set
        End Property
    End Class


    Public Class treeobj
        Private _text As String
        Private _value As String
        Private _value1 As String
        <DataMember()>
            Public Property text() As String
            Get
                Return _text
            End Get
            Set(ByVal Value As String)

                _text = Value

            End Set
        End Property
        <DataMember()>
            Public Property value() As String
            Get
                Return _value
            End Get
            Set(ByVal Value As String)

                _value = Value

            End Set
        End Property
        <DataMember()>
            Public Property value1() As String
            Get
                Return _value1
            End Get
            Set(ByVal Value As String)

                _value1 = Value

            End Set
        End Property
    End Class

    Private _code As String
    <DataMember()>
    Public Property code() As String
        Get
            Return _code
        End Get
        Set(ByVal Value As String)

            _code = Value

        End Set
    End Property

    Private _msg As String
    <DataMember()>
    Public Property msg() As String
        Get
            Return _msg
        End Get
        Set(ByVal Value As String)

            _msg = Value

        End Set
    End Property


End Class
