
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Public Class GenericErrorsPage1

    Inherits System.Web.UI.Page
    Dim conn As New SqlConnection
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("Generr") <> Nothing Then
            Label1.Text = "Error:Please Try again. "
            Label2.Text = If(Session("Generr") Is Nothing, "", Session("Generr").ToString)
            Label3.Text = If(Session("aspxvbline") Is Nothing, "", Session("aspxvbline").ToString)
        Else
            Label1.Text = "Error:Please Try again. "
        End If


        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        Session.RemoveAll()
        Session.Clear()
        Session.Abandon()
        'GC.Collect()
    End Sub

End Class