Imports System.Data.SqlClient
Imports System.EventArgs
Public Class frm_Modify_Data
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3 As New DataSet
    Dim dsCheck As New DataSet
    Dim irtn As Long
    Dim code As Int16
    Dim field_val As String
    Dim iriRetVal As New Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

End Class