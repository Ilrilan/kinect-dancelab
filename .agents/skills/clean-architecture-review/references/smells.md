# Smell catalogue

Each entry: definition, how to detect (see `detectors.md`), why it hurts, direction of the cure. The list follows the classic catalogues (Fowler, Beck, Martin) and adds WPF-specific smells seen in this project.

## Between classes

- **God class / large class.** One class knows screens, gestures, timers, files and regressions. Detect: file size, number of fields, number of `private` methods, number of distinct concerns named in method names. Cure: split by responsibility into classes the yardstick names.
- **Divergent change.** One class changed for many unrelated reasons. Detect: `git log --stat` shows the same file in commits of unrelated features.
- **Shotgun surgery.** One change needs edits in many places. Detect: the same literal, enum comparison or condition in several files or methods (`grep -c`). Cure: Single Source of Truth.
- **Feature envy.** A method reads mostly other objects' data. Detect: a method that references another class's members more than its own. Cure: move the method.
- **Inappropriate intimacy.** Two classes use each other's internals. Detect: mutual `internal`/`static` access, friend-like partials.
- **Lazy class / middle man.** A class that does nothing but forward. Detect: all methods are one-line delegations with no second implementation.
- **Refused bequest / type checks.** `is`/`as` on concrete types or `switch` on a type code where polymorphism or a table belongs.
- **Parallel enums.** Two enums describing one process in two layers. Detect: enum members with the same names in different namespaces. Cure: one enum in the owner layer.
- **Message chains.** `A.B.C.D` reaching through objects.
- **Event soup.** Dozens of events between two classes carrying navigation decisions. Detect: count of `event` declarations and subscriptions between a view and its owner; handlers that decide navigation inside the view.

## Inside a class or method

- **Long method.** More than one screenful or doing more than one thing. Detect: brace-depth scan, `detectors.md`.
- **Long parameter list.** More than three or four parameters; two methods sharing the same group.
- **Data clumps.** The same group of parameters in several signatures. Cure: a type.
- **Primitive obsession.** Strings and booleans standing for domain concepts.
- **Switch statements on screen or stage.** A handler branching over `CurrentScreen ==` / `stage ==` in several methods. Detect: count of such comparisons per file. Cure: a state table.
- **Temporary field.** A field set only for some code paths.
- **Flag state instead of a state machine.** Several booleans whose combinations are meaningful (`paused && !finalShown && countdown <= 0`). Detect: count of flags and of assignment sites per flag; conditions combining two or more flags.
- **Dead or never-reset flag.** A flag assigned `true` in several places and never `false`.
- **Duplicated condition.** The same compound condition in several methods. Cure: a named property or a state.
- **Comments explaining hacks.** `// костыль`, `// чтобы не`, `// правка по прогону`: each marks a patch to a symptom.

## Architecture-level

- **Business logic in the view.** Code-behind deciding navigation, gestures or rules.
- **Regression code inside production classes.** Test drivers and snapshot setup as private methods of the window.
- **Two input paths for one rule.** The same "no" rule in the gesture handler, the voice router and a button click handler.
- **Logging scattered.** Many classes format journal strings for the same concern.
- **Hidden dependency.** Static mutable state or singletons.
- **Global mutable defaults.** Tunable constants read from many places.

## Tests

- **Window-dependent tests for pure logic.** A pure rule tested only through a window regression.
- **Test data in production paths.** Demo and regression fixtures used by production code paths.
- **Assertion by text matching** where a state value exists.

## WPF-specific

- **Partial-class splitting as a cure.** One class over many files is still one class.
- **Code-behind with timer and sensor logic.** `OnTick` doing business decisions.
- **Controls built in code with layout magic numbers** spread over methods.
