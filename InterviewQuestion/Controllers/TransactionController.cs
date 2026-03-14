using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InterviewQuestion.DataObjects;
using InterviewQuestion.Services;

namespace InterviewQuestion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransactionController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpPost("transfer")]
        [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
        {
            var response = await _transferService.TransferAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
