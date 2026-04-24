using transaction_monitoring_api.Application.Transactions.Commands.ReviewTransaction;

namespace transaction_monitoring_api.Application.UnitTests.Transactions.Commands;

[TestFixture]
public class ReviewTransactionCommandValidatorTests
{
    private ReviewTransactionCommandValidator _validator = null!;

    [SetUp]
    public void SetUp() => _validator = new ReviewTransactionCommandValidator();

    [TestCase("approve")]
    [TestCase("flag")]
    [TestCase("dismiss")]
    [TestCase("APPROVE")]
    [TestCase("Flag")]
    public void Valid_action_passes(string action)
    {
        var result = _validator.Validate(new ReviewTransactionCommand(1, action, Notes: "looks good"));

        result.IsValid.ShouldBeTrue();
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Id_must_be_positive(int id)
    {
        var result = _validator.Validate(new ReviewTransactionCommand(id, "approve", null));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(ReviewTransactionCommand.Id));
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void Action_required(string? action)
    {
        var result = _validator.Validate(new ReviewTransactionCommand(1, action!, null));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(ReviewTransactionCommand.Action));
    }

    [TestCase("reject")]
    [TestCase("escalate")]
    [TestCase("approveX")]
    public void Action_must_be_known(string action)
    {
        var result = _validator.Validate(new ReviewTransactionCommand(1, action, null));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(ReviewTransactionCommand.Action));
    }

    [Test]
    public void Notes_over_max_length_is_rejected()
    {
        var notes = new string('x', ReviewTransactionCommandValidator.MaxNotesLength + 1);

        var result = _validator.Validate(new ReviewTransactionCommand(1, "approve", notes));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(ReviewTransactionCommand.Notes));
    }

    [Test]
    public void Notes_at_max_length_is_accepted()
    {
        var notes = new string('x', ReviewTransactionCommandValidator.MaxNotesLength);

        var result = _validator.Validate(new ReviewTransactionCommand(1, "approve", notes));

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Null_notes_is_accepted()
    {
        var result = _validator.Validate(new ReviewTransactionCommand(1, "approve", null));

        result.IsValid.ShouldBeTrue();
    }
}
