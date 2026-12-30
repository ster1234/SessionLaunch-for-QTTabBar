# SessionLaunch for QTTabBar

Windows 11 で通常のエクスプローラーから QTTabBar が表示されない環境向けの、実験的な非公式ランチャーです。従来型のウィンドウを直接開き、前回選んでいたフォルダーを最初の表示先に指定します。コントロール パネルを開く操作は不要です。

**対象は特定の Windows 11 x64 環境に限定されます。** Windows の未文書化インターフェースと QTTabBar の内部保存形式に依存します。確認した ExplorerFrame.dll とハッシュが異なるときは起動処理を中止します。同じバージョン番号でも動作を保証できません。

> **個人用に開発した実験的なツールです。** 作者が自分の環境で QTTabBar を使うために作成し、同じ問題に遭遇した方の参考になればと考えて現状のまま公開しています。継続的な保守、Windows Update への追従、不具合の修正、個別環境のサポートや問い合わせへの回答は保証しません。

## ダウンロード

[SessionLaunch-x64-RC.zip](https://github.com/ster1234/SessionLaunch-for-QTTabBar/releases/download/v1.0.0-rc.1/SessionLaunch-x64-RC.zip) · [SHA256SUMS.txt](https://github.com/ster1234/SessionLaunch-for-QTTabBar/releases/download/v1.0.0-rc.1/SHA256SUMS.txt) · [リリース情報](https://github.com/ster1234/SessionLaunch-for-QTTabBar/releases/tag/v1.0.0-rc.1)

ZIP に未署名の SessionLaunch.exe と文書を同梱しています。下記の「前提と確認」で対応環境を確かめ、ダウンロードしたフォルダーで次のコマンドを実行してください。ハッシュが一致したら ZIP を展開し、「ビルドと試用」の手順 1、3、4 に沿ってお試しください。

    Get-FileHash .\SessionLaunch-x64-RC.zip -Algorithm SHA256

ZIP の SHA-256

    E05BA37C93289A5C53E4B3BA1FD6914599E12A7AA72E13A8675958E7FEDA9B79

商用利用・企業内利用のご相談は [Issues](https://github.com/ster1234/SessionLaunch-for-QTTabBar/issues) で一次受付します。公開の場なので個人情報や機密情報は書き込まないでください。

## 既知の問題　以前のタブが開くことがあります

**最後に閉じたタブの構成と選択位置が復元されず、それ以前に開いていたフォルダーが表示される可能性があります。** QTTabBar の設定を初期化して再インポートした後、2枚で閉じたのに以前の7枚が開いた例が1件あります。起動前から保存内容は7枚のままでした。再試験では再現せず、初期化や再インポートが原因かどうかは分かっていません。

設定変更や試用の前に、必要なフォルダーの順序と選択位置を手元に控えてください。意図しないフォルダーが表示される場合があるので、初回の確認は画面共有を止めて行ってください。古いタブが開いた場合は、控えをもとにタブを開き直し、最後のウィンドウを閉じて再度確認してください。これは復旧の手順で、再発を防ぐものではありません。[検証記録](docs/TESTING.md)も参照してください。

## 何を復元するか

- QTTabBar が前回のタブ一覧と順序を復元します。ランチャーは保存された選択先を読み、最初に開く場所を決めます。
- 同じパスでもシェル上の経路が異なることがあるため、保存された項目識別子（PIDL）を使用します。デスクトップ配下のフォルダーが先頭にも開く症状への対策です。
- 選択先が使えないときは保存済みの先頭を試し、それも使えなければユーザーフォルダーを指定します。対象は固定ドライブと読み取り可能な光学ドライブ上のフォルダーです。
- 起動要求を渡したら終了します。標準のエクスプローラー、Win＋E、既定の関連付けは変更しません。左欄の中クリック制御や PinTabs は含みません。

## 前提と確認

日本語 Windows 11 Pro x64、OS ビルド 26300.10253、ExplorerFrame.dll 10.0.26100.10248、[Quizo 版 QTTabBar 2048 Beta 2](https://qttabbar-ja.wikidot.com/) の組み合わせを元にしています。QTTabBar は別途インストールして有効にします。

PowerShell で次を実行し、SHA-256 を照合します。

    Get-FileHash "$env:SystemRoot\System32\ExplorerFrame.dll" -Algorithm SHA256

    8DF139C05C2BA17EC093C2D66F60FD736599A61D05A19261E8E471F3F66FF40E

不一致の場合は使用を見合わせてください。ハッシュの書き換え、判定の削除、古い Windows DLL への置き換えは行わないでください。一致しても、ほかの Windows コンポーネントの変更や保存データの異常により失敗する場合があります。

## ビルドと試用

1. 作業を保存し、仮想マシンなど復元できる環境を用意します。Explorer が停止するおそれがあります。QTTabBar の設定を退避し、現在のタブ順と選択位置を控えます。
2. Windows の .NET Framework 4 系 x64 C# コンパイラを使い、ソースのルートで `build.cmd` を実行します。成功時の出力は `bin\SessionLaunch.exe` です。ビルド失敗時は過去の出力を使いません。
3. QTTabBar の Alt＋O → ウィンドウ → 全般で「新規ウィンドウでタブを復元する」「最初のウィンドウのときだけ復元する」を有効にします。設定ファイルの取り込みは不要です。
4. 手元のフォルダーを複数開き、先頭以外を選択して最後の QT ウィンドウを閉じます。通常ユーザーで実行し、[確認手順](docs/TESTING.md)に沿って表示を確認します。
5. 問題があれば使用を中止し、標準のエクスプローラーに戻します。追加したピンだけを外し、手順3で変更した設定を元に戻します。アンインストーラーやレジストリの編集は不要です。

## PinTabs との併用

開発時は [PinTabs 1.9](https://github.com/ster1234/PinTabs-for-QTTabBar) と併用する環境を想定していました。SessionLaunch は起動時の表示先を指定し、PinTabs は左のナビゲーション欄の中クリックを処理します。どちらも単独で使えます。起動経路やプラグインの組み合わせによって挙動が異なる可能性があります。問題が起きたら、同じ起動方法で PinTabs の有効・無効を切り替えて比較してください。

## 任意の設定　Win＋E で起動する

**SessionLaunch 自体は常駐せず、Win＋E の割り当ても変更しません。** 常駐ソフトを増やしたくない場合はこの節を飛ばし、EXE またはショートカットから起動してください。

以下は外部ツールの設定例です。今回の環境では Win＋E の置き換えを実機検証していません。先に ZIP を展開し、またはビルドを完了して、固定の場所に置いた `SessionLaunch.exe` が単独で動くことを確認してください。**どちらか一方だけ**を使用します。割り当て中は標準の Win＋E が使えなくなる場合があります。

### PowerToys の Keyboard Manager

1. [Microsoft の設定ガイド](https://learn.microsoft.com/ja-jp/windows/powertoys/keyboard-manager)を参照して Keyboard Manager を有効にし、ショートカットの再マップを追加します。
2. トリガーを Win＋E、アクションを「アプリを開く」にします。プログラムのパスには `SessionLaunch.exe` のフルパスを指定し、引数は空欄、実行権限は通常のまま保存します。
3. PowerToys を起動した状態で Win＋E を一度押し、目的のウィンドウが1つだけ開くか確認します。元に戻すには追加した割り当てを削除して保存します。

### AutoHotkey v2

[AutoHotkey v2 のホットキー](https://www.autohotkey.com/docs/v2/Hotkeys.htm)と [Run](https://www.autohotkey.com/docs/v2/lib/Run.htm) を使う例です。以下を `SessionLaunch-WinE.ahk` として EXE と同じフォルダーに保存し、通常権限で実行します。

```ahk
#Requires AutoHotkey v2.0
#SingleInstance Force
#e::{
    Run('"' A_ScriptDir '\SessionLaunch.exe"')
    KeyWait "e"
}
```

スクリプトの実行中だけ有効です。元に戻すには通知領域の該当スクリプトのアイコンを右クリックし、終了（Exit）を選びます。

Windows Update 後に起動できない場合や二重に開く場合は、まず割り当てを解除し、Win＋E で標準のエクスプローラーが開くことを確認してください。SessionLaunch が互換性チェックで停止しても、外部ツールの設定は自動で解除されません。

## 制限と利用条件

保存データは現在のユーザーのレジストリから読み取ります。ランチャー自体には設定の書き込み、独自ログ、外部送信の処理はありません。Windows や QTTabBar が履歴を更新することがあります。リンク先やシェル拡張によってネットワークへのアクセスが生じる可能性があります。信頼できない復元データを読み込ませないでください。

[利用条件](LICENSE)と[依存先・権利関係](THIRD_PARTY.md)を確認してください。個人の私的な非商用利用と非営利団体の非商用活動を対象とし、商用利用や企業内利用には事前の書面許諾が必要です。

Microsoft、Quizo、The Qt Company の公式製品ではありません。開発、検証、文書作成など、ほぼすべての工程で ChatGPT（Codex を含む）を利用しました。

## アイコン

青いフォルダーと起動矢印のオリジナルアイコンを使用しています。通常のビルドでは assets/SessionLaunch.ico をそのまま埋め込みます。描画用の C# ソースは assets/MakeIcon.cs です。再生成する場合は書き込み可能な別フォルダーで System.Drawing.dll を参照してコンパイルし、そこで実行します。
