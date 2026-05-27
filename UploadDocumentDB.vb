Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Public Class UploadDocumentDB
    Inherits System.Web.UI.Page
    Dim Sql As String
    Dim DB As New DBmanager
    Dim iRetVal As Long
    Dim RetDS As New DataSet
    Dim Rettbl As DataTable
    Dim retadp As New SqlDataAdapter
    Dim str As String

    Public Function SelectReq_Doc(ByVal category As String) As DataSet

        Dim qry As String = "select * from MDocument where Requirement = '" + category + "'"

        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.Text, qry)
        Return ds




    End Function
    Public Function SelectReq_Doc(ByVal commandtext As String, ByVal stdid As String) As DataSet
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@StudentId", stdid)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds




    End Function

    Public Function Download_Doc(ByVal stid As String, ByVal DId As String, ByVal downloadfrom As String) As DataTable
        Dim para(2) As SqlParameter
        Sql = "Y_Download_Document"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@doc_id", DId)
        para(2) = New SqlParameter("@downloadfrom", downloadfrom)
        Rettbl = DB.ExecuteDataTable(CommandType.StoredProcedure, Sql, para)
        Return Rettbl
    End Function





    Public Function Bind_ddldoc(ByVal DocId As String, ByVal commandtext As String) As DataSet
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@doc_id", DocId)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds

    End Function
    Public Function Bind_ddldoc_lock(ByVal DocId As String, ByVal commandtext As String, stid As String) As DataSet
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@doc_id", DocId)
        para(1) = New SqlParameter("@stid", stid)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds

    End Function
    '====================================== Aashish 13/08/2015============================================


    Public Function Download_Doc_ren(ByVal stid As String, ByVal DId As String, ByVal renid As Integer) As DataTable
        Dim para(2) As SqlParameter
        Sql = "A_Download_Document_ren"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@doc_id", DId)
        para(2) = New SqlParameter("@renid", renid)
        Rettbl = DB.ExecuteDataTable(CommandType.StoredProcedure, Sql, para)
        Return Rettbl
    End Function
    




    Public Function SelectReq_Doc_Ren(ByVal commandtext As String, ByVal stdid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@StudentId", stdid)
        para(1) = New SqlParameter("@renid", renid)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds




    End Function

    Public Function A_Bind_BAnkDoc_Select(ByVal commandtext As String, ByVal stdid As String, ByVal renid As Integer, ByVal apptye As Integer) As DataSet
        Dim para(2) As SqlParameter
        para(0) = New SqlParameter("@StudentId", stdid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@apptye", apptye)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds




    End Function





    Public Function Bind_ddldoc_lock_Ren(ByVal DocId As String, ByVal commandtext As String, ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(2) As SqlParameter
        para(0) = New SqlParameter("@doc_id", DocId)
        para(1) = New SqlParameter("@stid", stid)
        para(2) = New SqlParameter("@renid", renid)
        Dim ds As DataSet = DB.ExecuteDataSet(CommandType.StoredProcedure, commandtext, para)
        Return ds

    End Function

    Public Function Insert_Document_Ren(ByVal sd As UploadDocument)
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@studentid", sd.studentid)
        para(1) = New SqlParameter("@renid", sd.renewalid)
        Sql = "V_Insert_ScanDocument"
        'para(0) =  New SqlParameter ("@"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function

    Public Function update_DOcument_Ren(ByVal sd As UploadDocument)
        Dim para(10) As SqlParameter

        para(0) = New SqlParameter("@renid", sd.renewalid)
        para(1) = New SqlParameter("@studentid", sd.studentid)
        para(2) = New SqlParameter("@Doc_id", sd.Doc_id)

        If Session("storetype") = "couch" Then
            para(3) = New SqlParameter("@document_data", SqlDbType.Image) With {.Value = DBNull.Value}
        Else
            para(3) = New SqlParameter("@document_data", sd.Documentdata)
        End If
        para(4) = New SqlParameter("@Certi_No", sd.Certi_No)
        para(5) = New SqlParameter("@doc_ext", sd.doc_ext)
        If Session("storetype") = "couch" Then
            para(6) = New SqlParameter("@CouchDB_Id", sd.CouchDB_Id)
        Else
            para(6) = New SqlParameter("@CouchDB_Id", DBNull.Value)
        End If
        If Session("storetype") = "couch" Then
            para(7) = New SqlParameter("@rev_id", sd.rev_id)

        Else
            para(7) = New SqlParameter("@rev_id", DBNull.Value)
        End If

        If Session("storetype") = "couch" Then
            para(8) = New SqlParameter("@storetype", sd.storetype)
        Else
            para(8) = New SqlParameter("@storetype", sd.storetype)
        End If

        para(9) = New SqlParameter("@renewalyearno", sd.renewalyearno)
        para(10) = New SqlParameter("@filename", sd.filename)


        Sql = "A_insert_Scandocren"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function

    Public Function update_DOcument_Ren_ver(ByVal sd As UploadDocument, ByVal VerifiedBy As String)
        Dim para(6) As SqlParameter
        para(0) = New SqlParameter("@renid", sd.renewalid)
        para(1) = New SqlParameter("@studentid", sd.studentid)
        para(2) = New SqlParameter("@Doc_id", sd.Doc_id)
        para(3) = New SqlParameter("@document_data", sd.Documentdata)
        para(4) = New SqlParameter("@Certi_No", sd.Certi_No)
        para(5) = New SqlParameter("@doc_ext", sd.doc_ext)
        para(6) = New SqlParameter("@VerifiedBy", VerifiedBy)

        Sql = "A_insert_Scandocren_ver"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function

    Public Function update_DOcument_ver(ByVal sd As UploadDocument, ByVal VerifiedBy As String)



        Dim para(10) As SqlParameter
        para(0) = New SqlParameter("@studentid", sd.studentid)
        para(1) = New SqlParameter("@Doc_id", sd.Doc_id)

        If Session("storetype") = "couch" Then
            para(2) = New SqlParameter("@document_data", SqlDbType.Image) With {.Value = DBNull.Value}
        Else
            para(2) = New SqlParameter("@document_data", sd.Documentdata)
        End If
        para(3) = New SqlParameter("@Certi_No", sd.Certi_No)
        para(4) = New SqlParameter("@doc_ext", sd.doc_ext)
        If Session("storetype") = "couch" Then
            para(5) = New SqlParameter("@CouchDB_Id", sd.CouchDB_Id)
        Else
            para(5) = New SqlParameter("@CouchDB_Id", DBNull.Value)
        End If
        If Session("storetype") = "couch" Then
            para(6) = New SqlParameter("@rev_id", sd.rev_id)

        Else
            para(6) = New SqlParameter("@rev_id", DBNull.Value)
        End If

        If Session("storetype") = "couch" Then
            para(7) = New SqlParameter("@storetype", sd.storetype)
        Else
            para(7) = New SqlParameter("@storetype", sd.storetype)
        End If

        para(8) = New SqlParameter("@schyear", sd.schyear)
        para(9) = New SqlParameter("@filename", sd.filename)

        para(10) = New SqlParameter("@VerifiedBy", VerifiedBy)



        Sql = "A_insert_Scandoc_ver"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function

    Public Function update_remaindoc_ren(ByVal stdid As String, ByVal remain_doc As String, ByVal renid As Integer)
        Dim para(2) As SqlParameter
        para(0) = New SqlParameter("@renid", renid)
        para(1) = New SqlParameter("@sid", stdid)
        para(2) = New SqlParameter("@remaindoc", remain_doc)
        Sql = "A_Update_remainDoc_ren"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function


    Public Function deletedocren(ByVal stdid As String, ByVal docid As String, ByVal renid As Integer, ByVal userid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer)
        Dim para(6) As SqlParameter
        para(0) = New SqlParameter("@renid", renid)
        para(1) = New SqlParameter("@studentid", stdid)
        para(2) = New SqlParameter("@doc_id", docid)
        para(3) = New SqlParameter("@userid", userid)
        para(4) = New SqlParameter("@IPAddress", ip)
        para(5) = New SqlParameter("@SSOdesID", SSOdesID)
        para(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        Sql = "A_Remove_document_ren"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal



    End Function


    '====================================== Aashish 13/08/2015============================================
    Public Function Insert_Document(ByVal sd As UploadDocument)
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@studentid", sd.studentid)
        Sql = "V_Insert_ScanDocument"
        'para(0) =  New SqlParameter ("@"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function


    Public Function update_DOcument(ByVal sd As UploadDocument)
        Dim para(9) As SqlParameter
        para(0) = New SqlParameter("@studentid", sd.studentid)
        para(1) = New SqlParameter("@Doc_id", sd.Doc_id)

        If Session("storetype") = "couch" Then
            para(2) = New SqlParameter("@document_data", SqlDbType.Image) With {.Value = DBNull.Value}
        Else
            para(2) = New SqlParameter("@document_data", sd.Documentdata)
        End If
        para(3) = New SqlParameter("@Certi_No", sd.Certi_No)
        para(4) = New SqlParameter("@doc_ext", sd.doc_ext)
        If Session("storetype") = "couch" Then
            para(5) = New SqlParameter("@CouchDB_Id", sd.CouchDB_Id)
        Else
            para(5) = New SqlParameter("@CouchDB_Id", DBNull.Value)
        End If
        If Session("storetype") = "couch" Then
            para(6) = New SqlParameter("@rev_id", sd.rev_id)

        Else
            para(6) = New SqlParameter("@rev_id", DBNull.Value)
        End If

        If Session("storetype") = "couch" Then
            para(7) = New SqlParameter("@storetype", sd.storetype)
        Else
            para(7) = New SqlParameter("@storetype", sd.storetype)
        End If

        para(8) = New SqlParameter("@schyear", sd.schyear)
        para(9) = New SqlParameter("@filename", sd.filename)

        Sql = "V_insert_Scandoc"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function




    Public Function V_update_bankdoc(ByVal sd As UploadDocument)
        Dim para(4) As SqlParameter
        para(0) = New SqlParameter("@studentid", sd.studentid)
        para(1) = New SqlParameter("@Doc_id", sd.Doc_id)
        para(2) = New SqlParameter("@document_data", sd.Documentdata)
        para(3) = New SqlParameter("@renewal_id", sd.renewalid)
        para(4) = New SqlParameter("@doc_ext", sd.doc_ext)

        Sql = "V_update_bankdoc"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function

    'Public Function update_remaindoc(ByVal stdid As String, ByVal remain_doc As String)
    '    Dim para(1) As SqlParameter
    '    para(0) = New SqlParameter("@studentid", stdid)
    '    para(1) = New SqlParameter("@remaindoc", remain_doc)
    '    Sql = "V_Update_remainDoc"
    '    iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    '    Return iRetVal

    'End Function
    Public Function update_remaindoc(ByVal stdid As String, ByVal remain_doc As String)
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@studentid", stdid)
        para(1) = New SqlParameter("@remaindoc", remain_doc)

        Sql = "V_Update_remainDoc"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal

    End Function
    Public Function deletedoc(ByVal stdid As String, ByVal docid As String, ByVal userid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer)
        Dim para(5) As SqlParameter
        para(0) = New SqlParameter("@studentid", stdid)
        para(1) = New SqlParameter("@doc_id", docid)
        para(2) = New SqlParameter("@userid", userid)
        para(3) = New SqlParameter("@IPAddress", ip)
        para(4) = New SqlParameter("@SSOdesID", SSOdesID)
        para(5) = New SqlParameter("@SSOofficeID", SSOofficeID)
        Sql = "V_Remove_document"
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal



    End Function
End Class
