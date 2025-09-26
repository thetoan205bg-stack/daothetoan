Imports System
Imports System.Data
Imports System.Data.SqlClient
Module ketnoiSQL
    ''Khai báo biến toàn cục lưu mã khách hàng khi đăng nhập
    Public makh_dangnhap As String


    Public cnn As SqlConnection
    Public sql As String
    Public cmd As SqlCommand
    Dim dt As DataTable
    Public Function ketnoi() As SqlClient.SqlConnection
        Dim cnnstr As String
        cnnstr = "Data Source=.\SQLEXPRESS;Initial Catalog=qlban_laptop;Integrated Security=True"
        cnn = New SqlConnection(cnnstr)
        Return cnn
    End Function

    Public Function laydulieu(sql As String)
        Dim dtat As SqlDataAdapter
        Dim dt As DataTable
        dtat = New SqlDataAdapter(sql, ketnoi())
        dt = New DataTable()
        dtat.Fill(dt)
        Return dt

    End Function
    Public Sub gandulieu(dtgvname As DataGridView, sql As String)
        dtgvname.DataSource = laydulieu(sql)

    End Sub

    Public Function thuchiensql(sql As String) As Boolean
        On Error GoTo ex
        cmd = New SqlCommand(sql, ketnoi())
        If cnn.State <> ConnectionState.Open Then cnn.Open()
        cmd.ExecuteNonQuery()
        thuchiensql = True
        Exit Function
ex:
        thuchiensql = False
    End Function
End Module
