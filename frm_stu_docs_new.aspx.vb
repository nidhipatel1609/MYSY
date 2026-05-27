Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Net.NetworkInformation



Public Class frm_stu_docs_new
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            ds = CType(Session("docds"), DataSet)
            Dim i As Integer
            For i = 0 To ds.Tables(0).Rows.Count - 1
                Dim url As String
                url = "~/FileVB.ashx?Id=" + ds.Tables(0).Rows(i)("Doc_id").ToString + "$$" + ds.Tables(0).Rows(i)("CouchDb_Id").ToString + "$$" + Session("strid").ToString + "$$" + retdiff.ToString + "$$" + Convert.ToInt32(i).ToString
                Dim ltEmbed As New Literal
                ltEmbed = New Literal
                ltEmbed.ID = "ltEmbed" + i.ToString
                Session("doc_id") = ds.Tables(0).Rows(i)("Doc_id").ToString
                ' AddHandler ltEmbed.TextChanged, AddressOf HandleTextChanged
                ' Me.Controls.Add(ltEmbed)
                Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""1200px"" height=""1000px"">"
                embed += "If you are unable to view file, you can download from <a href = ""{0}{1}&download=1"">here</a>"
                embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
                embed += "</object>"

                If ds.Tables(0).Rows(i)("doc_ext").ToString.ToLower <> ".pdf" Then
                    embed = ""
                    embed = "<object data=""{0}{1}"" type=""image/jpeg"" >"
                    embed += "If you are unable to view file, you can download from <a href = ""{0}{1}&download=1"">here</a>"
                    embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
                    embed += "</object>"

                End If

                If i = 0 Then
                    Label0.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed0.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 1 Then
                    Label1.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed1.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 2 Then
                    Label2.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed2.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 3 Then
                    Label3.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed3.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 4 Then
                    Label4.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed4.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 5 Then
                    Label5.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed5.Text = String.Format(embed, ResolveUrl(url), "")
                End If


                If i = 6 Then
                    Label6.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed6.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 7 Then
                    Label7.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed7.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 8 Then
                    Label8.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed8.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 9 Then
                    Label9.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed9.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 10 Then
                    Label10.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed10.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 11 Then
                    Label11.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed11.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 12 Then
                    Label12.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed12.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 13 Then
                    Label13.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed13.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 14 Then
                    Label14.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed14.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 15 Then
                    Label15.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed15.Text = String.Format(embed, ResolveUrl(url), "")
                End If


                If i = 16 Then
                    Label16.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed16.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 17 Then
                    Label17.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed17.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 18 Then
                    Label18.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed18.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 19 Then
                    Label19.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed19.Text = String.Format(embed, ResolveUrl(url), "")
                End If

                If i = 20 Then
                    Label20.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed20.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 21 Then
                    Label21.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed21.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 22 Then
                    Label22.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed22.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 23 Then
                    Label23.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed23.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 24 Then
                    Label24.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed24.Text = String.Format(embed, ResolveUrl(url), "")
                End If
                If i = 25 Then
                    Label25.Text = "-------------------------------" + ds.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper + "-------------------------------"
                    ltEmbed25.Text = String.Format(embed, ResolveUrl(url), "")
                End If




            Next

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




End Class