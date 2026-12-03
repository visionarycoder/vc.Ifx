using System.Text.Json;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;
using global::RulesEngine.Models;

namespace vc.Ifx.Validation.RulesEngine;

/// <summary>
/// An immutable JSON-defined rule specification that reuses the portable Ifx filter AST
/// to select records and Microsoft RulesEngine to evaluate business expressions.
/// </summary>
/// <typeparam name="T">The concrete input type used as input1 by RulesEngine.</typeparam>
public sealed class JsonRuleSpecification<T> : IAsyncValidator<T>
{
    private readonly global::RulesEngine.RulesEngine evaluator;
    private readonly string workflowName;
    private readonly FilterNode? scope;
    private readonly Func<T, bool> inScope;

    private JsonRuleSpecification(string workflowName, FilterNode? scope, string[] workflowJson)
    {
        this.workflowName = workflowName;
        this.scope = scope;
        Scope = FilterSpec<T>.FromFilterNode(scope);
        inScope = Scope.Predicate.Compile();
        evaluator = new global::RulesEngine.RulesEngine(workflowJson);
    }

    /// <summary>Gets the portable predicate that selects records subject to these rules.</summary>
    public FilterSpec<T> Scope { get; }

    /// <summary>
    /// Loads versioned JSON rules. The source is authoritative; no rule definitions are
    /// generated from CLR delegates or modified at runtime.
    /// </summary>
    /// <exception cref="JsonException">The JSON rule document is malformed or unsupported.</exception>
    public static JsonRuleSpecification<T> FromJson(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("schemaVersion", out var version) ||
            version.ValueKind != JsonValueKind.Number ||
            !version.TryGetInt32(out var schemaVersion) || schemaVersion != 1 ||
            !root.TryGetProperty("workflowName", out var name) ||
            name.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(name.GetString()) ||
            !root.TryGetProperty("workflows", out var workflows) ||
            workflows.ValueKind != JsonValueKind.Array ||
            workflows.GetArrayLength() == 0)
        {
            throw new JsonException("Expected schemaVersion 1, workflowName, and a nonempty workflows array.");
        }

        string workflowName = name.GetString()!;
        var workflowJson = new List<string>();
        bool foundWorkflow = false;
        foreach (var workflow in workflows.EnumerateArray())
        {
            if (workflow.ValueKind != JsonValueKind.Object ||
                !workflow.TryGetProperty("WorkflowName", out var workflowNameElement) ||
                workflowNameElement.ValueKind != JsonValueKind.String ||
                !workflow.TryGetProperty("Rules", out var rules) ||
                rules.ValueKind != JsonValueKind.Array || rules.GetArrayLength() == 0)
            {
                throw new JsonException("Each workflow must have WorkflowName and a nonempty Rules array.");
            }

            if (string.Equals(workflowNameElement.GetString(), workflowName, StringComparison.Ordinal))
            {
                if (foundWorkflow)
                {
                    throw new JsonException("Duplicate target workflow.");
                }

                foundWorkflow = true;
            }

            foreach (var rule in rules.EnumerateArray())
            {
                if (rule.ValueKind != JsonValueKind.Object ||
                    !rule.TryGetProperty("RuleName", out var ruleName) ||
                    ruleName.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(ruleName.GetString()) ||
                    !rule.TryGetProperty("Expression", out var expression) ||
                    expression.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(expression.GetString()) ||
                    rule.TryGetProperty("Actions", out _) ||
                    rule.TryGetProperty("LocalParams", out _) ||
                    rule.TryGetProperty("Rules", out _))
                {
                    throw new JsonException("Rules require RuleName and Expression; side effects and nested rule graphs are not supported.");
                }
            }

            workflowJson.Add(workflow.GetRawText());
        }

        if (!foundWorkflow)
        {
            throw new JsonException("The named workflow is not present.");
        }

        FilterNode? scope = null;
        if (root.TryGetProperty("scope", out var scopeElement) && scopeElement.ValueKind != JsonValueKind.Null)
        {
            scope = JsonSerializer.Deserialize<FilterNode>(scopeElement.GetRawText())
                ?? throw new JsonException("The scope must be a portable Ifx FilterNode.");
        }

        return new JsonRuleSpecification<T>(workflowName, scope, workflowJson.ToArray());
    }

    /// <summary>Composes the persisted scope into a database query without enumerating it.</summary>
    public QuerySpec<T> ApplyTo(QuerySpec<T> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return scope is null ? query : query.ApplyFilter(scope);
    }

    /// <summary>
    /// Evaluates rules only when the input matches the persisted scope.
    /// Out-of-scope values have no validation failures.
    /// </summary>
    public async Task<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(value);
        cancellationToken.ThrowIfCancellationRequested();
        if (!inScope(value))
        {
            return ValidationResult.Success;
        }

        var results = await evaluator.ExecuteAllRulesAsync(workflowName, new RuleParameter("input1", value));
        cancellationToken.ThrowIfCancellationRequested();
        var failures = results
            .Where(static result => !result.IsSuccess)
            .Select(static result => new ValidationFailure(
                result.Rule.RuleName,
                result.Rule.ErrorMessage ?? "Rule failed."))
            .ToArray();
        return failures.Length == 0 ? ValidationResult.Success : new ValidationResult(failures);
    }
}
