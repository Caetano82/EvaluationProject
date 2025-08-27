using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Application.Sales.Commands;
using Ambev.DeveloperEvaluation.Application.Sales.Queries;

namespace Ambev.DeveloperEvaluation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SalesController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<SaleDto>> Create([FromBody] CreateSaleRequest request)
        {
            var result = await _mediator.Send(new CreateSaleCommand(request));
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<SaleDto>> Update([FromRoute] Guid id, [FromBody] UpdateSaleRequest request)
        {
            var result = await _mediator.Send(new UpdateSaleCommand(id, request));
            return Ok(result);
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> CancelSale([FromRoute] Guid id)
        {
            await _mediator.Send(new CancelSaleCommand(id));
            return NoContent();
        }

        [HttpPost("{id:guid}/items/{itemId:guid}/cancel")]
        public async Task<IActionResult> CancelItem([FromRoute] Guid id, [FromRoute] Guid itemId)
        {
            await _mediator.Send(new CancelItemCommand(id, itemId));
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<SaleDto>> GetById([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new GetSaleByIdQuery(id));
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new ListSalesQuery(page, pageSize));
            return Ok(result);
        }
    }
}