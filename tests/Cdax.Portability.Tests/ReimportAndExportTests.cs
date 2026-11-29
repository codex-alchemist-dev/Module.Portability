using Cdax.Portability;
using Cdax.Portability.Export;
using Cdax.Portability.Reimport;

namespace Cdax.Portability.Tests;

public sealed class ReimportAndExportTests
{
    [Theory]
    [InlineData(null, null, "b", MergeOutcome.Unchanged)]
    [InlineData("a", "a", null, MergeOutcome.Unchanged)]
    [InlineData(null, null, null, MergeOutcome.Unchanged)]
    [InlineData(null, null, "n", MergeOutcome.Create)]
    [InlineData(null, "c", "n", MergeOutcome.Conflict)]
    [InlineData(null, "n", "n", MergeOutcome.Unchanged)]
    [InlineData("a", "a", "a", MergeOutcome.Unchanged)]
    [InlineData("a", "a", "b", MergeOutcome.TakeIncoming)]
    [InlineData("a", "b", "a", MergeOutcome.KeepCurrent)]
    [InlineData("a", "b", "c", MergeOutcome.Conflict)]
    [InlineData("a", "b", "b", MergeOutcome.Unchanged)]
    [InlineData("a", null, "a", MergeOutcome.Unchanged)]
    [InlineData("a", null, "b", MergeOutcome.Conflict)]
    public void Three_way_decision_table(string? baseHash, string? current, string? incoming, MergeOutcome expected)
    {
        Assert.Equal(expected, ThreeWayMerge.Decide(baseHash, current, incoming));
    }

    [Fact]
    public void Planner_keeps_input_order_and_counts_conflicts()
    {
        var plan = ReimportPlanner.Plan(
        [
            new ReimportItem("k1", "a", "a", "b"),
            new ReimportItem("k2", "a", "b", "c"),
            new ReimportItem("k3", null, null, "n"),
        ]);

        Assert.Equal(["k1", "k2", "k3"], plan.Decisions.Select(d => d.SourceKey));
        Assert.Equal(1, plan.ConflictCount);
        Assert.True(plan.HasConflicts);
        Assert.Equal(["k3"], plan.KeysWith(MergeOutcome.Create));
    }

    [Fact]
    public void Planner_refuses_a_duplicate_source_key()
    {
        var error = Assert.Throws<ArgumentException>(() => ReimportPlanner.Plan(
        [
            new ReimportItem("dup", "a", "a", "a"),
            new ReimportItem("dup", "a", "b", "b"),
        ]));

        Assert.Contains("dup", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Missing_snapshot_base_is_rejected()
    {
        Assert.Throws<ImportRejectedException>(() => SnapshotBase.Require(null));
        Assert.Throws<ImportRejectedException>(() => SnapshotBase.Require(new RoundTripToken("", "abc")));
        Assert.Throws<ImportRejectedException>(() => SnapshotBase.Require(new RoundTripToken("exp-1", " ")));
    }

    [Fact]
    public void Complete_snapshot_base_passes_through()
    {
        var token = new RoundTripToken("exp-1", "abc123");

        Assert.Same(token, SnapshotBase.Require(token));
    }

    [Theory]
    [InlineData(null, "h1", ImportAction.Create)]
    [InlineData("h1", "h1", ImportAction.NoOp)]
    [InlineData("h1", "h2", ImportAction.NewVersion)]
    public void Re_running_an_import_is_a_no_op_for_the_same_content(string? stored, string incoming, ImportAction expected)
    {
        Assert.Equal(expected, ImportIdempotence.Decide(stored, incoming));
    }

    [Fact]
    public void Registry_refuses_duplicate_ids_and_runs_by_id()
    {
        var registry = new ExportRegistry();
        registry.Register(new FakeProvider("csv.table"));
        registry.Register(new FakeProvider("md.doc"));

        Assert.Equal(["csv.table", "md.doc"], registry.Ids);
        Assert.Throws<ArgumentException>(() => registry.Register(new FakeProvider("csv.table")));
        Assert.Throws<ArgumentException>(() => registry.Register(new FakeProvider(" ")));
    }

    [Fact]
    public async Task Registry_runs_the_provider_named_in_the_request()
    {
        var registry = new ExportRegistry();
        registry.Register(new FakeProvider("csv.table"));

        var result = await registry.ExportAsync(new ExportRequest("csv.table", [], null), CancellationToken.None);

        Assert.Equal("csv.table.csv", result.FileName);
    }

    [Fact]
    public async Task Registry_reports_an_unknown_provider()
    {
        var registry = new ExportRegistry();

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            registry.ExportAsync(new ExportRequest("missing", [], null), CancellationToken.None));
    }

    private sealed class FakeProvider(string id) : IExportProvider
    {
        public string Id { get; } = id;

        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken ct) =>
            Task.FromResult(new ExportResult(Id + ".csv", "text/csv", ReadOnlyMemory<byte>.Empty, request.Token));
    }
}
