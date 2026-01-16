using Microsoft.AspNetCore.Mvc;
using Orchestrator;

namespace SalaryIntegration.Controllers
{
    [ApiController]
    [Route("api/salary")]
    public class SalaryController : ControllerBase
    {
        private readonly ISalaryOrchestrator _orchestrator;

        public SalaryController(ISalaryOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        [HttpPost("process")]
        public async Task<IActionResult> Process(ProcessRequest request)
        {
            var jobId = await _orchestrator.StartAsync(request);
            return Ok(new { jobId, status = "IN_PROGRESS" });
        }
    }
}
