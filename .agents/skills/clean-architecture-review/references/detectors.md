# Mechanical detectors

Recipes for the review. Run from the repository root in Git Bash. Numbers are evidence; attach the command and its output line to the finding. Replace paths with the scope of the brief.

## Size

```bash
wc -l <files> | sort -n | tail -20          # largest files in scope
```

Limits come from the yardstick (the architecture spec). Default expectation for this project after migration: no production file over the limit stated in the spec; regression and snapshot code outside production classes.

## Repeated state conditions (switch on screen or stage)

```bash
grep -c "CurrentScreen ==" <file>
grep -c "stage == Stage" <file>
grep -c "uiMode ==" <file>
grep -n "paused &&\|!paused\|finalShown &&\|!finalShown" <file> | wc -l
```

A number in the dozens means navigation rules are scattered; the cure is the state table.

## Assignment sites per flag (single writer of state)

```bash
for f in paused pauseMenuOpen finalShown resumeCountdown startGate previewMode sceneCheckActive sceneSetupActive gesturesFrozen; do
  echo "$f: $(grep -c "$f = " <file>)"
done
```

One writer is the target. A flag with assignments and no reset is a finding.

## Parallel enums

```bash
grep -rn "enum " <dirs> | sort -k2
```

Compare member lists of enums with different names; same members in two namespaces is a finding.

## Dependency edges

```bash
grep -n "^using " <file> | sort | uniq -c | sort -rn     # namespaces used by a file
grep -rn "using System.Windows" src/DanceLab.Core       # must be empty
grep -rn "DanceLab.Core" tools/player_trial --include=*.cs -l | wc -l
```

For the window project: list which files reference `Microsoft.Kinect`, `DanceLab.Capture`, `DanceLab.Voice`, `System.Windows`. Only the files the yardstick names as adapters may.

## Reaching past an interface

```bash
grep -n " as \| is [A-Z]" <file>            # casts and type checks
grep -n "static [A-Za-z<>, ]* [a-z][A-Za-z]* =" <file>   # mutable static state
```

## Event soup

```bash
grep -c "public event " <file>
grep -c "+= " <file>
```

## Cross-cutting concern owners

For a concern (cursor, journal, voice, gestures):

```bash
grep -rln "<concern keyword>" tools/player_trial src | wc -l     # how many files touch it
grep -rn "journal?\.\(Input\|Note\|Heartbeat\)" tools/player_trial | wc -l   # journal call sites
```

The owner's rule: one owner class per concern. Journal lines about a concern are written by its owner only.

## Long methods (approximate)

```bash
awk '/^\s*(public|private|internal|protected).*\(.*\)\s*$/ {name=$0; start=NR; depth=0} {n=gsub(/{/,"{"); m=gsub(/}/,"}"); depth+=n-m; if (start && depth==0 && NR>start) {len=NR-start; if (len>80) print FILENAME": "len" lines: "name; start=0}}' <file>
```

Rough; confirm by reading.

## Patch markers

```bash
grep -rn "костыль\|правка по прогону\|чтобы не сломал\|TODO\|HACK\|FIXME" <dirs> | wc -l
grep -rn "правка первого контура\|T110[a-z]*[0-9]*" tools/player_trial --include=*.cs | wc -l
```

Task tags in comments are fine as history; patch markers that explain a workaround are findings.

## Regression code inside production classes

```bash
grep -n "Regress\|--shot\|ApplyGameState\|Say(" <file> | wc -l
```

## Test dependencies

```bash
grep -rn "data/sessions\|data/captures\|data/profiles" tests tools/player_trial --include=*.cs
```

Real personal data must not be read by tests or executors; only `data/preview` fixtures.
