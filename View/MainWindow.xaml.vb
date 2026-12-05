''  -*-  coding: utf-8-with-signature-unix;                 ''
''************************************************************************
''                                                                      ''
''                  ---   Kakeibo Ledger Project   ---                  ''
''                                                                      ''
''          Copyright (C), 2017-2026, Takahiro Itou                     ''
''          All Rights Reserved.                                        ''
''                                                                      ''
''          License: (See COPYING and LICENSE files)                    ''
''          GNU Affero General Public License (AGPL) version 3,         ''
''          or (at your option) any later version.                      ''
''                                                                      ''
''************************************************************************

Imports System
Imports System.Windows
Imports System.Windows.Media.Imaging


Namespace  Global.KakeiboView


Public Class MainWindow


Public Sub New()
''--------------------------------------------------------------------
''    コンストラクタ
''--------------------------------------------------------------------
    InitializeComponent()
End Sub


Private Sub MainWindow_Loaded(ByVal sender As Object, e As RoutedEventArgs) _
    Handles Me.Loaded
''--------------------------------------------------------------------
''    ウィンドウのロードイベント
''--------------------------------------------------------------------
Dim customIcon As String

    customIcon  = System.IO.Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "Resources", "MainWindow.ico")

    If System.IO.File.Exists(customIcon) Then
        Try
            Me.Icon = New BitmapImage(New Uri(customIcon, UriKind.Absolute))
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine(
                $"Failed custom icon: {ex.Message}")
        End Try
    End If

End Sub


End Class

End Namespace
