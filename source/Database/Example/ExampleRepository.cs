namespace Architecture.Database;

public sealed class ExampleRepository(Context context) : EFRepository<Example>(context), IExampleRepository
{
    private static readonly Expression<Func<Example, ExampleModel>> Model = entity => new ExampleModel(entity.Id, entity.Name);

    public Task<ExampleModel> GetModelAsync(long id) => Queryable.Where(entity => entity.Id == id).Select(Model).SingleOrDefaultAsync();

    public Task<Grid<ExampleModel>> GridAsync(GridParameters parameters) => Queryable.Select(Model).GridAsync(parameters);

    public async Task<IEnumerable<ExampleModel>> ListModelAsync() => await Queryable.Select(Model).ToListAsync();
}
