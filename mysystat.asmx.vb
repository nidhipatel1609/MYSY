Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports System.Net

Imports System.Net.NetworkInformation
Imports System.IO
<System.Web.Services.WebService(Namespace:="http://mysy.gujarat.gov.in/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class mysystat
    Inherits System.Web.Services.WebService
    Dim IPAddress As String

    Public Function getIPAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetIPv4Statistics.ToString
    End Function


    <WebMethod()> _
    Public Function Getstat(ByVal dat As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try


            ' ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then




            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_webser_stat"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@sch_year", SqlDbType.VarChar)
            cmd.Parameters("@sch_year").Value = dat
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            'Else

            '    Return Nothing


            'End If

        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function

    <WebMethod()> _
    Public Function Getstat2(ByVal dat As String, ByVal dat2 As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_webser_stat_public"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@dat", SqlDbType.VarChar)
            cmd.Parameters.Add("@dat2", SqlDbType.VarChar)
            cmd.Parameters("@dat").Value = dat
            cmd.Parameters("@dat2").Value = dat2
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function


    <WebMethod()> _
    Public Function CMDashboard_ToalApplicationSummary(ByVal schyear As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_Rpt_commiwise_total_Cmdashboard"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@sch_year", SqlDbType.VarChar)

            cmd.Parameters("@sch_year").Value = schyear

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function


    <WebMethod()> _
    Public Function CMDashboard_ToalApplicationSummary_Districtwise(ByVal schyear As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_Rpt_commiwise_total_distwise_cmdashbaord"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@sch_year", SqlDbType.VarChar)

            cmd.Parameters("@sch_year").Value = schyear

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function



    <WebMethod()> _
    Public Function CMDashboard_KKNSummary(ByVal schyear As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_Rpt_commiwise_total_KKNsahay"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@sch_year", SqlDbType.VarChar)

            cmd.Parameters("@sch_year").Value = schyear

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function


    <WebMethod()>
    Public Function CMDashboard_KKNDistrictWiseSummary(ByVal schyear As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_Rpt_commiwise_total_KKNsahay_districtwise"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@sch_year", SqlDbType.VarChar)

            cmd.Parameters("@sch_year").Value = schyear

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function



    <WebMethod()>
    Public Function MYSY_scholarships(ByVal aadharhash As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        Try

            '  System.Net.ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            'IPAddress = getIPAddress()
            'If IPAddress = "172.16.31.13" Then


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "MYSY_Scholarships_takenornot"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@aadhar_hash256", SqlDbType.VarChar)

            cmd.Parameters("@aadhar_hash256").Value = aadharhash

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            Return ds
            '  Else

            ' Return Nothing


            '  End If
        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function

End Class