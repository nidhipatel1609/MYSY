Imports System.Data
Imports System.ServiceModel
Imports System.Configuration
Imports System.Runtime.Serialization

' NOTE: You can use the "Rename" command on the context menu to change the interface name "IService" in both code and config file together.

<ServiceContract()> _
Public Interface IService
    <OperationContract()> _
    Function GetCustomers() As CustomerData
End Interface

<DataContract()> _
Public Class CustomerData
    Public Sub New()
        Me.CustomersTable = New DataSet("CustomersData")
    End Sub

    <DataMember()> _
    Public Property CustomersTable() As DataSet
        Get
            Return m_CustomersTable
        End Get
        Set(value As DataSet)
            m_CustomersTable = value
        End Set
    End Property
    Private m_CustomersTable As DataSet
End Class
