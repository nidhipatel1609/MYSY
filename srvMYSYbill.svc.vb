' NOTE: You can use the "Rename" command on the context menu to change the class name "srvMYSYbill" in code, svc and config file together.
Imports System
Imports System.Data
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.IO
Imports System.ServiceModel
Imports System.Runtime.Serialization


'Namespace srvMYSYbill

Public Class srvMYSYbill
    Implements IsrvMYSYbill




    Public Function givedatabytoken(ByVal token As Integer, ByVal dat As String) As String Implements IsrvMYSYbill.givedatabytoken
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

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()

            Dim swT As New StringWriter
            ds.Tables(0).WriteXml(swT)
            Dim swD As New StringWriter
            ds.Tables(1).WriteXml(swD)


            Dim result As String
            result = swT.ToString() + swD.ToString
            Return result

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function



End Class
'End Namespace