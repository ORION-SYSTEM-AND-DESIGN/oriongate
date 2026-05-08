namespace OrionGate.DBL.Repositories
{
    public class TxnRepository : BaseRepository, ITxnRepository
    {

        private string logFile;
        public TxnRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        #region API

        #endregion

    }
}
