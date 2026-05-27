
Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.Web.Script.Serialization
Imports System
Imports System.Collections.Generic

Imports System.ServiceModel.Activation
Imports System.ServiceModel.Web

Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography
'Imports Newtonsoft.Json


<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Required)>
Public Class um_mast
    Implements Ium_mast
    Dim ds, dsd As New DataSet
    Dim encr As New EncryDecry
    Public Function Getmast(ByVal timetsamp As String, ByVal apiid As String) As um_ma Implements Ium_mast.Getmast
        Try
            apiid = encr.Decrypt(apiid)
        Catch ex As Exception
            Dim um_pr_obj As New um_ma
            um_pr_obj.code = "1005"
            um_pr_obj.msg = "Issue in Password Decryption."
            ds = save_request(timetsamp, apiid, 1005)
            Return um_pr_obj
            Exit Function
        End Try
        Try
            Dim flag As Integer = 0
            If timetsamp.ToString.Length <> 0 Then

            Else
                flag = 1
            End If

            If flag <> 0 Then
                ds = save_request(timetsamp, apiid, 1002)
                Dim um_pr_obj As New um_ma
                um_pr_obj.code = "1002"
                um_pr_obj.msg = "Incorrect Input Parameter.Kindly Check"

                Return um_pr_obj
                Exit Function
            End If


            If apiid = "umangnic" Then
                Dim objdl As New Registration_DB

                Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
                Dim conn As New SqlConnection(constr)
                conn.Open()
                Dim cmd As New SqlCommand


                dsd = save_request(timetsamp, apiid, 1000)

                If dsd.Tables(0).Rows(0)("erorcode") = "1000" Then

                 

                    Try

                        Dim str1 = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
                        Dim exist As Integer = 0
                        Dim customerstr As String


                        Dim ds As New DataSet
                        cmd.CommandTimeout = 0
                        cmd.Connection = conn
                        cmd.CommandText = "A_send_mast_uma"
                        cmd.CommandTimeout = 0
                        cmd.CommandType = CommandType.StoredProcedure

                        Dim da As New SqlDataAdapter(cmd)
                        da.Fill(ds)
                        cmd.Parameters.Clear()
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If

                        Dim um_ma_obj As New um_ma
                        Dim application_type As List(Of um_ma.twoobj) = New List(Of um_ma.twoobj)()
                        For Each Dr As DataRow In ds.Tables(0).Rows
                            Dim appobj As New um_ma.twoobj
                            appobj.text = Dr("text").ToString
                            appobj.value = Dr("id").ToString
                            application_type.Add(appobj)
                        Next
                        um_ma_obj.application_typ = New List(Of um_ma.twoobj)(application_type)



                        Dim Renewal1 As List(Of um_ma.twoobj) = New List(Of um_ma.twoobj)()
                        For Each Dr As DataRow In ds.Tables(1).Rows
                            Dim appobj As New um_ma.twoobj
                            appobj.text = Dr("text").ToString
                            appobj.value = Dr("id").ToString
                            Renewal1.Add(appobj)
                        Next
                        um_ma_obj.Renewal = New List(Of um_ma.twoobj)(Renewal1)



                        Dim Standard1 As List(Of um_ma.twoobj) = New List(Of um_ma.twoobj)()
                        For Each Dr As DataRow In ds.Tables(2).Rows
                            Dim appobj As New um_ma.twoobj
                            appobj.text = Dr("text").ToString
                            appobj.value = Dr("id").ToString
                            Standard1.Add(appobj)
                        Next
                        um_ma_obj.Standard = New List(Of um_ma.twoobj)(Standard1)



                        Dim Board1 As List(Of um_ma.treeobj) = New List(Of um_ma.treeobj)()
                        For Each Dr As DataRow In ds.Tables(3).Rows
                            Dim appobj As New um_ma.treeobj
                            appobj.text = Dr("text").ToString
                            appobj.value = Dr("id").ToString
                            appobj.value1 = Dr("type").ToString
                            Board1.Add(appobj)
                        Next
                        um_ma_obj.board = New List(Of um_ma.treeobj)(Board1)

                        Dim Passing_Year1 As List(Of um_ma.twoobj) = New List(Of um_ma.twoobj)()
                        For Each Dr As DataRow In ds.Tables(4).Rows
                            Dim appobj As New um_ma.twoobj
                            appobj.text = Dr("yrtext").ToString
                            appobj.value = Dr("year").ToString
                            Passing_Year1.Add(appobj)
                        Next
                        um_ma_obj.Passing_Year = New List(Of um_ma.twoobj)(Passing_Year1)


                        Dim Stream1 As List(Of um_ma.treeobj) = New List(Of um_ma.treeobj)()
                        For Each Dr As DataRow In ds.Tables(5).Rows
                            Dim appobj As New um_ma.treeobj
                            appobj.text = Dr("Stream").ToString
                            appobj.value = Dr("id").ToString
                            appobj.value1 = Dr("type").ToString
                            Stream1.Add(appobj)
                        Next
                        um_ma_obj.Stream = New List(Of um_ma.treeobj)(Stream1)
                        um_ma_obj.code = dsd.Tables(0).Rows(0)("erorcode").ToString
                        um_ma_obj.msg = dsd.Tables(0).Rows(0)("errortext").ToString
                        Return um_ma_obj
                    Catch ex As Exception
                        Dim um_pr_obj As New um_ma

                        '   dsd = save_request(timetsamp, apiid, 1003)
                        um_pr_obj.code = "1003"
                        um_pr_obj.msg = "Server Issue .Kindly Try after sometime."
                        Return um_pr_obj
                        Exit Function
                    Finally
                        If cmd IsNot Nothing Then cmd.Dispose()
                        If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
                    End Try

                Else
                    '  save_request(timetsamp, apiid, 1001)
                    Dim um_pr_obj As New um_ma
                    um_pr_obj.code = dsd.Tables(0).Rows(0)("erorcode").ToString
                    um_pr_obj.msg = dsd.Tables(0).Rows(0)("errortext").ToString

                    Return um_pr_obj
                    Exit Function
                End If
            Else
                dsd = save_request(timetsamp, apiid, 1001)
                Dim um_pr_obj As New um_ma
                um_pr_obj.code = "1001"
                um_pr_obj.msg = "Please Enter Valid API Key"

                Return um_pr_obj
                Exit Function
            End If



        Catch ex As Exception
            Dim um_pr_obj As New um_ma

            ds = save_request(timetsamp, apiid, 1003)
            um_pr_obj.code = "1003"
            um_pr_obj.msg = "Server Issue .Kindly Try after sometime."
            Return um_pr_obj
            Exit Function
        Finally
            'If cmd IsNot Nothing Then cmd.Dispose()
            'If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try

    End Function

    Public Function save_request(ByVal timetsamp As String, ByVal apiid As String, ByVal code As Integer) As DataSet
        Dim constr1 As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Using con As New SqlConnection(constr1)
            Dim cmd1 As New SqlCommand

            Dim ds9 As New DataSet
            cmd1.CommandTimeout = 0
            cmd1.Connection = con
            cmd1.CommandText = "A_Umang_service_log"
            cmd1.CommandTimeout = 0
            cmd1.CommandType = CommandType.StoredProcedure


            cmd1.Parameters.AddWithValue("@app", DBNull.Value)
            cmd1.Parameters.AddWithValue("@renewal_no", DBNull.Value)
            cmd1.Parameters.AddWithValue("@Standard", DBNull.Value)

            cmd1.Parameters.AddWithValue("@Board", DBNull.Value)
            cmd1.Parameters.AddWithValue("@Stream", DBNull.Value)
            cmd1.Parameters.AddWithValue("@PassingYear", DBNull.Value)
            cmd1.Parameters.AddWithValue("@seatno", DBNull.Value)

            cmd1.Parameters.AddWithValue("@password", DBNull.Value)
            cmd1.Parameters.AddWithValue("@timetsamp", timetsamp)
            cmd1.Parameters.AddWithValue("@service_type", "master")
            cmd1.Parameters.AddWithValue("@code", code)

            Using sda As New SqlDataAdapter()
                cmd1.Connection = con
                sda.SelectCommand = cmd1
                sda.Fill(ds9)
                cmd1.Parameters.Clear()
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
                Return ds9
            End Using

        End Using
    End Function


End Class

