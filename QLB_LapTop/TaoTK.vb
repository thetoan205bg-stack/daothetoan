Imports System.Data

Public Class TaoTK
    ' Khi form được load
    Private Sub TaoTK_Load(sender As Object, e As EventArgs) Handles Me.Load
        ketnoi()
        ' Đặt giá trị mặc định cho combobox
        cmbvaitro.SelectedIndex = 0
    End Sub

    Private Sub TaoTK_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        txtho.Text = ""
        txtten.Text = ""
        txtemail.Text = ""
        txtmatkhau.Text = ""
        txthokh.Text = ""
        txttenkh.Text = ""
        txtsdt.Text = ""
        txtemailkh.Text = ""
        txtmatkhaukh.Text = ""
    End Sub

    Private Sub CheDoNhanVien()
        ' ==== Hiển thị các thành phần giao diện của nhân viên ====
        lbho.Visible = True
        txtho.Visible = True
        lbten.Visible = True
        txtten.Visible = True
        lbemail.Visible = True
        txtemail.Visible = True
        lbmatkhau.Visible = True
        txtmatkhau.Visible = True
        ' ==== Ẩn các thành phần giao diện của khách hàng ====
        lbhokh.Visible = False
        txthokh.Visible = False
        lbtenkh.Visible = False
        txttenkh.Visible = False
        lbsdt.Visible = False
        txtsdt.Visible = False
        lbemailkh.Visible = False
        txtemailkh.Visible = False
        lbmatkhaukh.Visible = False
        txtmatkhaukh.Visible = False
        ' ==== Đặt con trỏ vào ô nhập họ nhân viên ====
        txtho.Focus()
    End Sub

    Private Sub CheDoKhachHang()
        ' ==== Hiển thị các thành phần giao diện của khách hàng ====
        lbhokh.Visible = True
        txthokh.Visible = True
        lbtenkh.Visible = True
        txttenkh.Visible = True
        lbsdt.Visible = True
        txtsdt.Visible = True
        lbemailkh.Visible = True
        txtemailkh.Visible = True
        lbmatkhaukh.Visible = True
        txtmatkhaukh.Visible = True
        ' ==== Ẩn các thành phần giao diện của nhân viên ====
        lbho.Visible = False
        txtho.Visible = False
        lbten.Visible = False
        txtten.Visible = False
        lbemail.Visible = False
        txtemail.Visible = False
        lbmatkhau.Visible = False
        txtmatkhau.Visible = False
        ' ==== Đặt con trỏ vào ô nhập họ khách hàng ====
        txthokh.Focus()
    End Sub


    ' Khi thay đổi lựa chọn trong ComboBox
    Private Sub cmbvaitro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbvaitro.SelectedIndexChanged
        If cmbvaitro.SelectedItem.ToString() = "Nhân viên" Then
            CheDoNhanVien()
        ElseIf cmbvaitro.SelectedItem.ToString() = "Khách hàng" Then
            CheDoKhachHang()
        End If
    End Sub

    Private Sub btnhuy_Click(sender As Object, e As EventArgs) Handles btnhuy.Click
        DangNhap.Show()
        Me.Hide()
    End Sub
    ''Tạo hàm tự động tạo mã nhân viên mỗi lẫn thêm mới
    Public Function SinhMaNV() As String
        Dim dt As DataTable = laydulieu("SELECT TOP 1 manv FROM nhanvien ORDER BY manv DESC")
        If dt.Rows.Count > 0 Then
            Dim maCuoi As String = dt.Rows(0)("manv").ToString()
            Dim so As Integer = Integer.Parse(maCuoi.Substring(2)) + 1
            Return "NV" & so.ToString("D2")
        Else
            Return "NV01"
        End If
    End Function
    ''Hàm tạo tự động tạo mã khách hàng mỗi khi thêm mới
    Public Function SinhMaKH() As String
        Dim dt As DataTable = laydulieu("SELECT TOP 1 makh FROM khachhang ORDER BY makh DESC")
        If dt.Rows.Count > 0 Then
            Dim maCuoi As String = dt.Rows(0)("makh").ToString()
            Dim so As Integer = Integer.Parse(maCuoi.Substring(2)) + 1
            Return "KH" & so.ToString("D2")
        Else
            Return "KH01"
        End If
    End Function
    ''kiểm tra trùng email
    ' Hàm kiểm tra trùng email theo vai trò
    Public Function KiemTraTrungEmail(email As String, vaitro As String) As Boolean
        Dim sqlCheck As String = ""

        If vaitro = "Nhân viên" Then
            sqlCheck = "SELECT * FROM nhanvien WHERE emailnv = '" & email & "'"
        ElseIf vaitro = "Khách hàng" Then
            sqlCheck = "SELECT * FROM khachhang WHERE emailkh = '" & email & "'"
        End If

        Dim dt As DataTable = laydulieu(sqlCheck)
        Return dt.Rows.Count > 0
    End Function

    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        Dim manv As String = SinhMaNV()
        Dim makh As String = SinhMaKH()
        If cmbvaitro.SelectedItem.ToString() = "Nhân viên" Then
            If txtho.Text = "" Then
                MessageBox.Show("Vui lòng nhập họ đệm")
            ElseIf txtten.Text = "" Then
                MessageBox.Show("Vui lòng nhập tên")
            ElseIf txtemail.Text = "" Then
                MessageBox.Show("Vui lòng nhập email")
            ElseIf txtmatkhau.Text = "" Then
                MessageBox.Show("Vui lòng nhập mật khẩu")
            ElseIf KiemTraTrungEmail(txtemail.Text, cmbvaitro.SelectedItem.ToString()) Then
                MessageBox.Show("Email đã được sử dụng! Vui lòng chọn email khác.")
                Exit Sub
            Else
                sql = "insert into nhanvien(manv,hodem,tennv,emailnv,matkhaunv) values ('" & manv & "', N'" + txtho.Text + "',N'" + txtten.Text + "','" + txtemail.Text + "','" + txtmatkhau.Text + "')"
                If thuchiensql(sql) = True Then
                    MessageBox.Show("Thêm tài khoản cho nhân viên thành công")
                Else
                    MessageBox.Show("Lỗi khi thêm.")
                End If
            End If

        ElseIf cmbvaitro.SelectedItem.ToString() = "Khách hàng" Then
            If txthokh.Text = "" Then
                MessageBox.Show("Vui lòng nhập họ đệm")
            ElseIf txttenkh.Text = "" Then
                MessageBox.Show("Vui lòng nhập tên")
            ElseIf txtsdt.Text = "" Then
                MessageBox.Show("Vui lòng nhập số điện thoại")
            ElseIf txtemailkh.Text = "" Then
                MessageBox.Show("Vui lòng nhập email")
            ElseIf txtmatkhaukh.Text = "" Then
                MessageBox.Show("Vui lòng nhập mật khẩu")
            ElseIf KiemTraTrungEmail(txtemail.Text, cmbvaitro.SelectedItem.ToString()) Then
                MessageBox.Show("Email đã được sử dụng! Vui lòng chọn email khác.")
                Exit Sub
            Else
                sql = "insert into khachhang(makh,hodemkh,tenkh,sdt,emailkh,matkhaukh) values('" & makh & "', N'" + txthokh.Text + "',N'" + txttenkh.Text + "','" + txtsdt.Text + "','" + txtemailkh.Text + "','" + txtmatkhaukh.Text + "')"
                If thuchiensql(sql) = True Then
                    MessageBox.Show("Tạo tài khoản thành công")
                Else
                    MessageBox.Show("Lỗi khi tạo tài khoản.")
                End If
            End If
        End If
    End Sub

    Private Sub txtho_KeyDown(sender As Object, e As KeyEventArgs) Handles txtho.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtten.Focus()
        End If
    End Sub

    Private Sub txtten_KeyDown(sender As Object, e As KeyEventArgs) Handles txtten.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtemail.Focus()
        End If
    End Sub

    Private Sub txtemail_KeyDown(sender As Object, e As KeyEventArgs) Handles txtemail.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtmatkhau.Focus()
        End If
    End Sub

    Private Sub txtmatkhau_KeyDown(sender As Object, e As KeyEventArgs) Handles txtmatkhau.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnok.PerformClick()
        End If
    End Sub

    Private Sub txthokh_KeyDown(sender As Object, e As KeyEventArgs) Handles txthokh.KeyDown
        If e.KeyCode = Keys.Enter Then
            txttenkh.Focus()
        End If
    End Sub

    Private Sub txttenkh_KeyDown(sender As Object, e As KeyEventArgs) Handles txttenkh.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtsdt.Focus()
        End If
    End Sub

    Private Sub txtsdt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsdt.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtemailkh.Focus()
        End If
    End Sub

    Private Sub txtemailkh_KeyDown(sender As Object, e As KeyEventArgs) Handles txtemailkh.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtmatkhaukh.Focus()
        End If
    End Sub

    Private Sub txtmatkhaukh_KeyDown(sender As Object, e As KeyEventArgs) Handles txtmatkhaukh.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnok.PerformClick()
        End If
    End Sub
End Class


