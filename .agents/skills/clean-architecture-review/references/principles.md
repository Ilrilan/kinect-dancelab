# Principles

Short definitions with what they mean in this codebase (C#, .NET, WPF). Each entry: the rule, why it matters, how a violation looks, the direction of the cure.

## Dependency rule (Clean Architecture)

Source code dependencies point inward only. Layers from outer to inner: framework and UI (WPF window, controls, timers, files, sensors) → interface adapters (input sources, presenters, gateways) → use cases (application-specific rules: the flow of screens, commands) → domain (pure logic: trackers, geometry, profiles). An inner layer never names an outer one. A violation looks like `using System.Windows` in `DanceLab.Core`, or a core class taking a WPF `FrameworkElement`. Cure: move the decision inward as a pure function or an interface defined by the inner layer and implemented by the outer one.

## Single Responsibility Principle

A class has one reason to change. One reason means one actor or one concern. "Window that shows everything and decides everything" is many reasons. Violation: a method named after one concern that checks screens, flags and timers of other concerns. Cure: extract the concern into a class with a name that states it.

## Open/Closed Principle

A new confirmation method, a new screen or a new command is added by adding a class or a table row, not by editing a chain of `if` statements in several handlers. Violation: adding a gesture requires edits in the nod handler, the shake handler, the voice router and every screen. Cure: one input abstraction, a state table, sources registered by composition.

## Liskov Substitution Principle

A derived class or an implementation of an interface is usable through its base without the caller knowing which one it is. Violation: callers that test `is ConcreteType` or cast before calling. Cure: move the variation behind the interface.

## Interface Segregation Principle

Consumers depend only on members they use. Split by features and files around abstractions so that each consumer sees a small interface. Violation: one wide "everything about input" interface consumed by a class that calls two of its fifteen members.

## Interface necessity (owner's question, decision Д21)

For every interface ask: "Is this interface truly necessary, or can coupling be reduced?" An interface is justified when there are several implementations, when it separates a pure consumer from an impure producer, or when the yardstick names it as a boundary. Otherwise pass a value or a function, or remove it. Many single-implementation interfaces with one caller are ceremony, not architecture.

## Dependency Inversion

High-level policy (what happens on a command) does not depend on low-level detail (where the command came from). Both depend on an abstraction the policy owns. Violation: the screen flow calls into the Kinect tracker or into the voice recognizer.

## Single Source of Truth (owner's principle)

Every piece of knowledge exists once: a rule, a number, a label, a format, a state, a list. Duplication in code or between code and spec is a defect. Violations: the same list of "screens where no means back" in three handlers; the same constant in two classes; an enum in the window mirroring an enum in the core; a step list in the spec that disagrees with the code. Cure: name the knowledge once (a class, a table, a constant, a spec) and make everything else reference it.

## One owner per cross-cutting concern (owner's principle)

For each concern that spans the game (cursor position, gestures, logging, voice, journal), exactly one class owns it. The owner's test: "if only one class is responsible for the gesture cursor in the whole game, there is exactly one place to write the cursor to the log". Logging is an implementation detail of the owner class: other classes neither log that concern nor format its strings.

## Single writer of state

Each field that represents game state is written by one place. Violation: `paused` assigned in eighteen methods; a flag set in eight places and never cleared; two enums for one process. Cure: state lives in the state machine; transitions are table rows; anything else reads state and does not write it.

## Tell, Don't Ask

Objects are told what to do with their own data; callers do not pull data out to decide for them. Violation: a handler reads five flags of the window and decides what a screen does.

## Law of Demeter

Talk to immediate collaborators. Violation: long chains `a.B.C.D.Do()` reaching through layers into details.

## Composition over inheritance

Behavior is combined from small pieces, not by inheriting a giant class or by partial-class splitting of one giant class. Note: splitting a 20,000-line class into partial files hides the smell without removing it; the cure is separate classes with one responsibility each.

## Explicit dependencies

Dependencies are passed in (constructor parameters), not reached for statically or through global state. Violation: `static` mutable fields shared by many classes; services located through a global singleton.

## YAGNI and KISS

No speculative flexibility. A table row added now is cheap; an abstraction for a case that never comes is debt. Violation: interfaces with no second implementation "for the future".

## Primitive obsession and data clumps

A concept that has a name in the spec (a command, a state, a target) is a type, not a loose string or a pair of loose parameters. Violation: commands passed as `string` and compared by literals in several places.

## Error handling and boundaries

Errors are handled at the boundary that can act on them; validation happens once at input; failures leave state unchanged.

## UI thread affinity (WPF)

UI elements are touched only from the UI thread. Sensor callbacks deliver data; they do not touch state or UI directly.

## Stability of tests

Behavior-preserving refactoring is proven by the same checks before and after: unit tests, window regressions, replays of recorded sessions. A refactor step that changes a check's meaning is not behavior-preserving.
