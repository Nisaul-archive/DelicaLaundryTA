
Imports System.Windows.Forms
Imports System.Drawing

Module NavigasiForm

    Public Sub PindahForm(formAsal As Form, formTujuan As Form)

        ' Pastikan form tersedia
        If formAsal Is Nothing OrElse formTujuan Is Nothing Then Return

        ' Tidak perlu berpindah jika form sama
        If formAsal Is formTujuan Then Return

        ' Simpan ukuran dan posisi form asal
        Dim kondisi As FormWindowState = formAsal.WindowState

        Dim posisi As Rectangle =
            If(kondisi = FormWindowState.Normal,
               formAsal.Bounds,
               formAsal.RestoreBounds)

        ' Siapkan form tujuan
        formTujuan.StartPosition = FormStartPosition.Manual
        formTujuan.WindowState = FormWindowState.Normal
        formTujuan.Bounds = posisi

        ' Sembunyikan form asal
        formAsal.Hide()

        ' Tampilkan form tujuan
        If Not formTujuan.Visible Then
            formTujuan.Show()
        End If

        ' Kembalikan kondisi maximized jika sebelumnya maximized
        If kondisi = FormWindowState.Maximized Then
            formTujuan.WindowState = FormWindowState.Maximized
        End If

        ' Aktifkan form tujuan
        formTujuan.Activate()

    End Sub

End Module
