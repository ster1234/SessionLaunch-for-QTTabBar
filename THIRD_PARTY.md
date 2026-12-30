# 外部ソフトウェアと権利関係

- [Windows 11](https://www.microsoft.com/useterms) のシェルと COM を使用します。公開 API の [ILCreateFromPathW](https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/nf-shlobj_core-ilcreatefrompathw) と [SHGetPathFromIDListW](https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/nf-shlobj_core-shgetpathfromidlistw) に加え、未文書化の IExplorerHost に依存します。[Microsoft の互換性に関する注意](https://learn.microsoft.com/en-us/windows/compatibility/undocumented-apis)を参照してください。
- [.NET Framework](https://learn.microsoft.com/en-us/dotnet/framework/install/versions-and-dependencies) のインストール済みコンパイラと標準ライブラリを使用します。
- [Quizo 版 QTTabBar](https://qttabbar-ja.wikidot.com/) は別途必要です。現在のユーザーの復元データを参照します。保存形式の互換性は保証されません。
- Windows のバイナリ、シンボル、アイコン、.NET の配布物、QTTabBar 本体、QTPluginLib、他のプラグインや改造ツールは同梱していません。Qt フレームワークも使用していません。製品名は互換性を説明するために使用しています。
- 各製品の権利と使用条件は各権利者に帰属します。同梱 LICENSE の対象は本プロジェクトの独自部分に限ります。
