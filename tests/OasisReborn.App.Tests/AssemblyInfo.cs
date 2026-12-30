using Xunit;

// These tests share the static PlayerConfig / GlobalConfig state, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
