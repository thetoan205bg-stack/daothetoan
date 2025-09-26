Imports System.Data
Imports System.Data.SqlClient
Imports System.Xml

Public Class NhanVien

    Public dk As String
    Dim vitri As DataGridViewCellMouseEventArgs
    Public Sub xoatrang()
        txtma.Text = ""
        txtten.Text = ""
        txtgia.Text = ""
        txthang.Text = ""
        txtsoluong.Text = ""
    End Sub

    Public Sub laynguon()
        sql = "select * from danhsach"
        If dk <> "" Then
            sql = sql + " Where [Mã Laptop] Like '%" + dk + "%' or [Tên Laptop] Like '%" + dk + "%' "
        End If
        gandulieu(dtgvnv, sql)
    End Sub

    Public Sub laynguonkh()
        sql = "select * from thongtinkh"
        If dk <> "" Then
            sql = sql + " Where [Mã khách hàng] Like '%" + dk + "%' or [Họ đệm khách hàng] + [Tên khách hàng] Like '%" + dk + "%' or [Số điện thoại] like '" + dk + "' "
        End If
        gandulieu(dtgvkh, sql)
    End Sub

    'Tạo chú thích cho từng ô text box
    Private Sub DatPlaceholder(txt As TextBox, placeholder As String)
        txt.Text = placeholder
        txt.ForeColor = Color.Gray

        ' Khi có focus vào ô textbox
        AddHandler txt.GotFocus, Sub()
                                     If txt.Text = placeholder Then
                                         txt.Text = ""
                                         txt.ForeColor = Color.Black
                                     End If
                                 End Sub

        ' Khi mất focus khỏi ô textbox
        AddHandler txt.LostFocus, Sub()
                                      If txt.Text = "" Then
                                          txt.Text = placeholder
                                          txt.ForeColor = Color.Gray
                                      End If
                                  End Sub
    End Sub


    Private Sub NhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi()
        laynguon()
        laynguonkh()
        DatPlaceholder(txttim, "Nhập tên hoặc mã để tìm kiếm")
        DatPlaceholder(txttimkh, "Nhập mã, tên hoặc SĐT để tìm")
        cmbchedo.SelectedIndex = 0
        dtgvkh.Columns(0).Width = 100
        dtgvkh.Columns(1).Width = 200
        dtgvkh.Columns(2).Width = 150
        dtgvkh.Columns(3).Width = 150
        dtgvkh.ReadOnly = True
        dtgvnv.ReadOnly = True
        txtmakh.ReadOnly = True
    End Sub
    ''Sự kiện thoát
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        DangNhap.Show()
        Me.Hide()
    End Sub

    Private Sub dtgvnv_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtgvnv.CellMouseClick
        Dim row As DataGridViewRow
        If dtgvnv.RowCount <= 0 Then Exit Sub
        If (e.RowIndex) >= 0 Then
            row = dtgvnv.Rows(e.RowIndex)
            vitri = e
            txtma.Text = row.Cells(0).Value.ToString()
            txtten.Text = row.Cells(1).Value.ToString()
            txtgia.Text = row.Cells(2).Value.ToString()
            txthang.Text = row.Cells(3).Value.ToString()
            txtsoluong.Text = row.Cells(4).Value.ToString()
            cmbloai.SelectedItem = row.Cells(5).Value.ToString()
        End If
    End Sub

    ''Hàm kiểm tra mã laptop để đảm bảo không bị trùng khi thêm mới
    Public Function kiemtratrungmalaptop(ma As String) As Boolean
        Dim sqlkt As String = "SELECT COUNT(*) FROM laptop WHERE malaptop = @ma"
        Dim cmd As New SqlCommand(sqlkt, ketnoi())
        cmd.Parameters.AddWithValue("@ma", ma)

        If cnn.State <> ConnectionState.Open Then cnn.Open()
        Dim kq As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        cnn.Close()

        Return kq > 0 'Trả về True nếu có mã trùng
    End Function

    ''Hàm kiểm tra mã laptop để đảm bảo không bị trùng khi sửa thông tin
    Public Function kiemtratrungmalaptop_sua(malaptopmoi As String, malaptop_hientai As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM laptop WHERE malaptop = @malaptopmoi AND malaptop <> @malaptop_hientai"
        Dim cmd As New SqlCommand(sql, ketnoi())
        cmd.Parameters.AddWithValue("@malaptopmoi", malaptopmoi)
        cmd.Parameters.AddWithValue("@malaptop_hientai", malaptop_hientai)

        If cnn.State <> ConnectionState.Open Then cnn.Open()
        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        cnn.Close()
        Return count > 0 'Trả về True nếu bị trùng
    End Function



    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        ' Kiểm tra dữ liệu nhập vào
        If txtma.Text = "" Or txtma.Text = "Nhập mã laptop" Or
        txtten.Text = "" Or txtten.Text = "Nhập tên laptop" Or
        txtgia.Text = "" Or txtgia.Text = "Nhập giá laptop" Or
        txthang.Text = "" Or txthang.Text = "Nhập hãng sản xuất" Or
        txtsoluong.Text = "" Or txtsoluong.Text = "Nhập số lượng còn trong kho" Then

            MessageBox.Show("Vui lòng nhập đầy đủ thông tin")
            Exit Sub
        End If

        ' Kiểm tra mã laptop trùng
        If kiemtratrungmalaptop(txtma.Text) = True Then
            MessageBox.Show("Mã laptop đã tồn tại. Vui lòng nhập mã khác.")
            Exit Sub
        End If


        ' Kết nối CSDL
        Dim conn As SqlConnection = ketnoi()
            If conn.State <> ConnectionState.Open Then conn.Open()

            ' Câu lệnh SQL dùng tham số
            Dim sql As String = "INSERT INTO laptop (malaptop, tenlaptop, gia, hangsx, soluong, maloailaptop) " &
                            "VALUES (@ma, @ten, @gia, @hangsx, @soluong, @loai)"

            ' Tạo command
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", txtma.Text)
            cmd.Parameters.AddWithValue("@ten", txtten.Text)

            ' Chuyển đổi giá và số lượng sang kiểu số
            Dim gia As Double
            Dim soluong As Integer
            If Not Double.TryParse(txtgia.Text, gia) Then
                MessageBox.Show("Giá không hợp lệ!")
                Exit Sub
            End If
            If Not Integer.TryParse(txtsoluong.Text, soluong) Then
                MessageBox.Show("Số lượng không hợp lệ!")
                Exit Sub
            End If
            cmd.Parameters.AddWithValue("@gia", gia)
            cmd.Parameters.AddWithValue("@hangsx", txthang.Text)
            cmd.Parameters.AddWithValue("@soluong", soluong)

            ' Gán mã loại từ ComboBox (nếu dùng SelectedValue thì cần đảm bảo đã gán DataSource)
            cmd.Parameters.AddWithValue("@loai", cmbloai.SelectedIndex) ' hoặc .Text nếu bạn chỉ nhập tay

            ' Thực thi
            If cmd.ExecuteNonQuery() > 0 Then
                MessageBox.Show("Thêm mới laptop thành công!")
                laynguon()
                xoatrang()
            Else
                MessageBox.Show("Không thể thêm laptop.")
            End If

        conn.Close()
    End Sub


    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        ' Kiểm tra xem người dùng đã chọn mã laptop để xóa chưa
        If txtma.Text = "" Or txtma.Text = "Nhập mã laptop" Then
            MessageBox.Show("Vui lòng chọn hoặc nhập mã laptop cần xóa.")
            Exit Sub
        End If

        ' Xác nhận từ người dùng
        Dim ketqua As DialogResult = MessageBox.Show("Bạn có muốn xoá thông tin laptop này không?", "Xoá thông tin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If ketqua = DialogResult.Yes Then

            ' Kết nối CSDL
            Dim conn As SqlConnection = ketnoi()
                If conn.State <> ConnectionState.Open Then conn.Open()

                ' Tạo câu lệnh SQL có tham số
                Dim sql As String = "DELETE FROM laptop WHERE malaptop = @ma"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ma", txtma.Text)

                ' Thực thi xóa
                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Xoá thông tin laptop thành công", "Thông báo")
                    laynguon()
                    xoatrang()
                Else
                    MessageBox.Show("Không tìm thấy mã laptop để xoá", "Thông báo")
                End If

                conn.Close()
        End If
    End Sub


    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        ' Lấy mã laptop hiện tại từ dòng được chọn
        Dim malaptop_hientai As String = dtgvnv.CurrentRow.Cells(0).Value.ToString()
        Dim malaptop_moi As String = txtma.Text

        ' Kiểm tra dữ liệu đầu vào
        If txtma.Text = "" Or txtma.Text = "Nhập mã laptop" Or
       txtten.Text = "" Or txtten.Text = "Nhập tên laptop" Or
       txtgia.Text = "" Or txtgia.Text = "Nhập giá laptop" Or
       txthang.Text = "" Or txthang.Text = "Nhập hãng sản xuất" Or
       txtsoluong.Text = "" Or txtsoluong.Text = "Nhập số lượng còn trong kho" Then

            MessageBox.Show("Vui lòng nhập đầy đủ thông tin")
            Exit Sub
        End If

        ' Kiểm tra mã laptop bị trùng khi sửa
        If malaptop_moi <> malaptop_hientai Then
            If kiemtratrungmalaptop_sua(malaptop_moi, malaptop_hientai) Then
                MessageBox.Show("Mã laptop đã tồn tại. Vui lòng nhập mã khác.")
                Exit Sub
            End If
        End If

        ' Kết nối CSDL
        Dim conn As SqlConnection = ketnoi()
            If conn.State <> ConnectionState.Open Then conn.Open()

            ' Câu lệnh SQL có tham số
            Dim sql As String = "UPDATE laptop SET malaptop = @ma, tenlaptop = @ten, gia = @gia, hangsx = @hangsx, soluong = @soluong, maloailaptop = @loai WHERE malaptop = @ma_cu"

            ' Tạo SqlCommand
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", malaptop_moi)
            cmd.Parameters.AddWithValue("@ten", txtten.Text)

            ' Kiểm tra và chuyển đổi giá và số lượng
            Dim gia As Double
            Dim soluong As Integer
            If Not Double.TryParse(txtgia.Text, gia) Then
                MessageBox.Show("Giá không hợp lệ!")
                Exit Sub
            End If
            If Not Integer.TryParse(txtsoluong.Text, soluong) Then
                MessageBox.Show("Số lượng không hợp lệ!")
                Exit Sub
            End If

            cmd.Parameters.AddWithValue("@gia", gia)
            cmd.Parameters.AddWithValue("@hangsx", txthang.Text)
            cmd.Parameters.AddWithValue("@soluong", soluong)
            cmd.Parameters.AddWithValue("@loai", cmbloai.SelectedIndex) ' hoặc +1 nếu bạn muốn bắt đầu từ 1
            cmd.Parameters.AddWithValue("@ma_cu", malaptop_hientai)

            ' Thực thi
            If cmd.ExecuteNonQuery() > 0 Then
                MessageBox.Show("Cập nhật thông tin laptop thành công!")
                laynguon()
                xoatrang()
            Else
                MessageBox.Show("Không thể cập nhật laptop.")
            End If

            conn.Close()

    End Sub


    Private Sub txttim_KeyDown(sender As Object, e As KeyEventArgs) Handles txttim.KeyDown
        If e.KeyCode = Keys.Enter Then
            dk = txttim.Text.Trim()
            laynguon()
        End If
    End Sub

    Private Sub txtma_KeyDown(sender As Object, e As KeyEventArgs) Handles txtma.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtten.Focus()
        End If
    End Sub

    Private Sub txtten_KeyDown(sender As Object, e As KeyEventArgs) Handles txtten.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtgia.Focus()
        End If
    End Sub

    Private Sub txtgia_KeyDown(sender As Object, e As KeyEventArgs) Handles txtgia.KeyDown
        If e.KeyCode = Keys.Enter Then
            txthang.Focus()
        End If
    End Sub

    Private Sub txthang_KeyDown(sender As Object, e As KeyEventArgs) Handles txthang.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtsoluong.Focus()
        End If
    End Sub

    Private Sub chedoquanlykh()
        'ẩn các của chế độ quản lý sản phẩm
        txttim.Visible = False
        txtten.Visible = False
        txtma.Visible = False
        txtgia.Visible = False
        txthang.Visible = False
        txtsoluong.Visible = False
        cmbloai.Visible = False
        btnthem.Visible = False
        btnsua.Visible = False
        btnxoa.Visible = False
        dtgvnv.Visible = False
        lbmalaptop.Visible = False
        lbtenlaptop.Visible = False
        lbgia.Visible = False
        lbhang.Visible = False
        lbsoluong.Visible = False
        lbloai.Visible = False
        'hiện chế độ quản lý thông tin khách hàng
        txttimkh.Visible = True
        txtmakh.Visible = True
        txttenkh.Visible = True
        txtsdt.Visible = True
        txthodem.Visible = True
        btnsuakh.Visible = True
        btnxoakh.Visible = True
        dtgvkh.Visible = True
        lbmakh.Visible = True
        lbtenkh.Visible = True
        lbhodem.Visible = True
        lbsdt.Visible = True
    End Sub

    Private Sub chedoquanlysp()
        'hiện các của chế độ quản lý sản phẩm
        txttim.Visible = True
        txtten.Visible = True
        txtma.Visible = True
        txtgia.Visible = True
        txthang.Visible = True
        txtsoluong.Visible = True
        cmbloai.Visible = True
        btnthem.Visible = True
        btnsua.Visible = True
        btnxoa.Visible = True
        dtgvnv.Visible = True
        lbmalaptop.Visible = True
        lbtenlaptop.Visible = True
        lbgia.Visible = True
        lbhang.Visible = True
        lbsoluong.Visible = True
        lbloai.Visible = True
        'ẩn chế độ quản lý thông tin khách hàng
        txttimkh.Visible = False
        txtmakh.Visible = False
        txttenkh.Visible = False
        txtsdt.Visible = False
        txthodem.Visible = False
        btnsuakh.Visible = False
        btnxoakh.Visible = False
        dtgvkh.Visible = False
        lbmakh.Visible = False
        lbtenkh.Visible = False
        lbhodem.Visible = False
        lbsdt.Visible = False
    End Sub

    Private Sub cmbchedo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbchedo.SelectedIndexChanged
        If cmbchedo.SelectedItem.ToString() = "Thông tin sản phẩm" Then
            chedoquanlysp()
        ElseIf cmbchedo.SelectedItem.ToString() = "Thông tin khách hàng" Then
            chedoquanlykh()
        End If
    End Sub

    Private Sub txttimkh_KeyDown(sender As Object, e As KeyEventArgs) Handles txttimkh.KeyDown
        If e.KeyCode = Keys.Enter Then
            dk = txttimkh.Text.Trim()
            laynguonkh()
        End If
    End Sub

    Private Sub dtgvkh_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtgvkh.CellMouseClick
        Dim row As DataGridViewRow
        If dtgvkh.RowCount <= 0 Then Exit Sub
        If (e.RowIndex) >= 0 Then
            row = dtgvkh.Rows(e.RowIndex)
            vitri = e
            txtmakh.Text = row.Cells(0).Value.ToString()
            txthodem.Text = row.Cells(1).Value.ToString()
            txttenkh.Text = row.Cells(2).Value.ToString()
            txtsdt.Text = row.Cells(3).Value.ToString()
        End If
    End Sub

    Private Sub btnsuakh_Click(sender As Object, e As EventArgs) Handles btnsuakh.Click
        Dim conn As SqlConnection = ketnoi()
        If conn.State <> ConnectionState.Open Then conn.Open()

        ' Câu lệnh SQL có tham số
        Dim sql As String = "UPDATE khachhang SET hodemkh = @hodemkh, tenkh = @tenkh, sdt = @sdt WHERE makh = @makh"

        ' Tạo SqlCommand
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@makh", txtmakh.Text)
        cmd.Parameters.AddWithValue("@hodemkh", txthodem.Text)
        cmd.Parameters.AddWithValue("@tenkh", txttenkh.Text)
        cmd.Parameters.AddWithValue("@sdt", txtsdt.Text)

        ' Thực thi
        If cmd.ExecuteNonQuery() > 0 Then
            MessageBox.Show("Cập nhật thông tin khách hàng thành công!")
            laynguonkh()
            xoatrang()
        Else
            MessageBox.Show("Không thể cập nhật thông tin.")
        End If

        conn.Close()
    End Sub

    Private Sub btnxoakh_Click(sender As Object, e As EventArgs) Handles btnxoakh.Click
        Dim ketqua As DialogResult = MessageBox.Show("Bạn có muốn xoá thông tin khách hàng này không?", "Xoá thông tin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If ketqua = DialogResult.Yes Then

            ' Kết nối CSDL
            Dim conn As SqlConnection = ketnoi()
            If conn.State <> ConnectionState.Open Then conn.Open()

            ' Tạo câu lệnh SQL có tham số
            Dim sql As String = "DELETE FROM khachhang WHERE makh = @makh"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@makh", txtmakh.Text)

            ' Thực thi xóa
            If cmd.ExecuteNonQuery() > 0 Then
                MessageBox.Show("Xoá thông tin khách hàng thành công", "Thông báo")
                laynguonkh()
                xoatrang()
            Else
                MessageBox.Show("Xóa thất bại", "Thông báo")
            End If

            conn.Close()
        End If
    End Sub
End Class