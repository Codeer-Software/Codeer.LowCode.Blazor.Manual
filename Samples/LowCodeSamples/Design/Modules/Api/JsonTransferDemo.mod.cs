// 試すための最初の内容を入れる (このページは DB を持たない。開き直すと最初の内容に戻る)
void DetailLayoutDesign_OnAfterInitialization()
{
    using var suspend = SuspendNotifyStateChanged();

    件名.Value = "オフィス移転に伴う什器一式";
    顧客名.Value = "サンプル商事株式会社";
    見積日.Value = DateOnly.FromDateTime(DateTime.Now);
    状態.Value = "作成中";
    備考.Value = "納期は 3 月末。搬入は土曜日を希望。";

    var row = 明細.AddRow();
    row.品名.Value = "オフィスデスク 1400";
    row.数量.Value = 12;
    row.単価.Value = 38000;

    row = 明細.AddRow();
    row.品名.Value = "オフィスチェア";
    row.数量.Value = 12;
    row.単価.Value = 24500;

    row = 明細.AddRow();
    row.品名.Value = "書庫 (3 段)";
    row.数量.Value = 4;
    row.単価.Value = 31000;
}
