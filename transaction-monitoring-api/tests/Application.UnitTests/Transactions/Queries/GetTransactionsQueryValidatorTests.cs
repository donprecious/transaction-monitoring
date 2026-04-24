using transaction_monitoring_api.Application.Transactions.Queries.GetTransactions;

namespace transaction_monitoring_api.Application.UnitTests.Transactions.Queries;

[TestFixture]
public class GetTransactionsQueryValidatorTests
{
    private GetTransactionsQueryValidator _validator = null!;

    [SetUp]
    public void SetUp() => _validator = new GetTransactionsQueryValidator();

    [Test]
    public void Defaults_are_valid()
    {
        var result = _validator.Validate(new GetTransactionsQuery());

        result.IsValid.ShouldBeTrue();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PageNumber_below_one_is_rejected(int pageNumber)
    {
        var result = _validator.Validate(new GetTransactionsQuery(PageNumber: pageNumber));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.PageNumber));
    }

    [TestCase(0)]
    [TestCase(201)]
    public void PageSize_outside_range_is_rejected(int pageSize)
    {
        var result = _validator.Validate(new GetTransactionsQuery(PageSize: pageSize));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.PageSize));
    }

    [TestCase("PENDING")]
    [TestCase("settled")]
    [TestCase("Failed")]
    [TestCase(null)]
    [TestCase("")]
    public void Status_accepts_known_values_and_empty(string? status)
    {
        var result = _validator.Validate(new GetTransactionsQuery(Status: status));

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Status_unknown_value_is_rejected()
    {
        var result = _validator.Validate(new GetTransactionsQuery(Status: "bogus"));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.Status));
    }

    [TestCase("LOW")]
    [TestCase("medium")]
    [TestCase("HIGH")]
    [TestCase("critical")]
    [TestCase("NULL")]
    [TestCase("null")]
    public void RiskLevel_accepts_known_values_including_NULL(string riskLevel)
    {
        var result = _validator.Validate(new GetTransactionsQuery(RiskLevel: riskLevel));

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void RiskLevel_unknown_value_is_rejected()
    {
        var result = _validator.Validate(new GetTransactionsQuery(RiskLevel: "extreme"));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.RiskLevel));
    }

    [TestCase("createdAt")]
    [TestCase("AMOUNT")]
    [TestCase("walletId")]
    [TestCase("walletName")]
    [TestCase("status")]
    [TestCase("riskLevel")]
    [TestCase("reviewedAt")]
    [TestCase("id")]
    public void SortBy_accepts_allowed_columns_case_insensitively(string column)
    {
        var result = _validator.Validate(new GetTransactionsQuery(SortBy: column));

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void SortBy_rejects_unknown_column()
    {
        var result = _validator.Validate(new GetTransactionsQuery(SortBy: "notes"));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.SortBy));
    }

    [TestCase("asc")]
    [TestCase("DESC")]
    public void SortDirection_accepts_asc_and_desc(string direction)
    {
        var result = _validator.Validate(new GetTransactionsQuery(SortDirection: direction));

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void SortDirection_rejects_other_values()
    {
        var result = _validator.Validate(new GetTransactionsQuery(SortDirection: "up"));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(GetTransactionsQuery.SortDirection));
    }

    [Test]
    public void From_after_To_is_rejected()
    {
        var from = DateTimeOffset.UtcNow;
        var to = from.AddDays(-1);

        var result = _validator.Validate(new GetTransactionsQuery(From: from, To: to));

        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void From_equal_to_To_is_accepted()
    {
        var instant = DateTimeOffset.UtcNow;

        var result = _validator.Validate(new GetTransactionsQuery(From: instant, To: instant));

        result.IsValid.ShouldBeTrue();
    }
}
