using BenchmarkDotNet.Attributes;
using System.Linq.Expressions;
using System.Text.Json;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;

namespace vc.Ifx.Benchmarks.Filtering;

public class FilteringBenchmarks
{
    private FilterNode node = null!;
    private FilterSpec<BenchmarkCustomer> typed = null!;
    private QuerySpec<BenchmarkCustomer> query = null!;
    private string typedJson = string.Empty;
    private string json = string.Empty;

    [Params(1, 8)] public int PredicateCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        node = BuildNestedPredicate();
        typed = FilterSpec<BenchmarkCustomer>.FromFilterNode(node);
        typedJson = JsonSerializer.Serialize(typed);
        query = QuerySpec<BenchmarkCustomer>.For(Array.Empty<BenchmarkCustomer>().AsQueryable()).Where(typed).OrderBy(x => x.Age);
        json = SerializePortableFilter();
        if (DeserializePortableFilter() is null) throw new InvalidOperationException("Missing roundtrip filter.");
    }

    [Benchmark]
    public FilterNode BuildSimplePredicate() =>
        Filter.For<BenchmarkCustomer>()
            .Where(customer => customer.Age >= 18 && customer.Name.Contains("Smith"))
            .BuildNode();

    [Benchmark]
    public FilterNode BuildNestedPredicate()
    {
        var specification = new FilterSpec<BenchmarkCustomer>(customer => customer.Orders.Any(order => order.Amount >= 100));
        for (int index = 0; index < PredicateCount; index++)
        {
            int minimum = index + 18;
            specification = specification.Where(customer => customer.Age >= minimum);
        }
        return specification.ToFilterNode();
    }

    [Benchmark] public Expression<Func<BenchmarkCustomer, bool>> TranslatePortableFilter() => FilterExpression.Create<BenchmarkCustomer>(node);
    [Benchmark] public string SerializePortableFilter() => JsonSerializer.Serialize(node);
    [Benchmark] public FilterNode? DeserializePortableFilter() => JsonSerializer.Deserialize<FilterNode>(json);

    [Benchmark] public string SerializeTypedFilter() => JsonSerializer.Serialize(typed);
    [Benchmark] public FilterSpec<BenchmarkCustomer>? ReadTypedFilter() => JsonSerializer.Deserialize<FilterSpec<BenchmarkCustomer>>(typedJson);
    [Benchmark] public Expression<Func<BenchmarkCustomer, bool>> ReusePredicate() => typed.Predicate;
    [Benchmark] public Expression ComposeBoundQuery() => query.ToQueryable().Expression;

    public sealed class BenchmarkCustomer
    {
        public int Age { get; set; }

        public string Name { get; set; } = string.Empty;
        public Order[] Orders { get; set; } = [];
    }

    public sealed record Order(int Amount);
}
