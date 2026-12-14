# 入力 UX のパターン

フォームの入力体験を向上させる各種パターン。検証・連動・自動計算・既定値・キー操作などをスクリプトと宣言の組み合わせで実現します。

---

## 入力検証

<img src="../../Image/web/patterns/input_validation.png" alt="IsRequired と OnValidateInput" style="border: 1px solid #ccc;" width="800">

フィールドの `IsRequired: true` で必須入力、`OnValidateInput` スクリプトで独自検証を追加。検証 NG なら `SetError(message)` を呼んで赤枠 + エラーメッセージを表示。Submit 時は Elaphos が自動で全フィールドの検証を走らせる。

**標準パターン集の対応**: サイドバー **`入力UX/入力検証 → `ValidationSample``**

---
## 連動入力 (カスケーディング選択)

<img src="../../Image/web/patterns/input_cascade.png" alt="親フィールドの選択で子の選択肢が絞られる" style="border: 1px solid #ccc;" width="800">

`SelectField` / `RadioGroupField` の選択値に応じて、別フィールドの候補が動的に切り替わるパターン。スクリプトで親の `OnDataChanged` を契機に子の Candidates を組み立てる。

**標準パターン集の対応**: サイドバー **`入力UX/連動入力 → `CascadeInput``**

---
## 連動入力 (検索条件で宣言)

<img src="../../Image/web/patterns/input_cascade_search.png" alt="SearchCondition + FieldVariableMatch で宣言的に絞り込み" style="border: 1px solid #ccc;" width="800">

`SelectField.SearchCondition` に `FieldVariableMatchCondition` で「親フィールドの値で絞り込む」を**宣言的に**書ける (スクリプト不要)。マスタテーブルから動的に候補を引くケースに最適。

**標準パターン集の対応**: サイドバー **`入力UX/連動入力 (検索条件) → `CascadeInputBySearch``**

---
## 自動計算 (依存フィールド)

<img src="../../Image/web/patterns/input_calc.png" alt="入力値変更で別フィールドを自動更新" style="border: 1px solid #ccc;" width="800">

あるフィールドの `OnDataChanged` スクリプトで別フィールドの値を計算更新するパターン。数量 × 単価 = 小計、開始日 + 期間 = 終了日 などの典型ケース。

**標準パターン集の対応**: サイドバー **`入力UX/計算 → `CalcSample``**

---
## 既定値の自動セット

<img src="../../Image/web/patterns/input_default.png" alt="新規時に現在時刻・ログインユーザーなどを自動入力" style="border: 1px solid #ccc;" width="800">

新規作成時に `OnAfterInitialization` で `Field.Value = DateTime.Now` / `CurrentUser.Id.Value` などを入れる。または `DefaultValueAttribute` 系で宣言的に。Elaphos の予約名 `Creator` / `CreatedAt` は Elaphos 自動セットなので別途代入不要。

**標準パターン集の対応**: サイドバー **`入力UX/既定値 → `DefaultValueSample``**

---
## キーボードショートカット

<img src="../../Image/web/patterns/input_shortcut.png" alt="OnKeyDown でキー操作にアクション割当" style="border: 1px solid #ccc;" width="800">

`GridLayout.OnKeyDown` スクリプトでキー入力 (`Alt+S` 保存、`Ctrl+Enter` 送信、`Esc` クリア等) を受け取って、対応するアクションを実行。マウス操作なしで業務処理を完結させたい現場向け。

**標準パターン集の対応**: サイドバー **`入力UX/ショートカット → `ShortcutSample``**

---
## ファイル添付

<img src="../../Image/web/patterns/input_attach.png" alt="FileField でファイル添付" style="border: 1px solid #ccc;" width="800">

`FileField` でレコードに任意のファイルを添付。サーバー側 `appsettings.json` の `TemporaryFileTableInfo` + 一時ファイルテーブル + ファイル保存先 (`FileSystemStorages` など) の 3 点セット設定が必要 (JSON だけでは動かない)。保存先は Azure Blob Storage / Amazon S3 も選べる ([FileStorage (Extras)](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Extras/blob/main/docs/FileStorage.md))。

**標準パターン集の対応**: サイドバー **`入力UX/添付 → `AttachmentSample``**

---
## 画像アップロード + プレビュー

<img src="../../Image/web/patterns/input_image.png" alt="ImageField で画像アップロード + プレビュー" style="border: 1px solid #ccc;" width="800">

`ImageField` (= 画像専用 FileField) で画像のアップロードと**サムネプレビュー表示**を組み合わせる。商品画像・プロフィール写真などに。

**標準パターン集の対応**: サイドバー **`入力UX/画像 → `ImageUploadSample``**

---

## 関連ドキュメント

- [アプリ作成パターン一覧](patterns.md) ─ 全パターンのインデックス
- [モジュール定義の全体構造](../module/module.md)
- [Field リファレンス](../fields/)
