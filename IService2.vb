Imports System.ServiceModel
Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
Imports System.ServiceModel.Activation

<ServiceContract()>
Public Interface IService2
    <OperationContract()>
         <WebInvoke(Method:="POST", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="/Getstudentdata")>
    Function GetData(name As String, age As Integer) As String
End Interface

