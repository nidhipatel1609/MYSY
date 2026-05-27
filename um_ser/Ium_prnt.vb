Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
Imports System.ServiceModel.Activation

' NOTE: You can use the "Rename" command on the context menu to change the interface name "Ium_prnt" in both code and config file together.
<ServiceContract()>
Public Interface Ium_prnt

    '
    <OperationContract()>
    <WebInvoke(Method:="POST", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="Getprnt")>
    Function Getprnt(ByVal app As Integer, ByVal renewal_no As Integer, ByVal Standard As String, ByVal Board As Integer, ByVal Stream As Integer, ByVal PassingYear As Integer, ByVal seatno As String, ByVal password As String, ByVal timetsamp As String, ByVal apiid As String) As um_pr
End Interface


<DataContract()>
Public Class um_pr
    Public Sub New()
        '  Me.CustomersTable = New DataTable("CustomersData")
        ' Me.CustomersTable = New DataTable("CustomersData")
        '?app={app}&renewal_no={renewal_no}&Standard={Standard}&Board={Board}&Stream={Stream}&PassingYear={PassingYear}&seatno={seatno}&password={password}&timetsamp={timetsamp}&apiid={apiid}
        'Me.STR = New String("STR")
    End Sub

    '<DataMember()>
    'Public Property STR() As String
    '    Get
    '        Return m_STR
    '    End Get
    '    Set(value As String)
    '        m_STR = value
    '    End Set
    'End Property
    'Public m_STR As String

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

    Private _binstr As String
    <DataMember()>
    Public Property binstr() As String
        Get
            Return _binstr
        End Get
        Set(ByVal Value As String)

            _binstr = Value

        End Set
    End Property

End Class