Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
Imports System.ServiceModel.Activation


' NOTE: You can use the "Rename" command on the context menu to change the interface name "Itest2" in both code and config file together.

<ServiceContract()>
Public Interface Itest2


    <OperationContract()>
    <WebInvoke(Method:="GET", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="Getstudentdata?Studentid={Studentid}&renewal_no={renewal_no}&apptype={apptype}")>
    Function Getstudentdata(StudentId As String, renewal_no As Integer, apptype As Integer, Board As Integer) As String

End Interface


<DataContract()>
Public Class studentdata
    Public Sub New()
        '  Me.CustomersTable = New DataTable("CustomersData")
        ' Me.CustomersTable = New DataTable("CustomersData")
        Me.STR = New String("STR")
    End Sub

    <DataMember()>
    Public Property STR() As String
        Get
            Return m_STR
        End Get
        Set(value As String)
            m_STR = value
        End Set
    End Property
    Public m_STR As String

End Class