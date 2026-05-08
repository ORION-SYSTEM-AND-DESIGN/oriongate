using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.SqlClient;

namespace OrionGate.DBL.Repositories
{
    public abstract class BaseRepository
    {
        protected string _connString;
        protected string _logFile;
        protected int _dbType;
        public BaseRepository(string connectionString, int dbType, string logFile)
        {
            _connString = connectionString;
            _dbType = dbType;
            _logFile = logFile;
        }

        public IDbConnection GetDbConnection()
        {
            if (_dbType == 0)
                return new SqlConnection(_connString);
            else if (_dbType == 2)
                return new OracleConnection(_connString);
            else
                throw new Exception("Database type not supported!");
        }

        public string DeleteStatement(string tableName, string idColumn, int dbType = 0)
        {
            if (dbType == 2)
                return string.Format("Delete From {0} Where {1} = :d", tableName, idColumn);
            else
                return string.Format("Delete From {0} Where {1} = @Id", tableName, idColumn);
        }

        public string FindStatement(string tableName, string idColumn, int dbType = 0)
        {
            if (dbType == 2)
                return string.Format("Select * From {0} Where {1} = :Id", tableName, idColumn);
            else
                return string.Format("Select * From {0} Where {1} = @Id", tableName, idColumn);
        }

        public string FindStatement(string tableName, string idColumn, int top, int dbType = 0)
        {
            if (dbType == 2)
                return string.Format("Select top {2} * From {0} Where {1} = :Id", tableName, idColumn, top);
            else
                return string.Format("Select top {2} * From {0} Where {1} = @Id", tableName, idColumn, top);
        }

        public string GetAllStatement(string tableName)
        {
            return string.Format("Select * From {0}", tableName);
        }

        public string GetAllStatement(string tableName, int top)
        {
            return string.Format("Select top {1} * From {0}", tableName, top);
        }

    }
}
