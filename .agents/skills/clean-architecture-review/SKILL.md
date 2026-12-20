---
name: clean-architecture-review
description: Knowledge base and ordered procedure for architecture review in DanceLab. Use when reviewing an architecture spec before implementation, one migration step's diff, or an existing module before refactoring. Covers boundaries and the dependency rule, SOLID, Clean Code and Clean Architecture, Single Source of Truth, interface necessity, one owner per cross-cutting concern (logging as part of implementation), explicit state handling, a smell catalogue with mechanical detectors, and the report format. Read-only; the report is in Russian.
---

# Clean architecture review

## Purpose

A review answers three questions with evidence, not opinion:

1. Does the design keep the boundaries the project's architecture spec defines?
2. Can a change be made in one place, or does it require edits scattered over many files?
3. Does every dependency earn its existence?

Reviews are read-only. The reviewer edits nothing, proposes directions in one sentence, and never rewrites code.

## Read first

1. **The yardstick.** The architecture spec named in the brief (default `specs/player/trial-architecture.md`). It defines the parts, each part's single responsibility, which part may depend on which, the file layout, and the size limits. A review without the yardstick is a matter of taste.
2. `specs/decisions.md` — the owner's direction (Д21 and later entries).
3. The brief — what exactly is in scope, and the report file to write.

## Procedure (in this order; do not skip steps)

1. **Map.** List the files and types in scope with line counts. For each, list its `using` directives, project references, event subscriptions and static access. Produce a table of dependency edges "A → B".
2. **Dependency rule.** Check every edge against the yardstick. Dependencies point inward only: framework and UI → interface adapters → use cases → domain. Never the reverse. Sideways dependencies between features are allowed only through the interfaces the yardstick names.
3. **Single responsibility and size.** For each class write down its one reason to change. If you need the word "and", count it as a finding. Flag files over the size limit of the yardstick and classes with several responsibilities.
4. **Interface segregation and necessity.** For every interface ask the two owner questions:
   - "Is this interface necessary at all, or can coupling be reduced?" (could the consumer receive a value, a function, or nothing instead?)
   - "Do all consumers use all members?" If not, the interface is too wide: split it.
   Flag members that no consumer calls. Flag any consumer that reaches past an interface into implementation details: casts to the concrete type, static access to another class's state, reflection, reading fields of an implementation.
5. **Single Source of Truth.** Every fact, rule, string, constant, format and piece of state lives in exactly one place. Search for duplicates: the same condition repeated in several methods, parallel enums describing one thing, mirrored literals, one rule implemented in two code paths (for example in a gesture handler and again in a voice handler).
6. **One owner per cross-cutting concern.** For logging, input reading, cursor tracking, state change: ask "how many classes do this?". Exactly one class responsible for a concern across the whole game means exactly one place to change it. More than one is a finding. Logging is part of the implementation of the class that owns the behavior: the class that owns the gesture cursor writes the cursor to the journal itself; nobody else logs the cursor.
7. **State handling.** Each piece of state has one writer. Transitions are explicit (a state machine or table), not scattered boolean flags. Look for flags set in several places, flags never reset, flags that duplicate a state, and conditions on a screen or stage repeated across methods.
8. **Tests.** Pure logic is tested without the window. Regression and snapshot code is not inside production classes. Tests do not depend on live hardware or on real personal data files.
9. **Smells and detectors.** Walk `references/smells.md` and run the recipes in `references/detectors.md`; attach the numbers.
10. **Report.**

Definitions behind steps 2–8 are in `references/principles.md`.

## Severity

- **блокирует** — breaks a boundary or leaves a class of bugs possible; the step must not be merged.
- **важно** — a real smell that will cost later; fix in this step or open a named task.
- **желательно** — readability and hygiene.

## Report (Russian)

1. Verdict on the first line: «принять», «принять с замечаниями», «переработать».
2. Findings table: №, severity, principle, evidence (`file:line`, or command plus its output line), what is wrong, direction (one sentence).
3. Metrics: line counts of the files in scope, dependency edges allowed and violated, number of classes per cross-cutting concern, detector numbers.
4. «Не подтвердил» — what could not be checked and why.
5. At most one line «вне чек-листа» for something grave outside the scope.

After the report: stop. No re-verification loops, no fixes.
