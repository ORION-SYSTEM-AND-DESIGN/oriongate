namespace OrionGate.DBL.Repositories
{
    public class AccountMngtRepository : BaseRepository, IAccountMngtRepository
    {
        private string logFile;
        public AccountMngtRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        #region Account Lookup


        #endregion
    }
}
