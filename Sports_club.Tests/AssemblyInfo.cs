using Xunit;

// Database is a static class that points at ONE file at a time,
// so tests must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
