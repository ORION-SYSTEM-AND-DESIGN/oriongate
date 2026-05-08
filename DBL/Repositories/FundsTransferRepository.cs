namespace OrionGate.DBL.Repositories
{
    public class FundsTransferRepository : BaseRepository, IFundsTransferRepository
    {


        private string logFile;
        public FundsTransferRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
    }
}
