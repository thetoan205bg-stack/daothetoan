<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NhanVien
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dtgvnv = New System.Windows.Forms.DataGridView()
        Me.txtma = New System.Windows.Forms.TextBox()
        Me.txtten = New System.Windows.Forms.TextBox()
        Me.txtgia = New System.Windows.Forms.TextBox()
        Me.txtsoluong = New System.Windows.Forms.TextBox()
        Me.txthang = New System.Windows.Forms.TextBox()
        Me.txttim = New System.Windows.Forms.TextBox()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.cmbloai = New System.Windows.Forms.ComboBox()
        Me.cmbchedo = New System.Windows.Forms.ComboBox()
        Me.ColorDialog2 = New System.Windows.Forms.ColorDialog()
        Me.dtgvkh = New System.Windows.Forms.DataGridView()
        Me.btnsuakh = New System.Windows.Forms.Button()
        Me.btnxoakh = New System.Windows.Forms.Button()
        Me.txtmakh = New System.Windows.Forms.TextBox()
        Me.txttenkh = New System.Windows.Forms.TextBox()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        Me.txthodem = New System.Windows.Forms.TextBox()
        Me.txttimkh = New System.Windows.Forms.TextBox()
        Me.lbmalaptop = New System.Windows.Forms.Label()
        Me.lbtenlaptop = New System.Windows.Forms.Label()
        Me.lbgia = New System.Windows.Forms.Label()
        Me.lbhang = New System.Windows.Forms.Label()
        Me.lbsoluong = New System.Windows.Forms.Label()
        Me.lbloai = New System.Windows.Forms.Label()
        Me.lbhodem = New System.Windows.Forms.Label()
        Me.lbtenkh = New System.Windows.Forms.Label()
        Me.lbmakh = New System.Windows.Forms.Label()
        Me.lbsdt = New System.Windows.Forms.Label()
        CType(Me.dtgvnv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgvkh, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtgvnv
        '
        Me.dtgvnv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgvnv.Location = New System.Drawing.Point(21, 66)
        Me.dtgvnv.Name = "dtgvnv"
        Me.dtgvnv.RowHeadersWidth = 62
        Me.dtgvnv.RowTemplate.Height = 28
        Me.dtgvnv.Size = New System.Drawing.Size(994, 449)
        Me.dtgvnv.TabIndex = 0
        '
        'txtma
        '
        Me.txtma.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtma.Location = New System.Drawing.Point(238, 550)
        Me.txtma.Name = "txtma"
        Me.txtma.Size = New System.Drawing.Size(351, 37)
        Me.txtma.TabIndex = 1
        '
        'txtten
        '
        Me.txtten.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtten.Location = New System.Drawing.Point(238, 634)
        Me.txtten.Name = "txtten"
        Me.txtten.Size = New System.Drawing.Size(351, 37)
        Me.txtten.TabIndex = 2
        '
        'txtgia
        '
        Me.txtgia.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtgia.Location = New System.Drawing.Point(238, 720)
        Me.txtgia.Name = "txtgia"
        Me.txtgia.Size = New System.Drawing.Size(351, 37)
        Me.txtgia.TabIndex = 3
        '
        'txtsoluong
        '
        Me.txtsoluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsoluong.Location = New System.Drawing.Point(881, 634)
        Me.txtsoluong.Name = "txtsoluong"
        Me.txtsoluong.Size = New System.Drawing.Size(351, 37)
        Me.txtsoluong.TabIndex = 5
        '
        'txthang
        '
        Me.txthang.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txthang.Location = New System.Drawing.Point(881, 550)
        Me.txthang.Name = "txthang"
        Me.txthang.Size = New System.Drawing.Size(351, 37)
        Me.txthang.TabIndex = 4
        '
        'txttim
        '
        Me.txttim.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttim.Location = New System.Drawing.Point(21, 12)
        Me.txttim.Name = "txttim"
        Me.txttim.Size = New System.Drawing.Size(428, 37)
        Me.txttim.TabIndex = 7
        '
        'btnthem
        '
        Me.btnthem.Location = New System.Drawing.Point(1086, 109)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(175, 56)
        Me.btnthem.TabIndex = 8
        Me.btnthem.Text = "Thêm sản phẩm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Location = New System.Drawing.Point(1086, 198)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(175, 56)
        Me.btnsua.TabIndex = 9
        Me.btnsua.Text = "Sửa sản phẩm"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Location = New System.Drawing.Point(1086, 296)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(175, 56)
        Me.btnxoa.TabIndex = 10
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Location = New System.Drawing.Point(1086, 402)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(175, 56)
        Me.btnthoat.TabIndex = 11
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'cmbloai
        '
        Me.cmbloai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbloai.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbloai.FormattingEnabled = True
        Me.cmbloai.Items.AddRange(New Object() {"Gaming", "Đồ họa", "Văn phòng", "Sinh viên"})
        Me.cmbloai.Location = New System.Drawing.Point(881, 720)
        Me.cmbloai.Name = "cmbloai"
        Me.cmbloai.Size = New System.Drawing.Size(351, 38)
        Me.cmbloai.TabIndex = 12
        '
        'cmbchedo
        '
        Me.cmbchedo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbchedo.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbchedo.FormattingEnabled = True
        Me.cmbchedo.Items.AddRange(New Object() {"Thông tin sản phẩm", "Thông tin khách hàng"})
        Me.cmbchedo.Location = New System.Drawing.Point(773, 11)
        Me.cmbchedo.Name = "cmbchedo"
        Me.cmbchedo.Size = New System.Drawing.Size(242, 38)
        Me.cmbchedo.TabIndex = 13
        '
        'dtgvkh
        '
        Me.dtgvkh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgvkh.Location = New System.Drawing.Point(21, 66)
        Me.dtgvkh.Name = "dtgvkh"
        Me.dtgvkh.RowHeadersWidth = 62
        Me.dtgvkh.RowTemplate.Height = 28
        Me.dtgvkh.Size = New System.Drawing.Size(994, 449)
        Me.dtgvkh.TabIndex = 14
        '
        'btnsuakh
        '
        Me.btnsuakh.Location = New System.Drawing.Point(1086, 198)
        Me.btnsuakh.Name = "btnsuakh"
        Me.btnsuakh.Size = New System.Drawing.Size(175, 56)
        Me.btnsuakh.TabIndex = 15
        Me.btnsuakh.Text = "Sửa thông tin khách hàng"
        Me.btnsuakh.UseVisualStyleBackColor = True
        '
        'btnxoakh
        '
        Me.btnxoakh.Location = New System.Drawing.Point(1086, 296)
        Me.btnxoakh.Name = "btnxoakh"
        Me.btnxoakh.Size = New System.Drawing.Size(175, 56)
        Me.btnxoakh.TabIndex = 16
        Me.btnxoakh.Text = "Xóa thông tin khách hàng"
        Me.btnxoakh.UseVisualStyleBackColor = True
        '
        'txtmakh
        '
        Me.txtmakh.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmakh.Location = New System.Drawing.Point(238, 550)
        Me.txtmakh.Name = "txtmakh"
        Me.txtmakh.Size = New System.Drawing.Size(351, 37)
        Me.txtmakh.TabIndex = 17
        '
        'txttenkh
        '
        Me.txttenkh.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttenkh.Location = New System.Drawing.Point(881, 634)
        Me.txttenkh.Name = "txttenkh"
        Me.txttenkh.Size = New System.Drawing.Size(351, 37)
        Me.txttenkh.TabIndex = 18
        '
        'txtsdt
        '
        Me.txtsdt.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsdt.Location = New System.Drawing.Point(238, 634)
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(351, 37)
        Me.txtsdt.TabIndex = 19
        '
        'txthodem
        '
        Me.txthodem.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txthodem.Location = New System.Drawing.Point(881, 550)
        Me.txthodem.Name = "txthodem"
        Me.txthodem.Size = New System.Drawing.Size(351, 37)
        Me.txthodem.TabIndex = 20
        '
        'txttimkh
        '
        Me.txttimkh.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttimkh.Location = New System.Drawing.Point(21, 12)
        Me.txttimkh.Name = "txttimkh"
        Me.txttimkh.Size = New System.Drawing.Size(428, 37)
        Me.txttimkh.TabIndex = 21
        '
        'lbmalaptop
        '
        Me.lbmalaptop.AutoSize = True
        Me.lbmalaptop.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbmalaptop.Location = New System.Drawing.Point(78, 557)
        Me.lbmalaptop.Name = "lbmalaptop"
        Me.lbmalaptop.Size = New System.Drawing.Size(133, 30)
        Me.lbmalaptop.TabIndex = 22
        Me.lbmalaptop.Text = "Mã Laptop"
        '
        'lbtenlaptop
        '
        Me.lbtenlaptop.AutoSize = True
        Me.lbtenlaptop.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbtenlaptop.Location = New System.Drawing.Point(78, 641)
        Me.lbtenlaptop.Name = "lbtenlaptop"
        Me.lbtenlaptop.Size = New System.Drawing.Size(141, 30)
        Me.lbtenlaptop.TabIndex = 23
        Me.lbtenlaptop.Text = "Tên Laptop"
        '
        'lbgia
        '
        Me.lbgia.AutoSize = True
        Me.lbgia.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbgia.Location = New System.Drawing.Point(78, 727)
        Me.lbgia.Name = "lbgia"
        Me.lbgia.Size = New System.Drawing.Size(137, 30)
        Me.lbgia.TabIndex = 24
        Me.lbgia.Text = "Giá Laptop"
        '
        'lbhang
        '
        Me.lbhang.AutoSize = True
        Me.lbhang.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbhang.Location = New System.Drawing.Point(684, 557)
        Me.lbhang.Name = "lbhang"
        Me.lbhang.Size = New System.Drawing.Size(176, 30)
        Me.lbhang.TabIndex = 25
        Me.lbhang.Text = "Hãng sản xuất"
        '
        'lbsoluong
        '
        Me.lbsoluong.AutoSize = True
        Me.lbsoluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbsoluong.Location = New System.Drawing.Point(729, 641)
        Me.lbsoluong.Name = "lbsoluong"
        Me.lbsoluong.Size = New System.Drawing.Size(113, 30)
        Me.lbsoluong.TabIndex = 26
        Me.lbsoluong.Text = "Số lượng"
        '
        'lbloai
        '
        Me.lbloai.AutoSize = True
        Me.lbloai.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbloai.Location = New System.Drawing.Point(747, 728)
        Me.lbloai.Name = "lbloai"
        Me.lbloai.Size = New System.Drawing.Size(61, 30)
        Me.lbloai.TabIndex = 27
        Me.lbloai.Text = "Loại"
        '
        'lbhodem
        '
        Me.lbhodem.AutoSize = True
        Me.lbhodem.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbhodem.Location = New System.Drawing.Point(619, 557)
        Me.lbhodem.Name = "lbhodem"
        Me.lbhodem.Size = New System.Drawing.Size(241, 30)
        Me.lbhodem.TabIndex = 28
        Me.lbhodem.Text = "Họ đệm khách hàng"
        '
        'lbtenkh
        '
        Me.lbtenkh.AutoSize = True
        Me.lbtenkh.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbtenkh.Location = New System.Drawing.Point(647, 641)
        Me.lbtenkh.Name = "lbtenkh"
        Me.lbtenkh.Size = New System.Drawing.Size(195, 30)
        Me.lbtenkh.TabIndex = 29
        Me.lbtenkh.Text = "Tên khách hàng"
        '
        'lbmakh
        '
        Me.lbmakh.AutoSize = True
        Me.lbmakh.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbmakh.Location = New System.Drawing.Point(32, 557)
        Me.lbmakh.Name = "lbmakh"
        Me.lbmakh.Size = New System.Drawing.Size(187, 30)
        Me.lbmakh.TabIndex = 30
        Me.lbmakh.Text = "Mã khách hàng"
        '
        'lbsdt
        '
        Me.lbsdt.AutoSize = True
        Me.lbsdt.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbsdt.Location = New System.Drawing.Point(58, 641)
        Me.lbsdt.Name = "lbsdt"
        Me.lbsdt.Size = New System.Drawing.Size(161, 30)
        Me.lbsdt.TabIndex = 31
        Me.lbsdt.Text = "Số điện thoại"
        '
        'NhanVien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1492, 911)
        Me.Controls.Add(Me.lbsdt)
        Me.Controls.Add(Me.lbmakh)
        Me.Controls.Add(Me.lbtenkh)
        Me.Controls.Add(Me.lbhodem)
        Me.Controls.Add(Me.lbloai)
        Me.Controls.Add(Me.lbsoluong)
        Me.Controls.Add(Me.lbhang)
        Me.Controls.Add(Me.lbgia)
        Me.Controls.Add(Me.lbtenlaptop)
        Me.Controls.Add(Me.lbmalaptop)
        Me.Controls.Add(Me.txttimkh)
        Me.Controls.Add(Me.txthodem)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.txttenkh)
        Me.Controls.Add(Me.txtmakh)
        Me.Controls.Add(Me.btnxoakh)
        Me.Controls.Add(Me.btnsuakh)
        Me.Controls.Add(Me.dtgvkh)
        Me.Controls.Add(Me.cmbchedo)
        Me.Controls.Add(Me.cmbloai)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txttim)
        Me.Controls.Add(Me.txtsoluong)
        Me.Controls.Add(Me.txthang)
        Me.Controls.Add(Me.txtgia)
        Me.Controls.Add(Me.txtten)
        Me.Controls.Add(Me.txtma)
        Me.Controls.Add(Me.dtgvnv)
        Me.Name = "NhanVien"
        Me.Text = "NhanVien"
        CType(Me.dtgvnv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgvkh, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dtgvnv As DataGridView
    Friend WithEvents txtma As TextBox
    Friend WithEvents txtten As TextBox
    Friend WithEvents txtgia As TextBox
    Friend WithEvents txtsoluong As TextBox
    Friend WithEvents txthang As TextBox
    Friend WithEvents txttim As TextBox
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnthoat As Button
    Friend WithEvents cmbloai As ComboBox
    Friend WithEvents cmbchedo As ComboBox
    Friend WithEvents ColorDialog2 As ColorDialog
    Friend WithEvents dtgvkh As DataGridView
    Friend WithEvents btnsuakh As Button
    Friend WithEvents btnxoakh As Button
    Friend WithEvents txtmakh As TextBox
    Friend WithEvents txttenkh As TextBox
    Friend WithEvents txtsdt As TextBox
    Friend WithEvents txthodem As TextBox
    Friend WithEvents txttimkh As TextBox
    Friend WithEvents lbmalaptop As Label
    Friend WithEvents lbtenlaptop As Label
    Friend WithEvents lbgia As Label
    Friend WithEvents lbhang As Label
    Friend WithEvents lbsoluong As Label
    Friend WithEvents lbloai As Label
    Friend WithEvents lbhodem As Label
    Friend WithEvents lbtenkh As Label
    Friend WithEvents lbmakh As Label
    Friend WithEvents lbsdt As Label
End Class
