# AI Image Bridge 0.4.5

Gemini Nano Banana 3 is selected from the available model list and uses the Interactions API for generation and editing. / 利用可能なモデルからGemini Nano Banana 3を選び、Interactions APIで生成と編集を行えます。

![AI Image Bridge](docs/assets/cover.png)

Edit the current CLIP STUDIO PAINT raster layer with OpenAI or Gemini image APIs. Add a person, replace an object, or remove something and reconstruct the background, using a short instruction and an optional rough position hint. / CLIP STUDIO PAINTの現在のラスターレイヤーを、OpenAIまたはGeminiの画像APIで編集します。短い文章と必要に応じた位置の目安で、人物の追加、小物の置き換え、対象の消去と背景補完ができます。

No local GPU model, Python, or ComfyUI is required. Bring your own API key with paid image API access. / ローカルGPUモデル、Python、ComfyUIは不要です。画像APIを利用できるご自身のAPIキーと、API利用料金が必要です。

Click an image button to open the download or guide. / 画像ボタンをクリックすると、ダウンロードや案内を開きます。

[![Windows x64 配布用ZIPをダウンロード（v0.4.5） / Download Windows x64 ZIP (v0.4.5) — AI Image Bridge](docs/assets/download-button.png)](https://github.com/FURUYAN1234/ai-image-bridge/releases/download/v0.4.5/AI-Image-Bridge-0.4.5-Windows-x64.zip)

[Download Windows x64 ZIP (v0.4.5) / Windows x64 配布用ZIP（v0.4.5）](https://github.com/FURUYAN1234/ai-image-bridge/releases/download/v0.4.5/AI-Image-Bridge-0.4.5-Windows-x64.zip) · [GitHub repository / 配布元（GitHubトップ）](https://github.com/FURUYAN1234/ai-image-bridge) · [Source ZIP for developers / 開発者向けソースZIP](https://github.com/FURUYAN1234/ai-image-bridge/archive/refs/heads/main.zip)

**Distribution format / 配布形式について:** AI Image Bridge is a CLIP STUDIO PAINT plug-in distributed as a Windows x64 ZIP (`AI-Image-Bridge-0.4.5-Windows-x64.zip`, SHA-256: `ebec3eb9639429b93f224ff6c3eddf67a9c06f264cd7c7ea7f1a595f298e82d5`). There is no standalone `.exe` app download. Extract all files and run `Install.cmd` with CLIP STUDIO PAINT closed. **Do not run `BridgeUpdate.exe` directly** — it is an internal helper EXE invoked by the plug-in for startup update checks. / AI Image Bridge は Windows x64 用のクリスタ向けプラグインを ZIP で配布しており、単体 EXE 配布はありません。ZIP をすべて展開し、クリスタを終了してから `Install.cmd` を実行します。同梱の **`BridgeUpdate.exe` はプラグインの自動更新用補助EXEのため、直接起動して使わないでください。**

[![note記事を読む / Read the note article — AI Image Bridge — Features & examples / 特徴・作例・始め方](docs/assets/note-article-button.png)](https://note.com/happy_duck780/n/n6747a089fce7)

## Videos / 紹介・操作動画

### Introduction — 98 seconds / 紹介編 — 98秒

[![Watch the introduction / 紹介動画を見る](https://i.ytimg.com/vi/opLicBGC1ec/hqdefault.jpg)](https://youtu.be/opLicBGC1ec)

See examples of adding, replacing, and removing subjects in CLIP STUDIO PAINT. Click the thumbnail to watch on YouTube. / クリスタで人物や小物を追加・置き換え・消去する作例を紹介します。画像をクリックするとYouTubeで再生できます。

### How to use — 89 seconds / 操作編 — 89秒

[![Watch the usage guide / 操作動画を見る](https://i.ytimg.com/vi/4huidCzYocA/hqdefault.jpg)](https://youtu.be/4huidCzYocA)

Follow installation, opening the plugin, API setup, replacement instructions, result review, Apply, and PNG export. The candidate image is a previously published generation example. / 導入、プラグインの開き方、API接続、置き換えの指示、結果の確認、適用・PNG保存までを解説します。候補画像には公開済みの生成作例を使用しています。

Both videos are made with Narrated Video Maker, using Japanese AI narration and AI-generated background music. / 2本ともナレーション動画メーカーで制作し、日本語のAI音声とAI生成BGMを使用しています。

[Watch inside the note article / noteの記事内で再生する](https://note.com/happy_duck780/n/n6747a089fce7)

## Overview / できること

![Editing workflow / 編集の流れ](docs/assets/workflow.png)

<details>
<summary>Maintainable Mermaid source / 更新用Mermaid</summary>

```mermaid
flowchart TD
A["Current color raster layer / 現在のカラーラスターレイヤー"]
B["Optional position hint / 必要なら位置の目安を指定"]
C["Add / Replace / Remove + instruction / 追加・置き換え・消去を選び、指示を書く"]
D["Generate with OpenAI or Gemini / OpenAI または Gemini で生成"]
E["Inspect the complete result / 結果全体を確認する"]
F["Apply the accepted candidate / 採用する候補を適用"]
G["Host Ctrl+Z can undo the edit / クリスタの Ctrl+Z で取り消せる"]
X["On error: stop and inspect the message / エラー時は停止し、内容を確認"]
A --> B
B --> C
C --> D
D -->|Success / 成功| E
E -->|Accept / 採用| F
F --> G
D -->|Error / エラー| X
```

</details>

| Feature / 機能 | Behavior / 動作 |
| --- | --- |
| Add / 追加 | Add the requested subject while asking the model to preserve existing subjects. / 既存の人物などを保つよう指示して、対象を追加します。 |
| Replace / 置き換え | Replace the indicated subject without retaining a duplicate. / 指定した対象を、重複させず別の対象に置き換えます。 |
| Remove / 消去 | Remove the subject and its shadow and reconstruct the surrounding scene. / 対象と影を消し、周囲の背景を補完します。 |
| Rough position / 位置の目安 | Click or draw an open stroke on the source preview. The hint need not trace a silhouette. / 元画像をクリックするか線でなぞります。輪郭を正確に囲む必要はありません。 |
| Reference image / 見本画像 | Attach one image for appearance, clothes, props, or style. / 外見、服装、小物、画風の見本を1枚添えられます。 |
| Candidate editing / 候補からの編集 | Continue from the shown result or restart from the original layer. / 表示中の候補から続けるか、元レイヤーから編集できます。 |
| Undo and Redo / 取り消しとやり直し | Browse retained candidates locally, including the original image, without another API call. / 元画像を含め、保持した候補を追加のAPI呼び出しなしで戻せます。 |
| Japanese and English / 日本語と英語 | Switch the plugin interface language. Host compatibility is tested separately. / プラグイン画面の言語を切り替えます。ホスト側の対応状況は別に確認します。 |

The model receives the whole layer. The pink hint indicates an approximate position; it is not a crop or a boundary that forces a body into a narrow shape. Review the whole result because the background and other subjects may also change. / AIにはレイヤー全体を送ります。ピンクの表示は位置の目安で、切り抜き範囲や身体を押し込める枠ではありません。指定外の背景や人物が変わる場合もあるため、結果全体を確認してください。

## Download and editions / 入手先と版

| Edition / 版 | Download or route / 入手先と経路 | Status / 状況 |
| --- | --- | --- |
| Compatibility SDK build / 互換SDK版 | [Windows x64 ZIP (v0.4.5) / Windows x64 配布用ZIP（v0.4.5）](https://github.com/FURUYAN1234/ai-image-bridge/releases/download/v0.4.5/AI-Image-Bridge-0.4.5-Windows-x64.zip) · [GitHub repository / 配布元（GitHubトップ）](https://github.com/FURUYAN1234/ai-image-bridge) · [v0.4.5 release notes / v0.4.5 更新履歴](https://github.com/FURUYAN1234/ai-image-bridge/blob/v0.4.5/docs/releases/v0.4.5.md) · [Source ZIP / 開発者向けソースZIP](https://github.com/FURUYAN1234/ai-image-bridge/archive/refs/heads/main.zip) | Public distribution edition (ZIP only, no standalone EXE) / 一般配布用の非公式SDK版（ZIP配布のみ・単体EXEなし） |

The Windows release uses the independently published SDPlugin compatibility interface. Install.cmd validates the release manifest and the Compatibility SDK identity embedded in the plug-in. / Windows版は公開されているSDPlugin互換インターフェースを使います。Install.cmdは配布マニフェストとプラグイン本体の互換SDK識別情報を確認します。

The earlier v0.4.0 submission to the CLIP STUDIO plug-in store was declined. / 以前のv0.4.0はCLIP STUDIOのプラグインストアで公開見送りとなりました。

## Requirements / 必要な環境

| Item / 項目 | Requirement or verified scope / 条件と確認範囲 |
| --- | --- |
| Host / ホスト | Windows x64 and CLIP STUDIO PAINT EX; prior editing verification used EX 4.1.4. / Windows x64とCLIP STUDIO PAINT EX。従来の編集検証はEX 4.1.4で実施。 |
| Other editions / その他の版 | PRO, other operating systems, and English-language host plugin loading are unverified. / PRO版、他OS、英語版ホストでのプラグイン読み込みは未確認。 |
| API account / APIアカウント | OpenAI or Gemini API key with access to image models and sufficient API balance or billing. / 画像モデルを利用でき、残高または課金設定のあるOpenAIまたはGemini APIキー。 |
| Network / 通信 | HTTPS access to the selected provider. / 選択した提供元へのHTTPS接続。 |
| Layer / レイヤー | Current color raster layer; duplicate it first to retain the original. / 現在のカラーラスターレイヤー。元を残す場合は先に複製。 |

A ChatGPT subscription does not include OpenAI API usage. API requests can incur charges even if the result is not applied. / ChatGPTの月額契約とOpenAI API料金は別です。結果を適用しない場合も、API処理には料金がかかります。

## Install, update, and remove / 導入・更新・削除


1. Save open work and exit CLIP STUDIO PAINT. / 作業を保存し、CLIP STUDIO PAINTを終了します。
2. [Download the Windows ZIP / Windows用ZIPをダウンロード](https://github.com/FURUYAN1234/ai-image-bridge/releases/download/v0.4.5/AI-Image-Bridge-0.4.5-Windows-x64.zip). Right-click and choose **Extract All**. No build is required. / ZIPを右クリックし「すべて展開」を選びます。ビルドは不要です。
3. In the extracted folder, double-click `Install.cmd` and follow its prompts. Keep the included license files with the plugin. **Do not double-click `BridgeUpdate.exe` directly** — it is an internal updater helper started automatically by the plug-in. / 展開したフォルダー内の `Install.cmd` をダブルクリックして案内に従います。ライセンスファイルも一緒に保持してください。同梱の **`BridgeUpdate.exe` はプラグイン側が自動更新に使う補助EXEのため、直接実行しないでください。**
4. Windows may warn again after an update. Check the source and ZIP checksum. If a threat is detected or you are unsure, stop. Keep security protections on. / 初回に許可しても、更新後などにWindowsの警告が再び表示されることがあります。配布元とZIPの照合値を確認し、脅威が検出された場合や判断に迷う場合は実行を中止してください。保護機能を無効にしたり、除外設定を追加したりしないでください。 Follow your organization’s script policies. / スクリプトの実行が制限されている場合は組織の規定に従ってください。
5. Start CLIP STUDIO PAINT and open `Filter → AI Image Bridge (Compatibility SDK) → AI image editor...`. / CLIP STUDIO PAINTを起動し、`フィルター → AI Image Bridge (Compatibility SDK) → AI画像編集...`を開きます。
6. Enter an API key and use the model-retrieval button. Confirm that image models appear before generating. / APIキーを入力してモデル取得ボタンを押し、画像モデルが表示されてから生成します。

## Automatic updates / 起動時の自動更新

Install v0.4.5 once with CLIP STUDIO PAINT closed. When PAINT initializes this plug-in, BridgeUpdate.exe checks the project's GitHub releases in the background. It accepts newer stable Windows x64 Compatibility SDK builds. Close PAINT normally to finish installation. The next session loads the new version. / 初回はクリスタを終了して v0.4.5 を導入します。以後はプラグインの読み込み時に GitHub で新版を確認します。対象は Windows x64 の互換SDK正式版です。作業を保存して普段どおりクリスタを終了すると更新を適用し、次の起動から使えます。

The updater checks the release SHA-256, file hashes, version and SDK identity. It does not send your artwork or API keys. Failed downloads leave the current version in place. / 更新時は配布ZIPのSHA-256と各ファイルのハッシュ、版、SDKを確認します。原稿やAPIキーを更新先に送りません。ダウンロードに失敗したときも現在の版を使えます。

Create an empty disable-auto-update.txt next to AIImageBridge.cpm to opt out. Remove it to resume. Check %LOCALAPPDATA%/AIImageBridge/startup-update.txt for status and the backups subfolder for prior files. / 停止したい場合は AIImageBridge.cpm の隣に空の disable-auto-update.txt を作り、再開時は取り除いてください。確認結果は %LOCALAPPDATA%/AIImageBridge/startup-update.txt に、旧版は同じ場所の backups に残ります。

For manual updates, save your work and exit CLIP STUDIO PAINT. Download and extract the latest Windows release ZIP (`AI-Image-Bridge-0.4.5-Windows-x64.zip` for v0.4.5), then run its `Install.cmd` (or rebuild from source if you build locally). Do not run `BridgeUpdate.exe` directly. It replaces the installed files for the same SDK edition without a separate uninstall. Re-enter your API key after restarting. / 手動更新前に作業を保存し、CLIP STUDIO PAINTを終了してください。最新の Windows 配布用ZIP（v0.4.5では `AI-Image-Bridge-0.4.5-Windows-x64.zip`）を取得して「すべて展開」し、`Install.cmd` を実行します（自前ビルドする場合のみソースから作成）。`BridgeUpdate.exe` は直接起動しないでください。同じSDK版は上書き更新でき、再起動後はAPIキーを入力し直します。

To remove the plugin, exit CLIP STUDIO PAINT and run the bundled `Uninstall.cmd`. Backups and user files are retained. / 削除する場合はCLIP STUDIO PAINTを終了し、同梱の`Uninstall.cmd`を実行します。バックアップと利用者のファイルは保持します。

## First edit / 最初の編集

1. Duplicate the layer if needed. Clear any selection in CLIP STUDIO PAINT before opening the plugin. / 必要ならレイヤーを複製し、クリスタ側の選択範囲を解除してから開きます。
2. Choose OpenAI or Gemini, enter its key, and retrieve models. / OpenAIまたはGeminiを選び、その提供元のキーを入力してモデルを取得します。
3. Choose Add, Replace, or Remove. Click or draw over the approximate target in the left preview, or identify it only in text. / 追加、置き換え、消去を選びます。左の元画像で位置をクリック・なぞり書きするか、文章だけで対象を指定します。
4. Write the instruction and generate. Placeholder examples are not sent as instructions. / 指示を書いて生成します。薄い例文は指示として送信されません。
5. Inspect the right preview, then apply or save PNG. After applying, the host's Ctrl+Z restores the previous layer. / 右の候補を確認し、適用またはPNG保存します。適用後はクリスタのCtrl+Zで戻せます。

| Intent / 内容 | Example / 指示例 |
| --- | --- |
| Add / 追加 | Add a girl standing and waving on the left. Keep the man and the room. / 左に立って手を振る女の子を追加して。男性と部屋はそのまま。 |
| Replace / 置き換え | Replace the girl on the left with a large brown dog sitting naturally. Keep the man. / 左の女の子を、自然に座る大きめの茶色い犬に置き換えて。男性はそのまま。 |
| Remove / 消去 | Remove the man on the right and his shadow. Reconstruct the wall and floor. Keep the girl. / 右の男性と影を消して壁と床を補完して。女の子は残して。 |

## Controls / 操作の詳細

| Control / 操作 | Meaning / 内容 |
| --- | --- |
| Reference image / 見本画像を追加 | One optional appearance reference; confirm its thumbnail and filename, and clear it when no longer needed. / 任意の外見見本1枚。サムネイルと名前で確認し、不要なら解除します。 |
| Clear position / 位置指定を解除 | Remove the pink hint. A new click or stroke replaces the previous hint. / ピンクの目安を消します。新たなクリックや線でも前の指定を置き換えます。 |
| Original / Candidate / 元レイヤー／候補 | Choose the input for the next request. / 次の生成の入力を選びます。 |
| Undo / Redo / 取り消し／やり直し | Keep up to the latest eight candidates within an approximately 256 MB budget. Generating after Undo replaces the forward history. / 最新8候補、合計約256MBを目安に保持。戻した位置で新規生成すると、その先の履歴を置き換えます。 |
| Save PNG / PNG保存 | Export the shown candidate separately from applying it to the canvas. / 表示中の候補を、キャンバス適用とは別に保存します。 |
| Close without applying / 適用せず閉じる | Leave the canvas unchanged; ordinary candidate history is discarded. Save PNG to retain it. / キャンバスを変更せず閉じ、通常の候補履歴は破棄します。残す場合はPNG保存します。 |
| Cancel communication / 通信を中止 | Stop waiting locally. A submitted server request may continue and incur charges. / ローカルの通信待ちを停止します。送信済みの処理はサーバー側で続き、課金される場合があります。 |

## Models and request settings / モデルと生成設定

OpenAI initially selects the available GPT Image 2.6 Sunburst model, requesting `quality=max` and `complexity=high`. If unavailable, choose another supported model from the retrieved list. Gemini initially selects the newer retrieved image model, requesting 4K where supported; older 2.5 image models use their model-defined resolution. / OpenAIは利用可能なGPT Image 2.6 Sunburstを初期選択し、`quality=max`と`complexity=high`を指定します。利用できない場合は取得した対応モデルから選択します。Geminiは取得した画像モデルの新しい版を初期選択し、対応モデルでは4K、旧2.5画像モデルではモデル規定の解像度を使います。

Only an explicit HTTP 400 rejection of an unsupported quality or complexity setting triggers compatibility fallback, at most once per setting: quality to `high`, complexity to the model default. The used settings remain visible. Authentication, balance, rate-limit, safety, or general errors do not trigger lower-quality retries. / qualityまたはcomplexityの未対応がHTTP 400で明確に返された場合だけ、各設定1回まで互換対応を行います。qualityは`high`、complexityはモデル既定へ変更し、使用設定を表示します。認証、残高、混雑、安全性拒否、一般エラーで画質を下げて再生成することはありません。

## Layer limits and existing selections / レイヤーと既存の選択範囲

Only the current raster layer is edited; layers are not automatically merged and new layers are not created. A selected layer mask is rejected. Transparency lock preserves existing alpha. / 対象は現在のラスターレイヤーだけです。レイヤーの自動合成や新規作成は行いません。レイヤーマスク選択中は処理を拒否し、透明度ロック中は既存の透明度を保持します。

An existing host selection restricts filter writes. In that case only, hold the candidate with the deferred-apply control, close, press Ctrl+D, and reopen on the same unchanged layer. The candidate is restored only when source pixels, dimensions, and coordinates match; this does not regenerate or charge again. It disappears when the host exits. The normal workflow uses the plugin's own hint and applies directly. / クリスタ側に選択範囲がある場合は、フィルターの書き込み範囲が制限されます。その場合だけ選択解除後に適用する操作で候補を保持し、閉じてCtrl+Dで選択解除し、変更していない同じレイヤーで開き直します。元画像の画素、寸法、座標が一致した場合だけ復元し、再生成や追加課金はありません。ホスト終了で候補は消えます。通常はプラグイン内の位置指定を使い、そのまま適用してください。

Input limits are 33,554,432 pixels and 16,384 pixels per side. Reference files and responses are limited to 64 MB each; outgoing requests to 128 MB. Provider limits also apply. / 入力上限は33,554,432画素、各辺16,384pxです。見本画像ファイルと応答は各64MB、送信は128MBまで。API側の制限も適用されます。

## Keys, data, and diagnostics / キー・送信データ・診断記録

Keys are held separately per provider in host-process memory and are never saved to disk by the plugin. Switching providers or reopening the dialog retains them until the host exits. Editing a recognized key enables model retrieval again; clearing a key affects only the selected provider after confirmation. / キーは提供元ごとにホストプロセスのメモリで保持し、プラグインはディスクへ保存しません。接続先の切替や画面の開き直しでは保持し、ホスト終了で破棄します。認識済みキーを書き換えると再取得でき、キー消去は確認後に現在の提供元だけへ適用します。

Instructions, the layer image, the position guide, and an attached reference are sent to the selected provider. Connections use `api.openai.com` or `generativelanguage.googleapis.com`. Consider the provider's data terms before submitting unpublished or sensitive artwork. / 指示、レイヤー画像、位置の目安、添付した見本を選択した提供元へ送ります。接続先は`api.openai.com`または`generativelanguage.googleapis.com`です。未公開作品などを送る前に、提供元のデータ取扱条件を確認してください。

`diagnostics.jsonl` records run IDs, models, HTTP status, elapsed time, dimensions, settings, and usage. It does not record keys, prompts, images, or response bodies. Memory-only storage does not protect a compromised running computer. / `diagnostics.jsonl`には実行ID、モデル、HTTP状態、時間、寸法、設定、使用量を記録し、キー、指示文、画像、応答本文は記録しません。メモリ保持は、実行中のPCそのものが侵害された場合の保護を保証しません。

## 0.4.0 unofficial SDK verification / 0.4.0非公式SDK版の実動作確認

| Build and request / ビルドと処理 | Settings / 設定 | Elapsed / 所要時間 | Result / 結果 |
| --- | --- | --- | --- |
| Public unofficial SDK build, replace cat with rabbit / 公開用非公式SDK版で猫をウサギへ置換 | Gemini Nano Banana 2.1, 4K | 29.41 s / 秒 | One white rabbit, people and background retained; exact RGBA Apply and host Undo. / 白いウサギ1匹へ置換し、人物と背景を保持。適用とホストUndoの全RGBA一致。 |

The actual API request completed with HTTP 200 and no compatibility fallback. The unofficial build also retained the recognized provider, model, English instruction, and candidate when switching the interface back to Japanese. Times include the normal encode/network/generation/decode/UI path and are examples, not speed guarantees. / 実APIでHTTP 200、互換フォールバックなしで完了しました。非公式版では日本語へ切り替えたあとも、接続認識、モデル、英語の指示、候補が保持されることを確認しました。時間は通常経路のエンコード、通信、生成、デコード、画面受信を含む実測例で、速度保証ではありません。

![Gemini replacement / 白いウサギへ置換](docs/assets/040-replace-gemini.png)

## Earlier verification / 従来版の検証範囲

The following are earlier 0.3.x editing-path results, separate from the 0.4.0 host and API verification above. / 以下は従来の0.3.x編集経路の結果であり、上記0.4.0のホスト・実API検証とは別の記録です。

| Actual request / 実リクエスト | Elapsed / 所要時間 | Observed result / 確認結果 |
| --- | --- | --- |
| OpenAI Sunburst, max/high, Add / 追加 | 84.56 s / 秒 | Complete waving girl added; existing man retained. / 手を振る女の子を追加し、既存の男性を保持。 |
| Gemini Nano Banana 2.1, 4K, Add / 追加 | 41.42 s / 秒 | Girl added with natural proportions. / 自然な体形で女の子を追加。 |
| Gemini Nano Banana 2.1, 4K, Replace / 置き換え | 26.82 s / 秒 | Girl replaced with one brown dog; man retained. / 女の子を1匹の茶色い犬へ置換し、男性を保持。 |
| OpenAI Sunburst, max/high, Remove / 消去 | 97.32 s / 秒 | Man and shadow removed; girl retained. / 男性と影を消去し、女の子を保持。 |

Times cover encoding, communication, generation, decoding, and UI receipt after Generate, without retries. They are examples, not speed guarantees. Earlier exact-pixel checks confirmed candidate application and host Undo; 0.3.1 had 98 core assertions. / 時間は生成操作後のエンコード、通信、生成、デコード、画面受信までを含み、再試行はありません。速度保証ではありません。従来の全画素比較では候補の適用とホストUndoを確認し、0.3.1のコア検査は98項目でした。

## Interface source and acknowledgments / インターフェースの参照元・謝辞

The unofficial SDK build uses the ABI interface declarations in `FilterPlugIn.h`, obtained from [ComfyUIPlugin by Hiiragi (potechitakusan)](https://github.com/potechitakusan/ComfyUIPlugin) at commit `37101fe5c023e3759e8e3158a706b85cda502cf2`. That interface originates from [AonekoSS/SDPlugin](https://github.com/AonekoSS/SDPlugin). Thank you to both projects for publishing this work. / 非公式SDK版は、柊さん（potechitakusan）の[ComfyUIPlugin](https://github.com/potechitakusan/ComfyUIPlugin)の上記コミットから取得した `FilterPlugIn.h` のABIインターフェース宣言を利用しています。その由来は[AonekoSS/SDPlugin](https://github.com/AonekoSS/SDPlugin)です。両プロジェクトの公開に感謝します。

The reused interface retains its Unlicense. AI Image Bridge's cloud API integration and editing UI are separate application code; this does not claim endorsement from the upstream authors. See [third-party notices](THIRD_PARTY_NOTICES.md) for provenance and bundled licenses. / 利用部分には元のUnlicenseを保持しています。AI Image BridgeのクラウドAPI接続と編集画面は別途実装したもので、参照元作者の承認・推奨を意味しません。出典と同梱ライセンスは[第三者ライセンス表記](THIRD_PARTY_NOTICES.md)をご覧ください。

## Licenses and generated images / ライセンスと生成画像

Original application code is licensed under MIT. The unofficial SDPlugin interface is Unlicense; nlohmann/json 3.12.0 is MIT. Preserve their notices. CELSYS official SDK files and binaries are excluded from the public unofficial package. / 独自アプリコードはMITライセンスです。非公式SDPluginインターフェースはUnlicense、nlohmann/json 3.12.0はMITです。各表記を保持してください。公開する非公式版にCELSYS公式SDKのファイルとバイナリーは含めません。

The software license does not license generated images. The author claims no rights in your outputs. Your use remains subject to API terms, applicable law, and third-party rights; this does not guarantee copyright protection or exclusive rights in every output. / ソフトウェアのライセンスは生成画像には適用しません。作者は利用者の生成物への権利を主張しません。API条件、適用法令、第三者の権利は引き続き適用され、すべての生成物に著作権や独占権が成立する保証ではありません。

This is an independent project and does not claim CELSYS approval, endorsement, or universal legal clearance. / 独立したプロジェクトであり、CELSYSの承認や推奨、あらゆる利用の適法性を表明するものではありません。

## PDF manuals / PDFマニュアル

[![プラグインマニュアル / Plugin manual — AI Image Bridge — Open PDF · English / 日本語](docs/assets/plugin-manual-button.png)](https://github.com/FURUYAN1234/ai-image-bridge/blob/main/docs/manuals/AI-Image-Bridge-Manual.pdf)

[![OpenAI APIの取得・設定 / OpenAI API setup guide — AI Image Bridge — Open PDF · English / 日本語](docs/assets/openai-api-guide-button.png)](https://github.com/FURUYAN1234/ai-image-bridge/blob/main/docs/manuals/OpenAI-API-Setup.pdf)

[![Gemini APIの取得・設定 / Gemini API setup guide — AI Image Bridge — Open PDF · English / 日本語](docs/assets/gemini-api-guide-button.png)](https://github.com/FURUYAN1234/ai-image-bridge/blob/main/docs/manuals/Gemini-API-Setup.pdf)

Use the top-right Manual button and choose one of the three manuals. The installed PDF opens in your default PDF viewer. / 右上のマニュアルボタンから3冊のいずれかを選ぶと、インストール済みPDFを既定のビューアーで開きます。

| Manual / マニュアル | File / ファイル |
| --- | --- |
| Plugin guide / プラグインの使い方 | [AI Image Bridge Manual](docs/manuals/AI-Image-Bridge-Manual.pdf) |
| OpenAI setup / OpenAI API準備 | [OpenAI API Setup](docs/manuals/OpenAI-API-Setup.pdf) |
| Gemini setup / Gemini API準備 | [Gemini API Setup](docs/manuals/Gemini-API-Setup.pdf) |

The generated Windows package’s `manuals` folder is installed under the plugin folder. The installer backs up a previous CloudImage installation under `%LOCALAPPDATA%\AIImageBridge\backups`. The generated package contains only the unofficial SDK edition. / Windows用パッケージの`manuals`フォルダーもプラグイン内へ配置します。旧CloudImageは`%LOCALAPPDATA%\AIImageBridge\backups`へ退避します。生成パッケージに含まれるのは非公式SDK版のみです。

Gemini API terms require users to be at least 18, describe professional or business developer purposes rather than consumer use, and restrict availability by region. EEA, Switzerland, and UK API clients require Paid Services. Confirm your intended use before connecting. / Gemini API規約は18歳以上を条件とし、一般消費者用途ではなく業務・事業目的の開発者向け利用を定め、地域も制限しています。EEA、スイス、英国向けAPIクライアントには有料サービス条件があります。接続前にご自身の用途が条件に合うか確認してください。 [Terms / 規約](https://ai.google.dev/gemini-api/terms)

## Earlier editing examples / 従来版の編集例

Earlier accepted 0.3.x editing-path examples are shown below. / 以下は従来の0.3.x編集経路で採用した作例です。

| Before / 元画像 | Add with OpenAI / OpenAIで追加 |
| --- | --- |
| ![Original / 元画像](docs/assets/before.png) | ![Added girl / 女の子を追加](docs/assets/add-openai.png) |

| Replace with Gemini / Geminiで置換 | Remove with OpenAI / OpenAIで消去 |
| --- | --- |
| ![Brown dog / 茶色い犬](docs/assets/replace-gemini.png) | ![Man removed / 男性を消去](docs/assets/remove-openai.png) |

## Build from source / ソースからビルド

Use Visual Studio 2022 with Desktop development with C++, v143 and a Windows SDK. Reproduction was checked with MSVC 14.44.35207, Release x64. The default build uses the unofficial interface; no CELSYS SDK download is needed. / Visual Studio 2022のC++デスクトップ開発、v143、Windows SDKを使います。MSVC 14.44.35207のRelease x64で再現性を確認しました。既定は非公式インターフェースを使い、CELSYS SDKの取得は不要です。

```powershell
.\scripts\build-host-variants.ps1
msbuild CloudImage.vcxproj /p:Configuration=Release /p:Platform=x64 /p:Tests=true
.\build\unofficial\core_tests.exe
```

The build script also builds and runs the ABI tests. The resulting plugin is `build/unofficial/AIImageBridge.cpm`. Preserve bundled licenses and PDFs when preparing an installation package. / ビルドスクリプトはABI検査もビルドして実行します。生成プラグインは`build/unofficial/AIImageBridge.cpm`です。導入パッケージにはライセンスとPDFも保持してください。

For a reproducible offline ZIP after building, use Python 3's standard library only: / ビルド後のオフラインZIP作成には、Python 3の標準ライブラリだけを使います。

```powershell
python .\scripts\package_release.py --stage ..\release-stage --zip ..\AI-Image-Bridge-0.4.5-Windows-x64.zip
python .\scripts\verify_package.py ..\release-stage
```

Use a new or empty staging directory. The package records every file hash and uses fixed ZIP metadata. / 作業先は新規または空のフォルダーを使います。全ファイルのハッシュを記録し、ZIPのメタデータを固定します。

## Other apps and workflows / その他のアプリ・ワークフロー

[AI Manga Creative Suite overview / AIまんが制作エコシステムの全体案内](https://note.com/happy_duck780/n/nbdf826604ce7)

| Tool / ツール | Purpose / 用途 | Links / リンク |
| --- | --- | --- |
| Super FURU AI 4-koma System / Super FURU AI 4コマシステム | Manga generation / 漫画生成 | [GitHub](https://github.com/FURUYAN1234/nano-banana-pro) · [Guide / 解説](https://note.com/happy_duck780/n/ndf063558c1f5) |
| AI Story Maker / AI物語メーカー | Story and plot creation / 物語・プロット作成 | [GitHub](https://github.com/FURUYAN1234/story-maker) · [Guide / 解説](https://note.com/happy_duck780/n/nd3d972922868) |
| AI Character Sheet Maker / AIキャラクターシートメーカー | Character reference sheets / キャラクター資料作成 | [GitHub](https://github.com/FURUYAN1234/character-sheet-maker) · [Guide / 解説](https://note.com/happy_duck780/n/neccbebd7d957) |
| AI Comic Translation Tool / AI漫画翻訳ツール | Manga translation / 漫画翻訳 | [GitHub](https://github.com/FURUYAN1234/comic-translation) · [Guide / 解説](https://note.com/happy_duck780/n/ne462dfc55ec8) |
| PanoForge / 360度AIパノラマ生成ツール | 360-degree backgrounds / 360度背景生成 | [GitHub](https://github.com/FURUYAN1234/panoforge) · [Guide / 解説](https://note.com/happy_duck780/n/nb53b121fef88) |
| AI Voice Comic Maker / AI音声コミックメーカー | Voiced comic videos / 漫画の音声付き動画化 | [GitHub](https://github.com/FURUYAN1234/ai-voice-comic-maker) · [Guide / 解説](https://note.com/happy_duck780/n/ndc6533c1512f) |
| Monogatari Buzz Maker / 物語バズメーカー | Trend research and creative planning / 話題調査・創作企画 | [GitHub](https://github.com/FURUYAN1234/viral-radar) · [Guide / 解説](https://note.com/happy_duck780/n/ncc593101d77f) |
| Narrated Video Maker / ナレーション動画メーカー | Narrated videos with subtitles and BGM / ナレーション・字幕・BGM付き動画 | [GitHub](https://github.com/FURUYAN1234/gemini-narration-studio) · [Guide / 解説](https://note.com/happy_duck780/n/n97d49c1c98b1) |
| FURU Animation Studio / アニメ制作スタジオ | Animate manga with dialogue, music and sound effects / 漫画の人物を動かし、台詞・劇伴・効果音を合わせる | [GitHub](https://github.com/FURUYAN1234/furu-animation-studio) · [Guide / 解説](https://note.com/happy_duck780/n/nf9a11835069c) |
| FURU Voice Lens | Two-model speaker comparison / 2モデルによる声紋照合 | [GitHub](https://github.com/FURUYAN1234/furu-voice-lens) · [Guide / 解説](https://note.com/happy_duck780/n/n500688eb2cb5) |
| MiniMax H3 Video / MiniMax H3動画生成 | T2V, I2V and Ref2V workflows / 文章・開始画像・参照画像から動画生成 | [GitHub](https://github.com/FURUYAN1234/comfyui-h3-workflows) · [Guide / 解説](https://note.com/happy_duck780/n/n15e732b3147b) |
| MiniMax H3 MV / MiniMax H3ミュージックビデオ | Music videos from completed songs / 完成曲からMV制作 | [GitHub](https://github.com/FURUYAN1234/comfyui-h3-workflows) · [Guide / 解説](https://note.com/happy_duck780/n/ne8a84cb6db37) |
| KomaOrbit / 一枚絵から3D構図を探すツール | Explore viewpoints and export images / 視点の調整・画像出力 | [GitHub](https://github.com/FURUYAN1234/comfyui-h3-workflows) · [Guide / 解説](https://note.com/happy_duck780/n/n3f68482d5edd) |
| Long Video AnimeSharp Upscaler / 長尺動画AnimeSharpアップスケーラー | Video upscaling with audio retention / 音声を保持して動画を拡大 | [GitHub](https://github.com/FURUYAN1234/comfyui-long-video-upscaler) · [Guide / 解説](https://note.com/happy_duck780/n/n0f190160e307) |
| Japanese Song Creation / 日本語おまかせ作曲（LM Studio × YuE2） | Lyrics and song creation / 歌詞・歌の制作 | [GitHub](https://github.com/FURUYAN1234/ComfyUI-YuE2-Japanese) · [Guide / 解説](https://note.com/happy_duck780/n/n57df44cf7fd2) |
| Japanese Narration / 日本語おまかせナレーション | Voice consultation and speech synthesis / 声の相談・音声生成 | [GitHub](https://github.com/FURUYAN1234/ComfyUI-Local-Narration-Japanese) · [Guide / 解説](https://note.com/happy_duck780/n/nda7ed302d544) |
| MangaScreen JP / 日本語操作・原寸出力対応版 | Manga lines, fills and screentones / 漫画の線画・ベタ・網点処理 | [GitHub](https://github.com/FURUYAN1234/ComfyUI-MangaScreen-JP) · [Guide / 解説](https://note.com/happy_duck780/n/n5c89a250fb82) |
| AI Usage / 残量（旧：Codex Usage） | Windows AI usage overlay (Codex, Antigravity, Claude, Muse Code) / Codex・Antigravity・Claude・Muse Codeの残量表示ツール | [GitHub](https://github.com/FURUYAN1234/codex-usage-overlay) · [Guide / 解説](https://note.com/happy_duck780/n/n75393114c6c7) |
| Local Handoff MCP / ローカルの作業引き継ぎ | Resume work between Codex and Antigravity in the same project folder / 同じ作業フォルダーでCodexとAntigravityの作業を引き継ぐ | [GitHub](https://github.com/FURUYAN1234/local-handoff-mcp) · [Guide / 解説](https://note.com/happy_duck780/n/n806c7bc6de94) |
| AI Tracer Nazori-kun / AIトレーサー なぞり君 | Replay inking and original-color fills in a browser / ブラウザーでペン入れと元色の彩色を再生 | [Web app / 公開アプリ](https://furuyan1234.github.io/ai-tracer-nazori-kun/) · [GitHub](https://github.com/FURUYAN1234/ai-tracer-nazori-kun) · [Guide / 解説](https://note.com/happy_duck780/n/n75301de9493a) |

## Emergency stop in 0.4.3 / 0.4.3の緊急停止

The active **Emergency stop** button now has a red background and white text. It stops local communication during model lookup or image generation, immediately becomes disabled when pressed, and remains unavailable while idle. Inputs and earlier candidates remain intact. Submitted requests can still incur provider charges. / モデル取得・画像生成中の「緊急停止」を赤地・白文字にしました。押すとローカル通信を中止し、即座に非活性になります。待機中も操作できません。入力と以前の候補を保持します。送信済み処理は提供元で課金される場合があります。

After API connection, emergency stop is visible at the top right (hidden during initial API setup), with readable gray disabled styling; native frame dimensions are retained when fitting a small work area. / 初期API設定中は緊急停止を隠し、接続後は画面右上に表示し、非活性時はグレーと白文字で読めるようにしました。小さな作業領域への縮小ではネイティブの枠・タイトルバーの実寸を考慮します。

Previews contain the entire image within a visible frame and a 6-pixel inner gutter. Clicking the gutter does not add a position hint. Preview display does not crop or change source/output pixels. / プレビューは画像全体を枠と6pxの内余白に収めます。余白をクリックしても位置指定は付きません。表示の変更で元画像・出力画像を切り取りません。

The download banner and package identity are generated from `VERSION`. Run `python scripts/build_download_banner.py` before packaging; package verification rejects a stale banner. / ダウンロードバナーと配布版の番号は `VERSION` から取得します。配布前に `python scripts/build_download_banner.py` で生成し、古い版のバナーはパッケージ検査で拒否します。

Runtime title, version label, log and user-agent version are generated from `VERSION` at build time. Before packaging, run `python scripts/check_distribution.py`; it rejects runtime literals, stale banners, guides and release links. / 実行時タイトル・版表示・ログ・User-Agentの版は、ビルド時に `VERSION` から生成します。配布前の `python scripts/check_distribution.py` は、版の直書きとバナー・ガイド・配布リンクの不一致を拒否します。

## CLIP Drop / 習作・ベータ版

クリスタの .clip を SVG・PSD・PNG に変換するWindows用の習作です。 / An experimental Windows converter for Clip Studio Paint files.

- [GitHub](https://github.com/FURUYAN1234/clip-drop) · [note](https://note.com/happy_duck780/n/n8a38199a75db)

[Update design / 自動更新の技術解説](https://github.com/FURUYAN1234/ai-image-bridge/blob/main/docs/startup-updates.md)


### FURU Terminal Tidy / Windowsの補助窓を整理

Keep quiet helper consoles in the notification area while jobs continue. / 実行中の処理を止めずに、静かな補助窓を通知領域に収納できます。

[GitHub](https://github.com/FURUYAN1234/furu-terminal-tidy) · [Guide and experiment / 使い方と実験](https://note.com/happy_duck780/n/n77bd4ec04e70)
