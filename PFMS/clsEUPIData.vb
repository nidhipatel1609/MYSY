Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient

Public Class clsEUPIData
    Dim ConnectionString As String = ""

    Public Sub clsEUPIData(ByVal DepartmentCode As String)
        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
    End Sub
    Public Function IsBenAccVerificationData() As Int64
        Dim Result As Int64 = 0
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Dim da As New SqlDataAdapter(cmd)

        Try
            cmd.CommandText = "eupi_IsAccVerData"
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = conn
            cmd.CommandTimeout = 0

            Result = Convert.ToInt64(cmd.ExecuteScalar().ToString())
            conn.Close()
        Catch ex As Exception
            Throw ex
        Finally

            If conn.State = ConnectionState.Broken OrElse conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            If cmd IsNot Nothing Then
                cmd.Dispose()
            End If

            conn.Dispose()
        End Try

        Return Result
    End Function

    Public Function GetBenAccVerificationData(ByVal DeptName As String, ByVal DocId As String) As DataTable
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Dim da As New SqlDataAdapter(cmd)

        Dim dt As DataTable = New DataTable("BenVerData")

        Try
            da = New SqlDataAdapter("exec eupi_GetAccVerData '" & DeptName & "','" & DocId & "'", conn)
            da.SelectCommand.CommandTimeout = 0
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally

            If conn.State = ConnectionState.Broken OrElse conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Dispose()
        End Try

        Return dt
    End Function





    Public Function GetAccountVerificationReqXml() As DataTable
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Dim da As New SqlDataAdapter(cmd)

        Dim dt As DataTable = New DataTable("BenVerData")

        Try
            da = New SqlDataAdapter("exec eupi_GetAccVerReqXmlFile", conn)
            da.SelectCommand.CommandTimeout = 0
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally

            If conn.State = ConnectionState.Broken OrElse conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Dispose()
        End Try

        Return dt
    End Function


    Public Function GetFileDoc(ByVal DepartmentCode As String, ByVal FileType As String) As DataTable
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As DataTable = New DataTable("GetFileDocNumber")

        Try
            da = New SqlDataAdapter("exec GetFileDocNumber '" & DepartmentCode & "','" & FileType & "'", conn)
            da.SelectCommand.CommandTimeout = 0
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally

            If conn.State = ConnectionState.Broken OrElse conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Dispose()
        End Try

        Return dt
    End Function
    Public Function UpdateDocFileName(ByVal Id As String, ByVal FileName As String) As DataTable
        Dim con As SqlConnection = New SqlConnection(ConnectionString)
        Dim da As SqlDataAdapter
        Dim dt As DataTable = New DataTable("GetFileDocNumber")

        Try
            da = New SqlDataAdapter("exec UpdateDocFileName " & Id & ",'" & FileName & "'", con)
            da.SelectCommand.CommandTimeout = 0
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally

            If con.State = ConnectionState.Broken OrElse con.State = ConnectionState.Open Then
                con.Close()
            End If

            con.Dispose()
        End Try

        Return dt
    End Function
End Class
