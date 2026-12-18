namespace Architecture.Web;

[Route("api/users")]
public sealed class UserController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost]
    public Task<IActionResult> Add(AddUserRequest request) => Mediator.HandleAsync<AddUserRequest, long>(request).ApiResult();

    [HttpDelete("{id:long}")]
    public Task<IActionResult> Delete(long id) => Mediator.HandleAsync(new DeleteUserRequest(id)).ApiResult();

    [HttpGet("{id:long}")]
    public Task<IActionResult> Get(long id) => Mediator.HandleAsync<GetUserRequest, UserModel>(new(id)).ApiResult();

    [HttpGet("grid")]
    public Task<IActionResult> Grid([FromQuery] GridUserRequest request) => Mediator.HandleAsync<GridUserRequest, Grid<UserModel>>(request).ApiResult();

    [HttpPatch("{id:long}/inactivate")]
    public Task<IActionResult> Inactivate(long id) => Mediator.HandleAsync(new InactivateUserRequest(id)).ApiResult();

    [HttpGet]
    public Task<IActionResult> List() => Mediator.HandleAsync<ListUserRequest, IEnumerable<UserModel>>(new()).ApiResult();

    [HttpPut("{id:long}")]
    public Task<IActionResult> Update(long id, UpdateUserRequest request) => Mediator.HandleAsync(request with { Id = id }).ApiResult();
}
