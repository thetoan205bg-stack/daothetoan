Imports System.Data
Imports System.Data.SqlClient
Public Class KhachHang
    Dim maxoa As String
    Dim soluongdamua As Integer
    Dim malaptop As String
    Public Sub xoatrang()
        txtma.Text = ""
        txtten.Text = ""
        txtgia.Text = ""
        txthang.Text = ""
        txtsoluong.Text = ""
        txtloai.Text = ""
    End Sub

    ''Tạo chứ thích
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        DangNhap.Show()
        Me.Hide()
    End Sub

    Private Sub txttim_GotFocus(sender As Object, e As EventArgs) Handles txttim.GotFocus
        If txttim.Text = "Nhập thông tin để tìm kiếm" Then
            txttim.Text = ""
            txttim.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txttim_LostFocus(sender As Object, e As EventArgs) Handles txttim.LostFocus
        If txttim.Text = "" Then
            txttim.Text = "Nhập thông tin để tìm kiếm"
            txttim.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtsoluong_GotFocus(sender As Object, e As EventArgs) Handles txtsoluong.GotFocus
        If txtsoluong.Text = "Nhập số lượng muốn mua" Then
            txtsoluong.Text = ""
            txtsoluong.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtsoluong_LostFocus(sender As Object, e As EventArgs) Handles txtsoluong.LostFocus
        If txtsoluong.Text = "" Then
            txtsoluong.Text = "Nhập số lượng muốn mua"
            txtsoluong.ForeColor = Color.Gray
        End If
    End Sub

    ''Khai báo biến để sử dụng sql
    Public dk As String
    Dim vitri As DataGridViewCellMouseEventArgs
    Dim ktrathem As Boolean
    Dim macu As String

    Public Sub laynguon()
        sql = "select * from danhsach"
        If dk <> "" Then
            sql = sql + " Where [Mã Laptop] Like '%" + dk + "%' or [Tên Laptop] Like '%" + dk + "%' "
        End If
        gandulieu(dtgvkh, sql)
    End Sub

    Public Sub LoadHoaDon()
        sql = "select * from hienthi_hoadon where [Mã Khách Hàng] = '" + makh_dangnhap + "'"
        gandulieu(dtgvhoadon, sql)
    End Sub

    Private Sub CheDoHoaDon()
        ' ==== Ẩn các TextBox liên quan đến sản phẩm ====
        txtma.Visible = False
        txtten.Visible = False
        txtgia.Visible = False
        txthang.Visible = False
        txtsoluong.Visible = False
        txtloai.Visible = False
        txttim.Visible = False

        ' ==== Ẩn / Hiện các Button liên quan đến hóa đơn / khách hàng ====
        btnmua.Visible = False          ' Ẩn nút mua
        btnxoahd.Visible = True         ' Hiện nút xóa hóa đơn
        btnkh.Visible = True            ' Hiện nút khách hàng
        btnhoadon.Visible = False       ' Ẩn nút hóa đơn

        ' ==== Ẩn / Hiện các Label ====
        lbhd.Visible = True             ' Hiện label hóa đơn
        lbsp.Visible = False            ' Ẩn label sản phẩm

        ' ==== Ẩn / Hiện các DataGridView ====
        dtgvkh.Visible = False          ' Ẩn danh sách khách hàng
        dtgvhoadon.Visible = True       ' Hiện danh sách hóa đơn

    End Sub

    Private Sub CheDoMuaHang()
        ' ==== Hiển thị / Ẩn các Label và Button liên quan đến sản phẩm / hóa đơn ====
        lbsp.Visible = True        ' Hiện label sản phẩm
        lbhd.Visible = False       ' Ẩn label hóa đơn

        btnhoadon.Visible = True   ' Hiện nút hóa đơn
        btnkh.Visible = False      ' Ẩn nút khách hàng
        btnxoahd.Visible = False   ' Ẩn nút xóa hóa đơn
        btnmua.Visible = True      ' Hiện nút mua

        ' ==== Thiết lập hiển thị các TextBox ====
        txtma.Visible = True
        txtten.Visible = True
        txtgia.Visible = True
        txthang.Visible = True
        txtsoluong.Visible = True
        txtloai.Visible = True
        txttim.Visible = True

        ' ==== Thiết lập nội dung mặc định và màu chữ ====
        txttim.Text = "Nhập thông tin để tìm kiếm"
        txttim.ForeColor = Color.Gray

        txtsoluong.Text = "Nhập số lượng muốn mua"
        txtsoluong.ForeColor = Color.Gray

        ' ==== Thiết lập các TextBox chỉ đọc (dành cho thông tin sản phẩm không cho sửa) ====
        txtma.ReadOnly = True
        txtten.ReadOnly = True
        txtgia.ReadOnly = True
        txthang.ReadOnly = True
        txtloai.ReadOnly = True

        ' ==== Hiển thị / Ẩn các DataGridView ====
        dtgvkh.Visible = True          ' Hiện danh sách khách hàng
        dtgvhoadon.Visible = False     ' Ẩn danh sách hóa đơn
    End Sub

    Private Sub KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi()
        laynguon()
        ' ==== Thiết lập placeholder cho TextBox tìm kiếm và số lượng mua ====
        txttim.Text = "Nhập thông tin để tìm kiếm"
        txttim.ForeColor = Color.Gray

        txtsoluong.Text = "Nhập số lượng muốn mua"
        txtsoluong.ForeColor = Color.Gray

        ' ==== Đặt chế độ chỉ đọc cho các ô hiển thị thông tin sản phẩm ====
        txtma.ReadOnly = True
        txtten.ReadOnly = True
        txtgia.ReadOnly = True
        txthang.ReadOnly = True
        txtloai.ReadOnly = True

        ' ==== Hiển thị và ẩn các thành phần giao diện liên quan đến chế độ mua hàng ====
        lbhd.Visible = False          ' Ẩn tiêu đề hóa đơn
        btnkh.Visible = False         ' Ẩn nút chọn khách hàng
        btnxoahd.Visible = False      ' Ẩn nút xóa hóa đơn
        btnmua.Visible = True         ' Hiện nút Mua hàng

        ' ==== Hiển thị bảng khách hàng, ẩn bảng hóa đơn ====
        dtgvhoadon.Visible = False
        dtgvkh.Visible = True

    End Sub

    Private Sub btnhoadon_Click(sender As Object, e As EventArgs) Handles btnhoadon.Click
        LoadHoaDon()
        dtgvkh.DataSource = laydulieu(sql)
        CheDoHoaDon()
    End Sub


    Private Sub btnkh_Click(sender As Object, e As EventArgs) Handles btnkh.Click
        ketnoi()
        laynguon()
        CheDoMuaHang()
    End Sub

    Private Sub dtgvhoadon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtgvhoadon.CellClick
        If e.RowIndex >= 0 Then
            maxoa = dtgvhoadon.Rows(e.RowIndex).Cells("Mã Hóa Đơn").Value.ToString()
        End If
    End Sub


    Private Sub dtgvkh_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtgvkh.CellMouseClick
        Dim row As DataGridViewRow
        If dtgvkh.RowCount <= 0 Then Exit Sub
        If (e.RowIndex) >= 0 Then
            row = dtgvkh.Rows(e.RowIndex)
            vitri = e
            txtma.Text = row.Cells(0).Value.ToString()
            txtten.Text = row.Cells(1).Value.ToString()
            txtgia.Text = row.Cells(2).Value.ToString()
            txthang.Text = row.Cells(3).Value.ToString()
            txtloai.Text = row.Cells(5).Value.ToString()
        End If
    End Sub

    Private Sub btnmua_Click(sender As Object, e As EventArgs) Handles btnmua.Click
        If txtsoluong.Text = "" Or txtsoluong.Text = "Nhập số lượng muốn mua" Then
            MessageBox.Show("Vui lòng nhập số lượng muốn mua")
            Exit Sub
        End If
        Dim soluongmuonmua As Integer = CInt(txtsoluong.Text)

        ' Cập nhật số lượng trong bảng laptop
        Dim sql As String = "UPDATE laptop SET soluong = soluong - @soluongmuonmua WHERE malaptop = @malaptop"
        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                cmd.Parameters.AddWithValue("@soluongmuonmua", soluongmuonmua)
                cmd.Parameters.AddWithValue("@malaptop", txtma.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        cnn.Close()

        ' Tính thành tiền
        Dim gia As Decimal = Decimal.Parse(txtgia.Text)
        Dim thanhtien As Decimal = gia * soluongmuonmua

        ' Chèn dữ liệu hóa đơn
        Dim mahd As String = "HD" & DateTime.Now.ToString("yyyyMMddHHmmss")
        sql = "INSERT INTO hoadon (mahd, makh, malaptop, soluongmua, thanhtien) VALUES (@mahd, @makh, @malaptop, @soluongmua, @thanhtien)"
        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                cmd.Parameters.AddWithValue("@mahd", mahd)
                cmd.Parameters.AddWithValue("@makh", makh_dangnhap)
                cmd.Parameters.AddWithValue("@malaptop", txtma.Text)
                cmd.Parameters.AddWithValue("@soluongmua", soluongmuonmua)
                cmd.Parameters.AddWithValue("@thanhtien", thanhtien)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        cnn.Close()

        MessageBox.Show("Mua thành công!")
        laynguon()
        LoadHoaDon()
        xoatrang()
    End Sub

    Private Sub btnxoahd_Click(sender As Object, e As EventArgs) Handles btnxoahd.Click
        If String.IsNullOrEmpty(maxoa) Then
            MessageBox.Show("Vui lòng chọn hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ' Lấy malaptop và soluongdamua từ hóa đơn
            Dim dt As DataTable = laydulieu("SELECT malaptop, soluongmua FROM hoadon WHERE mahd = '" & maxoa & "'")
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Không tìm thấy hóa đơn.")
                Exit Sub
            End If

            Dim malaptop As String = dt.Rows(0)("malaptop").ToString()
            Dim soluongdamua As Integer = Convert.ToInt32(dt.Rows(0)("soluongmua"))


            ' Mở kết nối nếu chưa mở
            If cnn.State <> ConnectionState.Open Then cnn.Open()

                ' Cập nhật lại số lượng sản phẩm
                sql = "UPDATE laptop SET soluong = soluong + " & soluongdamua & " WHERE malaptop = '" & malaptop & "'"
                cmd = New SqlCommand(sql, cnn)
                cmd.ExecuteNonQuery()

                ' Xóa hóa đơn
                sql = "DELETE FROM hoadon WHERE mahd = '" & maxoa & "'"
                If thuchiensql(sql) = True Then
                    MessageBox.Show("Hủy đơn hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadHoaDon()
                    maxoa = ""
                Else
                    MessageBox.Show("Xảy ra lỗi khi xóa hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                cnn.Close()
        End If
    End Sub

    Private Sub txttim_KeyDown(sender As Object, e As KeyEventArgs) Handles txttim.KeyDown
        If e.KeyCode = Keys.Enter Then
            dk = txttim.Text.Trim()
            laynguon()
        End If
    End Sub

End Class