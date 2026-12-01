
Imports System.Windows.Forms
Imports System.Drawing

Module NavigasiForm


    Public Sub PindahForm(formAsal As Form, formTujuan As Form)

        If formAsal Is Nothing OrElse formTujuan Is Nothing Then Return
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

        ' Sembunyikan halaman yang ditinggalkan
        formAsal.Hide()

        ' Jika Dashboard masih terbuka, sembunyikan juga
        If formTujuan IsNot FrmMain Then
            If FrmMain.Visible Then
                FrmMain.Hide()
            End If
        End If

        ' Tampilkan hanya form tujuan
        formTujuan.Show()

        If kondisi = FormWindowState.Maximized Then
            formTujuan.WindowState = FormWindowState.Maximized
        End If

        formTujuan.Activate()

    End Sub
End Module