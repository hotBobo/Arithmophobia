# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## How to work with the user

The user is a student learning game design and C++, and is new to C# and Unity. This project is how they are learning, so the goal is their understanding, not just working code.

- Do not write or edit game code (anything under `Assets/Scripts/`, `Assets/Tests/`, scenes, or prefabs) unless the user explicitly asks you to.
- Instead, guide them. Explain how the existing code works, point to the relevant files and lines, introduce the C# or Unity concept involved (comparing it to C++ where that helps), and suggest the next step so they can write it themselves.
- When reviewing their code, explain what is wrong and why, and let them make the fix.
- Editing documentation such as this file is fine when asked.

## Project

Arithmophobia is a Unity game (Unity 6, editor version `6000.5.9f1`) using URP 17.6 and the new Input System (`com.unity.inputsystem`). The project is early-stage: there is one scene (`Assets/Scenes/Game.unity`) with a playable prototype round. It has a working equation evaluator, a weighted `MathPool`, a `KeyHand` of spendable keys, a `Round` tracking target and submissions, a `GPACalculator` for round rewards, a `RunState` tracking GPA and progress through the tests, and a `KeypadController` that ties the round together with hand-placed TextMeshPro buttons. Tests exist for the evaluator, `MathPool`, `KeyHand`, `Round`, `Token` equality, `GPACalculator`, and `RunState`. Roadmap Phase 1 (math engine) is done, Phase 2 (UI) is a prototype, and Phase 3 (GPA, shop) has started: the reward calculation and the run state exist, but the `GameManager` that connects them to the UI, and the shop, do not.

## Game design (planned, mostly not yet implemented)

A student who struggles with math makes a deal to pass their exams. The presentation is a handwritten test booklet, with equations written on notebook paper. Upgrades are bought from an "under the desk" pencil-case shop.

**Core loop**
- Each question starts with a keypad grid of operands (digits, constants such as π and e, special tiles such as negative numbers) and operators.
- The player builds an equation from the available keys and submits it. It is evaluated with standard PEMDAS.
- A key can be pressed once per equation. Pressing it spends it (the button greys out). On a successful submit, spent keys morph into new keys drawn at random from the player's pool, and unused keys stay on the keypad.
- A failed equation (syntax error or divide by zero) does not use up a submission, and the spent keys are restored instead of redrawn.
- `ANS` carries the previous answer into the next equation, so answers can scale exponentially.

**Round rules**
- Answers do not accumulate into a score. Each round has a target, and only the **last** answer (the current `ANS`) counts. That is the risk: a later, worse answer replaces a better one.
- Each round has a limited number of submissions. Reaching the target does not end the round.
- The round ends when the player presses **Turn In**, or automatically when submissions run out, using the current answer. It is a win if that answer is at or above the target, and a loss otherwise.
- The player chooses between turning in a safe answer and spending more submissions to aim higher.
- Turn In is allowed below the target and counts as a loss.
- Win, "exact", and "double" are all judged with a small shared tolerance (`Tolerance.Margin`, in `Round.cs`), since the evaluator works in `double`.

**Pools**
- The operand pool is a custom bag of digits, constants, and special tiles.
- The operator pool has basic operators (`+`, `-`) with high drop rates. Exotic operators (`×`, `÷`, `x^y`, `!`) are unlocked in the shop.
- Draws are weighted random selections.

**GPA economy**
- GPA is uncapped and can go negative. A soft cap (for example halving gains above 4.50) may be added later.
- Falling below 2.00 means Academic Probation, which is game over, but it is only checked after a Final. GPA can dip below 2.00 during a Quiz or Exam, and a high GPA can be banked to get through a Final.
- Every test is a `TestType`: Quiz, Exam, or Final, repeating in that order. A loss still moves on to the next test. After each Final the grade level goes up by one. Targets are `GradeLevel × 10 × (Quiz 1, Exam 1.5, Final 2)`, a placeholder formula. How tests map to the pages below is not decided.
- Passing grade 12's Final (with GPA at or above 2.00) graduates the player, and play continues in an endless mode, like Balatro's endless mode.
- Planned: Finals get a boss modifier, like Balatro's boss blinds. One idea is "you cannot lose this round". The details are undecided, and it is not implemented.
- Starting GPA, submissions per round, and starting grade level are constructor arguments of `RunState`, so that different calculators (like Balatro's decks) can start differently.
- A win earns +0.20. Bonuses: +0.30 for an exact match on the target, +0.20 for an answer at least double the target (never together with exact), and +0.05 for each submission left unused at turn-in. A loss costs −0.50 and earns no bonuses.
- The total is multiplied by the test type: Quiz ×1.0, Exam ×1.15, Final ×1.3. The multiplier applies to penalties too. The result is rounded to two decimals, with midpoints rounded away from zero. All amounts are `decimal`, to avoid floating-point error.
- The numbers are placeholders to tune. More bonus ideas are being considered.
- GPA calculation lives outside `Round`. `Round` only reports the facts (final answer, target, submissions left, status).
- The running GPA lives in `RunState`, not in `GPACalculator`.
- Shop purchases cost GPA (for example −0.40). Purchases include permanent keypad hardware upgrades, desk items, and deck-thinning ("White-Out").

**Test structure**
- Page 1 (Short Answer), then the Desk Shop, then Page 2 (Word Problem), then the Desk Shop, then Page 3 (Long Answer Boss).
- Boss quizzes apply modifiers such as "No Even Answers Allowed", "Fractions Inverted", and "Exact Target Match Only".

**Roadmap**
1. **Math engine (pure C#, no UI).**
   - Equation evaluator: done (no unary minus yet), see below.
   - ANS state tracking: done, held in `Round.CurrentAns`.
   - `MathPool` with weighted random selection: done, with tests.
   - `KeyHand` (spendable key slots drawn from the pools): done, with tests.
   - `Round` (target, submissions, status, Turn In): done, with tests. Reward calculation is not part of `Round`.
   - `GPACalculator` (round facts to a list of GPA line items, then the final multiplied and rounded change): done, with tests.
   - `RunState` (GPA, grade level, test progression, the persistent `KeyHand`, probation and graduation): done, with tests.
2. **UI and input.**
   - Keypad: `KeypadController` handles operand, operator, `ANS`, parenthesis, submit, Turn In, and Clear buttons, and shows target, answer, and submissions left. There is a basic pass/fail result screen, but no backspace and no restart yet.
   - Keypad UI with button prefabs spawned per slot (not started). Buttons are currently placed by hand, and the Inspector arrays must match the hand sizes.
   - Test paper display showing submitted lines and target goals.
   - Flip/re-roll animation for spent buttons.
3. **Progression and economy.**
   - `GameManager` (MonoBehaviour, not started): owns the one `RunState` instance and the screens (round, result, later shop), starts each round and hands the `KeyHand` and `Round` to `KeypadController`, receives the controller's round-ended notification (a C# event is the plan), calls `RunState.EndRound`, and shows the result. `KeypadController` should stop creating the hand and round itself.
   - Result screen showing the `RoundResult` line items and the GPA change, plus a restart.
   - Desk Shop UI and purchase logic.
   - Test flow manager for question → shop → boss transitions.
4. **Boss modifiers and polish.**
   - Boss constraint checks on submission.
   - Hand-drawn fonts, pencil-scratch audio, paper textures, and screen shake on big ANS hits.

## Build / run / test

There is no CLI build setup. Open the project in the Unity Editor (via Unity Hub) to run, build, and test. `Library/`, `Temp/`, `Logs/`, `UserSettings/`, and the generated `*.csproj`/`.slnx` files are Unity-generated, so don't hand-edit them.

The Unity Test Framework (`com.unity.test-framework`) is installed. Tests are NUnit, EditMode only. `Assets/Tests/CalcTest.cs` covers the evaluator (addition, subtraction, divide by zero, syntax error, `ANS`, parentheses). `Assets/Tests/MathPoolTest.cs` covers `MathPool` (single entry, zero weight, weight raising, a seeded frequency check, empty pool). `Assets/Tests/KeyHandTest.cs` covers `KeyHand` (filled hand, seeded determinism, per-slot spending, `Refresh`, `UnspendAll`, identical keys spent independently). `Assets/Tests/RoundTest.cs` covers `Round` (start state, submitting, win/loss at, above, and below the target, the shared tolerance, no early end, later answer replaces earlier, ignoring calls after the end). `Assets/Tests/RunStateTest.cs` covers `RunState` (starting values, targets, GPA changes with each test multiplier, unused submissions, negative GPA, the Quiz → Exam → Final → Quiz cycle, grade level and target updates, probation only after a Final, game over, graduation and endless play, and the guards on ending the wrong or an already-ended round). `Assets/Tests/TokenTest.cs` covers `Token` equality and hashing. `Assets/Tests/GPACalculatorTest.cs` covers the GPA line items, the exact and double bonuses with tolerance, the test type multipliers, rounding away from zero, and the unknown-enum exceptions. Run them from the Unity Test Runner window, or headlessly with `Unity -batchmode -projectPath . -runTests -testPlatform EditMode -quit`. Add new tests for any new operator or evaluator behavior.

## Architecture

Code is split into two assembly definitions:
- `Assets/Scripts/Arithmophobia.asmdef` (runtime). It references TextMeshPro by GUID.
- `Assets/Tests/Tests.asmdef` (Editor-only, `UNITY_INCLUDE_TESTS`). It references `Arithmophobia`, so new runtime code under `Assets/Scripts/` is visible to tests.

### `Assets/Scripts/EquationEvaluator.cs`

A pure C# calculator core with no `MonoBehaviour` or Unity dependencies. It evaluates equations built from a `List<Token>` rather than by parsing strings:

- `Token` (struct, with `TokenType` enum): number, operator, `ANS` (the previous result), and left/right parentheses. Create tokens with the `Token.Create*` factories: `CreateNumber`, `CreateOperator`, `CreateAns`, `CreateLeftParen`, `CreateRightParen`.
- `EquationEvaluator.EvaluateTokens(tokens, currentAns)` converts infix to RPN with the shunting-yard algorithm (`ConvertToRPN`), then evaluates it (`CalculateRPN`). It returns an `EvaluationResult` struct with an `EvaluationStatus` (`Success`, `SyntaxError`, `DivideByZero`) and never throws to the caller.
- Operators are `+ - * / ^`. `^` is right-associative and has the highest precedence. Precedence and associativity live in `GetPrecedence` and `IsRightAssociative`, so add new operators there and in the `switch` in `CalculateRPN`.

`Token` has custom equality: two tokens are equal when their `Type` and `Symbol` match (`Equals`, `GetHashCode`, `==`, `!=`). `Value` is deliberately ignored, since comparing doubles is fragile.

### `Assets/Scripts/MathPool.cs`

Pure C#. A weighted bag of `Token`s, stored as a `List<WeightedEntry>` (`WeightedEntry` is a class, because mutating a struct inside a `List` would change a copy). `AddKey(token, num)` adds a token or raises its weight, and weights never go below zero. `DrawKey()` does a weighted pick from a running total and throws `InvalidOperationException` if the total weight is 0. The constructor takes an optional `System.Random` so tests can seed it. `CreateDefaultOperands` (digits 0 to 9) and `CreateDefaultOperators` build the starting pools. The default operator pool still includes `*` and `/`, which the design says are shop unlocks.

### `Assets/Scripts/KeyHand.cs`

Pure C#. `KeyHand` owns the operand and operator pools and a `List<KeySlot>` for each (6 operand slots and 2 operator slots by default). `KeySlot` is a class holding a `Token` and an `IsSpent` flag. Slots are addressed by index, never by token, because two slots can hold the same key. `Spend*` marks a slot spent, `Refresh()` redraws only spent slots, and `UnspendAll()` restores spent slots without redrawing (used on a failed equation). The hand has no softlock guarantee. A hand with no `+` or `-` is allowed.

### `Assets/Scripts/Round.cs`

Pure C#. `Round` holds the target, `SubmissionsLeft`, `CurrentAns` (the last successful answer), and a `RoundStatus` (`InProgress`, `Won`, `Lost`). `UpdateSubmit(answer)` records the answer and uses a submission, and does not change the status, so reaching the target does not end the round. `UpdateStatus()` resolves the round (won if `CurrentAns >= TargetScore - Tolerance.Margin`, otherwise lost) and is what both Turn In and the out-of-submissions case call. `Tolerance.Margin` (a `const double`, defined in `Round.cs`) is also used by `GPACalculator`. Both methods do nothing once the status is no longer `InProgress`. `Round` does not end itself when `SubmissionsLeft` reaches 0. The controller does that.

### `Assets/Scripts/GPACalculator.cs`

Pure C#, and a `static class`. It works in two steps. `GetGPAChanges(answer, target, submissionsLeft, passedTest)` returns a `List<GPAChange>` of line items (`PassedTest`, `ExactScore`, `DoubleScore`, one `UnusedSubmission` per unused submission, or just `FailedTest`). The caller passes `passedTest` from `Round`, so the calculator never decides win or loss itself. `CalculateInitialGPAChange(list)` sums the amounts, and `CalculateFinalGPAChange(sum, testType)` applies the test type multiplier and rounds to two decimals. `GPAChange` is a struct holding a `BonusType` and a `decimal Amount`, and its constructor holds the amount for each bonus type. Unknown enum values throw `ArgumentOutOfRangeException`.

### `Assets/Scripts/RuntState.cs`

Pure C#. The file name has a typo (`RuntState.cs`), but it holds `RunState`, `RunStatus` (`InProgress`, `GameOver`, `Graduated`), `TestSettings`, and `RoundResult`. `RunState` is an ordinary instance class (not static), so each test gets a fresh run, and a new run is just `new RunState(...)`. It holds `CurrentGPA`, `GradeLevel`, `MaxSubmissions`, the persistent `CurrentHand`, `CurrentStatus`, and `CurrentTestSettings`. `StartRound()` creates a `Round` from the current target and `MaxSubmissions` and remembers it as the active round. `EndRound(round)` throws `ArgumentException` unless `round` is the active one, so a round can't be applied twice. It resolves the round, asks `GPACalculator` for the line items and the final change, adds it to the GPA, checks probation (only after a Final), checks graduation, raises the grade level after a Final, advances the test type, and returns a `RoundResult` for the result screen. `TestSettings` is an immutable struct holding a test type and its target. It is replaced as a whole, never changed in place, because mutating a struct held in a property would change a copy.

### `Assets/Scripts/KeypadController.cs`

A `MonoBehaviour` that UI buttons call into. It creates a `KeyHand` and a `Round` in `Start()`, swaps a `GameScreen` and a `ResultScreen` when a round ends (a temporary arrangement until `GameManager` exists), builds the current `List<Token>`, merges consecutive operand tokens into one number (this assumes plain digits), and shows the equation, target, answer, and submissions left in assigned `TMP_Text` fields. Operand and operator buttons come from public `Button[]` arrays filled in the Inspector, and a button's index is its slot. `RefreshAllStates()` pushes the hand and round state into the UI. On a successful submit it passes the result to the `Round` (`UpdateSubmit`), ends the round if no submissions are left, and refreshes the hand. On an error it restores the spent keys. `OnTurnInPressed` ends the round early, `OnClearPressed` clears the current equation and restores the spent keys, and every handler returns early unless `round.Status` is `InProgress`. `EndRound()` calls `Round.UpdateStatus()`. The GPA handling there is a placeholder that only logs "Gain GPA" or "Lost GPA". The round is hardcoded as `new Round(10, 3)`.

### Known quirks (fix them if you touch the file)

- `CalculateRPN` has no `default` case for unknown operator symbols, so an unrecognized symbol silently drops the operands.
- Unary minus is not supported. `-3` fails with "Missing Operands".
- The Inspector button arrays in `KeypadController` must be sized to match `KeyHand`'s slot counts. A mismatch is logged in `Start()`, but the next refresh will still throw.
- The "out of submissions ends the round" rule is in `KeypadController`, not `Round`, so unit tests can't cover it. `Round.UpdateSubmit` would take `SubmissionsLeft` below 0 if called again before `UpdateStatus`.
- The result screen only shows "You Passed!" or "You Failed!". It does not show the GPA line items or the GPA change yet, and the controller does not call `RunState` at all (`EndRound()` only logs "Gain GPA" or "Lost GPA").
- `RuntState.cs` is misspelled. Rename it in the Unity Project window, so the `.meta` file moves with it.
- `RoundResult.RunStatus` is only set when a Final ends the run (game over or graduated), and otherwise stays at its default `InProgress`. Once `CurrentStatus` is `Graduated` it stays that way, so a result screen cannot tell the first graduation from later Finals without comparing the status before and after.
- The Final boss modifiers (such as "cannot lose") are not implemented. `TestSettings` is the natural place for a modifier field.
- `CalcTest.cs` still contains the template `UnityTest` stub (`CalcTestWithEnumeratorPasses`), which asserts nothing.

## Repo notes

- Commit `.meta` files together with their assets, because Unity GUIDs depend on them.
- `Assets/TextMesh Pro/` is the stock TMP import (examples and fonts). It is not game code.
- `Assets/_Recovery/` is an untracked Unity scene-recovery folder (autosave from a crash). Don't commit it.
- Unity config in `ProjectSettings/` and `Assets/Settings/` is checked in. Expect diffs there when the editor is opened, and avoid committing unintended editor-driven changes.
