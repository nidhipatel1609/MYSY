Imports System.Data.SqlClient
Public Class Frm_Update_date
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim message As String
    Dim ds3 As New DataSet
    Dim rint As Integer

    Private Sub Frm_Update_date_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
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
        If txt_seatno.Text = "" Then
            message = "Enter the SeatNo First"
            objdl.VBShowMess(message)
            txt_seatno.Focus()
            Exit Sub
        End If
        strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
        ViewState("strid") = strid
        lbl_dob.Text = ""
        txt_dt.Text = ""
        bind()
        odt.Visible = True
        dt.Visible = True
        btn.Visible = True
    End Sub
    Public Sub bind()

        ds3 = objdl.Find_update_date(ViewState("strid"))
        Panel_date.Visible = True
        If ds3.Tables(0).Rows.Count > 0 Then
            grv_data.DataSource = ds3.Tables(0)
            grv_data.DataBind()
            lbl_dob.Text = ds3.Tables(0).Rows(0)("DateOfBirth").ToString()
            If lbl_dob.Text = "" Then
                lbl_dob.Text = "NULL"
            End If
        End If
    End Sub

    Protected Sub btn_ok0_Click(sender As Object, e As EventArgs) Handles btn_ok0.Click
        If txt_dt.Text = "" Then
            message = "Enter the New Birth Date "
            objdl.VBShowMess(message)
            txt_dt.Focus()
            Exit Sub
        End If
        Dim str As String = txt_dt.Text.ToString()

        rint = objdl.Update_Date_studentData(ViewState("strid"), str, Session("UserID"))
        If rint > 0 Then
            objdl.VBShowMess("Successfully Update.")
            lbl_dob.Text = ""
            txt_dt.Text = ""
            ds3 = objdl.Find_update_date(ViewState("strid"))
            Panel_date.Visible = True
            If ds3.Tables(0).Rows.Count > 0 Then
                grv_data.DataSource = ds3.Tables(0)
                grv_data.DataBind()
            End If
            odt.Visible = False
            dt.Visible = False
            btn.Visible = False
            txt_seatno.Text = ""

        Else
            objdl.VBShowMess("Not Update Date  !!!")
        End If
    End Sub
End Class