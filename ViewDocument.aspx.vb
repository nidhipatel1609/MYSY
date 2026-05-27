Public Class ViewDocument
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Dim a As String = Convert.ToString(Session(CStr("Doc_Ext"))).ToLower()
            Dim b As Byte() = Nothing

            If Equals(a.Trim(), ".pdf") Then
                b = CType(Session("Doc"), Byte())
                Response.ContentType = "application/pdf"
                Response.BinaryWrite(b)
            ElseIf (Equals(a.Trim(), ".jpeg")) Then
                b = CType(Session("img_enc"), Byte())
                Response.ContentType = "image/jpeg"
                'writes binary array with binary write
                Response.BinaryWrite(b)

            ElseIf (Equals(a.Trim(), ".jpg")) Then
                b = CType(Session("img_enc"), Byte())
                Response.ContentType = "image/jpg"
                'writes binary array with binary write
                Response.BinaryWrite(b)
            End If
            Response.End()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



End Class