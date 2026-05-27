Imports System.Data.SqlClient
Public Class DBmanager
    Dim conn As New SqlConnection
    Dim conn2 As New SqlConnection


    Public Sub open()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If


      
        'If econn.State = ConnectionState.Open Then
        '    econn.Close()
        'End If
        'HttpContext.Current.Response.Write(System.Configuration.ConfigurationManager.AppSettings.Item("conStringVPE"))

        'conn.ConnectionString = System.Configuration.ConfigurationManager.AppSettings.Item("conStringVPE")
        ConStrMake()
        conn.Open()

        ' econn.Open()
    End Sub
    Public Sub ConStrMake()
        'Dim SEle As Integer
        'Dim temstr As String
        'temstr = System.Web.HttpContext.Current.Session("ConStr")
        'SEle = System.Web.HttpContext.Current.Session("SEle")
        conn.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("CMConn").ToString()

        ' econn.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("escholarship").ToString()
    End Sub
    Private Sub AttachParameters(ByVal Cmd As SqlCommand, ByVal Param() As SqlParameter)
        For Each p As SqlParameter In Param
            Cmd.Parameters.Add(p)
        Next
    End Sub

    Private Sub PrepareCommand(ByVal Cmd As SqlCommand, ByVal CmdType As CommandType, ByVal CmdText As String, ByVal Params() As SqlParameter)

        If Cmd Is Nothing Then
            Throw New ArgumentNullException("Cmd")
        End If

        If CmdText = "" Or CmdText.Length = 0 Then
            Throw New ArgumentNullException("CmdText")
        End If

        If Not conn.State = ConnectionState.Open Then
            open()
        End If

        Cmd.Connection = conn
        Cmd.CommandText = CmdText
        Cmd.CommandTimeout = 0
        Cmd.CommandType = CmdType

        If Not Params Is Nothing Then
            AttachParameters(Cmd, Params)
        End If
    End Sub

    Public Function ExecuteNonQuery(ByVal CmdType As CommandType, ByVal CmdText As String) As Integer
        Try
            Return ExecuteNonQuery(CmdType, CmdText, CType(Nothing, SqlParameter()))
        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function ExecuteNonQuery(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As Integer
        'Try
        Dim cmd As New SqlCommand
        Dim retVal As Long
        cmd.CommandTimeout = 0
        PrepareCommand(cmd, CmdType, CmdText, Params)
        retVal = cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        Return retVal
        'Catch SQLExp As SqlException
        '    'If SQLExp.Number = 2627 Then

        '    '    Return SQLExp.Number
        '    'End If
        '    Throw SQLExp
        'Catch ex As Exception
        '    Throw ex
        'End Try
    End Function

    Public Function ExecuteDataSet(ByVal CmdType As CommandType, ByVal CmdText As String) As DataSet
        Try
            Return ExecuteDataSet(CmdType, CmdText, CType(Nothing, SqlParameter()))
        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function ExecuteDataSet(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As DataSet

        'Try

        Dim cmd As New SqlCommand
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet
        cmd.CommandTimeout = 0
        PrepareCommand(cmd, CmdType, CmdText, Params)
        da.Fill(ds)
        cmd.Parameters.Clear()

        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If

        Return ds

        'Catch SQLExp As SqlException
        '    Throw SQLExp
        'Catch ex As Exception
        '    Throw ex
        'End Try

    End Function

   



    Public Function ExecuteDataTable(ByVal CmdType As CommandType, ByVal CmdText As String) As DataTable
        Try
            Return ExecuteDataTable(CmdType, CmdText, CType(Nothing, SqlParameter()))
        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function ExecuteDataTable(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As DataTable

        Try

            Dim cmd As New SqlCommand
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            cmd.CommandTimeout = 0
            PrepareCommand(cmd, CmdType, CmdText, Params)
            da.Fill(dt)
            cmd.Parameters.Clear()

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            Return dt

        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try

    End Function
    Public Function ExecuteString(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As String

        Try
            Dim ret_pwd As String
            Dim cmd As New SqlCommand


            cmd.CommandTimeout = 0
            PrepareCommand(cmd, CmdType, CmdText, Params)
            cmd.Parameters.Add("RetVal", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output

            'cmd.Parameters.Clear()
            ret_PWD = cmd.ExecuteScalar()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            If IsDBNull(cmd.Parameters.Item("RetVal").Value) Then
                Return 0
            Else
                ret_pwd = cmd.Parameters.Item("RetVal").Value
                Return ret_pwd
            End If
            'ret_pwd = cmd.Parameters.Item("RetVal").Value
            'Return ret_pwd

        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try

    End Function


 


    Public Function ExecuteString(ByVal CmdType As CommandType, ByVal CmdText As String) As String

        Try
            Dim ret_pwd As String
            Dim cmd As New SqlCommand
            cmd.Parameters.Add("@CDoc", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output
            If Not conn.State = ConnectionState.Open Then
                open()
            End If
            cmd.Connection = conn
            cmd.CommandText = CmdText
            cmd.CommandTimeout = 0
            cmd.CommandType = CmdType
            ret_pwd = cmd.ExecuteScalar()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            ret_pwd = cmd.Parameters.Item("@CDoc").Value
            Return ret_pwd

        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try

    End Function

    '============================================================= Aashish 11/8/2015==================================================

    Public Function ExecuteStringwithreturn(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As String

        Try
            Dim ret_pwd As String
            Dim cmd As New SqlCommand


            cmd.CommandTimeout = 0
            PrepareCommand(cmd, CmdType, CmdText, Params)
            cmd.Parameters.Add("RetVal", SqlDbType.VarChar, 200).Direction = ParameterDirection.ReturnValue


            'cmd.Parameters.Clear()
            'ret_pwd = cmd.ExecuteScalar()
            ret_pwd = cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            If IsDBNull(cmd.Parameters.Item("RetVal").Value) Then
                Return 0
            Else
                ret_pwd = cmd.Parameters.Item("RetVal").Value
                Return ret_pwd
            End If
            'ret_pwd = cmd.Parameters.Item("RetVal").Value
            'Return ret_pwd

        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try

    End Function

    '============================================================= Aashish 11/8/2015==================================================






















    Public Function ExecuteString_mobile(ByVal CmdType As CommandType, ByVal CmdText As String, ByVal ParamArray Params As SqlParameter()) As String

        Try
            Dim ret_pwd As String
            Dim cmd As New SqlCommand


            cmd.CommandTimeout = 0
            PrepareCommand(cmd, CmdType, CmdText, Params)
            cmd.Parameters.Add("Mobile", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output

            'cmd.Parameters.Clear()
            ret_pwd = cmd.ExecuteScalar()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            ret_pwd = cmd.Parameters.Item("Mobile").Value
            Return ret_pwd

        Catch SQLExp As SqlException
            Throw SQLExp
        Catch ex As Exception
            Throw ex
        End Try


    End Function
   

End Class
