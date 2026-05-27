Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class Login_Bean

    Public Function ADD_SSOUserOffice(ByVal UserID As Long, ByVal FullName As String, ByVal UserName As String, _
                                      ByVal OfficeID As Long, ByVal Office_Eng As String, ByVal DesignationID As Integer, _
                                      ByVal Designation As String, ByVal OfficeDefinitionID As Integer, ByVal OfficeDefinition As String, _
                                      ByVal IPAddress As String) As Long
        Dim DBHelper As New DBManager
        Dim para(10) As SqlParameter
        Dim Sql As String = "SSO_GR_ADD_UserOfficeLoginDetail"
        Try

            para(0) = New SqlParameter("@UserID", UserID)
            para(1) = New SqlParameter("@FullName", FullName)
            para(2) = New SqlParameter("@UserName", UserName)
            para(3) = New SqlParameter("@OfficeID", OfficeID)
            para(4) = New SqlParameter("@Office_Eng", Office_Eng)
            para(5) = New SqlParameter("@DesignationID", DesignationID)
            para(6) = New SqlParameter("@Designation", Designation)
            para(7) = New SqlParameter("@OfficeDefinitionID", OfficeDefinitionID)
            para(8) = New SqlParameter("@OfficeDefinition", OfficeDefinition)
            para(9) = New SqlParameter("@IPAddress", IPAddress)
            para(10) = New SqlParameter("@ReturnValue", SqlDbType.BigInt)
            para(10).Direction = ParameterDirection.Output

            DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Catch Ex As Exception
            Throw Ex
        End Try
        Return para(10).Value
    End Function

    Public Function GET_Menu(ByVal OfficeDefID As Integer, ByVal DesignationID As Integer, ByVal mModule As String) As System.Data.DataSet
        Dim DBHelper As New DBManager
        Dim sql As String = "LOGIN_GR_GET_Menu"
        Dim para(2) As SqlParameter
        Dim ds As New DataSet
        Try
            para(0) = New SqlParameter("@OfficeDefID", OfficeDefID)
            para(1) = New SqlParameter("@DesignationID", DesignationID)
            para(2) = New SqlParameter("@mModule", mModule)
            ds = DBHelper.ExecuteDataSet(CommandType.StoredProcedure, sql, para)
        Catch ex As Exception
            Throw ex
        End Try
        Return ds
    End Function

    Public Function GET_SubMenu(ByVal OfficeDefID As Integer, ByVal DesignationID As Integer, ByVal mnucd As Integer) As System.Data.DataSet
        Dim DBHelper As New DBManager
        Dim sql As String = "LOGIN_GR_GET_SubMenu"
        Dim para(2) As SqlParameter
        Dim ds As New DataSet
        Try
            para(0) = New SqlParameter("@OfficeDefID", OfficeDefID)
            para(1) = New SqlParameter("@DesignationID", DesignationID)
            para(2) = New SqlParameter("@Menu_Code", mnucd)
            ds = DBHelper.ExecuteDataSet(CommandType.StoredProcedure, sql, para)
        Catch ex As Exception
            Throw ex
        End Try
        Return ds
    End Function

    Public Function GET_Date(ByVal UserID As Long) As DataSet
        Dim DBHelper As New DBManager
        Dim sql As String = "LOGIN_GR_GET_Date"
        Dim para(0) As SqlParameter
        Dim RetDS As DataSet
        Try
            para(0) = New SqlParameter("@UserID", UserID)
            RetDS = DBHelper.ExecuteDataSet(CommandType.StoredProcedure, sql, para)
        Catch ex As Exception
            Throw ex
        End Try
        Return RetDS
    End Function

    Public Function Form_Authentication(ByVal OfficeDefID As Integer, ByVal DesignationID As Integer, ByVal form_name As String) As Integer
        Dim DBHelper As New DBManager
        Dim sql As String = "LOGIN_GR_GET_FormAuthentication"
        Dim para(3) As SqlParameter
        Try
            para(0) = New SqlParameter("@OfficeDefID", OfficeDefID)
            para(1) = New SqlParameter("@DesignationID", DesignationID)
            para(2) = New SqlParameter("@form_name", form_name)
            para(3) = New SqlParameter("@ReturnCount", SqlDbType.BigInt)
            para(3).Direction = ParameterDirection.Output

            DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, sql, para)
        Catch ex As Exception
            Throw ex
        End Try
        Return CInt(para(3).Value)
    End Function

    Public Function GetPageNameSubFolder(ByVal urlArray As Array) As String
        Dim pageName As String = String.Empty
        If urlArray.Length > 0 Then
            pageName = urlArray((urlArray.Length - 2))
            ''''''pageName = pageName + "/"
            pageName = pageName + urlArray((urlArray.Length - 1))
            Return pageName
            '''''' 'Gives: "file-name.aspx"
        Else
            Return "-"
        End If
    End Function
End Class
