# Codeer.LowCode.Blazor

<img src="Image/lc_logo.png">

Codeer.LowCode.Blazor は、**Blazor アプリにローコード機能を組み込むためのライブラリ**です。
デザイナで画面やデータモデルを設定し、ホットリロードで Web アプリに即反映できます。

[サンプルギャラリー](https://lowcodedemo.azurewebsites.net/) ・ [YouTube チュートリアル](https://youtu.be/MchuOxWYR1o?si=7I9FfQB55dP9ctY-) ・ [製品ページ](https://www.codeer.co.jp/LowCode)

---

## Claude Code ですぐに試せます

空のフォルダで [Claude Code](https://claude.com/claude-code) を起動し、こう伝えます:

```
このURLを見て指示に従って https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Starter
```

必要なソフトの確認からアプリの作成・ビルド、Web アプリとデザイナの起動までを Claude Code が進めます。
あとは「商品マスタと受注入力の画面を作って」のように、作りたいアプリを伝えるだけです。**使い方や疑問点も、そのまま Claude Code に聞けば答えてくれます。**

Windows 専用です。試用にライセンス登録は不要です（デザイナはトライアルとして動作します）。詳しくは [Claude Code に環境構築を任せる](JP/quickstart/quickstart.md#claude-code-に環境構築を任せる)。

---

## 目的別の入り口

| あなたの状況 | 最短ルート |
|---|---|
| **まず何ができるか知りたい** | → [Codeer.LowCode.Blazor とは](JP/introduction/what_is_lowcode.md) |
| **とりあえず動かしてみたい** | → [クイックスタート（10 分）](JP/quickstart/quickstart.md) |
| **環境構築を Claude Code に任せたい** | → [Claude Code に全部やらせる](JP/quickstart/quickstart.md#claude-code-に環境構築を任せる) |
| **段階的に力をつけたい** | → [チュートリアル](#3-チュートリアル段階的に学ぶ) |
| **特定の機能の作り方を知りたい** | → [ガイド](#4-ガイド目的別の作り方) |
| **全仕様を引きたい** | → [リファレンス](#5-リファレンス全仕様) |
| **困っている / 動かない** | → [トラブルシューティング](JP/Help/troubleshooting.md) |

---

## 1. はじめに

Codeer.LowCode.Blazor を触り始める前に、全体像を掴むためのセクションです。

- [Codeer.LowCode.Blazor とは](JP/introduction/what_is_lowcode.md) — できること・3 つの開発スタイル・対応 DB
- [コア概念](JP/introduction/concepts.md) — PageFrame / Module / Field / Layout / Script の関係
- [入手とライセンス](JP/introduction/installation.md) — Visual Studio 拡張のインストール・ライセンス種別
- [オプション: VS Code を使う](JP/overview/vscode.md) — Visual Studio の代わりに VS Code で開発・ビルド・発行

---

## 2. クイックスタート

サンプル入りプロジェクトを最短で動かして感触をつかむセクションです。

- [クイックスタート（10 分）](JP/quickstart/quickstart.md) — サンプル入りプロジェクトを作成して Web で動かす
- [Claude Code に環境構築を任せる](JP/quickstart/quickstart.md#claude-code-に環境構築を任せる) — 空のフォルダで [Starter リポジトリ](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Starter) の URL を渡すだけで、ビルドからサーバー・デザイナの起動まで進む。あとは作りたいアプリを伝えるだけで、使い方や疑問点も Claude Code に聞ける

---

## 3. チュートリアル（段階的に学ぶ）

クイックスタートの次の一歩。**上から順番に**手を動かしていけば、少しずつ機能を使いこなせるようになります。

1. [はじめてのモジュール作成（30 分）](JP/tutorials/first_module.md) — DB と連動した CRUD 画面を作る
2. [モジュール連携](JP/tutorials/tutorial_modules.md) — LinkField・ModuleSearcher・2 つのリストの連動
3. [検索を作り込む](JP/tutorials/tutorial_search.md) — And/Or の組合せ・初期値・複数レイアウト・URL 連動
4. [スクリプトの基本](JP/tutorials/tutorial_script.md) — ボタンイベント・Field 操作・メッセージ表示・バリデーション
5. [Excel 帳票と PDF 出力](JP/tutorials/tutorial_excel_pdf.md) — テンプレートで帳票を作り、PDF に変換
6. [WebAPI 連携](JP/tutorials/tutorial_webapi.md) — 外部 API・カスタム Controller・JsonObject
7. [認可を設定する](JP/tutorials/tutorial_auth.md) — CurrentUserModule・アプリ/画面/モジュール/データ単位の認可（ログインは最初から入っている）

---

## 4. ガイド（目的別の作り方）

「こういうことをやりたい」から逆引きで読めるセクションです。

### アプリ作成パターン (デザインパターン集)

- [アプリ作成パターン一覧](JP/patterns/patterns.md)

  標準パターン集 (`PatternShowcase`) を起点にした全パターンを網羅。A〜K の 11 カテゴリ (アプリの基本13個 / 検索 / リスト系 / 一覧ページ / ダイアログ・通知 / 画面レイアウト / 入力UX / 可視化・ダッシュボード / 出力 / 別フレーム / **認証・権限・承認** 4個別) を「アプリの作り → データ構造 → モジュール構成 → CLB ではこう作る」の流れで解説

### 業務テンプレート（アプリのたたき台）

そのままでも業務で使える完成形のアプリをテンプレート化したもの。デザイナで新規プロジェクト作成時にテンプレートを選ぶだけで、画面・データモデル・サンプルデータが一式展開されます。自社向けに改造して本番運用へ持っていく起点として使ってください。

- [業務テンプレート一覧](JP/templates/templates.md) — 3 つのテンプレートの位置づけと共通の使い始め方
- [在庫管理テンプレート](JP/templates/inventory_management.md) — 入出庫・棚卸し・発注・要発注品アラート・在庫ダッシュボード
- [営業支援 (SFA) テンプレート](JP/templates/sfa.md) — 商談・活動履歴・顧客管理・パイプラインダッシュボード
- [プロジェクト管理テンプレート](JP/templates/project_management.md) — プロジェクト・タスク・ガント・タスクボード・進捗ダッシュボード

### モジュールの作り方

- [基本的な作成方法と DB 接続](JP/designer/create_module_with_db_simple.md)
- [モジュール作成時の注意点](JP/Help/PointToNote_CreateModule.md)
- [既存 DB からモジュールを一括作成](JP/designer/import_modules_from_db.md)

### データベース活用

- [Query フィールド](JP/db/query_field.md) — カスタム SQL で一覧を作る
- [ExecuteSql フィールド](JP/db/execute_sql_field.md) — 任意の SQL を実行する
- [集計 (ModuleAggregator)](JP/script/script_module_aggregator.md) — SQL を書かずに件数・合計などを DB でまとめる。表は [クロス集計フィールド](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/CrossTabField.md)、グラフは [集計チャート](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts/blob/main/docs/ApexAggregateChart.md)
- [集計 API の結線 (既存アプリ)](JP/user_code/aggregate_api.md) — 1.3.39 より前のテンプレートで作ったアプリで集計を使うとき

### サーバー側の処理（バッチ・定期実行）

- [Job スクリプト](JP/script/script_job.md) — 締め・一括更新・帳票作成・メール送信などのサーバー側の処理を、C# を書かずにデザイナの中でスクリプトとして書く。画面のボタンからも定期実行でも動かせる
- [バッチ処理（ジョブ）](JP/user_code/batch_job.md) — コマンドライン・タスクスケジューラ・Azure WebJobs からの起動、サービスアカウント、C# で書くジョブ

### スクリプトでよくやること（Tips）

- [Text フィールドを読み取り専用にする](JP/Examples/Tips_IsViewOnly.md)
- [AnchorTag のサイズ調整](JP/Examples/Tips_AnchorTagSizeSetting.md)
- [Label の位置調整](JP/Examples/Tips_LabelPositionSetting.md)
- [検索条件に初期値を設定](JP/Examples/Tips_SearchCriteriaInitialValueSetting.md)
- [Submit 時に処理を追加](JP/Examples/Tips_AddProcessingSubmit.md)
- [ModuleSearcher で他モジュールにアクセス](JP/Examples/Tips_ModuleSearcher.md)
- [リスト同士の連携](JP/Examples/DoubleList.md)
- [メールを送信する](JP/Examples/SendingMail.md)

### 認証・認可

- [ログインとユーザーの初期設定](JP/authorization/auth_getting_started.md) — ログインはすべてのテンプレートに最初から入っている。初期ユーザーと、標準パターン集の認証・権限・承認サンプルの動かし方
- [認証 / 認可の概要](JP/authorization/authorization.md) — 認可は本体、認証はテンプレート + MIT の Extras
- [認証の全体像 (Extras)](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/Authentication.md) — ログインアカウント契約・パスワード・[外部ログイン](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/ExternalLogin.md) (Entra ID / Google / AWS Cognito / OpenID Connect)・[二要素認証](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/TwoFactorLogin.md)

### AI 連携

- [AI 概要](JP/ai/ai_overview.md)
- [AI を使うための設定](JP/ai/ai_setup.md)
- [AITextAnalyzerField](JP/ai/AITextAnalyzerField.md)
- [AI でクエリを作成](JP/ai/ai_query.md)
- [Claude Code でデザインプロジェクトを編集](JP/ai/claude_code_designer.md)

### Extras (拡張ライブラリ)

[Codeer.LowCode.Blazor.Extras](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras) は、よく使うフィールド・業務機能・サーバー側の仕組みを追加する拡張ライブラリです (MIT。ソースを差し替え・改変できます)。
アプリテンプレートで作成したプロジェクトには最初から組み込まれています。既存プロジェクトへの追加は [Extras のセットアップ](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras#セットアップ) を参照してください。

| 分類 | 内容 | ドキュメント |
|---|---|---|
| フィールド | カレンダー / ガントチャート / タスクボード (カンバン) / リッチテキスト / Markdown / カラーピッカー / 画像マーカー / QR コード / 進捗バー・メーター / Enter キーでのフォーカス移動 / 画面の向き制御 | [提供フィールド一覧](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras#提供フィールド) |
| 認証 | ログインアカウント契約・パスワード・外部ログイン (Entra ID / Google / AWS Cognito / OpenID Connect)・二要素認証 | [認証の全体像](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/Authentication.md) / [外部ログイン](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/ExternalLogin.md) / [二要素認証](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/TwoFactorLogin.md) |
| 業務機能: メール | レコードの値で 1 通送る MailField、名簿へ一斉送信する BulkMailField、送信履歴。担当者本人のアカウントで送る Windows アプリ MailSender | [メール送信](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/Mail.md) / [MailSender](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/MailSender.md) |
| 業務機能: 承認フロー | 申請・承認・却下・差し戻し・取り下げ・再申請・回覧 | [承認フロー](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/ApprovalFlow.md) |
| 業務機能: クロス集計 | 行の項目 × 列の項目 で件数・合計・平均などを集計した表 (DB で集計・権限は一覧と同じ)。行・列の合計と総計、割合表示、セルから明細へ、利用者が自分用に行・列・値を組み替えるカスタマイズ | [クロス集計](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/CrossTabField.md) |
| 業務機能: タグ | レコードにタグを付けて分類。チップ表示・よく使われている順の候補・「すべて含む / いずれかを含む」でのタグ検索。タグはレコードの保存で一緒に保存され、Tools > タグのセットアップ でモジュールとテーブルを生成 | [タグ (TagField)](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/TagField.md) |
| 業務機能: 編集履歴 | 保存ごとにレコード全体 (明細込み) を版として記録。版の一覧・この版を表示・この版に戻す・削除したレコードの復活 | [編集履歴](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/EditHistory.md) |
| 監査ログ | 「いつ・誰が・どこから・何に・何をして・どうなったか」をサーバーが全 API で記録 (ログインの成功/失敗・参照・保存・取込・出力・メール送信・権限拒否・起動/停止・デザインの版)。appsettings だけで有効化。上場企業の内部統制 (J-SOX) / ISMS の証跡向け | [監査ログ](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/AuditLog.md) |
| AI | AI とのチャット (DB を読んで集計・グラフで回答)・意味検索・帳票やテキストの解析と自動入力 | [AIChatField](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/AIChatField.md) / [SemanticSearchField](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/SemanticSearchField.md) / [AITextAnalyzerField](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/AITextAnalyzerField.md) |
| ファイルストレージ | FileField の保存先。サーバーのフォルダ / Azure Blob Storage / Amazon S3 (S3 互換を含む) | [FileStorage](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/FileStorage.md) |
| ジョブトリガー | 画面のボタンからジョブ (Job スクリプト・C# のジョブ) を実行。画面の値を渡し、結果を受け取る | [JobTriggerField](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/JobTriggerField.md) |
| サーバー API の権限チェック | メール・承認・AI の API は、呼び出し元のフィールドがそのユーザーに見えるときだけ応じる | [サーバー API の権限チェック](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/ServerApiAuthorization.md) |
| 一括ファイル入出力 | 一覧の一括ダウンロード / 一括更新を CSV・固定長に切り替え、列の並び・外部列名・コード変換を宣言。詳細画面に置ける一括入出力ボタン、スクリプトでの取込・出力 | [取込書出パターン](JP/patterns/import_export.md) |
| スクリプトオブジェクト | Excel (帳票・PDF) / WebApiService / Toaster / BulkFileReader / BulkFileTransferService | [組み込みサービスとテンプレート由来サービス](JP/script/script_services.md) |

### プロコード拡張

- [プロコード概要](JP/overview/procode.md)
- [ユーザーコード](JP/user_code/user_code.md)
- [拡張サービスの登録と利用](JP/user_code/extension_services.md) — 自作サービスを DI 登録して Services.Provider / @inject で使う
- [C# でのデータ取得ヘルパ](JP/user_code/module_data_io_extensions.md) — モジュールに対応した C# クラス + LINQ ライクな書き方でデータを読む
- [プロコードでのデータ保存](JP/user_code/data_submit.md) — C# から追加・更新・削除する
- [データソースのコネクターを作る](JP/user_code/data_source_connector.md) — SQL の DB ではないデータ (外部のサービスの API など) をモジュールのデータソースにする (`IDataSourceConnector`)
- [バッチ処理（ジョブ）](JP/user_code/batch_job.md) — C# で書くジョブ (`IJob`)。作ったモジュールをそのまま使う。定期実行・画面のボタンからの起動・サービスアカウント (デザイナで書く場合は [Job スクリプト](JP/script/script_job.md))

### 見た目・スタイル

- [レスポンシブ対応の実現方法](JP/look_and_feel/responsive.md) — 画面幅・デバイスへの追従に使う機能のまとめ
- [CSS](JP/look_and_feel/css.md)
- [カスタムスタイル](JP/look_and_feel/custom_styles.md)
- [Fluent Design](JP/look_and_feel/fluent_design.md)
- [Material Design](JP/look_and_feel/material_design.md)

### デプロイ

- [Visual Studio ソリューション構成とデプロイ](JP/overview/vs_projects.md)
- [デプロイフォルダ](JP/overview/deploy_folder.md)
- [Web サーバーへのデプロイ](JP/overview/server_deploy.md)

### テスト

- [PageObject のエクスポート（自動テスト）](JP/designer/export_pageobject.md)

### 困ったとき

- [トラブルシューティング](JP/Help/troubleshooting.md) — 症状から逆引きで対処を探す

### サードパーティ UI ライブラリとの連携

- [ApexCharts バインディング (Codeer.LowCode.Bindings.Blazor-ApexCharts)](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts) — [Blazor-ApexCharts](https://github.com/joadan/Blazor-ApexCharts) のグラフをフィールドとして配置できる (MIT)。アプリテンプレートには最初から組み込まれています
  - 3 種のフィールド: [チャート](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts/blob/main/docs/ApexChart.md) (棒 / 折れ線 / 面 / ヒートマップ / 散布図など。複数系列・型の混在可) / [横棒チャート](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts/blob/main/docs/ApexHBarChart.md) / [ラジアルチャート](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts/blob/main/docs/ApexRadialChart.md) (ドーナツ / 円 / ポーラエリア)
  - 検索条件で取得したモジュールのデータをそのまま系列にする。スクリプトから再読み込み・追加の検索条件・基準線 (アノテーション) を操作できる ([スクリプト API](https://github.com/Codeer-Software/Codeer.LowCode.Bindings.Blazor-ApexCharts/blob/main/docs/Scripting.md))
  - 使い方の例: [可視化・ダッシュボードのパターン](JP/patterns/visualization_dashboard.md)
- [IgniteUI サンプル](https://lowcodedemo.azurewebsites.net/Main/ChartSample)

---

## 5. リファレンス（全仕様）

項目ごとに詳しく引くためのセクションです。

### デザイナ

- [デザイナ概要](JP/designer/designer.md)
- [app.clprj](JP/designer/app_clprj.md) — アプリ全体のプロジェクト設定
- [designer.settings](JP/designer/designer_settings.md) — Data Source 等の設定
- [PageFrame](JP/designer/page_frame.md) — アプリの外枠
- [モジュールページ種別](JP/designer/page_types.md) — ListToDetail / List / Detail / Auto の使い分け
- [列挙型（enum）](JP/designer/enums.md) — 決まった選択肢をプロジェクト全体で定義し、SelectField・スクリプトで共有する
- [デザイナのカスタマイズ](JP/designer/designer-customize.md) — スクリプト API / メニュー / テンプレート / 外部 CSS・JS / アイコンの追加・ウィンドウタイトル 等
- [検索コンポーネントのカスタマイズ](JP/designer/designer-match-customize.md)

### モジュール

- [Module 概要](JP/module/module.md)
- [全体設定](JP/module/module_general.md)
- [詳細設定](JP/module/module_detail.md)
- [一覧設定](JP/module/module_list.md)
- [検索設定](JP/module/module_search.md)
- [フォーカス制御](JP/module/focus_control.md) — Enter / Tab キーで入力欄を順に移動する
- [Document Outline と Property パネル](JP/module/DocumentOutline.md)
- [データモデルと Module の関係](JP/data_model/data-model.md)

### レイアウト

- [レイアウト（Grid / Canvas / Flow）](JP/module/layout.md)

### Field（入力・表示部品）

- [Field 概要・System Field](JP/fields/field.md)
- [Field 共通プロパティ](JP/fields/common_properties.md)

#### 入力系

- [TextField (テキスト)](JP/fields/Text.md) — 文字列入力（1 行／複数行）
- [NumberField (数値)](JP/fields/Number.md) — 数値・スライダー・桁数制限
- [BooleanField (ブール)](JP/fields/Boolean.md) — チェックボックス／スイッチ／トグル
- [DateField (日付)](JP/fields/Date.md) — 日付のみ
- [DateTimeField (日時)](JP/fields/DateTime.md) — 年月日＋時刻
- [DateTimeOffsetField (タイムゾーン付き日時)](JP/fields/DateTimeOffset.md) — オフセット付きの日時
- [TimeField (時刻)](JP/fields/Time.md) — 時刻のみ
- [PasswordField (パスワード)](JP/fields/Password.md) — パスワード（PasswordHash と組み合わせ）
- [FileField (ファイル)](JP/fields/File.md) — ファイルアップロード

#### 選択系

- [SelectField (セレクト)](JP/fields/Select.md) — プルダウン
- [RadioGroupField (ラジオボタングループ)](JP/fields/RadioGroup.md) — ラジオ選択値の本体
- [RadioButtonField (ラジオボタン)](JP/fields/RadioButton.md) — RadioGroup 内の選択肢
- [LinkField (リンク)](JP/fields/Link.md) — 他モジュールを検索ダイアログで選択

#### 表示系

- [LabelField (ラベル)](JP/fields/Label.md) — 見出し・キャプション
- [AnchorTagField (アンカータグ)](JP/fields/AnchorTag.md) — ハイパーリンク
- [IdField (ID)](JP/fields/Id.md) — 主キー／外部キー
- [ImageViewerField (画像表示)](JP/fields/ImageViewer.md) — 画像表示
- [MarkupStringField (マークアップストリング)](JP/fields/MarkupString.md) — HTML 直接表示

#### 構造系

- [ListField (リスト)](JP/fields/List.md) — テーブル形式
- [DetailListField (詳細リスト)](JP/fields/DetailList.md) — カード形式
- [TileListField (タイルリスト)](JP/fields/TileList.md) — タイル形式
- [ListNumberField (リスト番号)](JP/fields/ListNumber.md) — 行番号列
- [ListPagingField (ページ送り)](JP/fields/ListPaging.md) — ページャーを独立配置
- [RecordPagingField (レコードページ送り)](JP/fields/RecordPaging.md) — 詳細画面で前後のレコードへ移動
- [ListUpDownButtonField (リスト上下ボタン)](JP/fields/ListUpDownButton.md) — 一覧の行を上下に移動
- [ModuleField (モジュール)](JP/fields/Module.md) — 他モジュールの埋め込み
- [SearchField (検索)](JP/fields/Search.md) — 検索バー

#### 操作系

- [ButtonField (ボタン)](JP/fields/Button.md) — クリックでスクリプト実行
- [SubmitButtonField (サブミットボタン)](JP/fields/SubmitButton.md) — 標準の登録・更新
- [AutoSubmitField (自動サブミット)](JP/fields/AutoSubmit.md) — 変更を自動で保存
- [CopyModuleButtonField (モジュールコピーボタン)](JP/fields/CopyModuleButton.md) — データをコピーして新規作成
- [ViewEditToggleButtonField (閲覧編集切り替えボタン)](JP/fields/ViewEditToggleButton.md) — 閲覧／編集モードのトグル
- [ContextMenuField (コンテキストメニュー)](JP/fields/ContextMenu.md) — 右クリックメニュー

#### メニュー系（PageFrame 連携）

- [HeaderMenuField / SidebarMenuField](JP/fields/PageFrameMenu.md) — カスタムヘッダー／サイドバーモジュール内で使用

#### 特殊

- [ProCodeField (プロコード)](JP/fields/ProCode.md) — 独自 Blazor コンポーネント埋込
- [OptimisticLockingField (楽観ロック)](JP/fields/OptimisticLocking.md) — 楽観ロック用 System Field
- [DeleteArchiveField (削除時データ退避)](JP/fields/DeleteArchive.md) — 削除時に退避テーブルへコピーしてから物理削除する System Field
- [ModuleSelectField (廃止)](JP/fields/ModuleSelect.md) — 旧バージョンのフィールド。LinkField / SelectField への移行案内

#### DB 系（DB 操作に特化）

- [QueryField (Query)](JP/db/query_field.md) — 任意の SELECT 文の結果を画面で扱う
- [ExecuteSqlField (ExecuteSql)](JP/db/execute_sql_field.md) — INSERT/UPDATE/ストアド等を指定タイミングで実行
- [JsonField (JSON)](JP/db/json_field.md) — 複数値を JSON 文字列としてまとめて 1 列に保存

### スクリプト

- [スクリプト概要](JP/script/script.md) — 入口・どこに書くか・学ぶ順番
- [スクリプト構文リファレンス](JP/script/script_syntax.md) — 構文・型変換・名前解決
- [組み込みサービスとテンプレート由来サービス](JP/script/script_services.md) — Logger / NavigationService / Toaster / WebApiService / Excel など
- [ModuleSearcher / BatchSearcher](JP/script/script_module_searcher.md) — 他モジュールの検索
- [スクリプトの拡張](JP/script/script_extend.md) — `AddType` / `AddService` で独自サービスを足す
- [スクリプトデバッガ](JP/script/script_debugger.md)
- [Job スクリプト](JP/script/script_job.md) — サーバーで動くスクリプト。一括更新・帳票作成・メール送信などをデザイナの中で書き、画面のボタンや定期実行で動かす

### プロジェクト構成

- [概略](JP/overview/overview.md)
- [Visual Studio ソリューション構成](JP/overview/vs_projects.md)
- [ユーザーコード](JP/user_code/user_code.md)

### ライセンス登録詳細

- [ライセンスについて（種別と登録方法の全体）](JP/overview/about_license.md)
- [オンライン登録](JP/overview/license_online_registration.md) / [オフライン登録](JP/overview/license_web_registration.md)
- [Windows CLI 登録](JP/overview/licence_windows_cli_registration.md) / [Linux 登録](JP/overview/license_linux_registration.md)
- [ドメインライセンス登録](JP/overview/domain_license_registration.md) / [解除](JP/overview/domain_license_cancellation.md)
- [LicenseRegister アプリ](JP/overview/license_license_register_application.md)

---

## 6. リリースノート

- [破壊的変更一覧](JP/breaking_changes/breaking_changes.md)

---

## 動画

- [動画ガイド一覧](JP/movies.md)

---

## ライセンス情報

Codeer.LowCode.Blazor のライセンスは以下の通りです。

- **試用版**: 評価目的のみ 30 日間無料
- **商用利用**: 開発・本番運用ともにライセンス購入が必要
- **コミュニティ利用**: 申請により無償ライセンス発行（[Codeer](https://www.codeer.co.jp/LowCode) へお問い合わせ）

詳細:

- [ソフトウェアライセンス契約書（原本・英語）](https://www.nuget.org/packages/Codeer.LowCode.Blazor/1.0.9/License)
- [日本語版](JP/LicenseJP.md)（※英語版と齟齬がある場合は英語版が優先）
- [ライセンス種別と登録方法の全体](JP/overview/about_license.md)

ご購入・お問い合わせ: [codeer.co.jp/LowCode](https://www.codeer.co.jp/LowCode)

---

## 免責事項

本リポジトリに掲載するすべての情報・成果物（ドキュメント、サンプルコード、サンプルアプリケーション、テンプレート、設定例、画像等）は現状有姿 (AS IS) で提供され、内容の正確性・完全性・最新性・特定目的への適合性を含め、いかなる保証もありません。記載内容は製品のバージョンアップ等により予告なく変更されることがあります。

これらを参考・利用・流用したこと（サンプルやテンプレートを元に構築したアプリケーションの動作・運用を含む）に起因するいかなる損害についても、Codeer は一切の責任を負いません。利用はすべて利用者自身の責任と判断で行ってください。

なお、Claude Code 用ワークスペースはデザイナ（Tools > AI Workspace）から展開する方式です。利用時の注意（AI ツールによるデータ送信等）は [ClaudeCode/README.md](ClaudeCode/README.md) を参照してください。
