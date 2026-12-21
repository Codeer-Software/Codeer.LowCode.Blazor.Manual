void InitData()
{
    //列。モジュールの項目を指定した列は、その項目の設定 (型・見出し・書式) を借りる。同じ名前の列は増えないので、初期化のたびに呼んでよい
    Grid.AddColumn("商品コード", "商品マスタ", "商品コード");
    Grid.AddColumn("商品名", "商品マスタ", "商品名");
    Grid.AddColumn("価格", "商品マスタ", "価格");
    //名前だけの列は文字の列。行のデータに無い名前なので空で出て、保存のスクリプトも読まない
    var memo = Grid.AddColumn("メモ");
    memo.Label = "メモ (保存しない列)";
    memo.Width = 200;
    memo.CanSort = false;

    LoadRows();
}

//一覧は自分では読まないので、ここで読んで渡す
void LoadRows()
{
    var search = new ModuleSearcher<商品マスタ>();
    search.OrderBy(e => e.商品コード.Value);
    Grid.SetRows(search.ExecuteRaw());
    ShowState();
}

void AddCategory()
{
    var category = Grid.AddColumn("カテゴリ", "商品マスタ", "カテゴリ");
    category.Width = 140;
}

void RemoveCategory()
{
    Grid.RemoveColumn("カテゴリ");
}

//一覧は自分では保存しないので、変更した行を取り出してここで保存する
void Save()
{
    var count = 0;
    foreach (var row in Grid.GetModifiedRows())
    {
        var item = new 商品マスタ();
        item.Id.Value = row["Id"].Value;
        item.Reload();
        item.商品コード.Value = row["商品コード"].Value;
        item.商品名.Value = row["商品名"].Value;
        item.価格.Value = row["価格"].Value;
        if (Grid.GetColumn("カテゴリ") != null) item.カテゴリ.Value = row["カテゴリ"].Value;
        item.Submit();
        count++;
    }
    LoadRows();
    Toaster.Success(count + " 行を保存しました");
}

void Reject()
{
    Grid.RejectChanges();
    ShowState();
}

void ShowState()
{
    State.Value = "変更した行: " + Grid.GetModifiedRows().Count;
}

void Grid_OnDataChanged()
{
    ShowState();
}
