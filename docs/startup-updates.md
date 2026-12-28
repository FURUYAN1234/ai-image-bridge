# AI Image Bridge 0.4.5

## Automatic updates / 起動時の自動更新

Install v0.4.5 once with CLIP STUDIO PAINT closed. When PAINT initializes this plug-in, BridgeUpdate.exe checks the project's GitHub releases in the background. It accepts newer stable Windows x64 Compatibility SDK builds. Close PAINT normally to finish installation. The next session loads the new version. / 初回はクリスタを終了して v0.4.5 を導入します。以後はプラグインの読み込み時に GitHub で新版を確認します。対象は Windows x64 の互換SDK正式版です。作業を保存して普段どおりクリスタを終了すると更新を適用し、次の起動から使えます。

The updater checks the release SHA-256, file hashes, version and SDK identity. It does not send your artwork or API keys. Failed downloads leave the current version in place. / 更新時は配布ZIPのSHA-256と各ファイルのハッシュ、版、SDKを確認します。原稿やAPIキーを更新先に送りません。ダウンロードに失敗したときも現在の版を使えます。

Create an empty disable-auto-update.txt next to AIImageBridge.cpm to opt out. Remove it to resume. Check %LOCALAPPDATA%/AIImageBridge/startup-update.txt for status and the backups subfolder for prior files. / 停止したい場合は AIImageBridge.cpm の隣に空の disable-auto-update.txt を作り、再開時は取り除いてください。確認結果は %LOCALAPPDATA%/AIImageBridge/startup-update.txt に、旧版は同じ場所の backups に残ります。

## Update lifecycle / 更新処理の流れ

The module initialization callback starts one independent process. The host never waits for the network. The helper checks a fixed repository, bounds downloads and unpacked size, and rejects unexpected archive paths. Before replacement it waits for all PAINT processes to exit, verifies both copies and saves managed files. If a replacement fails, it restores the files it changed in reverse order. The diagnostics log is outside the replacement set.

モジュール初期化時に更新処理を別プロセスで起動するため、クリスタは通信の終了を待ちません。取得先を固定し、ダウンロード量と展開後の容量を制限します。クリスタの終了後に導入済みファイルと新版を照合し、管理対象だけを退避します。途中でファイルを置換できなければ、変更済みファイルを逆順に戻します。診断ログは置換の対象外です。

The release account and GitHub infrastructure remain trusted. The digest guards against corruption and is not an independent publisher signature. / ハッシュは破損の検出に使います。配布元のアカウントとGitHubを信頼する仕組みで、独立した発行者署名による検証は行いません。
