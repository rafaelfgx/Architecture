namespace Architecture.Web;

[Route("api/examples")]
public sealed class ExampleController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost]
    public Task<IActionResult> Add(AddExampleRequest request) => Mediator.HandleAsync<AddExampleRequest, long>(request).ApiResult();

    [HttpDelete("{id:long}")]
    public Task<IActionResult> Delete(long id) => Mediator.HandleAsync(new DeleteExampleRequest(id)).ApiResult();

    [HttpGet("{id:long}")]
    public Task<IActionResult> Get(long id) => Mediator.HandleAsync<GetExampleRequest, ExampleModel>(new(id)).ApiResult();

    [HttpGet("grid")]
    public Task<IActionResult> Grid([FromQuery] GridExampleRequest request) => Mediator.HandleAsync<GridExampleRequest, Grid<ExampleModel>>(request).ApiResult();

    [HttpGet]
    public Task<IActionResult> List() => Mediator.HandleAsync<ListExampleRequest, IEnumerable<ExampleModel>>(new()).ApiResult();

    [HttpPut("{id:long}")]
    public Task<IActionResult> Update(long id, UpdateExampleRequest request) => Mediator.HandleAsync(request with { Id = id }).ApiResult();
}
