Imports System.ServiceModel
Imports System.Data
Imports System.Configuration
Imports System.Runtime.Serialization
' NOTE: You can use the "Rename" command on the context menu to change the interface name "IsrvMYSYbill" in both code and config file together.
'Namespace srvMYSYbill
    <ServiceContract()> _
    Public Interface IsrvMYSYbill

        <OperationContract()> _
        Function givedatabytoken(ByVal token As Integer, ByVal dat As String) As String


    End Interface
'End Namespace

