using Codeer.LowCode.Blazor.DataIO;
using Codeer.LowCode.Blazor.Extras.Server.FileManagement;
using Codeer.LowCode.Blazor.DbAccess;

namespace LowCodeSamples.Server.Services
{
    public class DataService : IAuthenticationContext, IAsyncDisposable
    {
        public DbAccessor DbAccess { get; }
        public TemporaryFileManager TemporaryFileManager { get; }
        public CustomizedModuleDataIO ModuleDataIO { get; }

        public DataService()
        {
            DbAccess = new DbAccessor(SystemConfig.Instance.DataSources)
            {
                //1 つのリクエストで DB から読む量の上限 (値の大きさの概算。実際のメモリはこの数倍)。超えた読み出しはエラーになる。
                //サーバーのメモリに合わせて変える。0 にすると無制限
                MaxReadBytes = 1L << 30,
            };
            TemporaryFileManager = new TemporaryFileManager(DbAccess, SystemConfig.Instance.TemporaryFileTableInfo, FileStorageTable.Storages);
            ModuleDataIO = new CustomizedModuleDataIO(DesignerService.GetDesignData(), this, DbAccess, TemporaryFileManager);
        }

        //デモサイトは認証を持たないため、操作ユーザーは固定 (AppUser の Id=2 「佐藤 花子 (課長)」)。
        //承認フローの「自分の番」判定や CurrentUser 変数に使われる。実運用は Cookie 認証テンプレート (Starter) を使うこと
        public const string DemoUserId = "2";

        public Task<string> GetCurrentUserIdAsync()
            => Task.FromResult(DemoUserId);

        public async ValueTask DisposeAsync()
            => await DbAccess.DisposeAsync();
    }
}
