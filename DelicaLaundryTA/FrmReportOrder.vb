Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports Guna.UI2.WinForms
Imports MySql.Data.MySqlClient



Public Class FrmReportOrder

    Private ReadOnly idCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    Private ReadOnly printDoc As New PrintDocument()
    Private ReadOnly printPreview As New PrintPreviewDialog()

    Private printRowIndex As Integer = 0
    Private sedangInisialisasi As Boolean = False
    Private sedangLayout As Boolean = False

    Private ReadOnly pilihanPeriode As String() = {
        "Semua",
        "Hari Ini",
        "7 Hari Terakhir",
        "Bulan Ini",
        "Tahun Ini",
        "Rentang Tanggal"
    }

    Private ReadOnly pilihanStatusPesanan As String() = {
        "Semua",
        "Diterima",
        "Diproses",
        "Siap Diambil",
        "Dalam Pengantaran",
        "Selesai",
        "Dibatalkan"
    }

    ' ==========================================
    ' 1. FORM LOAD
    ' ==========================================

    Private Sub FrmReportOrder_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Try

            sedangInisialisasi = True

            Me.Text = "Delica Laundry - Laporan"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.WindowState = FormWindowState.Maximized
            Me.AutoScaleMode = AutoScaleMode.None

            ' Mempertahankan AutoScaleMode
            ' sesuai pengaturan Designer.

            InisialisasiFilter()
            InisialisasiTabel()
            InisialisasiTombol()
            InisialisasiLabel()
            RapikanSidebar()

            AddHandler printDoc.PrintPage,
                AddressOf CetakHalaman

            AddHandler Me.Resize,
                AddressOf FrmReportOrder_Resize

            AddHandler TabLaporan.SelectedIndexChanged,
                AddressOf TabLaporan_Changed

            sedangInisialisasi = False

            AturLayoutSemuaTab()
            TampilkanLaporanAktif()


        Catch ex As Exception

            sedangInisialisasi = False

            MessageBox.Show(
                "Gagal membuka laporan: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    Private Sub FrmReportOrder_Shown(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Shown

        AturLayoutSemuaTab()

    End Sub

    ' ==========================================
    ' 2. INISIALISASI FILTER
    ' ==========================================

    Private Sub IsiCombo(
        cbo As ComboBox,
        daftar As String()
    )

        cbo.DataSource = Nothing
        cbo.Items.Clear()
        cbo.DropDownStyle = ComboBoxStyle.DropDownList
        cbo.Items.AddRange(daftar)
        cbo.SelectedIndex = 0

    End Sub

    Private Sub InisialisasiFilter()

        ' PESANAN
        IsiCombo(cboPeriode, pilihanPeriode)
        IsiCombo(cboStatusPesanan, pilihanStatusPesanan)

        ' PEMBAYARAN
        IsiCombo(ComboBox4, pilihanPeriode)

        IsiCombo(ComboBox3, {
            "Semua",
            "Cash",
            "Transfer",
            "QRIS"
        })

        ' DELIVERY
        IsiCombo(ComboBox6, pilihanPeriode)

        IsiCombo(ComboBox5, {
            "Semua",
            "Menunggu",
            "Ditugaskan",
            "Dalam Perjalanan",
            "Selesai",
            "Dibatalkan"
        })

        ' LAYANAN
        IsiCombo(ComboBox8, pilihanPeriode)

        IsiCombo(ComboBox7, {
            "Semua",
            "KG",
            "ITEM"
        })

        ' FORMAT TANGGAL
        Dim daftarTanggal As DateTimePicker() = {
            dtpTanggalMulai,
            dtpTanggalAkhir,
            DateTimePicker4,
            DateTimePicker3,
            DateTimePicker6,
            DateTimePicker5,
            DateTimePicker8,
            DateTimePicker7
        }

        For Each dtp As DateTimePicker In daftarTanggal

            dtp.Format = DateTimePickerFormat.Custom
            dtp.CustomFormat = "dd/MM/yyyy"

        Next

        ' TANGGAL DEFAULT
        ResetTanggal(
            dtpTanggalMulai,
            dtpTanggalAkhir
        )

        ResetTanggal(
            DateTimePicker4,
            DateTimePicker3
        )

        ResetTanggal(
            DateTimePicker6,
            DateTimePicker5
        )

        ResetTanggal(
            DateTimePicker8,
            DateTimePicker7
        )

        ' PERUBAHAN PERIODE
        AddHandler cboPeriode.SelectedIndexChanged,
            AddressOf PeriodeChanged

        AddHandler ComboBox4.SelectedIndexChanged,
            AddressOf PeriodeChanged

        AddHandler ComboBox6.SelectedIndexChanged,
            AddressOf PeriodeChanged

        AddHandler ComboBox8.SelectedIndexChanged,
            AddressOf PeriodeChanged

    End Sub

    Private Sub ResetTanggal(
        mulai As DateTimePicker,
        akhir As DateTimePicker
    )

        Dim hariIni As Date = Date.Today

        mulai.Value =
            New Date(hariIni.Year, hariIni.Month, 1)

        akhir.Value = hariIni

    End Sub

    Private Sub PeriodeChanged(
        sender As Object,
        e As EventArgs
    )

        If sedangInisialisasi Then Return

        Dim cbo As ComboBox =
            DirectCast(sender, ComboBox)

        Dim mulai As DateTimePicker = Nothing
        Dim akhir As DateTimePicker = Nothing

        Select Case cbo.Name

            Case "cboPeriode"
                mulai = dtpTanggalMulai
                akhir = dtpTanggalAkhir

            Case "ComboBox4"
                mulai = DateTimePicker4
                akhir = DateTimePicker3

            Case "ComboBox6"
                mulai = DateTimePicker6
                akhir = DateTimePicker5

            Case "ComboBox8"
                mulai = DateTimePicker8
                akhir = DateTimePicker7

        End Select

        If mulai Is Nothing OrElse akhir Is Nothing Then
            Return
        End If

        Dim hariIni As Date = Date.Today

        Select Case cbo.Text

            Case "Hari Ini"

                mulai.Value = hariIni
                akhir.Value = hariIni

            Case "7 Hari Terakhir"

                mulai.Value = hariIni.AddDays(-6)
                akhir.Value = hariIni

            Case "Bulan Ini"

                mulai.Value =
                    New Date(hariIni.Year, hariIni.Month, 1)

                akhir.Value = hariIni

            Case "Tahun Ini"

                mulai.Value =
                    New Date(hariIni.Year, 1, 1)

                akhir.Value = hariIni

            Case "Semua", "Rentang Tanggal"

                ' Tanggal dibiarkan.
                ' "Semua" tidak menggunakan batas tanggal
                ' dalam query.

        End Select

    End Sub

    ' ==========================================
    ' 3. INISIALISASI TABEL
    ' ==========================================

    Private Sub InisialisasiTabel()

        Dim daftar As DataGridView() = {
            dgvLaporanPesanan,
            dgvLaporanPembayaran,
            dgvLaporanAntarJemput,
            dgvLaporanLayanan
        }

        For Each dgv As DataGridView In daftar

            dgv.ReadOnly = True

            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

            dgv.MultiSelect = False
            dgv.RowHeadersVisible = False

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None

            dgv.BackgroundColor = Color.White

            dgv.BorderStyle =
                BorderStyle.FixedSingle

        Next

    End Sub

    ' ==========================================
    ' 4. INISIALISASI TOMBOL
    ' ==========================================

    Private Sub InisialisasiTombol()

        ' PESANAN
        AddHandler btnTampilkanLaporan.Click,
            AddressOf TombolTampilkan_Click

        AddHandler btnResetFilter.Click,
            AddressOf TombolReset_Click

        ' PEMBAYARAN
        AddHandler Guna2GradientButton4.Click,
            AddressOf TombolTampilkan_Click

        AddHandler Guna2GradientButton3.Click,
            AddressOf TombolReset_Click

        ' DELIVERY
        AddHandler Guna2GradientButton7.Click,
            AddressOf TombolTampilkan_Click

        AddHandler Guna2GradientButton6.Click,
            AddressOf TombolReset_Click

        ' LAYANAN
        AddHandler Guna2GradientButton10.Click,
            AddressOf TombolTampilkan_Click

        AddHandler Guna2GradientButton9.Click,
            AddressOf TombolReset_Click

    End Sub


    ' ==========================================
    ' MERAPIKAN FILTER LAPORAN PESANAN
    ' Menggunakan komponen asli Designer
    ' ==========================================



    ' ==========================================
    ' 5. MEMPERBAIKI LABEL ASLI
    ' ==========================================

    Private Sub InisialisasiLabel()

        ' Header asli Guna2

        ' HEADER DELICA LAUNDRY
        Guna2HtmlLabel2.Visible = True
        Guna2HtmlLabel2.AutoSize = False
        Guna2HtmlLabel2.Text = "DELICA LAUNDRY SERVICES"
        Guna2HtmlLabel2.ForeColor = Color.White
        Guna2HtmlLabel2.BackColor = Color.Transparent
        Guna2HtmlLabel2.Size = New Size(450, 38)
        Guna2HtmlLabel2.TextAlignment =
    ContentAlignment.MiddleLeft

        ' SUBJUDUL
        Guna2HtmlLabel3.Visible = True
        Guna2HtmlLabel3.AutoSize = False
        Guna2HtmlLabel3.Text = "Management System"
        Guna2HtmlLabel3.ForeColor = Color.White
        Guna2HtmlLabel3.BackColor = Color.Transparent
        Guna2HtmlLabel3.Size = New Size(300, 28)
        Guna2HtmlLabel3.TextAlignment =
    ContentAlignment.MiddleLeft

        lblTitleOrder.Visible = True
        lblTitleOrder.Text =
            "Laporan Delica Laundry"

        ' Gunakan ukuran teks otomatis pada
        ' Guna2HtmlLabel untuk menghindari
        ' pemotongan dalam kotak teks tetap.

        Guna2HtmlLabel2.AutoSize = True
        Guna2HtmlLabel3.AutoSize = True
        lblTitleOrder.AutoSize = True

        pnlSidebar.Width = 170

        ' Logo
        Guna2ImageButton1.Size = New Size(120, 90)
        Guna2ImageButton1.ImageSize = New Size(90, 90)
        Guna2ImageButton1.Location = New Point(25, 10)
        Guna2ImageButton1.BackColor = Color.Transparent
        Guna2ImageButton1.UseTransparentBackground = True

        Dim labelFilter As Guna.UI2.WinForms.Guna2HtmlLabel() = {
            Guna2HtmlLabel10,
            Guna2HtmlLabel1,
            Guna2HtmlLabel4,
            Guna2HtmlLabel5,
            Guna2HtmlLabel20,
            Guna2HtmlLabel19,
            Guna2HtmlLabel18,
            Guna2HtmlLabel17,
            Guna2HtmlLabel26,
            Guna2HtmlLabel25,
            Guna2HtmlLabel24,
            Guna2HtmlLabel21,
            Guna2HtmlLabel32,
            Guna2HtmlLabel31,
            Guna2HtmlLabel30,
            Guna2HtmlLabel27
        }

        For Each lbl In labelFilter
            lbl.AutoSize = True
            lbl.Visible = True
        Next

        Dim labelTotal As Guna.UI2.WinForms.Guna2HtmlLabel() = {
            lblTotalPendapatanText,
            lblTotalPendapatan,
            Guna2HtmlLabel22,
            lblLaporanPembayaran,
            Guna2HtmlLabel28,
            lblTotalAntarJemput,
            Guna2HtmlLabel34,
            Guna2HtmlLabel33
        }

        For Each lbl In labelTotal
            lbl.AutoSize = True
            lbl.Visible = True
        Next

        lblTotalPendapatan.Text = "Rp 0"
        lblLaporanPembayaran.Text = "Rp 0"
        lblTotalAntarJemput.Text = "0"
        Guna2HtmlLabel33.Text = "Rp 0"

        Guna2HtmlLabel22.Text =
            "Total Pembayaran"

        Guna2HtmlLabel28.Text =
            "Total Tugas"

        Guna2HtmlLabel34.Text =
            "Total Nilai Layanan"

        ' Hindari perubahan ukuran Form
        ' yang tidak diperlukan.

    End Sub

    ' ==========================================
    ' 6. LAYOUT UTAMA
    ' ==========================================

    Private Sub FrmReportOrder_Resize(
        sender As Object,
        e As EventArgs
    )

        If sedangInisialisasi Then Return
        If Not Me.IsHandleCreated Then Return

        AturLayoutSemuaTab()


        ' ===== DATAGRIDVIEW LAPORAN PEMBAYARAN =====

        With dgvLaporanPembayaran

            ' Aktifkan scrollbar horizontal dan vertikal
            .ScrollBars = ScrollBars.Both

            ' Kolom tidak dipaksa mengikuti lebar tabel
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

            ' Lebar kolom mengikuti isi saat diinisialisasi
            .ColumnHeadersHeightSizeMode =
        DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            ' Pengguna dapat menggeser kolom
            .AllowUserToOrderColumns = False

            ' Ukuran baris tetap rapi
            .RowTemplate.Height = 32

        End With


    End Sub

    Private Sub AturLayoutSemuaTab()

        If sedangLayout Then Return
        If sedangInisialisasi Then Return

        sedangLayout = True

        Try

            pnlContent.SuspendLayout()
            TabLaporan.SuspendLayout()

            ' Header asli dari Designer
            Guna2CustomGradientPanel1.Height = 78

            Guna2HtmlLabel2.Location =
                New Point(15, 10)

            Guna2HtmlLabel3.Location =
                New Point(15, 45)

            ' Judul halaman
            Dim judulX As Integer =
                Math.Max(
                    8,
                    (pnlContent.ClientSize.Width -
                     lblTitleOrder.Width) \ 2
                )

            lblTitleOrder.Location =
                New Point(judulX, 88)

            ' TabControl mengisi area konten
            TabLaporan.Dock = DockStyle.None

            TabLaporan.Anchor =
                AnchorStyles.Top Or AnchorStyles.Left

            TabLaporan.SetBounds(
                7,
                126,
                Math.Max(500,
                    pnlContent.ClientSize.Width - 14),
                Math.Max(300,
                    pnlContent.ClientSize.Height - 132)
            )

            ' Atur keempat tab dengan pola sama
            AturTab(
                tabPesanan,
                Guna2Panel2,
                dgvLaporanPesanan,
                Guna2Panel1
            )

            AturTab(
                tabPembayaran,
                Guna2Panel6,
                dgvLaporanPembayaran,
                Guna2Panel7
            )

            AturTab(
                tabAntarJemput,
                Guna2Panel8,
                dgvLaporanAntarJemput,
                Guna2Panel9
            )

            AturTab(
                tabLayanan,
                Guna2Panel10,
                dgvLaporanLayanan,
                lblTotalLayanan
            )

            ' Posisi label header/filter/total
            AturLabelDanFilter()
            RapikanSemuaFilter()
            RapikanSemuaTombolCetak()

            ' Nominal pembayaran di sebelah kanan
            lblTotalPendapatan.AutoSize = True
            lblTotalPendapatan.Location = New Point(
    Guna2Panel1.ClientSize.Width -
    lblTotalPendapatan.Width - 20,
    20
)

            ' Label Pembayaran Diterima
            lblTotalPendapatanText.AutoSize = True
            lblTotalPendapatanText.Location = New Point(
    lblTotalPendapatan.Left -
    lblTotalPendapatanText.Width - 35,
    20
)

            ' Mengatur urutan tampilan
            btnCetakLaporan.BringToFront()
            lblTotalPendapatanText.BringToFront()
            lblTotalPendapatan.BringToFront()

        Finally

            TabLaporan.ResumeLayout()
            pnlContent.ResumeLayout()

            sedangLayout = False

        End Try

    End Sub

    ' ==========================================
    ' 7. LAYOUT SETIAP TAB
    ' ==========================================

    Private Sub AturTab(
        halaman As TabPage,
        panelFilter As Control,
        tabel As DataGridView,
        panelBawah As Control
    )

        halaman.SuspendLayout()

        Try

            Dim lebar As Integer =
                Math.Max(300, halaman.ClientSize.Width - 12)

            Dim tinggi As Integer =
                halaman.ClientSize.Height

            Dim tinggiFilter As Integer = 110
            Dim tinggiBawah As Integer = 60

            ' Nonaktifkan AutoSize hanya pada
            ' wadah filter yang sudah ada.
            ' Tidak menambah atau menghapus panel.
            If TypeOf panelFilter Is
                Guna.UI2.WinForms.Guna2Panel Then

                DirectCast(
                    panelFilter,
                    Guna.UI2.WinForms.Guna2Panel
                ).AutoSize = False

            End If

            panelFilter.Dock = DockStyle.None
            tabel.Dock = DockStyle.None
            panelBawah.Dock = DockStyle.None

            ' Pengaturan posisi dihitung ulang
            ' ketika ukuran Form berubah.
            Dim anchorTetap As AnchorStyles =
                AnchorStyles.Top Or AnchorStyles.Left

            panelFilter.Anchor = anchorTetap
            tabel.Anchor = anchorTetap
            panelBawah.Anchor = anchorTetap

            ' Panel filter
            panelFilter.SetBounds(
                6, 6,
                lebar,
                tinggiFilter
            )

            ' Panel cetak di bawah
            Dim yBawah As Integer =
                Math.Max(
                    tinggiFilter + 65,
                    tinggi - tinggiBawah - 6
                )

            panelBawah.SetBounds(
                6,
                yBawah,
                lebar,
                tinggiBawah
            )

            ' Tabel tepat di antara keduanya
            Dim yTabel As Integer =
                panelFilter.Bottom + 5

            Dim tinggiTabel As Integer =
                Math.Max(
                    50,
                    panelBawah.Top - yTabel - 5
                )

            tabel.SetBounds(
                6,
                yTabel,
                lebar,
                tinggiTabel
            )

        Finally

            halaman.ResumeLayout()

        End Try

    End Sub

    ' ==========================================
    ' 8. POSISI LABEL DAN FILTER
    ' ==========================================

    Private Sub AturLabelDanFilter()

        ' Label filter:
        ' posisi mengikuti tata letak Designer.
        AturLabelFilter(
            Guna2HtmlLabel10,
            Guna2HtmlLabel1,
            Guna2HtmlLabel4,
            Guna2HtmlLabel5
        )

        AturLabelFilter(
            Guna2HtmlLabel20,
            Guna2HtmlLabel19,
            Guna2HtmlLabel18,
            Guna2HtmlLabel17
        )

        AturLabelFilter(
            Guna2HtmlLabel26,
            Guna2HtmlLabel25,
            Guna2HtmlLabel24,
            Guna2HtmlLabel21
        )

        AturLabelFilter(
            Guna2HtmlLabel32,
            Guna2HtmlLabel31,
            Guna2HtmlLabel30,
            Guna2HtmlLabel27
        )

        ' Total pada keempat tab
        AturLabelTotal(
            Guna2Panel1,
            lblTotalPendapatanText,
            lblTotalPendapatan
        )

        AturLabelTotal(
            Guna2Panel7,
            Guna2HtmlLabel22,
            lblLaporanPembayaran
        )

        AturLabelTotal(
            Guna2Panel9,
            Guna2HtmlLabel28,
            lblTotalAntarJemput
        )

        AturLabelTotal(
            lblTotalLayanan,
            Guna2HtmlLabel34,
            Guna2HtmlLabel33
        )

    End Sub


    Private Sub AturLabelFilter(
    labelPeriode As Guna.UI2.WinForms.Guna2HtmlLabel,
    labelDari As Guna.UI2.WinForms.Guna2HtmlLabel,
    labelSampai As Guna.UI2.WinForms.Guna2HtmlLabel,
    labelStatus As Guna.UI2.WinForms.Guna2HtmlLabel
)

        ' Tidak menggunakan koordinat manual lama.
        ' Posisi label mengikuti input di panel yang sama.

        Dim panel As Control = labelPeriode.Parent

        Dim comboPeriode As ComboBox = Nothing
        Dim tanggalMulai As DateTimePicker = Nothing
        Dim tanggalAkhir As DateTimePicker = Nothing
        Dim comboStatus As ComboBox = Nothing

        If panel Is Guna2Panel2 Then

            comboPeriode = cboPeriode
            tanggalMulai = dtpTanggalMulai
            tanggalAkhir = dtpTanggalAkhir
            comboStatus = cboStatusPesanan

        ElseIf panel Is Guna2Panel6 Then

            comboPeriode = ComboBox4
            tanggalMulai = DateTimePicker4
            tanggalAkhir = DateTimePicker3
            comboStatus = ComboBox3

        ElseIf panel Is Guna2Panel8 Then

            comboPeriode = ComboBox6
            tanggalMulai = DateTimePicker6
            tanggalAkhir = DateTimePicker5
            comboStatus = ComboBox5

        ElseIf panel Is Guna2Panel10 Then

            comboPeriode = ComboBox8
            tanggalMulai = DateTimePicker8
            tanggalAkhir = DateTimePicker7
            comboStatus = ComboBox7

        Else

            Return

        End If

        Dim yLabel As Integer = 21

        labelPeriode.Location = New Point(
        Math.Max(5, comboPeriode.Left -
                 labelPeriode.Width - 7),
        yLabel
    )

        labelDari.Location = New Point(
        Math.Max(5, tanggalMulai.Left -
                 labelDari.Width - 7),
        yLabel
    )

        labelSampai.Location = New Point(
        Math.Max(5, tanggalAkhir.Left -
                 labelSampai.Width - 7),
        yLabel
    )

        labelStatus.Location = New Point(
        Math.Max(5, comboStatus.Left -
                 labelStatus.Width - 7),
        yLabel
    )

    End Sub





    Private Sub RapikanSemuaFilter()

        ' LAPORAN PESANAN
        RapikanFilterTab(
        Guna2Panel2,
        cboPeriode,
        dtpTanggalMulai,
        dtpTanggalAkhir,
        cboStatusPesanan,
        btnTampilkanLaporan,
        btnResetFilter,
        "Status"
    )

        ' LAPORAN PEMBAYARAN
        RapikanFilterTab(
        Guna2Panel6,
        ComboBox4,
        DateTimePicker4,
        DateTimePicker3,
        ComboBox3,
        Guna2GradientButton4,
        Guna2GradientButton3,
        "Metode"
    )

        ' LAPORAN DELIVERY
        RapikanFilterTab(
        Guna2Panel8,
        ComboBox6,
        DateTimePicker6,
        DateTimePicker5,
        ComboBox5,
        Guna2GradientButton7,
        Guna2GradientButton6,
        "Status"
    )

        ' LAPORAN LAYANAN
        RapikanFilterTab(
        Guna2Panel10,
        ComboBox8,
        DateTimePicker8,
        DateTimePicker7,
        ComboBox7,
        Guna2GradientButton10,
        Guna2GradientButton9,
        "Jenis"
    )

    End Sub

    Private Sub RapikanFilterTab(
    panelFilter As Control,
    cboPeriodeFilter As Control,
    dtpMulai As Control,
    dtpAkhir As Control,
    cboPilihan As Control,
    btnTampilkan As Control,
    btnReset As Control,
    teksPilihan As String
)

        Dim daftarLabel As New List(Of Guna.UI2.WinForms.Guna2HtmlLabel)

        ' Ambil label asli pada panel
        For Each kontrol As Control In panelFilter.Controls

            If TypeOf kontrol Is Guna.UI2.WinForms.Guna2HtmlLabel Then
                daftarLabel.Add(
                DirectCast(
                    kontrol,
                    Guna.UI2.WinForms.Guna2HtmlLabel
                )
            )
            End If

        Next

        ' Pastikan terdapat empat label
        If daftarLabel.Count <> 4 Then Return

        ' Urutkan berdasarkan posisi awal dari kiri
        daftarLabel.Sort(
        Function(a, b) a.Left.CompareTo(b.Left)
    )

        Dim lblPeriode = daftarLabel(0)
        Dim lblDari = daftarLabel(1)
        Dim lblSampai = daftarLabel(2)
        Dim lblPilihan = daftarLabel(3)

        lblPeriode.Text = "Periode"
        lblDari.Text = "Dari"
        lblSampai.Text = "Sampai"
        lblPilihan.Text = teksPilihan

        For Each lbl In daftarLabel
            lbl.AutoSize = True
            lbl.Font = New Font("Segoe UI", 8, FontStyle.Regular)
            lbl.ForeColor = Color.Black
            lbl.Visible = True
        Next

        ' Jarak rapat agar tidak keluar panel
        Dim jarak As Integer = 1
        Dim x As Integer = 8

        ' PERIODE
        lblPeriode.Location = New Point(x, 20)

        x = lblPeriode.Right + jarak
        cboPeriodeFilter.SetBounds(x, 16, 85, 28)

        ' DARI
        x = cboPeriodeFilter.Right + jarak
        lblDari.Location = New Point(x, 20)

        x = lblDari.Right + jarak
        dtpMulai.SetBounds(x, 16, 105, 28)

        ' SAMPAI
        x = dtpMulai.Right + jarak
        lblSampai.Location = New Point(x, 20)

        x = lblSampai.Right + jarak
        dtpAkhir.SetBounds(x, 16, 105, 28)

        ' STATUS / METODE / JENIS
        x = dtpAkhir.Right + jarak
        lblPilihan.Location = New Point(x, 20)

        x = lblPilihan.Right + jarak
        cboPilihan.SetBounds(x, 16, 90, 28)

        ' Tombol baris kedua
        btnTampilkan.SetBounds(98, 54, 170, 35)
        btnReset.SetBounds(280, 54, 120, 35)

    End Sub





    Private Sub AturLabelTotal(
    panel As Control,
    labelJudul As Guna.UI2.WinForms.Guna2HtmlLabel,
    labelNominal As Guna.UI2.WinForms.Guna2HtmlLabel
)

        ' Menggunakan lebar aktual panel
        Dim lebarPanel As Integer = panel.ClientSize.Width

        ' Beri margin kanan 20 piksel
        Dim marginKanan As Integer = 20
        Dim jarak As Integer = 12

        ' Lebar tetap untuk judul dan nominal
        Dim lebarJudul As Integer = 205
        Dim lebarNominal As Integer = 145

        ' Hitung posisi dari kanan
        Dim xNominal As Integer =
        lebarPanel - marginKanan - lebarNominal

        Dim xJudul As Integer =
        xNominal - jarak - lebarJudul

        ' Pakai ukuran tetap agar teks tidak
        ' meluas melewati batas panel
        labelJudul.AutoSize = False
        labelNominal.AutoSize = False

        labelJudul.SetBounds(
        xJudul, 12,
        lebarJudul, 36
    )

        labelNominal.SetBounds(
        xNominal, 12,
        lebarNominal, 36
    )

        labelJudul.TextAlignment =
        ContentAlignment.MiddleRight

        labelNominal.TextAlignment =
        ContentAlignment.MiddleRight

        labelJudul.BringToFront()
        labelNominal.BringToFront()

    End Sub


    ' ==========================================
    ' 9. MENGAMBIL FILTER TAB AKTIF
    ' ==========================================

    Private Function FilterAktif(
    ) As Tuple(Of ComboBox, ComboBox,
               DateTimePicker, DateTimePicker)

        Select Case TabLaporan.SelectedIndex

            Case 0
                Return Tuple.Create(
                    cboPeriode,
                    cboStatusPesanan,
                    dtpTanggalMulai,
                    dtpTanggalAkhir
                )

            Case 1
                Return Tuple.Create(
                    ComboBox4,
                    ComboBox3,
                    DateTimePicker4,
                    DateTimePicker3
                )

            Case 2
                Return Tuple.Create(
                    ComboBox6,
                    ComboBox5,
                    DateTimePicker6,
                    DateTimePicker5
                )

            Case Else
                Return Tuple.Create(
                    ComboBox8,
                    ComboBox7,
                    DateTimePicker8,
                    DateTimePicker7
                )

        End Select

    End Function

    Private Function ParameterTanggal(
        periode As ComboBox,
        mulai As DateTimePicker,
        akhir As DateTimePicker
    ) As Dictionary(Of String, Object)

        If periode.Text <> "Semua" AndAlso
           mulai.Value.Date > akhir.Value.Date Then

            Throw New ArgumentException(
                "Tanggal awal tidak boleh melebihi tanggal akhir."
            )

        End If

        Dim dari As Date = New Date(2000, 1, 1)
        Dim sampai As Date = New Date(9999, 12, 31)

        If periode.Text <> "Semua" Then

            dari = mulai.Value.Date

            ' Batas akhir eksklusif:
            ' mencakup seluruh tanggal terakhir
            sampai = akhir.Value.Date.AddDays(1)

        End If

        Return New Dictionary(Of String, Object) From {
            {"@from", dari},
            {"@to", sampai}
        }

    End Function

    ' ==========================================
    ' 10. EVENT TOMBOL
    ' ==========================================

    Private Sub TombolTampilkan_Click(
        sender As Object,
        e As EventArgs
    )

        TampilkanLaporanAktif()

    End Sub

    Private Sub TombolReset_Click(
        sender As Object,
        e As EventArgs
    )

        sedangInisialisasi = True

        Try

            Dim filter = FilterAktif()

            filter.Item1.SelectedIndex = 0
            filter.Item2.SelectedIndex = 0

            ResetTanggal(
                filter.Item3,
                filter.Item4
            )

        Finally

            sedangInisialisasi = False

        End Try

        TampilkanLaporanAktif()

    End Sub

    Private Sub TabLaporan_Changed(
        sender As Object,
        e As EventArgs
    )

        If sedangInisialisasi Then Return

        AturLayoutSemuaTab()
        TampilkanLaporanAktif()

    End Sub

    ' ==========================================
    ' 11. MENAMPILKAN LAPORAN
    ' ==========================================

    Private Sub TampilkanLaporanAktif()

        If sedangInisialisasi Then Return

        Try

            Select Case TabLaporan.SelectedIndex

                Case 0
                    LoadOrderReport()

                Case 1
                    LoadPaymentReport()

                Case 2
                    LoadDeliveryReport()

                Case 3
                    LoadServiceReport()

            End Select

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan laporan:" &
                vbCrLf & ex.Message,
                "Laporan Delica Laundry",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 12. LAPORAN PESANAN
    ' ==========================================

    Private Sub LoadOrderReport()

        Dim pars = ParameterTanggal(
            cboPeriode,
            dtpTanggalMulai,
            dtpTanggalAkhir
        )

        Dim sql As String =
            "SELECT o.order_no AS `No Pesanan`, " &
            "o.order_date AS `Tanggal`, " &
            "c.customer_name AS `Pelanggan`, " &
            "s.service_name AS `Layanan`, " &
            "CASE WHEN o.weight_kg IS NOT NULL " &
            "THEN CONCAT(o.weight_kg,' Kg') " &
            "WHEN o.item_qty IS NOT NULL " &
            "THEN CONCAT(o.item_qty,' Pcs') " &
            "ELSE '-' END AS `Qty/Kg`, " &
            "o.subtotal AS `Subtotal`, " &
            "o.express_fee AS `Express`, " &
            "o.transport_fee AS `Transport`, " &
            "o.final_total AS `Total`, " &
            "o.order_status AS `Status`, " &
            "o.payment_status AS `Pembayaran` " &
            "FROM orders o " &
            "JOIN customers c " &
            "ON c.customer_id = o.customer_id " &
            "JOIN services s " &
            "ON s.service_id = o.service_id " &
            "WHERE o.order_date >= @from " &
            "AND o.order_date < @to "

        If cboStatusPesanan.Text <> "Semua" Then

            sql &= "AND o.order_status = @status "

            pars.Add(
                "@status",
                cboStatusPesanan.Text
            )

        End If

        sql &= "ORDER BY o.order_date DESC"

        dgvLaporanPesanan.DataSource =
            GetTable(sql, pars)

        ' Total pembayaran yang diterima untuk
        ' pesanan yang masuk filter.
        Dim sqlTotal As String =
            "SELECT COALESCE(SUM(p.amount),0) AS total " &
            "FROM orders o " &
            "LEFT JOIN payments p " &
            "ON p.order_id = o.order_id " &
            "WHERE o.order_date >= @from " &
            "AND o.order_date < @to "

        If cboStatusPesanan.Text <> "Semua" Then

            sqlTotal &=
                "AND o.order_status = @status "

        End If

        Dim hasil As DataTable =
            GetTable(sqlTotal, pars)

        Dim nominal As Decimal =
            CDec(hasil.Rows(0)("total"))

        lblTotalPendapatanText.Text =
            "Pembayaran Diterima"

        lblTotalPendapatan.Text =
            "Rp " & nominal.ToString("N0", idCulture)

        AturLayoutSemuaTab()

    End Sub

    ' ==========================================
    ' 13. LAPORAN PEMBAYARAN
    ' ==========================================

    Private Sub LoadPaymentReport()

        Dim pars = ParameterTanggal(
            ComboBox4,
            DateTimePicker4,
            DateTimePicker3
        )

        Dim sql As String =
            "SELECT " &
            "CONCAT('PAY-',LPAD(p.payment_id,3,'0')) " &
            "AS `ID Pembayaran`, " &
            "o.order_no AS `No Pesanan`, " &
            "c.customer_name AS `Pelanggan`, " &
            "p.payment_date AS `Tanggal Bayar`, " &
            "p.amount AS `Nominal`, " &
            "p.payment_method AS `Metode`, " &
            "u.full_name AS `Dicatat Oleh` " &
            "FROM payments p " &
            "JOIN orders o ON o.order_id = p.order_id " &
            "JOIN customers c " &
            "ON c.customer_id = o.customer_id " &
            "JOIN users u " &
            "ON u.user_id = p.recorded_by " &
            "WHERE p.payment_date >= @from " &
            "AND p.payment_date < @to "

        If ComboBox3.Text <> "Semua" Then

            sql &= "AND p.payment_method = @metode "

            pars.Add(
                "@metode",
                ComboBox3.Text
            )

        End If

        sql &= "ORDER BY p.payment_date DESC"

        dgvLaporanPembayaran.DataSource =
            GetTable(sql, pars)

        ' Semua kolom punya lebar yang cukup
        With dgvLaporanPembayaran

            .AutoSizeColumnsMode =
        DataGridViewAutoSizeColumnsMode.None

            .ScrollBars = ScrollBars.Both

            For Each kolom As DataGridViewColumn In .Columns
                kolom.AutoSizeMode =
            DataGridViewAutoSizeColumnMode.None

                kolom.Width = 130
                kolom.MinimumWidth = 90
            Next

        End With


        Dim sqlTotal As String =
            "SELECT COALESCE(SUM(p.amount),0) AS total " &
            "FROM payments p " &
            "WHERE p.payment_date >= @from " &
            "AND p.payment_date < @to "

        If ComboBox3.Text <> "Semua" Then

            sqlTotal &=
                "AND p.payment_method = @metode "

        End If

        Dim hasil As DataTable =
            GetTable(sqlTotal, pars)

        Dim nominal As Decimal =
            CDec(hasil.Rows(0)("total"))

        Guna2HtmlLabel22.Text =
            "Total Pembayaran"

        lblLaporanPembayaran.Text =
            "Rp " & nominal.ToString("N0", idCulture)

        AturLayoutSemuaTab()

    End Sub

    ' ==========================================
    ' 14. LAPORAN DELIVERY
    ' ==========================================

    Private Sub LoadDeliveryReport()

        Dim pars = ParameterTanggal(
            ComboBox6,
            DateTimePicker6,
            DateTimePicker5
        )

        Dim sql As String =
            "SELECT " &
            "CONCAT('DEL-',LPAD(d.task_id,4,'0')) " &
            "AS `ID Tugas`, " &
            "o.order_no AS `No Pesanan`, " &
            "d.task_type AS `Jenis Tugas`, " &
            "COALESCE(u.full_name,'Belum Ditugaskan') " &
            "AS `Kurir`, " &
            "d.schedule_at AS `Jadwal`, " &
            "d.address AS `Alamat`, " &
            "d.task_status AS `Status` " &
            "FROM delivery_tasks d " &
            "JOIN orders o " &
            "ON o.order_id = d.order_id " &
            "LEFT JOIN users u " &
            "ON u.user_id = d.assigned_to " &
            "WHERE d.schedule_at >= @from " &
            "AND d.schedule_at < @to "

        If ComboBox5.Text <> "Semua" Then

            sql &= "AND d.task_status = @status "

            pars.Add(
                "@status",
                ComboBox5.Text
            )

        End If

        sql &= "ORDER BY d.schedule_at DESC"

        dgvLaporanAntarJemput.DataSource =
            GetTable(sql, pars)

        Dim jumlah As Integer =
            dgvLaporanAntarJemput.Rows.Count

        Guna2HtmlLabel28.Text =
            "Total Tugas"

        lblTotalAntarJemput.Text =
            jumlah.ToString()

        AturLayoutSemuaTab()

    End Sub

    ' ==========================================
    ' 15. LAPORAN LAYANAN
    ' ==========================================

    Private Sub LoadServiceReport()

        Dim pars = ParameterTanggal(
            ComboBox8,
            DateTimePicker8,
            DateTimePicker7
        )

        Dim sql As String =
            "SELECT " &
            "d.service_name_snapshot AS `Layanan`, " &
            "d.pricing_type_snapshot AS `Jenis`, " &
            "COUNT(DISTINCT d.order_id) " &
            "AS `Jumlah Pesanan`, " &
            "SUM(d.quantity) AS `Total Kuantitas`, " &
            "SUM(d.subtotal) AS `Nilai Layanan` " &
            "FROM order_details d " &
            "JOIN orders o " &
            "ON o.order_id = d.order_id " &
            "WHERE o.order_date >= @from " &
            "AND o.order_date < @to "

        If ComboBox7.Text <> "Semua" Then

            sql &=
                "AND d.pricing_type_snapshot = @jenis "

            pars.Add(
                "@jenis",
                ComboBox7.Text
            )

        End If

        sql &=
            "GROUP BY d.service_name_snapshot, " &
            "d.pricing_type_snapshot " &
            "ORDER BY SUM(d.subtotal) DESC"

        dgvLaporanLayanan.DataSource =
            GetTable(sql, pars)

        Dim sqlTotal As String =
            "SELECT COALESCE(SUM(d.subtotal),0) AS total " &
            "FROM order_details d " &
            "JOIN orders o ON o.order_id = d.order_id " &
            "WHERE o.order_date >= @from " &
            "AND o.order_date < @to "

        If ComboBox7.Text <> "Semua" Then

            sqlTotal &=
                "AND d.pricing_type_snapshot = @jenis "

        End If

        Dim hasil As DataTable =
            GetTable(sqlTotal, pars)

        Dim nominal As Decimal =
            CDec(hasil.Rows(0)("total"))

        Guna2HtmlLabel34.Text =
            "Total Nilai Layanan"

        Guna2HtmlLabel33.Text =
            "Rp " & nominal.ToString("N0", idCulture)

        AturLayoutSemuaTab()

    End Sub

    ' ==========================================
    ' 16. TABEL DAN JUDUL AKTIF
    ' ==========================================

    Private Function TabelAktif() As DataGridView

        Select Case TabLaporan.SelectedIndex

            Case 0
                Return dgvLaporanPesanan

            Case 1
                Return dgvLaporanPembayaran

            Case 2
                Return dgvLaporanAntarJemput

            Case Else
                Return dgvLaporanLayanan

        End Select

    End Function

    Private Function NamaLaporanAktif() As String

        Select Case TabLaporan.SelectedIndex

            Case 0
                Return "Pesanan"

            Case 1
                Return "Pembayaran"

            Case 2
                Return "Delivery"

            Case Else
                Return "Layanan"

        End Select

    End Function

    ' ==========================================
    ' 17. CETAK LAPORAN
    ' ==========================================

    Private Sub TombolCetak_Click(
        sender As Object,
        e As EventArgs
    )

        Dim tabel As DataGridView = TabelAktif()

        If tabel.Rows.Count = 0 Then

            MessageBox.Show(
                "Tidak ada data laporan untuk dicetak.",
                "Cetak Laporan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            Return

        End If

        Try

            printRowIndex = 0

            printDoc.DocumentName =
                "Delica Laundry - Laporan " &
                NamaLaporanAktif()

            printDoc.DefaultPageSettings.Landscape = True

            printPreview.Document = printDoc

            printPreview.WindowState =
                FormWindowState.Maximized

            printPreview.ShowDialog(Me)

        Catch ex As Exception

            MessageBox.Show(
                "Gagal mencetak laporan: " & ex.Message,
                "Cetak Laporan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 18. HALAMAN CETAK
    ' ==========================================

    Private Sub CetakHalaman(
        sender As Object,
        e As PrintPageEventArgs
    )

        Dim tabel As DataGridView = TabelAktif()

        Dim kolom As List(Of DataGridViewColumn) =
            tabel.Columns.
                Cast(Of DataGridViewColumn)().
                Where(Function(c) c.Visible).
                ToList()

        If kolom.Count = 0 Then

            e.HasMorePages = False
            Return

        End If

        Dim g As Graphics = e.Graphics

        Dim xAwal As Integer = e.MarginBounds.Left
        Dim y As Integer = e.MarginBounds.Top

        Dim lebarCetak As Integer =
            e.MarginBounds.Width

        Dim lebarKolom As Integer =
            Math.Max(1, lebarCetak \ kolom.Count)

        Using fontJudul As New Font(
            "Segoe UI", 16, FontStyle.Bold
        )

            Using fontHeader As New Font(
                "Segoe UI", 8, FontStyle.Bold
            )

                Using fontIsi As New Font(
                    "Segoe UI", 8, FontStyle.Regular
                )

                    g.DrawString(
                        "DELICA LAUNDRY SERVICES",
                        fontJudul,
                        Brushes.Black,
                        xAwal,
                        y
                    )

                    y += 38

                    g.DrawString(
                        "Laporan " & NamaLaporanAktif(),
                        fontHeader,
                        Brushes.Black,
                        xAwal,
                        y
                    )

                    y += 25

                    Dim filter = FilterAktif()

                    Dim periodeText As String =
                        "Periode: " & filter.Item1.Text

                    If filter.Item1.Text <> "Semua" Then

                        periodeText &=
                            " (" &
                            filter.Item3.Value.ToString("dd/MM/yyyy") &
                            " - " &
                            filter.Item4.Value.ToString("dd/MM/yyyy") &
                            ")"

                    End If

                    g.DrawString(
                        periodeText,
                        fontIsi,
                        Brushes.Black,
                        xAwal,
                        y
                    )

                    y += 30

                    ' CETAK HEADER TABEL
                    Dim x As Integer = xAwal

                    For Each c In kolom

                        Dim rect As New Rectangle(
                            x, y, lebarKolom, 38
                        )

                        g.DrawRectangle(Pens.Black, rect)

                        g.DrawString(
                            c.HeaderText,
                            fontHeader,
                            Brushes.Black,
                            New RectangleF(
                                x + 3, y + 3,
                                lebarKolom - 6, 33
                            )
                        )

                        x += lebarKolom

                    Next

                    y += 38

                    ' CETAK BARIS DATA
                    While printRowIndex < tabel.Rows.Count

                        Dim baris As DataGridViewRow =
                            tabel.Rows(printRowIndex)

                        If baris.IsNewRow Then
                            printRowIndex += 1
                            Continue While
                        End If

                        x = xAwal

                        For Each c In kolom

                            Dim nilai As String =
                                Convert.ToString(
                                    baris.Cells(c.Index).FormattedValue
                                )

                            Dim rect As New Rectangle(
                                x, y, lebarKolom, 38
                            )

                            g.DrawRectangle(Pens.Gray, rect)

                            g.DrawString(
                                nilai,
                                fontIsi,
                                Brushes.Black,
                                New RectangleF(
                                    x + 3, y + 3,
                                    lebarKolom - 6, 33
                                )
                            )

                            x += lebarKolom

                        Next

                        y += 38
                        printRowIndex += 1

                        If y + 45 > e.MarginBounds.Bottom Then

                            e.HasMorePages = True
                            Return

                        End If

                    End While

                    e.HasMorePages = False

                End Using

            End Using

        End Using

    End Sub



    Private Sub RapikanSidebar()

        pnlSidebar.SuspendLayout()

        Try
            ' Lebar sidebar tetap
            pnlSidebar.Width = 200

            ' Logo tidak terlalu besar
            Guna2ImageButton1.SetBounds(15, 5, 170, 105)
            Guna2ImageButton1.ImageSize = New Size(105, 95)

            ' Tinggi tombol dan jarak dibuat lebih ringkas
            Dim tinggiTombol As Integer = 32
            Dim jarak As Integer = 3
            Dim posisiY As Integer = 105

            Dim daftarMenu As Control() = {
                Guna2Button1,
                btnMasterCustomer,
                btnMasterService,
                btnMasterUser,
                Guna2Button5,
                Guna2Button6,
                btnAntarJemput,
                Guna2Button7
            }

            For Each menu As Control In daftarMenu

                menu.SetBounds(
                    8,
                    posisiY,
                    pnlSidebar.ClientSize.Width - 16,
                    tinggiTombol
                )

                posisiY += tinggiTombol + jarak

            Next

            ' Logout selalu berada di bawah menu terakhir
            ' dan tetap di dalam batas sidebar
            Dim tinggiLogout As Integer = 40
            Dim posisiLogout As Integer =
                Math.Min(
                    pnlSidebar.ClientSize.Height - tinggiLogout - 12,
                    posisiY + 12
                )

            Guna2TileButton1.SetBounds(
                12,
                posisiLogout,
                pnlSidebar.ClientSize.Width - 24,
                tinggiLogout
            )

        Finally
            pnlSidebar.ResumeLayout()
        End Try

    End Sub

    Private Sub RapikanSemuaTombolCetak()

        Dim tombolCetak As Control() = {
        btnCetakLaporan,
        Guna2GradientButton5,
        Guna2GradientButton8,
        Guna2GradientButton11
    }

        For Each tombol As Control In tombolCetak

            ' Pertahankan posisi vertikal dari Designer
            Dim posisiY As Integer = tombol.Top

            ' Ukuran seragam untuk semua tab
            tombol.Anchor =
            AnchorStyles.Top Or AnchorStyles.Left

            tombol.SetBounds(
            12,
            posisiY,
            180,
            40
        )

            ' Hindari tertutup oleh kontrol lain
            tombol.BringToFront()

        Next

    End Sub
    Private dgvYangDicetak As DataGridView
    Private judulLaporanCetak As String = ""

    Private Sub BukaPreviewCetak(
        dgv As DataGridView,
        judul As String
    )

        If dgv Is Nothing OrElse dgv.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk dicetak.")
            Return
        End If

        dgvYangDicetak = dgv
        judulLaporanCetak = judul
        printRowIndex = 0

        printDoc.DefaultPageSettings.Landscape = True
        printPreview.Document = printDoc
        printPreview.WindowState = FormWindowState.Maximized

        printPreview.ShowDialog(Me)

    End Sub

    Private Sub CetakPesanan_Click(
    sender As Object,
    e As EventArgs
) Handles btnCetakLaporan.Click

        BukaPreviewCetak(dgvLaporanPesanan, "Laporan Pesanan")

    End Sub

    Private Sub CetakPembayaran_Click(
        sender As Object,
        e As EventArgs
    ) Handles Guna2GradientButton5.Click

        BukaPreviewCetak(dgvLaporanPembayaran, "Laporan Pembayaran")

    End Sub

    Private Sub CetakDelivery_Click(
        sender As Object,
        e As EventArgs
    ) Handles Guna2GradientButton8.Click

        BukaPreviewCetak(dgvLaporanAntarJemput, "Laporan Antar-Jemput")

    End Sub

    Private Sub CetakLayanan_Click(
        sender As Object,
        e As EventArgs
    ) Handles Guna2GradientButton11.Click

        BukaPreviewCetak(dgvLaporanLayanan, "Laporan Layanan")

    End Sub


    ' ==========================================
    ' NAVIGASI SIDEBAR FORM LAPORAN
    ' ==========================================

    ' DASHBOARD
    Private Sub Guna2Button1_Click(
    sender As Object,
    e As EventArgs
) Handles Guna2Button1.Click

        PindahForm(Me, FrmMain)

    End Sub


    ' PESANAN PELANGGAN
    Private Sub btnMasterCustomer_Click(
    sender As Object,
    e As EventArgs
) Handles btnMasterCustomer.Click

        PindahForm(Me, FrmCustomer)

    End Sub


    ' MASTER LAYANAN
    Private Sub btnMasterService_Click(
    sender As Object,
    e As EventArgs
) Handles btnMasterService.Click

        If Sesi.UserRole <> "Owner" AndAlso
       Sesi.UserRole <> "Staff Laundry" AndAlso
       Sesi.UserRole <> "Staff Antar-Jemput" Then

            MessageBox.Show(
            "Anda tidak memiliki akses ke Master Layanan.",
            "Akses Ditolak",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )

            Return

        End If

        PindahForm(Me, FrmServices)

    End Sub


    ' MASTER PENGGUNA
    Private Sub btnMasterUser_Click(
    sender As Object,
    e As EventArgs
) Handles btnMasterUser.Click

        If Sesi.UserRole <> "Owner" Then
            MessageBox.Show(
            "Hanya Owner yang dapat mengakses Master Pengguna.",
            "Akses Ditolak",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )
            Return
        End If

        PindahForm(Me, FrmUser)

    End Sub


    ' TRANSAKSI PESANAN
    Private Sub Guna2Button5_Click(
    sender As Object,
    e As EventArgs
) Handles Guna2Button5.Click

        PindahForm(Me, FrmOrder)

    End Sub


    ' PEMBAYARAN
    Private Sub Guna2Button6_Click(
    sender As Object,
    e As EventArgs
) Handles Guna2Button6.Click

        PindahForm(Me, FrmPayment)

    End Sub


    ' LAPORAN
    Private Sub Guna2Button7_Click(
    sender As Object,
    e As EventArgs
) Handles Guna2Button7.Click

        ' Sudah berada di halaman Laporan
        TabLaporan.SelectedTab = tabPesanan

    End Sub


    ' LOGOUT
    Private Sub Guna2TileButton1_Click(
    sender As Object,
    e As EventArgs
) Handles Guna2TileButton1.Click

        Dim hasil As DialogResult = MessageBox.Show(
        "Apakah Anda yakin ingin logout?",
        "Konfirmasi Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If hasil = DialogResult.Yes Then

            PindahForm(Me, FrmLogin)

        End If

    End Sub

End Class