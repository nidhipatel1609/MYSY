Imports System.Net
Imports System.IO
Imports System.Net.Mail
Public Class Frm_Send_mail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub SendEmail(sender As Object, e As EventArgs) Handles Button1.Click
        Dim [to] As String = txtTo.Text
        Dim from As String = txtEmail.Text
        Dim subject As String = txtSubject.Text
        Dim body As String = txtBody.Text
        Using mm As New MailMessage("sttl.kalpesh@gmail.com", "aeshakansagra@gmail.com")
            mm.Subject = txtSubject.Text
            mm.Body = txtBody.Text
            If fuAttachment.HasFile Then
                Dim FileName As String = Path.GetFileName(fuAttachment.PostedFile.FileName)
                mm.Attachments.Add(New Attachment(fuAttachment.PostedFile.InputStream, FileName))
            End If
            mm.IsBodyHtml = False
            Dim smtp As New SmtpClient()
            smtp.Host = "smtp.gmail.com"
            smtp.EnableSsl = True
            Dim NetworkCred As New NetworkCredential("sttl.kalpesh@gmail.com", "kmsilvertouch@99")
            smtp.UseDefaultCredentials = True
            smtp.Credentials = NetworkCred
            smtp.Port = 465
            smtp.Timeout = 100000
            Try
                smtp.Send(mm)
                ClientScript.RegisterStartupScript(Me.GetType, "alert", "alert('Email sent.');", True)
            Catch ex As Exception

            End Try


        End Using
    End Sub
    '    
    '
End Class