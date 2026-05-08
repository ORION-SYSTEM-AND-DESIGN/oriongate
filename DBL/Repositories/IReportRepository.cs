using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IReportRepository
    {
        Task<IEnumerable<GenericVModel>> GetReportDataAsync(RptFilterModel req);
        Task<IEnumerable<MonitorsummaryListModel>> GetMonitoringSummaryDataAsync(OutTxnFilterModel req);
        Task<GenericModel> GetKPISummaryDataAsync(OutTxnFilterModel req);
    }
}
