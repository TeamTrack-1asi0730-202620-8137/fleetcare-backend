using Fleet.Care.Platform.Iam.Application.QueryServices;
using Fleet.Care.Platform.Iam.Interfaces.Rest.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fleet.Care.Platform.Iam.Interfaces.Rest;
[Authorize]
[ApiController]
[Route("api/v1/users")]
public class UsersController(IUserQueryService users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok((await users.GetAllAsync(ct)).Select(UserResource.From));
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) => (await users.GetByIdAsync(id, ct)) is { } u ? Ok(UserResource.From(u)) : NotFound();
}
