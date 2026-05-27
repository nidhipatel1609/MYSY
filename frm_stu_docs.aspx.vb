Imports System.Data.SqlClient
Imports System.IO
Imports System.Net.NetworkInformation

Public Class frm_stu_docs
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim ds As DataSet
    Dim da As New SqlDataAdapter
    'Dim irtn As Integer
    Dim irtn, retdiff As Long
    Dim objent As New Registration

    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function


    Private Sub Frm_Doc_Verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Aashish"
        'Session("UserID") = 120842
        'Session("Designation") = "Senior Technical Director"

        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1532
        'Session("strid") = "6D315126710309031"


        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")


        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Session("strid") = Session("strid")
            Dim str As String

            If Session("appln") = "Renewal" Then
                retdiff = Convert.ToInt32(Session("ren_year_id"))
                ds = objdl.getdocsren(Session("strid"), retdiff)
            Else

                ds = objdl.getdocs(Session("strid"))
            End If

            GridView2.DataSource = ds
            GridView2.DataBind()


            '==============================
            'Dim i As Integer = 0

            'For i = 0 To GridView2.Rows.Count - 1



            '    Dim ar As [Byte]() = DirectCast(ds.Tables(0).Rows(i)("Document_data"), [Byte]())
            '    Dim st As [String] = Server.MapPath("abc" + i.ToString + ".jpg")
            '    Dim fs As New FileStream(st, FileMode.Create, FileAccess.Write)
            '    fs.Write(ar, 0, ar.Length)
            '    fs.Close()
            '    'Image1.ImageUrl = "abc.jpg"
            '    Dim im As Image = DirectCast(GridView2.Rows(i).FindControl("Image1"), Image)
            '    ' Dim lab As Label = DirectCast(GridView2.Rows(i).FindControl("Label1"), Label)
            '    Dim lab As Label = TryCast(GridView2.Rows(i).FindControl("Label1"), Label)
            '    im.ImageUrl = "abc" + i.ToString + ".jpg"

            '    str = ds.Tables(0).Rows(i)("Doc_Name").ToString
            '    TryCast(GridView2.Rows(i).FindControl("Label1"), Label).Text = str
            'Next




            ' =============================

            'Dim bytes() As Byte = CType(ds.Tables(0).Rows(0)("Document_data"), Byte())
            'Response.Buffer = True
            'Response.Charset = ""
            'Response.Cache.SetCacheability(HttpCacheability.NoCache)
            ''Response.ContentType = dt.Rows(0)("ContentType").ToString()
            'Response.AddHeader("content-disposition", _
            '    "attachment;filename=" _
            '  & ds.Tables(0).Rows(0)("Doc_id").ToString() + ds.Tables(0).Rows(0)("doc_ext").ToString())
            'Response.BinaryWrite(bytes)
            'Response.Flush()
            'Response.End()






        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try




    End Sub


    Public Function GetImage(img As Object) As String
        Return "data:image/jpg;base64," + Convert.ToBase64String(DirectCast(img, Byte()))
    End Function

End Class