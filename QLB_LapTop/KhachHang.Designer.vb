<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class KhachHang
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dtgvkh = New System.Windows.Forms.DataGridView()
        Me.txtma = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.txttim = New System.Windows.Forms.TextBox()
        Me.txtten = New System.Windows.Forms.TextBox()
        Me.txtgia = New System.Windows.Forms.TextBox()
        Me.txthang = New System.Windows.Forms.TextBox()
        Me.txtsoluong = New System.Windows.Forms.TextBox()
        Me.txtloai = New System.Windows.Forms.TextBox()
        Me.btnmua = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btnhoadon = New System.Windows.Forms.Button()
        Me.btnxoahd = New System.Windows.Forms.Button()
        Me.btnkh = New System.Windows.Forms.Button()
        Me.lbsp = New System.Windows.Forms.Label()
        Me.lbhd = New System.Windows.Forms.Label()
        Me.dtgvhoadon = New System.Windows.Forms.DataGridView()
        CType(Me.dtgvkh, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgvhoadon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtgvkh
        '
        Me.dtgvkh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgvkh.Location = New System.Drawing.Point(69, 124)
        Me.dtgvkh.Name = "dtgvkh"
        Me.dtgvkh.RowHeadersWidth = 62
        Me.dtgvkh.RowTemplate.Height = 28
        Me.dtgvkh.Size = New System.Drawing.Size(990, 423)
        Me.dtgvkh.TabIndex = 0
        '
        'txtma
        '
        Me.txtma.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtma.Location = New System.Drawing.Point(69, 608)
        Me.txtma.Name = "txtma"
        Me.txtma.Size = New System.Drawing.Size(357, 37)
        Me.txtma.TabIndex = 1
        '
        'txttim
        '
        Me.txttim.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttim.Location = New System.Drawing.Point(69, 49)
        Me.txttim.Name = "txttim"
        Me.txttim.Size = New System.Drawing.Size(357, 37)
        Me.txttim.TabIndex = 2
        '
        'txtten
        '
        Me.txtten.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtten.Location = New System.Drawing.Point(69, 680)
        Me.txtten.Name = "txtten"
        Me.txtten.Size = New System.Drawing.Size(357, 37)
        Me.txtten.TabIndex = 3
        '
        'txtgia
        '
        Me.txtgia.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtgia.Location = New System.Drawing.Point(69, 758)
        Me.txtgia.Name = "txtgia"
        Me.txtgia.Size = New System.Drawing.Size(357, 37)
        Me.txtgia.TabIndex = 4
        '
        'txthang
        '
        Me.txthang.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txthang.Location = New System.Drawing.Point(702, 608)
        Me.txthang.Name = "txthang"
        Me.txthang.Size = New System.Drawing.Size(357, 37)
        Me.txthang.TabIndex = 5
        '
        'txtsoluong
        '
        Me.txtsoluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsoluong.Location = New System.Drawing.Point(702, 680)
        Me.txtsoluong.Name = "txtsoluong"
        Me.txtsoluong.Size = New System.Drawing.Size(357, 37)
        Me.txtsoluong.TabIndex = 6
        '
        'txtloai
        '
        Me.txtloai.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtloai.Location = New System.Drawing.Point(702, 758)
        Me.txtloai.Name = "txtloai"
        Me.txtloai.Size = New System.Drawing.Size(357, 37)
        Me.txtloai.TabIndex = 7
        '
        'btnmua
        '
        Me.btnmua.Location = New System.Drawing.Point(1146, 173)
        Me.btnmua.Name = "btnmua"
        Me.btnmua.Size = New System.Drawing.Size(153, 49)
        Me.btnmua.TabIndex = 8
        Me.btnmua.Text = "Mua"
        Me.btnmua.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Location = New System.Drawing.Point(1146, 382)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(153, 49)
        Me.btnthoat.TabIndex = 9
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'btnhoadon
        '
        Me.btnhoadon.Location = New System.Drawing.Point(1146, 282)
        Me.btnhoadon.Name = "btnhoadon"
        Me.btnhoadon.Size = New System.Drawing.Size(153, 49)
        Me.btnhoadon.TabIndex = 10
        Me.btnhoadon.Text = "Hóa đơn"
        Me.btnhoadon.UseVisualStyleBackColor = True
        '
        'btnxoahd
        '
        Me.btnxoahd.Location = New System.Drawing.Point(1146, 173)
        Me.btnxoahd.Name = "btnxoahd"
        Me.btnxoahd.Size = New System.Drawing.Size(153, 49)
        Me.btnxoahd.TabIndex = 11
        Me.btnxoahd.Text = "Hủy mua"
        Me.btnxoahd.UseVisualStyleBackColor = True
        '
        'btnkh
        '
        Me.btnkh.Location = New System.Drawing.Point(1146, 282)
        Me.btnkh.Name = "btnkh"
        Me.btnkh.Size = New System.Drawing.Size(153, 49)
        Me.btnkh.TabIndex = 12
        Me.btnkh.Text = "Sản phẩm"
        Me.btnkh.UseVisualStyleBackColor = True
        '
        'lbsp
        '
        Me.lbsp.AutoSize = True
        Me.lbsp.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbsp.Location = New System.Drawing.Point(584, 31)
        Me.lbsp.Name = "lbsp"
        Me.lbsp.Size = New System.Drawing.Size(252, 37)
        Me.lbsp.TabIndex = 13
        Me.lbsp.Text = "Bảng sản phẩm "
        '
        'lbhd
        '
        Me.lbhd.AutoSize = True
        Me.lbhd.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbhd.Location = New System.Drawing.Point(584, 31)
        Me.lbhd.Name = "lbhd"
        Me.lbhd.Size = New System.Drawing.Size(228, 37)
        Me.lbhd.TabIndex = 14
        Me.lbhd.Text = "Bảng hóa đơn "
        '
        'dtgvhoadon
        '
        Me.dtgvhoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgvhoadon.Location = New System.Drawing.Point(69, 124)
        Me.dtgvhoadon.Name = "dtgvhoadon"
        Me.dtgvhoadon.RowHeadersWidth = 62
        Me.dtgvhoadon.RowTemplate.Height = 28
        Me.dtgvhoadon.Size = New System.Drawing.Size(990, 423)
        Me.dtgvhoadon.TabIndex = 15
        '
        'KhachHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1464, 852)
        Me.Controls.Add(Me.dtgvhoadon)
        Me.Controls.Add(Me.lbhd)
        Me.Controls.Add(Me.lbsp)
        Me.Controls.Add(Me.btnkh)
        Me.Controls.Add(Me.btnxoahd)
        Me.Controls.Add(Me.btnhoadon)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnmua)
        Me.Controls.Add(Me.txtloai)
        Me.Controls.Add(Me.txtsoluong)
        Me.Controls.Add(Me.txthang)
        Me.Controls.Add(Me.txtgia)
        Me.Controls.Add(Me.txtten)
        Me.Controls.Add(Me.txttim)
        Me.Controls.Add(Me.txtma)
        Me.Controls.Add(Me.dtgvkh)
        Me.Name = "KhachHang"
        Me.Text = "KhachHang"
        CType(Me.dtgvkh, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgvhoadon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dtgvkh As DataGridView
    Friend WithEvents txtma As TextBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents txttim As TextBox
    Friend WithEvents txtten As TextBox
    Friend WithEvents txtgia As TextBox
    Friend WithEvents txthang As TextBox
    Friend WithEvents txtsoluong As TextBox
    Friend WithEvents txtloai As TextBox
    Friend WithEvents btnmua As Button
    Friend WithEvents btnthoat As Button
    Friend WithEvents btnhoadon As Button
    Friend WithEvents btnxoahd As Button
    Friend WithEvents btnkh As Button
    Friend WithEvents lbsp As Label
    Friend WithEvents lbhd As Label
    Friend WithEvents dtgvhoadon As DataGridView
End Class
