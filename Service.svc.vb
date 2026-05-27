Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization

' NOTE: You can use the "Rename" command on the context menu to change the class name "Service" in code, svc and config file together.
Public Class Service
    Implements IService
    Public Function GetCustomers() As CustomerData Implements IService.GetCustomers
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try
            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_bank_bill_stat"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            'cmd.Parameters.Add("@token", SqlDbType.BigInt)
            'cmd.Parameters("@token").Value = token
            Dim customers As New CustomerData()
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(customers.CustomersTable)
            Return customers
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If


        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function
End Class

