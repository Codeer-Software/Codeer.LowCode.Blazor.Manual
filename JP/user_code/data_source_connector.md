# データソースのコネクターを作る

SQL の DB ではないデータ (外部のサービスの API など) を、モジュールのデータソースにするための C# の拡張点です (1.3.76 以降)。
コネクターを 1 つ書いて登録すると、そのサービスの表が DB のテーブルと同じようにモジュールになり、一覧・検索・詳細・保存・集計といった操作がサービスの読み書きになります。

- 実装するのは `IDataSourceConnector` (名前空間 `Codeer.LowCode.Blazor.DataIO.Connectors`)
- 権限・論理削除・リンク・一覧での検索は、本体が「表と列の言葉の問い合わせ」に直してから渡します。コネクターは、それを自分のサービスの API に訳すだけです
- 公開しているコネクター ([NetSuite](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.NetSuite)・[Pleasanter](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.Pleasanter)・[FileMaker](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.FileMaker)・[kintone](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.Kintone)・[desknet's NEO](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.DeskNets)・[Salesforce](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.Salesforce)・[Microsoft 365 (SharePoint のリスト)](https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Connectors.M365)) はこの口の実装で、ソースが実例になります

このページは約束の全体を説明します。型とプロパティごとの細かい約束は、それぞれの doc コメントに書いてあります。

## 全体の流れ

```
画面の操作 → 本体 (権限・論理削除・リンクを問い合わせに合成) → コネクター → サービスの API
```

1. アプリの設定のデータソースに、種別 `Connector` で登録する
2. `IDataSourceConnector` を実装する
3. アプリとデザイナの `DbAccessor` にコネクターを渡す
4. デザイナで、コネクターが返す表からモジュールを作る (DB のテーブルと同じ手順)

## 1. データソースの設定

`DataSourceType` は `Connector`。`ConnectionString` の中身はコネクターが決めます (本体は解釈しません)。

```json
{
  "Name": "MyService",
  "DataSourceType": "Connector",
  "ConnectionString": "Provider=MyService;Url=https://example.com/;ApiKey=..."
}
```

1 つのアプリに製品の違うコネクターを並べられるので、接続文字列の先頭に `Provider=...;` のような目印を入れて、自分のデータソースだけを拾うようにします。

## 2. 実装するもの

```csharp
public interface IDataSourceConnector
{
    string DataSourceName { get; }
    Task<List<DbTableDefinition>> GetTableDefinitionsAsync();
    Task<DbTableDefinition?> GetTableDefinitionAsync(string tableName);
    Task<ConnectorSelectResult> SelectAsync(ConnectorSelectQuery query);
    Task<ConnectorAggregateResult> AggregateAsync(ConnectorAggregateQuery query);
    Task<ConnectorInsertResult> InsertAsync(ConnectorInsertCommand command);
    Task<ConnectorUpdateResult> UpdateAsync(ConnectorUpdateCommand command);
    Task<ConnectorDeleteResult> DeleteAsync(ConnectorDeleteCommand command);
}
```

必須は**表の定義と読み出し**です。集計・結合・一覧での検索 (exists)・書き込みは、サービスにできなければ例外で断って構いません (その操作がエラーになります)。
できない操作は、利用者に分かる文言の例外にして、コネクターの文書に書いておきます。

| メンバー | 内容 |
|---|---|
| `DataSourceName` | 受け持つデータソースの名前 (設定の `Name`) |
| `GetTableDefinitionsAsync` | 全部の表の定義。呼ぶのはデザイナだけ (アプリの実行中は呼ばれません) |
| `GetTableDefinitionAsync` | 表 1 つの定義。無ければ null。返す定義の `Name` には、渡された名前をそのまま入れます |
| `SelectAsync` | 行を読む |
| `AggregateAsync` | 集計する |
| `InsertAsync` / `UpdateAsync` / `DeleteAsync` | 1 行ずつ書く |

### 表の定義

表は `DbTableDefinition` (`Name` と `Columns`)、列は `DbColumnDefinition` です。

| プロパティ | 約束 |
|---|---|
| `Name` | 列の名前。モジュールの DbColumn と、大文字・小文字まで一致。問い合わせの列はこの名前で来ます |
| `NetTypeFullName` | 値の .NET の型 (`typeof(decimal).FullName` など)。本体は値をこの型に直して渡し、コネクターはこの型で返します。使えるのは bool・整数・float / double / decimal・string・DateTime・DateOnly・TimeOnly・TimeSpan・DateTimeOffset・Guid など |
| `RawDbTypeName` | 本体は解釈しません。コネクターが自分の列の種類の印に使えます |
| `IsNullable` | 空の値を書ける列は true (既定が false なので、書ける列では必ず true を入れる)。false の列には、デザイナが必須を提案します |
| `IsUtcInstant` | DateTime の列が UTC の時点なら true (下の「日時」) |

本体は、1 回の要求の中では表ごとに 1 回だけ定義を読みます。要求をまたいで持っておくかはホスト次第なので、定義を読むのが遅いサービスは、コネクターの側で持っておきます。

## 3. 共通の約束

### 空の値

- 「空」は値が無いこと (null) です。長さ 0 の文字は、空ではない値です
- 値は表の定義の型で渡り、同じ型で返します。空は null のままです (既定値に置き換えません)
- null と長さ 0 の文字を区別しないサービスは、読み出しでは null を返し、長さ 0 の文字の書き込みは空として書きます

### 日時

DateTime の列は、列ごとに `IsUtcInstant` で扱いを約束します。

| `IsUtcInstant` | 扱い |
|---|---|
| true | UTC で読み書きする。受け取る値は `Kind` が Local なら `ToUniversalTime` で直し、Utc / Unspecified はそのまま UTC の時刻として扱う。返す値は UTC の時刻 |
| false | 時刻の数字をそのまま読み書きする (時差の換算をしない) |

どちらの列も、返す値の `Kind` は Utc か Unspecified にします (Local で返すと、画面に届くまでに時刻がずれます)。
true の列に付ける日時フィールドは「UTC で保存」をオンにします (デザイナは既定でオンにします)。

### 書き込みとトランザクション

コネクターへの書き込みはトランザクションに入りません。1 行ずつ確定し、保存が途中で失敗しても、先に書いた行は残ります。
本体は、残った行を保存の結果の `ModuleSubmitResult.UnrevertedRecords` に載せます (利用者への案内はホストが作ります)。

載るのは、コネクターの呼び出しが例外なく戻った書き込みだけです。
サービスには書けたのに例外で終わることがあるコネクターは、その例外のメッセージに「書き込み済みかもしれない」ことを入れてください。

## 4. 読み出し (`SelectAsync`)

`ConnectorSelectQuery` を受け取って、`ConnectorSelectResult` を返します。

| `ConnectorSelectQuery` | 内容 |
|---|---|
| `Source` | どの行か (主の表 `TableName`・結合 `Joins`・条件 `Where`) |
| `Columns` | 読む列。結果の 1 行は、この順・この数の値の配列 |
| `OrderBy` | 並び。空なら順は決めない |
| `Limit` | 読む行の数の上限。null なら全部。0 も来ます (行は返さず、件数だけ) |
| `Offset` | 読み飛ばす行の数 (ページの頭) |
| `IncludeTotalCount` | true なら、上限・読み飛ばしを当てる前の件数 `TotalCount` も返す |

- 行の値の数が `Columns` と違う・求められた `TotalCount` が無いと、本体は例外にします
- `Source.Where` には、**権限 (行の閲覧条件) と論理削除の除外まで合成してあります**。コネクターは足しも外しもしません
- 列は `ConnectorColumnRef` (`Name` と `JoinId`)。`JoinId` が null なら主の表、値があればその番号の結合の表の列です

### 並び

空の値の位置と、文字の並び (照合順序) は、データソースに従います。
行を手元で並べるコネクターは、**空を昇順で後ろ**に置きます (データソースに並べさせる問い合わせと手元で並べる問い合わせが混ざるなら、手元でもデータソースと同じ位置に置く)。

1 回の読み出しを複数の要求に分けるコネクターは、自分でキーを足して順を固定します (並びで行が一意に決まるとは限りません)。

### 結合 (`ConnectorJoin`)

リンク先の表示名などを読むための左外部結合です。`FromColumn` の値と、結合する表の `ToColumnName` の値が等しい行を結びます (無ければ、結合した表の列は空)。

- 結合は `JoinId` で区別します (同じ表が 2 回結合されることがあります。`Joins` の中の位置ではありません)
- `ToColumnName` の値は、結合する表で一意である前提です
- `CompareAsText` が true なら、両辺を文字にして比べます (数の列と文字の列を結ぶとき)
- `Joins` に入るのは、問い合わせの中で使う結合と、その元になる結合だけです

サービスに結合が無ければ、主の表を読んでから、結合先を値で読んで手元で結ぶ、という実装になります。

### 条件 (`ConnectorCondition`)

条件は木になっています。種類は次のものだけです。

| 型 | 意味 |
|---|---|
| `ConnectorAndCondition` / `ConnectorOrCondition` | 全部に合う / どれかに合う。子は 2 つ以上。and の直下に and・or の直下に or は来ません |
| `ConnectorCompareCondition` | 列と値の比較 (`Equal`・`NotEqual`・`LessThan`・`LessThanOrEqual`・`GreaterThan`・`GreaterThanOrEqual`)。値は null になりません |
| `ConnectorInCondition` | 列の値が、値の並びのどれかに等しい (`IsNot` ならどれにも等しくない)。並びは空にならず、null も入りません |
| `ConnectorContainsCondition` | 列の文字が `Text` を含む (`IsNot` なら含まない)。`%` や `_` は普通の文字。`Text` は長さ 0 になりません |
| `ConnectorIsNullCondition` | 列の値が空である (`IsNot` なら空でない) |
| `ConnectorExistsCondition` | 合う行が、別の表 (同じデータソース) にある (`IsNot` なら無い)。一覧の項目での検索 |
| `ConnectorOuterColumnCondition` | exists の中の列と、1 つ外側の問い合わせの列の比較。exists の中にだけ来ます |
| `ConnectorNoRowsCondition` | どの行も合わない。`Where` の根にだけ来ます (全部の行は `Where` が null) |

本体が先に整えているので、コネクターの側は次のことを当てにできます。

- **否定は葉だけ**が持ちます (`IsNot`、または逆の比較)。and / or / not の組み合わせは、本体が畳んでから渡します
- **列の値が空の行は、比較・In・部分一致に合いません** (`NotEqual` でも `IsNot` でも合わない)。空かどうかは `ConnectorIsNullCondition` で来ます
- そのため、サービスが返す「不明」(空の値との比較) は、偽として扱って構いません
- 条件の値は、表の定義の列の型の値です

文字の等しさ・大小・部分一致で大文字と小文字を区別するかは、データソースに従います。
サービスの検索が文字の並びの一致と違う (語の単位で探すなど) ときは、どう違うかをコネクターの文書に書いてください。行の閲覧条件にその検索を使った設計では、その違いが「見える行の違い」になります。

**Id での 1 件の読み出し**は、Id の列の `Equal` の比較が、`Where` の根の and の直下 (またはそれ単体) に入った形で来ます。
1 件を取る API を持つサービスはこれで見分けられます。その API で読んだ行にも、残りの条件 (論理削除の除外・閲覧条件) を当ててください。

**一覧の項目での検索 (exists)** は、`Source` の条件の中に、外側の行との結び付き (`ConnectorOuterColumnCondition`) と、子の表の行の閲覧条件まで入っています。
結び付きは、ふつう `Source.Where` の直下に `Equal` で 1 つ来ます。それ以外の形しか扱えないなら、例外で断ります。

### 条件をサービスに渡しきれないとき

サービスの検索で表せない条件は、広めに読んでから手元で絞る、という実装ができます。そのときは次の 2 つを守ります。

- サービスに渡す絞り込みは、**合う行を必ず含む**ものにする (サービスが行を落とすと、手元では戻せません)
- 読んだ行に、**条件の全体**を手元で当て直す (権限と論理削除の除外も条件に入っているので、当て直さないと見えてはいけない行が見えます)

手元で読む行の数には上限を設けて、超えたら切り捨てずにエラーにします。

## 5. 集計 (`AggregateAsync`)

`ConnectorAggregateQuery` を受け取って、`ConnectorAggregateResult` を返します。

| `ConnectorAggregateQuery` | 内容 |
|---|---|
| `Source` | どの行を集計するか (読み出しと同じ) |
| `Groups` | 軸。空なら全体で 1 行 |
| `Measures` | 集計する値 (`Count`・`CountDistinct`・`Sum`・`Avg`・`Min`・`Max`)。空の値は数えない・足さない |
| `Having` | 集計した値での絞り込み |
| `OrderBy` | 並び。先頭から順に当てる。本体がすべての軸を含めて渡すので、コネクターは渡された順に当てるだけです |
| `Limit` | 返す行の数の上限 |
| `WithinGroupsOf` | 集計する行を、別の集計の結果で絞る (「売上の上位 10 社だけで、取引先 × 月の表を作る」など) |

- 軸 (`ConnectorAggregateGroup`) は、列の値ごと、または日付・日時の区切り (`Bucket`: 年・四半期・月・週・日・時) ごと。週は月曜始まり。`FiscalYearStartMonth` は年度の始まりの月、`UtcOffsetMinutes` は区切る前に足す時差です
- `DisplayColumn` のある軸は、軸の値に対応する表示名 (リンク先の表示項目) も返します
- 結果の 1 行 (`ConnectorAggregateRow`) は、`GroupValues`・`GroupDisplayValues`・`MeasureValues` を、それぞれ問い合わせの順・同じ数で返します
- `TotalCount` は集計の対象になった元の行の数、`GroupCount` は絞り込みの後・上限を当てる前の行の数です

サービスに集計が無ければ、条件に合う行を読んで手元で集計します (公開しているコネクターが実例です)。

## 6. 書き込み

### 追加 (`InsertAsync`)

`Values` (書く列と値) で 1 行足し、足した行のキーの列の値を `KeyValues` に返します (`KeyColumnNames` と同じ数・同じ順。空は不可)。
Id の列が `Values` に入るのは、Id を利用者が決める設計のときだけです。

### 更新 (`UpdateAsync`)

`Key` の行を、`ExpectedVersion` と `Where` にも合うときだけ書き換えます。論理削除と、その取り消しもこれで来ます。

- 書き換えたかを `IsUpdated` で返します。合う行が無ければ false (サービスが版の不一致・行が無いことをエラーで返すときも、例外にせず false)
- `ExpectedVersion` は楽観ロックの列と、読んだときの値です。版つきの更新を持つサービスは、その API にそのまま渡します
- 条件つきの更新を持たないサービスは、合う行があるかを先に読んで確かめてから書いて構いません

### 削除 (`DeleteAsync`)

`Key` の行を消します (物理削除)。合う行が無ければ、例外にせず何もしません。

## 7. 登録

アプリ (サーバー) とデザイナの両方で、本体に渡す `DbAccessor` (パッケージ `Codeer.LowCode.Blazor.DbAccess`) の `Connectors` にコネクターを渡します。

```csharp
var dbAccess = new DbAccessor(dataSources)
{
    Connectors = dataSources
        .Where(e => e.DataSourceType == DataSourceType.Connector && e.ConnectionString.StartsWith("Provider=MyService;"))
        .Select(e => new MyServiceConnector(e))
        .ToArray(),
};
```

- 製品の違うコネクターを並べられます。同じデータソース名が 2 つあると例外です
- デザイナは `IDbAccessorFactory` の実装で同じように渡します。デザイナは起動時に `GetTableDefinitionsAsync` で表を読み、DB のテーブルと同じ手順でモジュールを作れるようにします
- `IDbAccessor` を自分で実装している・包んでいる (ログなど) ホストは、`GetConnector(dataSourceName)` でコネクターを返し (包む実装は内側へ転送し)、そのデータソースを `GetDataSource` では返さないようにします

デザイナが毎回サービスに表の定義を取りに行くと遅い・つながらない環境で開けない、というときは、定義をファイルに保存して配る作りにできます。
デザインのプロジェクトの「サーバー専用ファイル」(デザインと一緒にアプリへ配られ、画面には送られないファイル) に書けます (公開しているコネクターの「メタ情報」が実例です)。接続文字列・鍵は入れません。

## 8. 使えない機能

コネクターのデータソースは SQL のデータソースではないので、SQL を前提にした機能は使えません (エラーになります)。

- QueryField のモジュール
- SQL 文の ExecuteSqlField (ストアドプロシージャの種類のものは、下の「名前で呼ぶ処理」に流せます)
- 退避つきの削除
- JSON の列の中の値での条件・並び

データソースをまたぐリンク・一覧 (DB のテーブルとコネクターの表の組み合わせ) は、別々の問い合わせで読むので使えます。ただし、一覧の項目での検索がデータソースをまたぐ形は使えません。

## 9. 名前で呼ぶ処理 (任意)

サービスに登録したスクリプト・手続きを呼べるデータソースは、`IDataSourceProcedureConnector` も実装します。
本体は、そのデータソースのモジュールにある ExecuteSqlField のうち、種類がストアドプロシージャのものを `CallProcedureAsync` に渡します。

- `ConnectorProcedureCall`: `Name` (設定の文)・`Arguments` (入力 / 入出力のパラメータ)・`OutputNames` (出力 / 入出力のパラメータ)
- `ConnectorProcedureResult`: `ReturnValue` と、`OutputNames` と同じ順の `OutputValues`
- 引数の値は、フィールドが持っている値のままです (データソースに列の型が無いので、本体は型を変えません)
- 実装していないコネクターでは、その ExecuteSqlField のある行の書き込みは、その行を書く前にエラーになります

## 作るときの手がかり

- 最初は表の定義と読み出し (条件・並び・ページ・件数) から。モジュールを作って一覧が出るところまでを先に通します
- サービスにできないことを、黙って違う結果にしない (例外にする)。特に、条件を渡しきれないのに絞り直さない・行を上限で切り捨てる、は見える行が変わります
- テストは、本体の読み書き (`ModuleDataIO`) を通して、コネクターにどんな問い合わせが来るかを確かめる形にすると、本体の約束とのずれに気付けます (公開しているコネクターのテストが実例です)
