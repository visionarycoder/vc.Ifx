using vc.Ifx.Filtering;
using vc.Ifx.Querying;
using vc.Ifx.Validation.RulesEngine;

namespace vc.Ifx.UnitTests.Validation;

[TestClass]
public sealed class JsonRuleSpecificationTests
{
    private static string Json => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Validation", "foundational-rules.json"));

    [TestMethod]
    public async Task ValidInputPassesAllFourRuleFamilies()
    {
        var spec = JsonRuleSpecification<RuleInput>.FromJson(Json);

        var result = await spec.ValidateAsync(Valid());

        result.IsValid.Should().BeTrue();
        result.Failures.Should().BeEmpty();
    }

    [TestMethod]
    public async Task FailingInputReportsAllFourStableRuleCodes()
    {
        var spec = JsonRuleSpecification<RuleInput>.FromJson(Json);
        var input = new RuleInput
        {
            InScope = true,
            Amount = 12m,
            Fee = 5m,
            Limit = 10m,
            BookedOn = new DateTime(2025, 12, 31),
            Enabled = true,
            Approved = false,
            Reference = "BAD"
        };

        var result = await spec.ValidateAsync(input);

        result.IsValid.Should().BeFalse();
        result.Failures.Select(failure => failure.Code).Should().BeEquivalentTo("Arithmetic", "Date", "Logic", "String");
    }

    [TestMethod]
    public async Task PersistedScopeComposesWithFilterAndQuerySpecifications()
    {
        var spec = JsonRuleSpecification<RuleInput>.FromJson(Json);
        var matching = Valid();
        var excluded = new RuleInput { InScope = false };
        var inputs = new[] { matching, excluded };

        spec.Scope.Apply(inputs).Should().ContainSingle().Which.Should().BeSameAs(matching);
        spec.ApplyTo(new QuerySpec<RuleInput>()).Apply(inputs.AsQueryable()).Should().ContainSingle().Which.Should().BeSameAs(matching);
        (await spec.ValidateAsync(excluded)).IsValid.Should().BeTrue();
    }

    [TestMethod]
    public void MalformedAndUnsupportedJsonFailClosed()
    {
        Action malformed = () => JsonRuleSpecification<RuleInput>.FromJson("{}");
        Action missingWorkflow = () => JsonRuleSpecification<RuleInput>.FromJson(Json.Replace("\"workflowName\": \"Foundations\"", "\"workflowName\": \"Missing\"", StringComparison.Ordinal));
        Action sideEffect = () => JsonRuleSpecification<RuleInput>.FromJson(Json.Replace("\"RuleName\": \"Arithmetic\"", "\"Actions\": {}, \"RuleName\": \"Arithmetic\"", StringComparison.Ordinal));

        malformed.Should().Throw<System.Text.Json.JsonException>();
        missingWorkflow.Should().Throw<System.Text.Json.JsonException>();
        sideEffect.Should().Throw<System.Text.Json.JsonException>();
    }

    [TestMethod]
    public async Task CancelledEvaluationDoesNotRun()
    {
        var spec = JsonRuleSpecification<RuleInput>.FromJson(Json);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Func<Task> action = () => spec.ValidateAsync(Valid(), cancellation.Token);
        await action.Should().ThrowAsync<OperationCanceledException>();
    }

    private static RuleInput Valid() => new()
    {
        InScope = true,
        Amount = 8m,
        Fee = 2m,
        Limit = 10m,
        BookedOn = new DateTime(2026, 1, 15),
        Enabled = true,
        Approved = true,
        Reference = "INV-2026-01"
    };

    public sealed class RuleInput
    {
        public bool InScope { get; init; }
        public decimal Amount { get; init; }
        public decimal Fee { get; init; }
        public decimal Limit { get; init; }
        public DateTime BookedOn { get; init; }
        public bool Enabled { get; init; }
        public bool Approved { get; init; }
        public string Reference { get; init; } = string.Empty;
    }
}
