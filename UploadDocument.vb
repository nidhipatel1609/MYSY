

Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class UploadDocument



    Private _mother_proff_certi As Byte()
    Public Property mother_proff_certi() As Byte()
        Get
            Return _mother_proff_certi
        End Get
        Set(ByVal value As Byte())
            _mother_proff_certi = value
        End Set
    End Property

    Private _father_proff_certi As Byte()
    Public Property father_proff_certi() As Byte()
        Get
            Return _father_proff_certi
        End Get
        Set(ByVal value As Byte())
            _father_proff_certi = value
        End Set
    End Property

    Private _authority_certi As Byte()
    Public Property authority_certi() As Byte()
        Get
            Return _authority_certi
        End Get
        Set(ByVal value As Byte())
            _authority_certi = value
        End Set
    End Property

    Private _non_criminal As Byte()
    Public Property non_criminal() As Byte()
        Get
            Return _non_criminal
        End Get
        Set(ByVal value As Byte())
            _non_criminal = value
        End Set
    End Property

    Private _income_certi As Byte()
    Public Property income_certi() As Byte()
        Get
            Return _income_certi
        End Get
        Set(ByVal value As Byte())
            _income_certi = value
        End Set
    End Property

    Private _cast_certi As Byte()
    Public Property cast_certi() As Byte()
        Get
            Return _cast_certi
        End Get
        Set(ByVal value As Byte())
            _cast_certi = value
        End Set
    End Property

    Private _marksheet As Byte()
    Public Property marksheet() As Byte()
        Get
            Return _marksheet
        End Get
        Set(ByVal value As Byte())
            _marksheet = value
        End Set
    End Property

    Private _Studentid As String
    Public Property studentid() As String
        Get
            Return _Studentid
        End Get
        Set(ByVal value As String)
            _Studentid = value
        End Set
    End Property



    Private _CouchDB_Id As String
    Public Property CouchDB_Id() As String
        Get
            Return _CouchDB_Id
        End Get
        Set(ByVal value As String)
            _CouchDB_Id = value
        End Set
    End Property



    Private _rev_id As String
    Public Property rev_id() As String
        Get
            Return _rev_id
        End Get
        Set(ByVal value As String)
            _rev_id = value
        End Set
    End Property


    Private _storetype As String
    Public Property storetype() As String
        Get
            Return _storetype
        End Get
        Set(ByVal value As String)
            _storetype = value
        End Set
    End Property










    Private _schyear As Integer
    Public Property schyear() As Integer
        Get
            Return _schyear
        End Get
        Set(ByVal value As Integer)
            _schyear = value
        End Set
    End Property


    Private _renewalyearno As Integer
    Public Property renewalyearno() As Integer
        Get
            Return _renewalyearno
        End Get
        Set(ByVal value As Integer)
            _renewalyearno = value
        End Set
    End Property

    Private _filename As String
    Public Property filename() As String
        Get
            Return _filename
        End Get
        Set(ByVal value As String)
            _filename = value
        End Set
    End Property

    '========================================== Aashish 13/08/2015=======================================

    Private _renewalid As Integer
    Public Property renewalid() As Integer
        Get
            Return _renewalid
        End Get
        Set(ByVal value As Integer)
            _renewalid = value
        End Set
    End Property

    Private _doc_ext As String
    Public Property doc_ext() As String
        Get
            Return _doc_ext
        End Get
        Set(ByVal value As String)
            _doc_ext = value
        End Set
    End Property

    '===================================================================================================

    Private _Doc_id As String
    Public Property Doc_id() As String
        Get
            Return _Doc_id
        End Get
        Set(ByVal value As String)
            _Doc_id = value
        End Set
    End Property
    Private _Documentdata As Byte()
    Public Property Documentdata() As Byte()
        Get
            Return _Documentdata
        End Get
        Set(ByVal value As Byte())
            _Documentdata = value
        End Set
    End Property


    

    Private _Certi_No As String
    Public Property Certi_No() As String
        Get
            Return _Certi_No
        End Get
        Set(ByVal value As String)
            _Certi_No = value
        End Set
    End Property

End Class
