using System.Net.Mime;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionApiService.Subscriptions.Domain.Model.Commands;
using SubscriptionApiService.Subscriptions.Domain.Model.Queries;
using SubscriptionApiService.Subscriptions.Domain.Services.Commands;
using SubscriptionApiService.Subscriptions.Domain.Services.Queries;
using SubscriptionApiService.Subscriptions.Interfaces.REST.Resources;

namespace SubscriptionApiService.Subscriptions.Interfaces.REST;


[Controller]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class SubscriptionController(
    ISubscriptionCommandService subscriptionCommandService,
    ISubscriptionQueryService subscriptionQueryService
    ): ControllerBase
{
    [HttpPost("subscribe")]
    [Authorize]
    public async Task<IActionResult> SubscribePlan(
        [FromBody] SubscribeResource request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;

        //var userId = await tokenService.ValidateToken(token!);
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var command = new SubscribeUserCommand(
            UserId: userId,
            PlanId: request.PlanId,
            PhoneNumber: request.PhoneNumber,
            Otp: request.Otp
        );

        var result = await subscriptionCommandService.Handle(
            command,
            cancellationToken
        );

        if (!result)
            return BadRequest(new
            {
                message = "No se pudo completar el pago. Verifica los datos de Yape."
            });

        return Ok(new
        {
            message = "¡Pago realizado correctamente! Tu suscripción está activa."
        });
    }



    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetSubscribeMe()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;

        //var userId = await tokenService.ValidateToken(token!);
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        //if (userId is null)
        //    return Unauthorized();

        var subscription = await subscriptionQueryService.Handle(new GetSubscriptionByUserIdQuery(userId));
        if (subscription is null) 
            return NotFound(new { message = "El usuario no tiene una suscripción activa." });
        
        return Ok(subscription);
    }
}