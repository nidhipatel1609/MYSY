Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Public Class Rpt_frm_Appln_Verification
    Inherits System.Web.UI.Page
    Dim ds, ds1 As New DataSet
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim message As String
    Dim ds3 As New DataSet
    Dim rint As Integer
    Dim str As String

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        '  Session("DesignationID") = 2061
        ' Session("Designation") = "Help Desk Controller"
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        ElseIf Session("Designation") <> "Help Desk Controller" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not IsPostBack Then
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())

        End If
        
    End Sub
    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_N_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        If rbl_hrd.SelectedValue = 1 Then
            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
                Exit Sub
            End If
        Else
            If txt_stid.Text = "" Then
                message = "Enter the Student Details"
                objdl.VBShowMess(message)
                txt_stid.Focus()
                Exit Sub
            End If
        End If
       
        strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
        Session("strid") = strid

        Dim url As String = "frm_Print_verification.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'width=800,height=800,left=100,top=100,resizable=yes');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

    End Sub
   
    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            txt_stid.Focus()
        End If
    End Sub
End Class