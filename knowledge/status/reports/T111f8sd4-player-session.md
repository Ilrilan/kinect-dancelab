# T111f8sd4: split tools/player_trial/PlayerSession.cs

Date: 2026-12-24
Copy: C:/work/dancelab-wt/s29-playersession (branch s29-playersession, from main)

## Log

- Started. Source: tools/player_trial/PlayerSession.cs (225 LOC by locfile).
- Read source (225 LOC), InternalsVisibleTo, PlayerTrial.csproj (SDK glob, new files auto-included), tests use PlayerSession.TryReadFaceAngles (internal) and internal ctor: both must stay.

## Entities (candidates -> decision)

| candidate | members (lines in source) | LOC | deps | decision |
|---|---|---|---|---|
| face angles reading | TryReadFaceAngles (186-238), TryReadFaceBodyId (240-256), TryReadAngle (258-284) | 78 | SkeletonFrame/SceneInfo (DanceLab.Capture), CultureInfo, IReadOnlyDictionary | EXTRACT to tools/player_trial/FaceAngleReader.cs, internal static class FaceAngleReader; PlayerSession keeps same-signature internal static wrapper (tests read it: PlayerSessionFaceTests, PlayerSessionFaceAnglesTests) |
| tracker source factory | Create (105-117), CreateReplay (119-132) | 14 | Nuitrack/Kinect/Replay sources, Topology, Path | keep: public static surface of PlayerSession (window calls it), bodies only 14 LOC, move would add a delegating hop without narrowing anything; factory needs internal ctor anyway |
| frame pump + session state | sync/pose/clock/reconstructor/latest/skeleton/face fields (21-35, 103), OnSkeleton (286-304), Latest, TryGetUser, SkeletonFps, FaceBodyId, Start, Dispose | ~120 | IPoseSource, MultiUserReconstructor, StreamStats | keep: core, shared state under one lock (sync); split would spread locked state across types |
| fps stats | skeleton StreamStats (103), SkeletonFps (92-101) | 11 | StreamStats | keep: wired into OnSkeleton, not isolated |

Expected result: PlayerSession.cs ~150 LOC, FaceAngleReader.cs ~95 LOC.
- Created tools/player_trial/FaceAngleReader.cs (internal static, code word-for-word from PlayerSession) and tests/DanceLab.View.Tests/FaceAngleReaderTests.cs (8 facts). PlayerSession.TryReadFaceAngles is now a same-signature delegating wrapper; using System.Globalization removed from PlayerSession. New type picked up by SDK glob (csproj has no explicit Compile items), tests see internals via assembly-level InternalsVisibleTo.
- LOC: PlayerSession.cs 225 -> 154; FaceAngleReader.cs 84 (new); FaceAngleReaderTests.cs 133 (new). All within 80-180.
- copy_check.sh s29-playersession T111f8sd4 launched in background, waiting for result.

## Made

| file | before | after |
|---|---|---|
| tools/player_trial/PlayerSession.cs | 225 | 154 |
| tools/player_trial/FaceAngleReader.cs | new | 84 |
| tests/DanceLab.View.Tests/FaceAngleReaderTests.cs | new | 133 (8 facts) |

Entity: face angle reading (TryReadFaceAngles + helpers TryReadFaceBodyId, TryReadAngle, 78 LOC) extracted word-for-word to internal static class FaceAngleReader; PlayerSession keeps same-signature internal static wrapper (read by PlayerSessionFaceTests, PlayerSessionFaceAnglesTests). Rejected candidates with reasons: see Entities table above.

Tests DanceLab.View.Tests: before 919, after 927 (+8 new facts, exact).

Check (copy_check.sh s29-playersession T111f8sd4, build exit 0, test exit 0):
Passed!  - Failed: 0, Passed: 922, Skipped: 2, Total: 924 - DanceLab.Core.Tests.dll
Passed!  - Failed: 0, Passed: 88, Skipped: 0, Total: 88 - DanceLab.Capture.Tests.dll
Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
Passed!  - Failed: 0, Passed: 927, Skipped: 0, Total: 927 - DanceLab.View.Tests.dll

## Wrong or imprecise

- The private brief names copy s28-playersession; that folder does not exist, the task message names s29-playersession and the source file is there. Worked in s29-playersession (branch s29-playersession).
- PlayerSession.cs after extraction is 154 LOC: above the ideal bottom (80) is not, but the wrapper (6 LOC) and the factory Create/CreateReplay (kept on PlayerSession, see Entities) keep it slightly above 150. The owner rule (max 150-200) holds; moving the factory was rejected as a delegating hop without narrowing (public static surface must stay on PlayerSession).

## Skipped

- Nothing.
