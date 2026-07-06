using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisitorRequestWebAPI.Data.Interfaces;
using VisitorWebApi.Core.Models;

namespace VisitorRequestWebAPI.Controllers
{
    [Authorize]

    [Route("api/[controller]")]

    [ApiController]
    public class VisitorController : ControllerBase
    {
        private readonly IVisitorRepository _repo;
        
        private readonly ILogger<VisitorController>
            _logger;

        public VisitorController(

            IVisitorRepository repo,

            ILogger<VisitorController> logger
        )
        {
            _repo = repo;

            _logger = logger;
        }

        [HttpGet("GetAllRequests")]
        public async Task<IActionResult>
            GetAllRequests()
        {
            try
            {
                var data =
                    await _repo.GetAllRequests();

                return Ok(data);
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while getting all requests"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpGet("GetPendingRequests")]
        public async Task<IActionResult>
            GetPendingRequests()
        {
            try
            {
                var data =
                    await _repo.GetPendingRequests();

                return Ok(data);
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while getting pending requests"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpPost("AddRequest")]
        public async Task<IActionResult>
            AddRequest(
                [FromBody]
                VisitorRequest request
            )
        {
            try
            {
                if (!ModelState.IsValid)

                    return BadRequest(
                        ModelState
                    );

                var result =
                    await _repo.AddRequest(
                        request
                    );

                return result > 0

                    ? Ok()

                    : BadRequest(
                        "Failed to add request."
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while adding request"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpPut("UpdateRequest")]
        public async Task<IActionResult>
            UpdateRequest(
                [FromBody]
                VisitorRequest request
            )
        {
            try
            {
                if (!ModelState.IsValid)

                    return BadRequest(
                        ModelState
                    );

                if (request.RequestId <= 0)

                    return BadRequest(
                        "Invalid Request ID."
                    );

                var result =
                    await _repo.UpdateRequest(
                        request
                    );

                return result > 0

                    ? Ok()

                    : BadRequest(
                        "Only Pending requests can be edited."
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while updating request"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpDelete("DeleteRequest/{id}")]
        public async Task<IActionResult>
            DeleteRequest(int id)
        {
            try
            {
                if (id <= 0)

                    return BadRequest(
                        "Invalid Request ID."
                    );

                var result =
                    await _repo.DeleteRequest(id);

                return result > 0

                    ? Ok()

                    : BadRequest(
                        "Only Pending requests can be deleted."
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while deleting request"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpPut("ApproveRequest/{id}")]
        public async Task<IActionResult>
            ApproveRequest(int id)
        {
            try
            {
                if (id <= 0)

                    return BadRequest(
                        "Invalid Request ID."
                    );

                var result =
                    await _repo.ApproveRequest(id);

                return result > 0

                    ? Ok()

                    : BadRequest(
                        "Approval failed."
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while approving request"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpPut("RejectRequest")]
        public async Task<IActionResult>
            RejectRequest(
                [FromBody]
                RejectDto dto
            )
        {
            try
            {
                if (dto.Id <= 0)

                    return BadRequest(
                        "Invalid Request ID."
                    );

                if (
                    string.IsNullOrWhiteSpace(
                        dto.Remarks
                    )
                )

                    return BadRequest(
                        "Reject remarks are mandatory."
                    );

                if (
                    dto.Remarks.Length > 250
                )

                    return BadRequest(
                        "Remarks cannot exceed 250 characters."
                    );

                var result =
                    await _repo.RejectRequest(
                        dto.Id,
                        dto.Remarks
                    );

                return result > 0

                    ? Ok()

                    : BadRequest(
                        "Rejection failed."
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while rejecting request"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }

        [HttpGet("GetRequestById/{id}")]
        public async Task<IActionResult>
            GetRequestById(int id)
        {
            try
            {
                if (id <= 0)

                    return BadRequest(
                        "Invalid Request ID."
                    );

                var data =
                    await _repo.GetRequestById(id);

                if (data == null)

                    return NotFound();

                return Ok(data);
            }

            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Error while getting request by id"
                );

                return StatusCode(

                    500,

                    "Internal Server Error"
                );
            }
        }
    }

    public class RejectDto
    {
        public int Id { get; set; }

        public string Remarks { get; set; }
    }
}