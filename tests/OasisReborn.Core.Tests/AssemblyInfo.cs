using Xunit;

// The tests share the static SessionManager / config state, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
