Imports System.Net
Imports System.Net.Http
Imports System.Web.Http
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data

<RoutePrefix("api/hostel-food")>
Public Class HostelFoodController
    Inherits ApiController

    ' POST api/hostel-food/get
    <HttpPost>
    <Route("get")>
    Public Function GetHostelStudentsData(<FromBody> req As HostelFoodRequest) As HttpResponseMessage
        Dim ds As New DataSet()

        Try
            Dim connStr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand("Food_data_forapi", conn)
                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@aadhar_hash256", req.aadhar_hash256)
                    cmd.Parameters.AddWithValue("@fixed_param", req.fixed_param)

                    Dim da As New SqlDataAdapter(cmd)
                    da.Fill(ds)
                End Using
            End Using

            ' No data found
            If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
                Return Request.CreateResponse(HttpStatusCode.NotFound,
                    New With {.Message = "Aadhaar not found"})
            End If

            ' Success
            Return Request.CreateResponse(HttpStatusCode.OK,
                New With {
                    .Message = "Success",
                    .Records = ds.Tables(0),
                    .Count = ds.Tables(0).Rows.Count
                })

        Catch ex As Exception
            Return Request.CreateResponse(HttpStatusCode.InternalServerError,
                New With {.Message = "Error", .Detail = ex.Message})
        End Try
    End Function

End Class
Public Class HostelFoodRequest
    Public Property aadhar_hash256 As String
    Public Property fixed_param As String
End Class
