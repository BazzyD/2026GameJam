// using System;
// using System.Collections;
// using UnityEngine;

// public enum LevelMode
// {
//     Normal = 0,
//     Chaos = 1
// }

// public class LevelRunner : MonoBehaviour
// {
//     [Header("Round Settings (per level / per scene)")]
//     [SerializeField] private int roundsInLevel = 6;

//     [Tooltip("TOTAL Normal time budget per round (split across switches).")]
//     [SerializeField] private float normalDuration = 12f;

//     [Tooltip("TOTAL Chaos time budget per round (split across switches).")]
//     [SerializeField] private float chaosDuration = 6f;

//     [Header("Mode Timing Scaling (switches + randomness over rounds)")]
//     [SerializeField] private int switchesStart = 1;
//     [SerializeField] private int switchesIncreaseEveryNRounds = 2;
//     [SerializeField] private int switchesMax = 6;

//     [SerializeField] private float randomnessStart = 0f;
//     [SerializeField] private float randomnessPerRound = 0.08f;
//     [SerializeField] private float randomnessMax = 0.45f;


//     [Header("Difficulty State (start values)")]
//     [SerializeField] private float goodIntervalStart = 1.0f;
//     [SerializeField] private float badIntervalStart = 0.7f;

//     [SerializeField] private float goodSpeedStart = 7f;
//     [SerializeField] private float badSpeedStart = 9f;

//     [SerializeField] private float chaosBurstChanceStart = 0.10f;
//     [SerializeField] private int chaosBurstCountStart = 2;

//     [SerializeField] private float chaosBiasStart = 0f;

//     [Header("Difficulty Steps (only 1�2 knobs change per round)")]
//     [Tooltip("Multiply interval by this when interval difficulty increases. Lower = harder. (0.85 = 15% faster)")]
//     [SerializeField] private float intervalStepMultiplier = 0.85f;

//     [Tooltip("Multiply speed by this when speed difficulty increases. (1.12 = 12% faster)")]
//     [SerializeField] private float speedStepMultiplier = 1.12f;

//     [Tooltip("Add chance when burst chance increases. (+0.08 = +8%)")]
//     [SerializeField] private float burstChanceStepAdd = 0.08f;

//     [Tooltip("Add to burst count when it increases (rare).")]
//     [SerializeField] private int burstCountStepAdd = 1;

//     [Tooltip("Add to chaos bias when this knob is selected. (0.05 = noticeable)")]
//     [SerializeField] private float chaosBiasStepAdd = 0.05f;

//     [Header("Difficulty Clamps")]
//     [SerializeField] private float goodIntervalMin = 0.25f;
//     [SerializeField] private float badIntervalMin = 0.18f;

//     [SerializeField] private float goodSpeedMax = 18f;
//     [SerializeField] private float badSpeedMax = 22f;

//     [SerializeField] private float chaosBurstChanceMax = 0.65f;
//     [SerializeField] private int chaosBurstCountMax = 4;

//     [SerializeField] private float chaosBiasMax = 0.35f;

//     [Header("How often to apply a SECOND difficulty change (optional)")]
//     [Tooltip("Example: 3 means every 3rd round we apply a second knob change too.")]
//     [SerializeField] private int applySecondChangeEveryNRounds = 2;

//     [Header("Scene References")]
//     [SerializeField] private EnemyController librarian;
//     [SerializeField] private EnvironmentController environmentController;
//     [SerializeField] private PlayerHealth playerHealth;
//     [SerializeField] private ScoreSystem scoreSystem;

//     public int CurrentRound { get; private set; } = 0;
//     public LevelMode CurrentMode { get; private set; } = LevelMode.Normal;

//     private bool _running;
//     private Coroutine _loopCo;

//     private LevelStats _stats = new LevelStats();
//     private float _levelStartTime;

//     // Current difficulty values (mutated per round, but stable within the round)
//     private DifficultyState _diff;

//     // Which knobs exist (we�ll cycle them deterministically)
//     private enum DifficultyKnob
//     {
//         GoodSpeed,
//         GoodInterval,
//         BadSpeed,
//         BadInterval,
//         ChaosBurstChance,
//         ChaosBurstCount,
//         ChaosBias
//     }

//     private void Awake()
//     {
//         if (GameManager.Instance != null)
//             GameManager.Instance.RegisterLevelRunner(this);
//     }


//     public void StartLevel()
//     {
//         if (_running) return;

//         _running = true;
//         _levelStartTime = Time.time;

//         ResetStats();
//         ResetDifficultyState();
//         CurrentRound = 0;

//         if (_loopCo != null) StopCoroutine(_loopCo);
//         _loopCo = StartCoroutine(LevelLoop());
//     }


//     public void StopLevel()
//     {
//         _running = false;

//         if (_loopCo != null)
//         {
//             StopCoroutine(_loopCo);
//             _loopCo = null;
//         }

//         if (librarian != null)
//             librarian.StopThrowing();
//     }

//     public void OnPaused()
//     {
//         if (librarian != null)
//             librarian.StopThrowing();
//     }

//     public void OnResumed()
//     {
//         if (librarian != null)
//             librarian.StartThrowing();
//     }

//     /// <summary>
//     /// Main gameplay coroutine:
//     /// For each round:
//     /// - apply 1 (or sometimes 2) difficulty knob changes
//     /// - compute how many switch pairs happen (more over time)
//     /// - compute randomness and chaos bias for this round
//     /// - run Normal segment then Chaos segment, repeated "switches" times
//     /// At the end, report LevelComplete.
//     /// </summary>
//     private IEnumerator LevelLoop()
//     {
//         for (int r = 0; r < roundsInLevel; r++)
//         {
//             CurrentRound = r;

//             // Update difficulty ONCE at the start of the round (1�2 knobs).
//             ApplyDifficultyStepsForRound(r);

//             int switches = GetSwitchCountForRound(r);      // number of Normal/Chaos pairs in this round
//             float randomness = GetRandomnessForRound(r);   // +/- jitter fraction
//             float chaosBias = _diff.chaosBias;     // shifts more time into chaos over rounds

//             // Split TOTAL budgets across number of switch pairs.
//             float baseNormalSeg = normalDuration / Mathf.Max(1, switches);
//             float baseChaosSeg = chaosDuration / Mathf.Max(1, switches);

//             // Bias: shorten normal segments, lengthen chaos segments (as rounds go on).
//             baseNormalSeg *= (1f - chaosBias);
//             baseChaosSeg *= (1f + chaosBias);

//             for (int i = 0; i < switches; i++)
//             {
//                 // ---- NORMAL segment ----
//                 SetMode(LevelMode.Normal);
//                 ApplyModeSettings(LevelMode.Normal);

//                 float normalSegDur = JitterDuration(baseNormalSeg, randomness);
//                 yield return RunSegment(normalSegDur);
//                 if (!_running) yield break;

//                 // ---- CHAOS segment ----
//                 SetMode(LevelMode.Chaos);
//                 ApplyModeSettings(LevelMode.Chaos);

//                 float chaosSegDur = JitterDuration(baseChaosSeg, randomness);
//                 yield return RunSegment(chaosSegDur);
//                 if (!_running) yield break;
//             }

//             _stats.roundsSurvived = r + 1;
//         }

//         // Level completed
//         _stats.timeElapsed = Time.time - _levelStartTime;
//         StopLevel();

//         if (GameManager.Instance != null)
//             GameManager.Instance.LevelComplete(_stats);
//     }


//     private IEnumerator RunSegment(float duration)
//     {
//         float t = 0f;
//         while (_running && t < duration)
//         {
//             t += Time.deltaTime;
//             yield return null;
//         }
//     }


//     private void SetMode(LevelMode mode)
//     {
//         CurrentMode = mode;

//         if (environmentController != null)
//             environmentController.SetChaos(mode == LevelMode.Chaos);

//         if (librarian != null)
//             librarian.SetMode(mode == LevelMode.Chaos ? LibrarianMode.Chaos : LibrarianMode.Normal);
//     }


//     private void ApplyModeSettings(LevelMode mode)
//     {
//         if (librarian == null) return;

//         if (mode == LevelMode.Normal)
//         {
//             librarian.ApplyThrowSettings(new ThrowSettings
//             {
//                 intervalSeconds = _diff.goodInterval,
//                 speed = _diff.goodSpeed,
//                 isEvil = false,

//                 // chaos-only knobs (ignored by librarian when isEvil == false)
//                 chaosBurstChance = 0f,
//                 chaosBurstCount = 1
//             });

//             librarian.StartThrowing();
//         }
//         else
//         {
//             librarian.ApplyThrowSettings(new ThrowSettings
//             {
//                 intervalSeconds = _diff.badInterval,
//                 speed = _diff.badSpeed,
//                 isEvil = true,

//                 chaosBurstChance = _diff.chaosBurstChance,
//                 chaosBurstCount = _diff.chaosBurstCount
//             });

//             librarian.StartThrowing();
//         }
//     }

//     public void OnPlayerDied()
//     {
//         if (!_running) return;

//         _stats.timeElapsed = Time.time - _levelStartTime;
//         StopLevel();

//         if (GameManager.Instance != null)
//             GameManager.Instance.GameOver(_stats);
//     }


//     private void ResetStats()
//     {
//         _stats.goodCollected = 0;
//         _stats.evilHitsTaken = 0;
//         _stats.damageTaken = 0;
//         _stats.roundsSurvived = 0;
//         _stats.timeElapsed = 0f;
//     }


//     private void ResetDifficultyState()
//     {
//         _diff = new DifficultyState
//         {
//             goodInterval = goodIntervalStart,
//             badInterval = badIntervalStart,
//             goodSpeed = goodSpeedStart,
//             badSpeed = badSpeedStart,
//             chaosBurstChance = chaosBurstChanceStart,
//             chaosBurstCount = chaosBurstCountStart,
//             chaosBias = chaosBiasStart
//         };

//         ClampDifficulty();
//     }

//     /// <summary>
//     /// Called later by item logic when a good book is collected.
//     /// This feeds your end-of-level stats/grade screen later.
//     /// </summary>
//     public void NotifyGoodCollected(int amount = 1) => _stats.goodCollected += amount;

//     /// <summary>
//     /// Called later by item logic when an evil book hits the player.
//     /// This feeds your end-of-level stats/grade screen later.
//     /// </summary>
//     public void NotifyEvilHit(int damageAmount)
//     {
//         _stats.evilHitsTaken += 1;
//         _stats.damageTaken += Mathf.Max(0, damageAmount);
//     }


//     /// <summary>
//     /// Applies noticeable difficulty changes at the start of each round.
//     /// Round 0 keeps the start values.
//     /// Each subsequent round changes 1 knob (and optionally a 2nd every N rounds).
//     /// Knobs are chosen deterministically by cycling a list.
//     /// </summary>
//     private void ApplyDifficultyStepsForRound(int roundIndex)
//     {
//         if (roundIndex <= 0) return;

//         DifficultyKnob primary = GetPrimaryKnobForRound(roundIndex);
//         ApplyKnobStep(primary);

//         if (applySecondChangeEveryNRounds > 0 && (roundIndex % applySecondChangeEveryNRounds) == 0)
//         {
//             DifficultyKnob secondary = GetSecondaryKnobForRound(roundIndex, primary);
//             ApplyKnobStep(secondary);
//         }

//         ClampDifficulty();
//     }

//     /// <summary>
//     /// Returns which knob to change for this round (primary change).
//     /// This cycles through a fixed list so progression is readable and tunable.
//     /// </summary>
//     private DifficultyKnob GetPrimaryKnobForRound(int roundIndex)
//     {
//         DifficultyKnob[] cycle =
//         {
//             DifficultyKnob.GoodSpeed,
//             DifficultyKnob.GoodInterval,
//             DifficultyKnob.BadSpeed,
//             DifficultyKnob.BadInterval,
//             DifficultyKnob.ChaosBurstChance,
//             DifficultyKnob.ChaosBurstCount,
//             DifficultyKnob.ChaosBias
//         };

//         int idx = (roundIndex - 1) % cycle.Length; // round 1 -> cycle[0]
//         return cycle[idx];
//     }

//     /// <summary>
//     /// Returns the second knob to change (only on some rounds).
//     /// Picks the next knob in the cycle that isn't the primary.
//     /// </summary>
//     private DifficultyKnob GetSecondaryKnobForRound(int roundIndex, DifficultyKnob primary)
//     {
//         DifficultyKnob[] cycle =
//         {
//             DifficultyKnob.GoodSpeed,
//             DifficultyKnob.GoodInterval,
//             DifficultyKnob.BadSpeed,
//             DifficultyKnob.BadInterval,
//             DifficultyKnob.ChaosBurstChance,
//             DifficultyKnob.ChaosBurstCount,
//             DifficultyKnob.ChaosBias
//         };

//         int start = (roundIndex - 1) % cycle.Length;
//         for (int i = 1; i <= cycle.Length; i++)
//         {
//             DifficultyKnob k = cycle[(start + i) % cycle.Length];
//             if (k != primary) return k;
//         }

//         return primary;
//     }

//     /// <summary>
//     /// Applies a single step to a specific knob.
//     /// Steps should be noticeable (multipliers/adds), not tiny linear increments.
//     /// </summary>
//     private void ApplyKnobStep(DifficultyKnob knob)
//     {
//         switch (knob)
//         {
//             case DifficultyKnob.GoodInterval:
//                 _diff.goodInterval *= intervalStepMultiplier;
//                 break;

//             case DifficultyKnob.BadInterval:
//                 _diff.badInterval *= intervalStepMultiplier;
//                 break;

//             case DifficultyKnob.GoodSpeed:
//                 _diff.goodSpeed *= speedStepMultiplier;
//                 break;

//             case DifficultyKnob.BadSpeed:
//                 _diff.badSpeed *= speedStepMultiplier;
//                 break;

//             case DifficultyKnob.ChaosBurstChance:
//                 _diff.chaosBurstChance += burstChanceStepAdd;
//                 break;

//             case DifficultyKnob.ChaosBurstCount:
//                 _diff.chaosBurstCount += burstCountStepAdd;
//                 break;
//             case DifficultyKnob.ChaosBias:
//                 _diff.chaosBias += chaosBiasStepAdd;
//                 break;
//         }
//     }

//     /// <summary>
//     /// Clamps the difficulty values to prevent the game becoming impossible/unreadable.
//     /// Call after applying steps or resets.
//     /// </summary>
//     private void ClampDifficulty()
//     {
//         _diff.goodInterval = Mathf.Max(goodIntervalMin, _diff.goodInterval);
//         _diff.badInterval = Mathf.Max(badIntervalMin, _diff.badInterval);

//         _diff.goodSpeed = Mathf.Min(goodSpeedMax, _diff.goodSpeed);
//         _diff.badSpeed = Mathf.Min(badSpeedMax, _diff.badSpeed);

//         _diff.chaosBurstChance = Mathf.Clamp(_diff.chaosBurstChance, 0f, chaosBurstChanceMax);
//         _diff.chaosBurstCount = Mathf.Clamp(_diff.chaosBurstCount, 1, chaosBurstCountMax);

//         _diff.chaosBias = Mathf.Clamp(_diff.chaosBias, 0f, chaosBiasMax);
//     }


//     private int GetSwitchCountForRound(int roundIndex)
//     {
//         int extra = roundIndex / Mathf.Max(1, switchesIncreaseEveryNRounds);
//         return Mathf.Clamp(switchesStart + extra, switchesStart, switchesMax);
//     }

//     /// <summary>
//     /// Returns how much segment durations should jitter this round.
//     /// 0.1 means each segment can vary +/-10% around its base.
//     /// </summary>
//     private float GetRandomnessForRound(int roundIndex)
//     {
//         return Mathf.Clamp(randomnessStart + randomnessPerRound * roundIndex, 0f, randomnessMax);
//     }


//     /// <summary>
//     /// Randomly jitters a segment duration by +/- randomness fraction.
//     /// This causes round length to vary slightly (which feels good and less predictable).
//     /// </summary>
//     private float JitterDuration(float baseDuration, float randomness)
//     {
//         if (randomness <= 0f) return baseDuration;

//         float min = baseDuration * (1f - randomness);
//         float max = baseDuration * (1f + randomness);

//         // Avoid micro-segments if settings get extreme
//         min = Mathf.Max(0.15f, min);

//         return UnityEngine.Random.Range(min, max);
//     }

//     [Serializable]
//     private struct DifficultyState
//     {
//         public float goodInterval;
//         public float badInterval;
//         public float goodSpeed;
//         public float badSpeed;
//         public float chaosBias;
//         public float chaosBurstChance;
//         public int chaosBurstCount;
//     }
// }
