Imports System.Data.SqlClient

Public Class DangNhap

    Private Sub DangNhap_Load(sender As Object, e As EventArgs) Handles Me.Load
        cmb.SelectedIndex = 0
        ketnoi()
        txtemail.Focus()
    End Sub
    ''Reset các ô textbox
    Private Sub DangNhap_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        txtemail.Text = ""
        txtmatkhau.Text = ""
    End Sub

    Private Sub lbtaotaikhoan_Click(sender As Object, e As EventArgs) Handles lbtaotaikhoan.Click
        TaoTK.Show()
        Me.Hide()
    End Sub

    Private Sub lbquenmatkhau_Click(sender As Object, e As EventArgs) Handles lbquenmatkhau.Click
        QuenMK.Show()
        Me.Hide()
    End Sub

    Public Function KiemTraDangNhapkh(email As String, matkhau As String) As Boolean
        Dim sql As String = "SELECT * FROM khachhang WHERE emailkh = @email AND matkhaukh = @matkhau"
        Dim dt As New DataTable()

        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@matkhau", matkhau)

                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        Return dt.Rows.Count > 0
    End Function

    Public Function KiemTraDangNhapnv(email As String, matkhau As String) As Boolean
        Dim sql As String = "select * from nhanvien where emailnv = @email AND matkhaunv = @matkhau"
        Dim dt As New DataTable()

        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@matkhau", matkhau)

                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        Return dt.Rows.Count > 0
    End Function

    Public Sub laymakh()
        Dim sql As String = "SELECT makh FROM khachhang WHERE emailkh = '" & txtemail.Text & "'"
        Dim dt As DataTable = laydulieu(sql)
        If dt.Rows.Count > 0 Then
            makh_dangnhap = dt.Rows(0)("makh").ToString()
        Else
            makh_dangnhap = ""
        End If
    End Sub


    Private Sub btndn_Click(sender As Object, e As EventArgs) Handles btndn.Click
        Dim email As String = txtemail.Text.Trim()
        Dim matkhau As String = txtmatkhau.Text.Trim()
        If cmb.SelectedItem.ToString() = "Khách hàng" Then
            If KiemTraDangNhapkh(email, matkhau) Then
                laymakh()
                MessageBox.Show("Mã KH đang nhập: " & makh_dangnhap)
                KhachHang.Show()
                Me.Hide()
            Else
                MessageBox.Show("Tài khoản, mật khẩu không hợp lệ")
            End If
        ElseIf cmb.SelectedItem.ToString() = "Nhân viên" Then
            If KiemTraDangNhapnv(email, matkhau) Then
                NhanVien.Show()
                Me.Hide()
            Else
                MessageBox.Show("Tài khoản, mật khẩu không hợp lệ")
            End If
        End If
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

    Private Sub txtemail_KeyDown(sender As Object, e As KeyEventArgs) Handles txtemail.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtmatkhau.Focus()
        End If
    End Sub

    Private Sub txtmatkhau_KeyDown(sender As Object, e As KeyEventArgs) Handles txtmatkhau.KeyDown
        If e.KeyCode = Keys.Enter Then
            btndn.PerformClick()
        End If
    End Sub
End Class