Imports System.Data.SqlClient
Imports System.Data.DataSet

Public Class Frm_aadhar_insert
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim retval As Integer
    Dim ds As New DataSet
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        
        'Session("name") = "a"
        'Session("StudentId") = "1H114B700004"
        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then


            fetch_aadharnumber(Session("StudentId"))
        End If


    End Sub

    Public Sub fetch_aadharnumber(ByVal stid As String)
        Try

            rw_edit.Visible = False

            ds = objdl.Student_Editdata(stid)
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_Name.Text = ds.Tables(0).Rows(0)("Student").ToString()
                If ds.Tables(0).Rows(0)("aadhar_no").ToString() <> Nothing Then

                    lbl_aadh.Text = ds.Tables(0).Rows(0)("aadhar_no").ToString()
                    txtAadhar.Text = ds.Tables(0).Rows(0)("aadhar_no").ToString()
                End If


            Else

                'objdl.VBShowMess("Please fill your Admission Details first....")
                ''ClientScript.RegisterStartupScript(Me.GetType(), "Msg", "<script>alert('Please fill your registration details first....')</script>")
                ''Response.Redirect("frm_stu_Registration.aspx")
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill your registration details first....');window.location='frm_stu_Registration.aspx';", True)
                ' objdl.VBShowMessredirect("Please fill your Admission Details first....", "frm_stu_Registration.aspx")
            End If
        Catch ex As Exception
        End Try
    End Sub


    Protected Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click


    
        If txtAadhar.Text.Length < 12 Then

            objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
            txtAadhar.Focus()
        
            Exit Sub
        End If
        If txtAadhar.Text.StartsWith("0") Or txtAadhar.Text.StartsWith("1") Then

            objdl.VBShowMess("Please enter valid Aadhaar Number.")
            txtAadhar.Focus()

            Exit Sub
        End If
        retval = objdl.update_aadhar(Session("StudentId"), txtAadhar.Text)
        If retval < 0 Then

            objdl.VBShowMess("Your aadhaar number has not Updated.Please try again....")
        Else
            objdl.VBShowMess("Your aadhaar number has been successfully Updated.")
            fetch_aadharnumber(Session("StudentId"))
        End If
        txtAadhar.Text = ""
    End Sub

    Protected Sub lnk_btn_Click(sender As Object, e As EventArgs) Handles lnk_btn.Click
        rw_edit.Visible = True
    End Sub
End Class