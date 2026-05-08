using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.Threading.Tasks;
namespace OrionGateSTPA.Controllers
{
    //[Route("request/api/v1/[Action]")]
    [Route("[controller]/[Action]")]
    [ApiController]
    public class RequestController : ControllerBase
    {

        private Bl bl;
        public RequestController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            bl.LogFile = dbConn.Value.LogFile;
        }

        [HttpPost]
        public ResponseData CreateAuthheaderFinal([FromBody] ApiRequest requestData)
        {
            try
            {
                return bl.ApiLoginRequestTestAsync(requestData);
            }
            catch (Exception ex)
            {
                return Util.CreateApiErrorResponse("Api.Request.CreateAuthheader", ex);
            }

        }
        [HttpPost]
        public async Task<ResponseData> CreateAuthheader3([FromBody] ApiRequest requestData)
        {
            try
            {
                return await bl.ApiLoginRequestAsync(requestData);
            }
            catch (Exception ex)
            {
                return Util.CreateApiErrorResponse("Api.Request.CreateAuthheader", ex);
            }
        }


    }
}
