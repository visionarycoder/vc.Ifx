using vc.Ifx.Validation;

namespace vc.Ifx.UnitTests.Validation;

[TestClass]
public sealed class ValidationTests
{
    [TestMethod]
    public void EmptyPipelineSucceeds()
    {
        var pipeline = new ValidationPipeline<decimal>(Array.Empty<IValidator<decimal>>());

        pipeline.Validate(0m).IsValid.Should().BeTrue();
        pipeline.Validate(-1m).Failures.Should().BeEmpty();
    }

    [TestMethod]
    public void PipelineCombinesFailuresInDeclaredOrder()
    {
        var pipeline = new ValidationPipeline<decimal>(
        [
            new PredicateValidator(value => value > 0m, "positive"),
            new PredicateValidator(value => value < 100m, "maximum")
        ]);

        var result = pipeline.Validate(150m);

        result.IsValid.Should().BeFalse();
        result.Failures.Select(failure => failure.Code).Should().Equal("maximum");
        pipeline.Validate(-1m).Failures.Select(failure => failure.Code).Should().Equal("positive");
    }

    [TestMethod]
    public void PipelineRetainsEveryFailureInOrder()
    {
        var pipeline = new ValidationPipeline<decimal>(
        [
            new PredicateValidator(value => value > 0m, "positive"),
            new PredicateValidator(value => value >= 10m, "minimum")
        ]);

        pipeline.Validate(-5m).Failures.Select(failure => failure.Code).Should().Equal("positive", "minimum");
    }

    [TestMethod]
    public void ResultSnapshotsInputsAndCannotBeMutated()
    {
        var input = new List<ValidationFailure> { new("one", "First") };
        var result = new ValidationResult(input);
        input.Add(new ValidationFailure("two", "Second"));

        result.Failures.Should().ContainSingle();
        result.Failures.Should().BeAssignableTo<System.Collections.ObjectModel.ReadOnlyCollection<ValidationFailure>>();
    }

    [TestMethod]
    public void PipelineSnapshotsValidatorSequence()
    {
        var source = new List<IValidator<decimal>> { new PredicateValidator(value => value > 0m, "positive") };
        var pipeline = new ValidationPipeline<decimal>(source);
        source.Clear();

        pipeline.Validate(-1m).Failures.Should().ContainSingle();
    }

    [TestMethod]
    public void InvalidConstructionIsRejected()
    {
        Action nullResults = () => _ = new ValidationResult(null!);
        Action nullFailures = () => _ = new ValidationResult(new ValidationFailure[] { null! });
        Action nullValidators = () => _ = new ValidationPipeline<decimal>(null!);
        Action invalidValidators = () => _ = new ValidationPipeline<decimal>(new IValidator<decimal>[] { null! });

        nullResults.Should().Throw<ArgumentNullException>();
        nullFailures.Should().Throw<ArgumentException>();
        nullValidators.Should().Throw<ArgumentNullException>();
        invalidValidators.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void ValidatorReturningNullIsRejected()
    {
        var pipeline = new ValidationPipeline<decimal>([new NullValidator()]);
        Action action = () => pipeline.Validate(1m);

        action.Should().Throw<InvalidOperationException>();
    }

    [TestMethod]
    public void RepeatedEvaluationsAreIndependent()
    {
        var pipeline = new ValidationPipeline<decimal>([new PredicateValidator(value => value > 0m, "positive")]);

        var failed = pipeline.Validate(-1m);
        var passed = pipeline.Validate(1m);

        failed.Failures.Should().ContainSingle();
        passed.IsValid.Should().BeTrue();
        failed.Failures.Should().ContainSingle();
    }

    private sealed class PredicateValidator(Func<decimal, bool> predicate, string code) : IValidator<decimal>
    {
        public ValidationResult Validate(decimal value) => predicate(value)
            ? ValidationResult.Success
            : new ValidationResult([new ValidationFailure(code, "Constraint failed", nameof(value))]);
    }

    private sealed class NullValidator : IValidator<decimal>
    {
        public ValidationResult Validate(decimal value) => null!;
    }
}
