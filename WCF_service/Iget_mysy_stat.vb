Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
' NOTE: You can use the "Rename" command on the context menu to change the interface name "Iget_mysy_stat" in both code and config file together.
<ServiceContract()>
Public Interface Iget_mysy_stat

    <OperationContract()>
 <WebInvoke(Method:="GET", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="Search/{searchName}/{fieldValues}")>
    Function Getstudentdata(StudentId As String, renewal_no As Integer, apptype As Integer) As String

End Interface


'<DataContract()> _
'Public Class studentdata
'    Public Sub New()
'        '  Me.CustomersTable = New DataTable("CustomersData")
'        Me.CustomersTable = New DataTable("CustomersData")
'        ' Me.STR =  String
'    End Sub

'    <DataMember()> _
'    Public Property CustomersTable() As DataTable
'        Get
'            Return m_CustomersTable
'        End Get
'        Set(value As DataTable)
'            m_CustomersTable = value
'        End Set
'    End Property
'    Public m_CustomersTable As DataTable

'End Class

