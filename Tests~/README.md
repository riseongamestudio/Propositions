# Tree accessor checks

Package maintainers copy `TreeAccessorTests.cs` into an Editor test assembly in a
temporary Unity project with Odin and `RiseOn.Propositions` references, then run
EditMode through Unity Test Framework without `-quit`. The tests verify the
additive tree accessors and unchanged connective semantics. They do not modify
the allowed-type picker or use runtime reflection in consumer code.
