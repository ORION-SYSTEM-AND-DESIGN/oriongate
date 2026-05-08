using Dapper;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Repositories
{
    public class ReportRepository : BaseRepository, IReportRepository
    {

        private string logFile;
        public ReportRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        public async Task<IEnumerable<GenericVModel>> GetReportDataAsync(RptFilterModel req)
        {
            var resp = new List<GenericVModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Code", req.Code);
                    parameters.Add("@DateFrom", req.DateFrom);
                    parameters.Add("@DateTo", req.DateTo);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericVModel>("Sp_Reports", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ReportRepository.GetReportDataAsync", ex);
                resp.Add(new GenericVModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<IEnumerable<MonitorsummaryListModel>> GetMonitoringSummaryDataAsync(OutTxnFilterModel req)
        {
            var resp = new List<MonitorsummaryListModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DateFrom", req.DateFrom);
                    parameters.Add("@DateTo", req.DateTo);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<MonitorsummaryListModel>("SP_Monitoring_Summary", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ReportRepository.GetMonitoringSummaryDataAsync", ex);
                resp.Add(new MonitorsummaryListModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> GetKPISummaryDataAsync(OutTxnFilterModel req)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DateFrom", req.DateFrom);
                    parameters.Add("@DateTo", req.DateTo);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("SP_KPI_Summary", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ReportRepository.GetKPISummaryDataAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
    }
}
