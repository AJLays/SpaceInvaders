using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using SpaceInvaders.Data;
using System.Text;
using System.Data;

namespace SpaceInvaders.Views.GAMES.TicTacToe_Form
{
    public partial class TicTacToe : Form
    {
        private int UserId;
        public TicTacToe(int userId)
        {
            this.UserId = userId;
            InitializeComponent();
            LoadTicTacToeLeaderboard();
            SetupTicTacToeLeaderboardGridView();
        }


        // ===================== HUD COLORS =====================
        private static class Hud
        {
            public static readonly Color Bg = Color.FromArgb(6, 12, 22);
            public static readonly Color Panel = Color.FromArgb(10, 18, 32);
            public static readonly Color Neon = Color.FromArgb(0, 238, 210);
            public static readonly Color NeonDim = Color.FromArgb(0, 160, 150);
            public static readonly Color Text = Color.FromArgb(210, 255, 250);
            public static readonly Color Muted = Color.FromArgb(120, 170, 175);
            public static readonly Color Alert = Color.FromArgb(255, 45, 45);
            public static readonly Color Cell = Color.FromArgb(12, 22, 40);
            public static readonly Color Disabled = Color.FromArgb(14, 18, 28);
            public static readonly Color Win = Color.FromArgb(0, 255, 230);
        }

        // ===================== BALANCE / DIFFICULTY KNOBS =====================
        private const int BaseDamagePerRound = 5;
        private Color hudBorderColor = Color.FromArgb(0, 238, 210); // neon border


        private const int EmpBaseChancePct = 35;
        private const int EmpChancePerRoundPct = 2;
        private const int EmpMaxChancePct = 60;

        private const int RegenerateHeal = 10;
        private const int OverchargeBonus = 5;

        private const int LockdownDurationTurns = 2;

        private const int AiSmartBasePct = 65;
        private const int AiSmartPerRoundPct = 2;
        private const int AiSmartMaxPct = 90;

        // ===================== PLAYER ENERGY (MATCH RESOURCE) =====================
        private const int StartEnergy = 7;
        private const int MaxEnergy = 10;

        private const int CostBait = 2;
        private const int CostLockdown = 4;
        private const int CostRewind = 3;

        private const int EnergyGainEveryNRounds = 3; // +1 energy every 3 rounds
        private const int DrainAmount = 2;

        private const int DrainChancePct = 30;

        private int playerEnergy = StartEnergy;
        private bool drainActiveThisRound = false;

        // ===================== GAME STATE =====================
        private enum Turn { Player, Alien }
        private Turn currentTurn;

        private bool matchEnded = false;
        private bool transitionLock = false;

        private bool playerStartsNextMatch = true; // alternates AFTER each round ends
        private readonly Random rnd = new Random();

        private int round = 1;

        private const int MaxHP = 100;
        private int playerHP = MaxHP;
        private int alienHP = MaxHP;

        private int DamageThisRound => BaseDamagePerRound * round;

        // ===================== MATCH SCORE =====================
        private int playerMatchWins = 0;
        private Label hudScore;

        // ===================== COMBAT LOG =====================
        private Label hudTurn;
        private Label hudLogTitle;
        private Label hudLogBody;
        private readonly Queue<string> combatLog = new Queue<string>();
        private const int CombatLogMax = 5;

        // ===================== MATCH STATS (SUMMARY) =====================
        private int totalPlayerDamageTaken = 0;
        private int totalAlienDamageTaken = 0;
        private int totalRoundsCompleted = 0;

        private int totalBaitUsed = 0;
        private int totalLockdownUsed = 0;
        private int totalRewindUsed = 0;

        // EMP
        private Button empTile = null;
        private bool empActive = false;

        // ===================== ALIEN ABILITIES (MECHANICS - UNCHANGED) =====================
        private enum AlienAbility
        {
            EMP,
            Shield,
            Overcharge,
            Regenerate,
            Jam
        }

        // ===================== ALIEN PERSONALITIES (MATCH-SCOPED) =====================
        private enum AlienPersonality
        {
            Warlord,
            Trickster,
            Revenant
        }

        // Unique NAMES (no repeats across personalities)
        private enum PersonalityAbility
        {
            // WARLORD (4)
            EMP_BREACH,
            SHIELD_MATRIX,
            OVERCHARGE_SPIKE,
            REGEN_CORE,

            // TRICKSTER (4)
            JAM_FIELD,
            PHASE_GLITCH,
            MIRROR_FEINT,
            NULL_PULSE,

            // REVENANT (4)
            VOID_ANCHOR,
            ECHO_STORM,
            GRAVITY_SNARE,
            CHRONO_SCAR
        }

        private AlienPersonality currentPersonality = AlienPersonality.Warlord;
        private PersonalityAbility[] currentPersonalityPool = null;

        private PersonalityAbility currentPersonalityAbilityThisRound = PersonalityAbility.EMP_BREACH;

        private readonly List<AlienPersonality> personalityRotation = new List<AlienPersonality>
        {
            AlienPersonality.Warlord,
            AlienPersonality.Trickster,
            AlienPersonality.Revenant
        };
        private int personalityRotationIndex = -1;

        private Dictionary<AlienPersonality, PersonalityAbility[]> personalityPools = null;
        private Dictionary<PersonalityAbility, AlienAbility> personalityAbilityToMechanic = null;

        // Part 6: validation guard (no repeats across personalities)
        private bool personalityPoolsValidated = false;

        private void EnsurePersonalityPoolsInitialized()
        {
            if (personalityPools == null)
            {
                personalityPools = new Dictionary<AlienPersonality, PersonalityAbility[]>
                {
                    { AlienPersonality.Warlord, new[] { PersonalityAbility.EMP_BREACH, PersonalityAbility.SHIELD_MATRIX, PersonalityAbility.OVERCHARGE_SPIKE, PersonalityAbility.REGEN_CORE } },
                    { AlienPersonality.Trickster, new[] { PersonalityAbility.JAM_FIELD, PersonalityAbility.PHASE_GLITCH, PersonalityAbility.MIRROR_FEINT, PersonalityAbility.NULL_PULSE } },
                    { AlienPersonality.Revenant, new[] { PersonalityAbility.VOID_ANCHOR, PersonalityAbility.ECHO_STORM, PersonalityAbility.GRAVITY_SNARE, PersonalityAbility.CHRONO_SCAR } },
                };
            }

            if (personalityAbilityToMechanic == null)
            {
                personalityAbilityToMechanic = new Dictionary<PersonalityAbility, AlienAbility>
                {
                    // WARLORD
                    { PersonalityAbility.EMP_BREACH, AlienAbility.EMP },
                    { PersonalityAbility.SHIELD_MATRIX, AlienAbility.Shield },
                    { PersonalityAbility.OVERCHARGE_SPIKE, AlienAbility.Overcharge },
                    { PersonalityAbility.REGEN_CORE, AlienAbility.Regenerate },

                    // TRICKSTER
                    { PersonalityAbility.JAM_FIELD, AlienAbility.Jam },
                    { PersonalityAbility.PHASE_GLITCH, AlienAbility.EMP },
                    { PersonalityAbility.MIRROR_FEINT, AlienAbility.Shield },
                    { PersonalityAbility.NULL_PULSE, AlienAbility.Overcharge },

                    // REVENANT
                    { PersonalityAbility.VOID_ANCHOR, AlienAbility.Jam },
                    { PersonalityAbility.ECHO_STORM, AlienAbility.Regenerate },
                    { PersonalityAbility.GRAVITY_SNARE, AlienAbility.EMP },
                    { PersonalityAbility.CHRONO_SCAR, AlienAbility.Shield },
                };
            }

            // ===== Part 6: validate once =====
            if (!personalityPoolsValidated)
            {
                personalityPoolsValidated = true;

                bool ok = true;

                // Ensure each pool has exactly 4 and no duplicates inside the same pool
                foreach (var kv in personalityPools.ToList())
                {
                    var pool = kv.Value ?? Array.Empty<PersonalityAbility>();
                    var distinct = pool.Distinct().ToArray();

                    if (pool.Length != 4 || distinct.Length != pool.Length)
                    {
                        ok = false;
                        LogEvent("WARNING: Personality pool invalid for " + kv.Key + " (needs 4 unique abilities).");
                    }
                }

                // Ensure no repeats across personalities
                var all = personalityPools.Values.SelectMany(v => v ?? Array.Empty<PersonalityAbility>()).ToArray();
                if (all.Length != all.Distinct().Count())
                {
                    ok = false;
                    LogEvent("WARNING: Duplicate PersonalityAbility found across personalities (must be unique).");
                }

                // Safe fallback if anything is wrong (keeps game running; mechanics unchanged)
                if (!ok)
                {
                    LogEvent("SYSTEM: Personality pool validation failed. Falling back to WARLORD pool.");
                    currentPersonality = AlienPersonality.Warlord;
                    currentPersonalityPool = personalityPools[AlienPersonality.Warlord];
                }
            }
        }

        // Part 7 helper (still used for logging)
        private string GetCurrentPersonalityPoolText()
        {
            if (currentPersonalityPool == null || currentPersonalityPool.Length == 0) return "N/A";
            return string.Join(", ", currentPersonalityPool.Select(PersonalityAbilityToText));
        }

        private void AssignNextPersonalityForNewMatch(bool initial = false)
        {
            EnsurePersonalityPoolsInitialized();

            if (personalityRotation == null || personalityRotation.Count == 0)
            {
                currentPersonality = AlienPersonality.Warlord;
            }
            else
            {
                personalityRotationIndex++;
                if (personalityRotationIndex >= personalityRotation.Count) personalityRotationIndex = 0;
                currentPersonality = personalityRotation[personalityRotationIndex];
            }

            if (personalityPools != null && personalityPools.TryGetValue(currentPersonality, out var pool))
                currentPersonalityPool = pool;
            else
                currentPersonalityPool = null;

            LogEvent("ALIEN PERSONALITY: " + currentPersonality.ToString().ToUpper() + " (match).");

            // Part 7: keep pool log (HUD pool display removed as requested)
            LogEvent("PERSONALITY POOL: " + GetCurrentPersonalityPoolText());
        }

        private string PersonalityAbilityToText(PersonalityAbility a)
        {
            return a.ToString().Replace('_', ' ');
        }

        private AlienAbility currentAlienAbility = AlienAbility.EMP;
        private Dictionary<AlienAbility, int> abilityCounts = new Dictionary<AlienAbility, int>();

        // round-scoped flags
        private bool shieldAvailableThisRound = false;
        private bool empBlockedThisRound = false;
        private bool powerupsJammedThisRound = false;

        // ===================== POWERUPS =====================
        private bool baitUsedThisRound = false;
        private bool baitArmedThisRound = false;
        private int baitIndex = -1;

        private bool lockdownUsedThisRound = false;
        private int lockdownTurnsRemaining = 0;
        private int lockdownIndex = -1;

        private bool rewindUsedThisMatch = false;
        private bool powerupsLockedThisRound = false;

        private int lastAlienMoveIndex = -1;
        private bool lastAlienMoveEndedRound = false;

        private bool empCreatedThisAlienTurn = false;
        private int empCreatedIndex = -1;
        private bool empWasActiveBeforeAlienTurn = false;
        private int empIndexBeforeAlienTurn = -1;

        private enum PowerupMode
        {
            None,
            Bait_Select,
            Lockdown_Select
        }
        private PowerupMode powerupMode = PowerupMode.None;

        // ===================== ALIEN MOVE DELAY =====================
        private System.Windows.Forms.Timer alienMoveTimer;

        private const int AlienMoveDelayMs = 650;

        // ===================== HUD CONTROLS (PROGRAMMATIC) =====================
        private Label hudRound;
        private Label hudDamage;

        private Label hudPlayerHpText;
        private Panel playerHpOuter;
        private Panel playerHpFill;

        private Label hudAlienHpText;
        private Panel alienHpOuter;
        private Panel alienHpFill;

        private Label hudEnergy;

        // ===================== LAYOUT PARAMS =====================
        private const int TopHudY = 45;
        private const int TopHudGap = 6;

        private const int SideMargin = 70;
        private const int BottomMargin = 28;

        private const int PowerupVGap = 10;

        private int boardTopY = 140;

        // ===================== TOOLTIP =====================
        private ToolTip powerupTip;

        private const int TipPadX = 12;
        private const int TipPadY = 10;

        // ===================== BOARD =====================
        private Button[] board = new Button[9];

        // ===================== FORM LOAD =====================
        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.Bounds = Screen.PrimaryScreen.Bounds;

            groupBox1.Text = "";
            groupBox1.ForeColor = groupBox1.BackColor;

            powerupTip = new ToolTip
            {
                AutoPopDelay = 9000,
                InitialDelay = 250,
                ReshowDelay = 80,
                ShowAlways = true,
                OwnerDraw = true
            };
            powerupTip.Popup += PowerupTip_Popup;
            powerupTip.Draw += PowerupTip_Draw;

            ApplyHudTheme();

            if (btnPUHeal != null && btnPUHeal.Text != "BAIT") btnPUHeal.Text = "BAIT";
            if (btnPUDisrupt != null && btnPUDisrupt.Text != "LOCKDOWN") btnPUDisrupt.Text = "LOCKDOWN";
            if (btnPUScan != null && btnPUScan.Text != "REWIND") btnPUScan.Text = "REWIND";
            if (btnResetGame != null && btnResetGame.Text != "GO BACK") btnResetGame.Text = "GO BACK";
            if (btnRestartMatch != null && btnRestartMatch.Text != "RESTART MATCH") btnRestartMatch.Text = "RESTART MATCH";

            SetPowerupIcon(btnPUHeal, global::SpaceInvaders.Properties.Resources.IconBait);
            SetPowerupIcon(btnPUDisrupt, global::SpaceInvaders.Properties.Resources.IconLockdown);
            SetPowerupIcon(btnPUScan, global::SpaceInvaders.Properties.Resources.IconRewind);

            alienMoveTimer = new System.Windows.Forms.Timer();

            alienMoveTimer.Interval = AlienMoveDelayMs;
            alienMoveTimer.Tick += AlienMoveTimer_Tick;

            InitBoardMappingSafe();

            ResetMatchStatsForNewMatch();
            playerEnergy = StartEnergy;

            AssignNextPersonalityForNewMatch(initial: true);

            CreateCampaignHud();
            CreateCombatHud();

            StartNewRound(initial: true);

            this.Resize += (s, args) => LayoutAll();
            LayoutAll();

            LogEvent("SYSTEM: Match initialized.");
        }

        // ===================== LOGGING =====================
        private void LogEvent(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return;

            if (msg.Length > 140) msg = msg.Substring(0, 140) + "…";

            combatLog.Enqueue(msg);
            while (combatLog.Count > CombatLogMax)
                combatLog.Dequeue();

            if (hudLogBody != null)
                hudLogBody.Text = string.Join("\n", combatLog.Reverse());
        }

        // ===================== BOARD MAPPING =====================
        private void InitBoardMappingSafe()
        {
            Button FindBtn(string name)
            {
                var found = Controls.Find(name, true);
                return (found != null && found.Length > 0) ? found[0] as Button : null;
            }

            Button[] byName =
            {
                FindBtn("btn1"), FindBtn("btn2"), FindBtn("btn3"),
                FindBtn("btn4"), FindBtn("btn5"), FindBtn("btn6"),
                FindBtn("btn7"), FindBtn("btn8"), FindBtn("btn9")
            };

            if (byName.All(b => b != null))
            {
                board = byName;
                return;
            }

            var gbButtons = groupBox1.Controls
                .OfType<Button>()
                .OrderBy(b => b.Top)
                .ThenBy(b => b.Left)
                .Take(9)
                .ToList();

            if (gbButtons.Count == 9)
            {
                board = gbButtons.ToArray();
                return;
            }

            for (int i = 0; i < 9; i++) board[i] = null;

            MessageBox.Show(
                "ERROR: Could not map the 9 grid buttons.\n\nMake sure your 9 tiles are WinForms Buttons inside groupBox1.",
                "Board Mapping Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void ResetBoardMappingToDefaultIfPossible()
        {
            Button FindBtn(string name)
            {
                var found = Controls.Find(name, true);
                return (found != null && found.Length > 0) ? found[0] as Button : null;
            }

            Button[] byName =
            {
                FindBtn("btn1"), FindBtn("btn2"), FindBtn("btn3"),
                FindBtn("btn4"), FindBtn("btn5"), FindBtn("btn6"),
                FindBtn("btn7"), FindBtn("btn8"), FindBtn("btn9")
            };

            if (byName.All(b => b != null))
                board = byName;
        }

        // ===================== TIMER =====================
        private void AlienMoveTimer_Tick(object sender, EventArgs e)
        {
            alienMoveTimer.Stop();

            if (matchEnded || transitionLock) return;
            if (currentTurn != Turn.Alien) return;

            AlienTurnImmediate();
        }

        private void ScheduleAlienTurn()
        {
            if (matchEnded || transitionLock) return;

            alienMoveTimer.Stop();
            alienMoveTimer.Start();
        }

        // ===================== UI THEME =====================
        private void ApplyHudTheme()
        {
            groupBox1.BackColor = Hud.Panel;
            groupBox1.Text = "";
            groupBox1.ForeColor = groupBox1.BackColor;

            if (label2 != null)
            {
                if (label2.Text != "") label2.Text = "";
                label2.ForeColor = Hud.Neon;
            }

            if (label1 != null) label1.Visible = false;
            if (lblPlayer != null) lblPlayer.Visible = false;
            if (label3 != null) label3.Visible = false;
            if (lblWinner != null) lblWinner.Visible = false;

            groupBox1.BackColor = Hud.Panel;
            groupBox1.ForeColor = Hud.Text;

            foreach (Control c in groupBox1.Controls)
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 2;
                    b.FlatAppearance.BorderColor = Hud.NeonDim;
                    b.BackColor = Hud.Cell;
                    b.ForeColor = Hud.Text;
                }
            }

            if (lblPowerups != null)
            {
                lblPowerups.ForeColor = Hud.Muted;
                lblPowerups.BackColor = Color.Transparent;
                lblPowerups.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            if (lblAlienAbility != null)
            {
                lblAlienAbility.BackColor = Color.Transparent;
                lblAlienAbility.ForeColor = Hud.Text;
                lblAlienAbility.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }

            if (lblAlienAbilityDesc != null)
            {
                lblAlienAbilityDesc.BackColor = Color.Transparent;
                lblAlienAbilityDesc.ForeColor = Hud.Muted;
                lblAlienAbilityDesc.Font = new Font("Segoe UI", 9.0F, FontStyle.Regular);
            }

            SetupPowerupButtonStyle(btnPUHeal);
            SetupPowerupButtonStyle(btnPUDisrupt);
            SetupPowerupButtonStyle(btnPUScan);
        }

        private void SetupPowerupButtonStyle(Button b)
        {
            if (b == null) return;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = Hud.NeonDim;
            b.BackColor = Hud.Panel;
            b.ForeColor = Hud.Text;
        }

        // ===================== HUD CREATION =====================
        private void CreateCampaignHud()
        {
            hudRound = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Neon,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Text = "ROUND 1"
            };

            hudDamage = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = "DAMAGE THIS ROUND: 5"
            };

            hudScore = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = "MATCH WINS: 0"
            };

            hudPlayerHpText = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = "PLAYER HP: 100"
            };

            playerHpOuter = new Panel
            {
                BackColor = Hud.Panel,
                Size = new Size(180, 18)
            };
            playerHpOuter.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Hud.Neon, 2))
                    e.Graphics.DrawRectangle(p, 1, 1, playerHpOuter.Width - 3, playerHpOuter.Height - 3);
            };

            playerHpFill = new Panel
            {
                BackColor = Hud.Neon,
                Location = new Point(2, 2),
                Size = new Size(playerHpOuter.Width - 4, playerHpOuter.Height - 4)
            };
            playerHpOuter.Controls.Add(playerHpFill);

            hudEnergy = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Muted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "ENERGY: 7/10"
            };

            hudAlienHpText = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Text = "ALIEN HP: 100"
            };

            alienHpOuter = new Panel
            {
                BackColor = Hud.Panel,
                Size = new Size(180, 18)
            };
            alienHpOuter.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Hud.Neon, 2))
                    e.Graphics.DrawRectangle(p, 1, 1, alienHpOuter.Width - 3, alienHpOuter.Height - 3);
            };

            alienHpFill = new Panel
            {
                BackColor = Hud.Neon,
                Location = new Point(2, 2),
                Size = new Size(alienHpOuter.Width - 4, alienHpOuter.Height - 4)
            };
            alienHpOuter.Controls.Add(alienHpFill);

            Controls.Add(hudRound);
            Controls.Add(hudDamage);
            Controls.Add(hudScore);
            Controls.Add(hudPlayerHpText);
            Controls.Add(playerHpOuter);
            Controls.Add(hudEnergy);
            Controls.Add(hudAlienHpText);
            Controls.Add(alienHpOuter);

            UpdateCampaignHud();
        }

        private void CreateCombatHud()
        {
            hudTurn = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = "TURN: PLAYER"
            };

            hudLogTitle = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Hud.Muted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "COMBAT LOG"
            };

            hudLogBody = new Label
            {
                AutoSize = false,
                BackColor = Hud.Panel,
                ForeColor = Hud.Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Text = "",
                BorderStyle = BorderStyle.FixedSingle
            };

            Controls.Add(hudTurn);
            Controls.Add(hudLogTitle);
            Controls.Add(hudLogBody);
        }

        // ===================== RESPONSIVE LAYOUT =====================
        private void LayoutAll()
        {
            LayoutTopHud();
            LayoutSidesHud();
            LayoutBoard();
            LayoutBottom();
        }

        private void LayoutTopHud()
        {
            int centerX = ClientSize.Width / 2;

            hudRound.Location = new Point(centerX - (hudRound.Width / 2), TopHudY);
            hudDamage.Location = new Point(centerX - (hudDamage.Width / 2), hudRound.Bottom + 2);

            if (hudScore != null)
                hudScore.Location = new Point(centerX - (hudScore.Width / 2), hudDamage.Bottom + 2);

            if (hudTurn != null)
                hudTurn.Location = new Point(centerX - (hudTurn.Width / 2), (hudScore != null ? hudScore.Bottom : hudDamage.Bottom) + 4);

            boardTopY = (hudTurn != null ? hudTurn.Bottom : (hudScore != null ? hudScore.Bottom : hudDamage.Bottom)) + 24;
        }

        private void LayoutSidesHud()
        {
            int leftX = SideMargin;
            int topY = TopHudY + 60;

            hudPlayerHpText.Location = new Point(leftX, topY);
            playerHpOuter.Location = new Point(leftX, hudPlayerHpText.Bottom + TopHudGap);

            if (hudEnergy != null)
                hudEnergy.Location = new Point(leftX, playerHpOuter.Bottom + 10);

            if (lblPowerups != null)
            {
                int yBase = (hudEnergy != null) ? hudEnergy.Bottom + 10 : playerHpOuter.Bottom + 14;
                lblPowerups.Location = new Point(leftX, yBase);
            }

            if (btnPUHeal != null && btnPUDisrupt != null && btnPUScan != null && lblPowerups != null)
            {
                int y = lblPowerups.Bottom + 10;

                btnPUHeal.Location = new Point(leftX, y);
                btnPUDisrupt.Location = new Point(leftX, btnPUHeal.Bottom + PowerupVGap);
                btnPUScan.Location = new Point(leftX, btnPUDisrupt.Bottom + PowerupVGap);
            }

            if (hudLogTitle != null && hudLogBody != null && btnPUScan != null)
            {
                int logY = btnPUScan.Bottom + 18;
                hudLogTitle.Location = new Point(leftX, logY);

                int logW = 260;
                int logH = 120;

                hudLogBody.Location = new Point(leftX, hudLogTitle.Bottom + 6);
                hudLogBody.Size = new Size(logW, logH);
            }

            // ===== Right side =====
            int rightX = ClientSize.Width - SideMargin - alienHpOuter.Width;

            hudAlienHpText.Location = new Point(rightX, topY);
            alienHpOuter.Location = new Point(rightX, hudAlienHpText.Bottom + TopHudGap);

            // ===== Minimal spacing fix: give ability labels a wider lane so text doesn't clip =====
            int rightLabelW = 320;
            int rightLabelX = ClientSize.Width - SideMargin - rightLabelW;

            if (lblAlienAbility != null)
            {
                lblAlienAbility.Location = new Point(rightLabelX, alienHpOuter.Bottom + 14);
                lblAlienAbility.MaximumSize = new Size(rightLabelW, 0);
                lblAlienAbility.AutoSize = true;
            }

            if (lblAlienAbilityDesc != null && lblAlienAbility != null)
            {
                lblAlienAbilityDesc.Location = new Point(rightLabelX, lblAlienAbility.Bottom + 6);
                lblAlienAbilityDesc.MaximumSize = new Size(rightLabelW, 0);
                lblAlienAbilityDesc.AutoSize = true;
            }
            // ===== Leaderboard under Alien Ability (layout only) =====
            if (dgvTicTacToeLeaderboard != null)
            {
                int spacing = 40; // was 14 (push it down)



                int anchorY =
                    (lblAlienAbilityDesc != null && lblAlienAbilityDesc.Visible)
                        ? lblAlienAbilityDesc.Bottom
                        : (lblAlienAbility != null && lblAlienAbility.Visible)
                            ? lblAlienAbility.Bottom
                            : alienHpOuter.Bottom;

                int x = rightLabelX;     // uses your existing "right lane"
                int y = anchorY + spacing;
                int w = rightLabelW;

                // Height: fit on screen with bottom margin, clamp to a clean range
                int h = ClientSize.Height - y - BottomMargin - 120;
                if (h < 180) h = 180;
                if (h > 360) h = 360;

                dgvTicTacToeLeaderboard.Location = new Point(x, y);
                dgvTicTacToeLeaderboard.Size = new Size(w, h);
                dgvTicTacToeLeaderboard.BringToFront();
            }

        }

        private void LayoutBoard()
        {
            int bottomButtonsH = 0;
            if (btnResetGame != null) bottomButtonsH = Math.Max(bottomButtonsH, btnResetGame.Height);
            if (btnRestartMatch != null) bottomButtonsH = Math.Max(bottomButtonsH, btnRestartMatch.Height);

            int availableH = ClientSize.Height - boardTopY - bottomButtonsH - 2 * BottomMargin;
            int availableW = ClientSize.Width - 2 * SideMargin;

            int boardSize = (int)Math.Min(availableH * 0.90, availableW * 0.50);
            if (boardSize < 420) boardSize = 420;
            if (boardSize > 780) boardSize = 780;

            groupBox1.Size = new Size(boardSize, boardSize);
            int centerX = ClientSize.Width / 2;
            groupBox1.Location = new Point(centerX - (groupBox1.Width / 2), boardTopY);

            ArrangeBoardButtons();
            groupBox1.Invalidate();
        }

        private void ArrangeBoardButtons()
        {
            if (board == null || board.Length != 9 || board.Any(b => b == null))
                return;

            int clientW = groupBox1.ClientSize.Width;
            int clientH = groupBox1.ClientSize.Height;
            int side = Math.Min(clientW, clientH);

            int pad = Math.Max(18, (int)(side * 0.08));
            int gap = Math.Max(16, (int)(side * 0.06));

            int cell = (side - (2 * pad) - (2 * gap)) / 3;
            if (cell < 70) cell = 70;

            int total = (cell * 3) + (gap * 2);

            int startX = (clientW - total) / 2;
            int startY = (clientH - total) / 2;

            for (int i = 0; i < 9; i++)
            {
                int r = i / 3;
                int c = i % 3;

                int x = startX + c * (cell + gap);
                int y = startY + r * (cell + gap);

                Button b = board[i];
                b.Location = new Point(x, y);
                b.Size = new Size(cell, cell);
                b.ImageAlign = ContentAlignment.MiddleCenter;
            }
        }

        private void LayoutBottom()
        {
            if (btnResetGame == null && btnRestartMatch == null) return;

            int centerX = ClientSize.Width / 2;
            int y = ClientSize.Height - BottomMargin;

            int gap = 16;

            int w1 = btnRestartMatch != null ? btnRestartMatch.Width : 0;
            int w2 = btnResetGame != null ? btnResetGame.Width : 0;

            int totalW = 0;
            if (btnRestartMatch != null) totalW += w1;
            if (btnResetGame != null) totalW += w2;
            if (btnRestartMatch != null && btnResetGame != null) totalW += gap;

            int startX = centerX - (totalW / 2);

            if (btnRestartMatch != null)
            {
                btnRestartMatch.Location = new Point(startX, y - btnRestartMatch.Height);
                startX += w1 + gap;
            }

            if (btnResetGame != null)
            {
                btnResetGame.Location = new Point(startX, y - btnResetGame.Height);
            }
        }

        // ===================== HUD UPDATE =====================
        private void UpdateCampaignHud()
        {
            if (hudRound == null) return;

            hudRound.Text = "ROUND " + round;
            hudDamage.Text = "DAMAGE THIS ROUND: " + DamageThisRound;

            if (hudScore != null)
                hudScore.Text = "MATCH WINS: " + playerMatchWins;

            hudPlayerHpText.Text = "PLAYER HP: " + playerHP;
            hudAlienHpText.Text = "ALIEN HP: " + alienHP;

            if (hudEnergy != null)
                hudEnergy.Text = "ENERGY: " + playerEnergy + "/" + MaxEnergy;

            UpdateHpBar(playerHpFill, playerHpOuter, playerHP);
            UpdateHpBar(alienHpFill, alienHpOuter, alienHP);

            // Part 5: show personality + ability name (match-scoped personality)
            if (lblAlienAbility != null)
                lblAlienAbility.Text = "ALIEN [" + currentPersonality.ToString().ToUpper() + "] ABILITY: " + PersonalityAbilityToText(currentPersonalityAbilityThisRound);

            // ===== Pool label removed (as requested) =====
            if (lblAlienAbilityDesc != null)
                lblAlienAbilityDesc.Text = GetAlienAbilityDescription(currentAlienAbility);

            if (hudTurn != null)
            {
                hudTurn.Text = (currentTurn == Turn.Player) ? "TURN: PLAYER" : "TURN: ALIEN";
                hudTurn.ForeColor = (currentTurn == Turn.Player) ? Hud.Neon : Hud.Alert;
            }

            StylePowerupButtons();
            LayoutAll();
        }

        private void UpdateHpBar(Panel fill, Panel outer, int hp)
        {
            if (hp < 0) hp = 0;
            if (hp > MaxHP) hp = MaxHP;

            int usableWidth = outer.Width - 4;
            int w = (int)Math.Round(usableWidth * (hp / (double)MaxHP));

            fill.Size = new Size(w, outer.Height - 4);
            fill.Location = new Point(2, 2);

            fill.BackColor = (hp <= 25) ? Hud.Alert : Hud.Neon;
        }

        private string AbilityToText(AlienAbility a)
        {
            switch (a)
            {
                case AlienAbility.EMP: return "EMP";
                case AlienAbility.Shield: return "SHIELD";
                case AlienAbility.Overcharge: return "OVERCHARGE";
                case AlienAbility.Regenerate: return "REGENERATE";
                case AlienAbility.Jam: return "JAM";
                default: return "UNKNOWN";
            }
        }

        private string GetAlienAbilityDescription(AlienAbility a)
        {
            switch (a)
            {
                case AlienAbility.EMP:
                    return "EMP: May disable 1 random empty tile until you make a move.";
                case AlienAbility.Shield:
                    return "SHIELD: If you win this round, the alien blocks the round damage once.";
                case AlienAbility.Overcharge:
                    return "OVERCHARGE: If the alien wins this round, it deals +" + OverchargeBonus + " bonus damage.";
                case AlienAbility.Regenerate:
                    return "REGENERATE: At round start, the alien heals +" + RegenerateHeal + " HP (max 100).";
                case AlienAbility.Jam:
                    return "JAM: Your powerups are disabled for this round.";
                default:
                    return "";
            }
        }

        // ===================== TOOLTIP =====================
        private void PowerupTip_Popup(object sender, PopupEventArgs e)
        {
            string text = powerupTip.GetToolTip(e.AssociatedControl) ?? "";
            if (string.IsNullOrWhiteSpace(text)) text = " ";

            using (Font f = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            {
                Size textSize = TextRenderer.MeasureText(text, f, new Size(340, 0), TextFormatFlags.WordBreak);
                e.ToolTipSize = new Size(textSize.Width + TipPadX * 2, textSize.Height + TipPadY * 2);
            }
        }

        private void PowerupTip_Draw(object sender, DrawToolTipEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle r = e.Bounds;
            using (SolidBrush bg = new SolidBrush(Hud.Panel))
                e.Graphics.FillRectangle(bg, r);

            using (Pen border = new Pen(Hud.NeonDim, 2))
                e.Graphics.DrawRectangle(border, r.X + 1, r.Y + 1, r.Width - 3, r.Height - 3);

            Rectangle textRect = new Rectangle(r.X + TipPadX, r.Y + TipPadY, r.Width - TipPadX * 2, r.Height - TipPadY * 2);
            TextRenderer.DrawText(
                e.Graphics,
                e.ToolTipText,
                new Font("Segoe UI", 9.5F, FontStyle.Regular),
                textRect,
                Hud.Text,
                TextFormatFlags.WordBreak
            );
        }

        private void SetPowerupTip(Control c, string text)
        {
            if (powerupTip == null || c == null) return;
            powerupTip.SetToolTip(c, text ?? "");
        }

        private void StylePowerupButtons()
        {
            if (btnPUHeal == null || btnPUDisrupt == null || btnPUScan == null) return;

            bool jammed = powerupsJammedThisRound;
            bool hardLocked = powerupsLockedThisRound;

            bool hasBaitEnergy = (playerEnergy >= CostBait);
            bool hasLockEnergy = (playerEnergy >= CostLockdown);
            bool hasRewindEnergy = (playerEnergy >= CostRewind);

            bool baitEnabled = !matchEnded && !transitionLock && !jammed && !hardLocked && !baitUsedThisRound && hasBaitEnergy;
            btnPUHeal.Enabled = baitEnabled;

            SetPowerupTip(btnPUHeal,
                !hasBaitEnergy ? "LOCKED — Not enough ENERGY (" + CostBait + " required).\n\nBAIT: Arm 1 empty tile. If alien plays it next, its move is cancelled (once per round)." :
                jammed ? "LOCKED — JAMMED.\n\nBAIT: Arm 1 empty tile. If alien plays it next, its move is cancelled (once per round)." :
                hardLocked ? "LOCKED — Powerups disabled this round (REWIND penalty).\n\nBAIT: Arm 1 empty tile (once per round)." :
                baitUsedThisRound ? "LOCKED — Used this round.\n\nBAIT: Arm 1 empty tile (once per round)." :
                "BAIT (ENERGY " + CostBait + "): Click, then select 1 EMPTY tile. If alien plays it next, its move is cancelled."
            );

            bool lockdownEnabled = !matchEnded && !transitionLock && !jammed && !hardLocked && !lockdownUsedThisRound && hasLockEnergy;
            btnPUDisrupt.Enabled = lockdownEnabled;

            SetPowerupTip(btnPUDisrupt,
                !hasLockEnergy ? "LOCKED — Not enough ENERGY (" + CostLockdown + " required).\n\nLOCKDOWN: Lock 1 empty tile for " + LockdownDurationTurns + " turns (once per round)." :
                jammed ? "LOCKED — JAMMED.\n\nLOCKDOWN: Lock 1 empty tile for " + LockdownDurationTurns + " turns (once per round)." :
                hardLocked ? "LOCKED — Powerups disabled this round (REWIND penalty).\n\nLOCKDOWN: Lock 1 empty tile for " + LockdownDurationTurns + " turns (once per round)." :
                lockdownUsedThisRound ? "LOCKED — Used this round.\n\nLOCKDOWN: Lock 1 empty tile for " + LockdownDurationTurns + " turns (once per round)." :
                "LOCKDOWN (ENERGY " + CostLockdown + "): Click, then select 1 EMPTY tile to lock for " + LockdownDurationTurns + " turns."
            );

            bool canRewindThisMoment = (lastAlienMoveIndex != -1 && !lastAlienMoveEndedRound);
            bool rewindEnabled = !matchEnded && !transitionLock && !jammed && !hardLocked && !rewindUsedThisMatch && canRewindThisMoment && hasRewindEnergy;
            btnPUScan.Enabled = rewindEnabled;

            SetPowerupTip(btnPUScan,
                !hasRewindEnergy ? "LOCKED — Not enough ENERGY (" + CostRewind + " required).\n\nREWIND: Undo alien last move (once per match). Locks powerups for the round." :
                jammed ? "LOCKED — JAMMED.\n\nREWIND: Undo alien last move (once per match). Locks powerups for the round." :
                hardLocked ? "LOCKED — Powerups disabled this round (REWIND penalty)." :
                rewindUsedThisMatch ? "LOCKED — Used this match.\n\nREWIND: Undo alien last move (once per match)." :
                (!canRewindThisMoment ? "LOCKED — No valid alien move to rewind.\n\nREWIND: Undo alien last move (once per match)." :
                "REWIND (ENERGY " + CostRewind + "): Undo alien last move (once per match). Locks powerups for the rest of this round.")
            );

            if (jammed || hardLocked)
            {
                btnPUHeal.FlatAppearance.BorderColor = Hud.Alert;
                btnPUDisrupt.FlatAppearance.BorderColor = Hud.Alert;
                btnPUScan.FlatAppearance.BorderColor = Hud.Alert;
            }
            else
            {
                btnPUHeal.FlatAppearance.BorderColor = Hud.NeonDim;
                btnPUDisrupt.FlatAppearance.BorderColor = Hud.NeonDim;
                btnPUScan.FlatAppearance.BorderColor = Hud.NeonDim;
            }
        }

        // ===================== ROUND / BOARD FLOW =====================
        private void StartNewRound(bool initial = false)
        {
            alienMoveTimer?.Stop();

            transitionLock = false;
            matchEnded = false;

            shieldAvailableThisRound = false;
            empBlockedThisRound = false;
            powerupsJammedThisRound = false;

            baitUsedThisRound = false;
            baitArmedThisRound = false;
            baitIndex = -1;

            lockdownUsedThisRound = false;
            powerupsLockedThisRound = false;

            CancelPowerupSelectionMode();

            lastAlienMoveIndex = -1;
            lastAlienMoveEndedRound = false;
            empCreatedThisAlienTurn = false;
            empCreatedIndex = -1;
            empWasActiveBeforeAlienTurn = false;
            empIndexBeforeAlienTurn = -1;

            ClearLockdownVisualOnly();
            lockdownTurnsRemaining = 0;
            lockdownIndex = -1;

            ApplyEnergyGainAndDrainModifier();

            AssignAlienAbilityForRound();
            ApplyAlienAbilityRoundStartEffects();

            ResetBoardOnly();

            UpdateCampaignHud();
            SetStartingTurn();
            UpdateCampaignHud();

            LogEvent("ROUND " + round + " started. Ability: " + PersonalityAbilityToText(currentPersonalityAbilityThisRound) + ".");
        }

        private void ApplyEnergyGainAndDrainModifier()
        {
            drainActiveThisRound = false;

            if (totalRoundsCompleted > 0 && (totalRoundsCompleted % EnergyGainEveryNRounds == 0))
            {
                int before = playerEnergy;
                playerEnergy = Math.Min(MaxEnergy, playerEnergy + 1);
                if (playerEnergy > before)
                    LogEvent("ENERGY: +" + (playerEnergy - before) + " (every " + EnergyGainEveryNRounds + " rounds).");
            }

            if (rnd.Next(100) < DrainChancePct)
            {
                drainActiveThisRound = true;

                int before = playerEnergy;
                playerEnergy = Math.Max(0, playerEnergy - DrainAmount);

                LogEvent("ALIEN DRAIN: -" + (before - playerEnergy) + " ENERGY.");
            }
        }

        // Part 4: Roll from current match personality pool ONLY
        private void AssignAlienAbilityForRound()
        {
            EnsurePersonalityPoolsInitialized();

            AlienAbility[] fallback =
            {
                AlienAbility.EMP,
                AlienAbility.Shield,
                AlienAbility.Overcharge,
                AlienAbility.Regenerate,
                AlienAbility.Jam
            };

            if (currentPersonalityPool != null && currentPersonalityPool.Length > 0)
            {
                currentPersonalityAbilityThisRound = currentPersonalityPool[rnd.Next(currentPersonalityPool.Length)];

                if (personalityAbilityToMechanic != null &&
                    personalityAbilityToMechanic.TryGetValue(currentPersonalityAbilityThisRound, out var mech))
                {
                    currentAlienAbility = mech;
                }
                else
                {
                    currentAlienAbility = fallback[rnd.Next(fallback.Length)];
                }
            }
            else
            {
                currentPersonalityAbilityThisRound = PersonalityAbility.EMP_BREACH;
                currentAlienAbility = fallback[rnd.Next(fallback.Length)];
            }

            shieldAvailableThisRound = (currentAlienAbility == AlienAbility.Shield);
            powerupsJammedThisRound = (currentAlienAbility == AlienAbility.Jam);

            if (!abilityCounts.ContainsKey(currentAlienAbility))
                abilityCounts[currentAlienAbility] = 0;
            abilityCounts[currentAlienAbility]++;
        }

        private void ApplyAlienAbilityRoundStartEffects()
        {
            if (currentAlienAbility == AlienAbility.Regenerate)
            {
                alienHP += RegenerateHeal;
                if (alienHP > MaxHP) alienHP = MaxHP;

                FlashControl(alienHpOuter, pulses: 2, intervalMs: 80, flashColor: Color.FromArgb(0, 220, 120));
                LogEvent("ALIEN REGENERATE: +" + RegenerateHeal + " HP.");
            }

            if (currentAlienAbility == AlienAbility.Jam)
            {
                LogEvent("ALIEN JAM: Powerups disabled this round.");
            }
        }

        private void ResetBoardOnly()
        {
            alienMoveTimer?.Stop();

            transitionLock = false;
            matchEnded = false;

            ClearEMP();

            if (board != null && board.Length == 9)
            {
                foreach (Button b in board)
                {
                    if (b == null) continue;
                    b.Tag = "?";
                    RefreshTileImage(b);
                    b.Enabled = true;
                    b.BackColor = Hud.Cell;
                    b.FlatAppearance.BorderColor = Hud.NeonDim;
                    b.FlatAppearance.BorderSize = 2;
                }
            }

            ArrangeBoardButtons();
        }

        private void SetStartingTurn()
        {
            currentTurn = playerStartsNextMatch ? Turn.Player : Turn.Alien;

            if (currentTurn == Turn.Alien)
                ScheduleAlienTurn();
        }

        // ===================== GRID CLICK =====================
        private void btnClick(object sender, EventArgs e)
        {
            if (matchEnded || transitionLock) return;
            if (alienMoveTimer != null && alienMoveTimer.Enabled) return;

            Button btn = (Button)sender;

            if (powerupMode != PowerupMode.None)
            {
                HandlePowerupTileSelection(btn);
                return;
            }

            if (!ApplyMove(btn)) return;

            UpdateCampaignHud();

            if (currentTurn == Turn.Alien && !matchEnded)
                ScheduleAlienTurn();
        }

        private bool ApplyMove(Button btn)
        {
            if (!btn.Enabled) return false;
            if (btn.Tag == null || btn.Tag.ToString() != "?") return false;

            int idx = IndexOfButton(btn);

            btn.Tag = (currentTurn == Turn.Player) ? "X" : "O";
            RefreshTileImage(btn);

            if (currentTurn == Turn.Player && baitArmedThisRound && idx == baitIndex)
            {
                ClearBaitVisualAndState();
                LogEvent("BAIT cleared (you played the baited tile).");
            }

            if (currentTurn == Turn.Player && empActive)
            {
                ClearEMP();
                LogEvent("EMP cleared (player made a move).");
            }

            AdvanceLockdownTimerAfterSuccessfulMove();

            if (CheckWin(out int[] winLine))
            {
                if (currentTurn == Turn.Alien)
                    lastAlienMoveEndedRound = true;

                transitionLock = true;
                matchEnded = true;
                alienMoveTimer?.Stop();
                CancelPowerupSelectionMode();

                HighlightWinLine(winLine, 300, () =>
                {
                    EndRoundImmediate(currentTurn);
                });

                return true;
            }

            if (GetValidMoves().Count == 0)
            {
                if (currentTurn == Turn.Alien)
                    lastAlienMoveEndedRound = true;

                EndRoundImmediate(null);
                return true;
            }

            currentTurn = (currentTurn == Turn.Player) ? Turn.Alien : Turn.Player;
            return true;
        }

        // ===================== ALIEN TURN =====================
        private void AlienTurnImmediate()
        {
            if (matchEnded || transitionLock) return;
            if (currentTurn != Turn.Alien) return;

            empWasActiveBeforeAlienTurn = empActive;
            empIndexBeforeAlienTurn = (empActive && empTile != null) ? IndexOfButton(empTile) : -1;

            empCreatedThisAlienTurn = false;
            empCreatedIndex = -1;

            if (currentAlienAbility == AlienAbility.EMP && !empBlockedThisRound)
            {
                bool before = empActive;
                bool created = TryEMP();
                if (!before && created && empActive && empTile != null)
                {
                    empCreatedThisAlienTurn = true;
                    empCreatedIndex = IndexOfButton(empTile);

                    StaticFlickerTile(empTile, flashes: 3, intervalMs: 55);
                    LogEvent("ALIEN EMP: Disabled tile " + (empCreatedIndex + 1) + ".");
                }
            }

            Button move = GetAlienMove();
            if (move == null)
            {
                UpdateCampaignHud();
                return;
            }

            int moveIdx = IndexOfButton(move);

            if (baitArmedThisRound && moveIdx == baitIndex && move.Enabled && move.Tag != null && move.Tag.ToString() == "?")
            {
                move.FlatAppearance.BorderColor = Hud.Alert;
                move.BackColor = Hud.Panel;

                ClearBaitVisualAndState();
                LogEvent("BAIT TRIGGERED: Alien move cancelled on tile " + (moveIdx + 1) + ".");

                currentTurn = Turn.Player;
                UpdateCampaignHud();
                return;
            }

            lastAlienMoveIndex = moveIdx;
            lastAlienMoveEndedRound = false;

            ApplyMove(move);

            if (move.Tag != null && move.Tag.ToString() == "O")
                LogEvent("ALIEN played tile " + (moveIdx + 1) + ".");

            UpdateCampaignHud();
        }

        private Button GetAlienMove()
        {
            var valid = GetValidMoves();
            if (valid.Count == 0) return null;

            int smartChance = AiSmartBasePct + (round - 1) * AiSmartPerRoundPct;
            if (smartChance > AiSmartMaxPct) smartChance = AiSmartMaxPct;

            bool playSmart = (rnd.Next(100) < smartChance);

            if (playSmart)
            {
                Button win = FindCritical("O");
                if (win != null) return win;

                Button block = FindCritical("X");
                if (block != null) return block;

                Button center = (board != null && board.Length == 9) ? board[4] : null;
                if (center != null && center.Enabled && center.Tag != null && center.Tag.ToString() == "?")
                    return center;

                int[] corners = { 0, 2, 6, 8 };
                var cornerMoves = corners
                    .Select(i => board[i])
                    .Where(b => b != null && b.Enabled && b.Tag != null && b.Tag.ToString() == "?")
                    .ToList();

                if (cornerMoves.Count > 0)
                    return cornerMoves[rnd.Next(cornerMoves.Count)];
            }

            return valid[rnd.Next(valid.Count)];
        }

        // ===================== EMP =====================
        private bool TryEMP()
        {
            if (empActive) return false;

            var valid = GetValidMoves();
            if (valid.Count < 2) return false;

            int chance = EmpBaseChancePct + (round - 1) * EmpChancePerRoundPct;
            if (chance > EmpMaxChancePct) chance = EmpMaxChancePct;

            if (rnd.Next(100) < chance)
            {
                empTile = valid[rnd.Next(valid.Count)];
                empTile.Enabled = false;
                empTile.BackColor = Hud.Disabled;
                empTile.FlatAppearance.BorderColor = Hud.Alert;
                empActive = true;
                return true;
            }

            return false;
        }

        private void ClearEMP()
        {
            if (!empActive || empTile == null) return;

            if (empTile.Tag != null && empTile.Tag.ToString() == "?")
            {
                int idx = IndexOfButton(empTile);
                if (idx != lockdownIndex)
                {
                    empTile.Enabled = true;
                    empTile.BackColor = Hud.Cell;
                    empTile.FlatAppearance.BorderColor = Hud.NeonDim;
                }
            }

            empTile = null;
            empActive = false;
        }

        // ===================== BAIT HELPERS =====================
        private void ClearBaitVisualAndState()
        {
            int oldIndex = baitIndex;

            baitArmedThisRound = false;
            baitIndex = -1;

            if (oldIndex >= 0 && oldIndex <= 8 && board != null && board.Length == 9)
            {
                Button b = board[oldIndex];
                if (b != null)
                {
                    PulseTile(b, pulses: 3, intervalMs: 70);

                    if (IndexOfButton(b) == lockdownIndex)
                    {
                        b.BackColor = Hud.Disabled;
                        b.FlatAppearance.BorderColor = Hud.Alert;
                    }
                    else if (empActive && empTile == b)
                    {
                        b.BackColor = Hud.Disabled;
                        b.FlatAppearance.BorderColor = Hud.Alert;
                    }
                    else
                    {
                        b.BackColor = Hud.Cell;
                        b.FlatAppearance.BorderColor = Hud.NeonDim;
                    }

                    if (b.Tag != null && b.Tag.ToString() == "?")
                        RefreshTileImage(b);
                }
            }
        }

        // ===================== HELPERS =====================
        private List<Button> GetValidMoves()
        {
            List<Button> list = new List<Button>();
            if (board == null) return list;

            foreach (Button b in board)
            {
                if (b != null && b.Enabled && b.Tag != null && b.Tag.ToString() == "?")
                    list.Add(b);
            }
            return list;
        }

        private void FlashControl(Control c, int pulses, int intervalMs, Color flashColor)
        {
            if (c == null) return;

            Color original = c.BackColor;
            int ticks = 0;
            int maxTicks = pulses * 2;

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = intervalMs;

            timer.Tick += (s, e) =>
            {
                c.BackColor = (ticks % 2 == 0) ? flashColor : original;
                ticks++;

                if (ticks >= maxTicks)
                {
                    timer.Stop();
                    timer.Dispose();
                    c.BackColor = original;
                }
            };

            timer.Start();
        }

        private void PulseTile(
            Button tile,
            int pulses = 2,
            int intervalMs = 80,
            Color? flashBack = null,
            Color? flashBorder = null)
        {
            if (tile == null) return;

            Color originalBack = tile.BackColor;
            Color originalBorder = tile.FlatAppearance.BorderColor;

            Color backFlash = flashBack ?? Hud.Neon;
            Color borderFlash = flashBorder ?? Hud.Alert;

            int ticks = 0;
            int maxTicks = pulses * 2;

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = intervalMs;

            timer.Tick += (s, e) =>
            {
                bool on = (ticks % 2 == 0);

                if (on)
                {
                    tile.BackColor = backFlash;
                    tile.FlatAppearance.BorderColor = borderFlash;
                }
                else
                {
                    tile.BackColor = originalBack;
                    tile.FlatAppearance.BorderColor = originalBorder;
                }

                ticks++;

                if (ticks >= maxTicks)
                {
                    timer.Stop();
                    timer.Dispose();

                    tile.BackColor = originalBack;
                    tile.FlatAppearance.BorderColor = originalBorder;
                }
            };

            timer.Start();
        }

        private void StaticFlickerTile(Button tile, int flashes = 3, int intervalMs = 55)
        {
            if (tile == null) return;

            Color originalBack = tile.BackColor;
            Color originalBorder = tile.FlatAppearance.BorderColor;

            int ticks = 0;
            int maxTicks = flashes * 2;

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = intervalMs;

            timer.Tick += (s, e) =>
            {
                bool on = (ticks % 2 == 0);

                if (on)
                {
                    tile.BackColor = Hud.Panel;
                    tile.FlatAppearance.BorderColor = Hud.Neon;
                }
                else
                {
                    tile.BackColor = originalBack;
                    tile.FlatAppearance.BorderColor = originalBorder;
                }

                ticks++;

                if (ticks >= maxTicks)
                {
                    timer.Stop();
                    timer.Dispose();

                    tile.BackColor = originalBack;
                    tile.FlatAppearance.BorderColor = originalBorder;
                }
            };

            timer.Start();
        }

        private void HighlightWinLine(int[] line, int durationMs, Action after)
        {
            if (line == null || line.Length != 3 || board == null) { after?.Invoke(); return; }

            var tiles = line
                .Where(i => i >= 0 && i < 9)
                .Select(i => board[i])
                .Where(b => b != null)
                .ToArray();

            if (tiles.Length != 3) { after?.Invoke(); return; }

            var origBack = tiles.Select(t => t.BackColor).ToArray();
            var origBorder = tiles.Select(t => t.FlatAppearance.BorderColor).ToArray();
            var origBorderSize = tiles.Select(t => t.FlatAppearance.BorderSize).ToArray();

            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].BackColor = Hud.Win;
                tiles[i].FlatAppearance.BorderColor = Hud.Neon;
                tiles[i].FlatAppearance.BorderSize = Math.Max(4, origBorderSize[i]);
            }

            var tmr = new System.Windows.Forms.Timer();
            tmr.Interval = Math.Max(50, durationMs);
            tmr.Tick += (s, e) =>
            {
                tmr.Stop();
                tmr.Dispose();

                for (int i = 0; i < tiles.Length; i++)
                {
                    tiles[i].BackColor = origBack[i];
                    tiles[i].FlatAppearance.BorderColor = origBorder[i];
                    tiles[i].FlatAppearance.BorderSize = origBorderSize[i];
                }

                after?.Invoke();
            };
            tmr.Start();
        }

        private Button FindCritical(string symbol)
        {
            int[][] lines =
            {
                new[] { 0, 1, 2 },
                new[] { 3, 4, 5 },
                new[] { 6, 7, 8 },
                new[] { 0, 3, 6 },
                new[] { 1, 4, 7 },
                new[] { 2, 5, 8 },
                new[] { 0, 4, 8 },
                new[] { 2, 4, 6 }
            };

            foreach (var line in lines)
            {
                int count = 0;
                Button empty = null;

                for (int i = 0; i < 3; i++)
                {
                    Button b = board[line[i]];
                    if (b == null) continue;
                    if (!b.Enabled) continue;

                    if (b.Tag != null && b.Tag.ToString() == symbol) count++;
                    else if (b.Tag != null && b.Tag.ToString() == "?") empty = b;
                }

                if (count == 2 && empty != null)
                    return empty;
            }

            return null;
        }

        private bool CheckWin(out int[] winLine)
        {
            if (CheckLine(0, 1, 2, out winLine)) return true;
            if (CheckLine(3, 4, 5, out winLine)) return true;
            if (CheckLine(6, 7, 8, out winLine)) return true;
            if (CheckLine(0, 3, 6, out winLine)) return true;
            if (CheckLine(1, 4, 7, out winLine)) return true;
            if (CheckLine(2, 5, 8, out winLine)) return true;
            if (CheckLine(0, 4, 8, out winLine)) return true;
            if (CheckLine(2, 4, 6, out winLine)) return true;

            winLine = null;
            return false;
        }

        private bool CheckLine(int a, int b, int c, out int[] winLine)
        {
            winLine = null;
            if (board == null || board.Length != 9) return false;
            if (board[a] == null || board[b] == null || board[c] == null) return false;

            Button A = board[a];
            Button B = board[b];
            Button C = board[c];

            if (A.Tag != null && A.Tag.ToString() != "?" &&
                A.Tag == B.Tag &&
                B.Tag == C.Tag)
            {
                winLine = new[] { a, b, c };
                return true;
            }

            return false;
        }

        private int IndexOfButton(Button b)
        {
            if (board == null) return -1;
            for (int i = 0; i < 9; i++)
                if (board[i] == b) return i;
            return -1;
        }

        // ===================== LOCKDOWN TIMER =====================
        private void AdvanceLockdownTimerAfterSuccessfulMove()
        {
            if (lockdownTurnsRemaining <= 0 || lockdownIndex < 0 || lockdownIndex > 8) return;

            lockdownTurnsRemaining--;

            if (lockdownTurnsRemaining <= 0)
            {
                UnlockLockdownTile();
                LogEvent("LOCKDOWN ended.");
            }
        }

        private void UnlockLockdownTile()
        {
            if (board == null || lockdownIndex < 0 || lockdownIndex > 8) return;

            Button b = board[lockdownIndex];
            if (b != null && b.Tag != null && b.Tag.ToString() == "?")
                RefreshTileImage(b);

            if (!(empActive && empTile == b))
            {
                b.Enabled = true;
                b.BackColor = Hud.Cell;
                b.FlatAppearance.BorderColor = Hud.NeonDim;
            }

            lockdownIndex = -1;
            lockdownTurnsRemaining = 0;
        }

        private void ClearLockdownVisualOnly()
        {
            if (board == null || lockdownIndex < 0 || lockdownIndex > 8) return;
            Button b = board[lockdownIndex];
            if (b == null) return;

            b.BackColor = Hud.Cell;
            b.FlatAppearance.BorderColor = Hud.NeonDim;
        }

        // ===================== ROUND END =====================
        private void EndRoundImmediate(Turn? winner)
        {
            matchEnded = true;
            transitionLock = true;
            alienMoveTimer?.Stop();

            CancelPowerupSelectionMode();

            int baseDmg = DamageThisRound;
            int dmg = baseDmg;

            string resultText;
            int playerDamageTaken = 0;
            int alienDamageTaken = 0;

            string abilityNote = "";

            if (winner == Turn.Player)
            {
                if (currentAlienAbility == AlienAbility.Shield && shieldAvailableThisRound)
                {
                    dmg = 0;
                    abilityNote = " (ALIEN SHIELD blocked damage)";
                    shieldAvailableThisRound = false;
                    LogEvent("ALIEN SHIELD: Round damage blocked.");
                }

                alienHP -= dmg;
                if (alienHP < 0) alienHP = 0;
                alienDamageTaken = dmg;

                if (dmg > 0) FlashControl(alienHpOuter, pulses: 2, intervalMs: 80, flashColor: Hud.Alert);

                resultText = "PLAYER WINS";
            }
            else if (winner == Turn.Alien)
            {
                if (currentAlienAbility == AlienAbility.Overcharge)
                {
                    dmg += OverchargeBonus;
                    abilityNote = " (OVERCHARGE +" + OverchargeBonus + ")";
                    LogEvent("OVERCHARGE: +" + OverchargeBonus + " bonus damage.");
                }

                playerHP -= dmg;
                if (playerHP < 0) playerHP = 0;
                playerDamageTaken = dmg;

                if (dmg > 0) FlashControl(playerHpOuter, pulses: 2, intervalMs: 80, flashColor: Hud.Alert);

                resultText = "ALIEN WINS";
            }
            else
            {
                dmg = 0;
                resultText = "DRAW";
            }

            totalRoundsCompleted++;
            totalPlayerDamageTaken += playerDamageTaken;
            totalAlienDamageTaken += alienDamageTaken;

            LogEvent("ROUND " + round + " RESULT: " + resultText + " | Damage: " + dmg + abilityNote);

            round++;
            playerStartsNextMatch = !playerStartsNextMatch;

            UpdateCampaignHud();

            if (playerHP <= 0)
            {
                ShowMatchSummaryDialog(won: false);

                var result = HudMessageBox.Show(
     "YOU LOST THE MATCH.\n\nTry again?",
     "GAME OVER",
     HudMessageBoxButtons.YesNo,
     HudMessageBoxIcon.Warning,
     this,
     "TRY AGAIN",
     "GO BACK"
 );

                if (result == DialogResult.Yes)
                {
                    RestartMatchCore();
                    return;
                }

                Close();
                return;

            }

            if (alienHP <= 0)
            {
                playerMatchWins++;

                ShowMatchSummaryDialog(won: true);

                var result = HudMessageBox.Show(
     "YOU WON THE MATCH!\n\nMATCH WINS: " + playerMatchWins + "\n\nPlay again?",
     "MATCH VICTORY",
     HudMessageBoxButtons.YesNo,
     HudMessageBoxIcon.Success,
     this,
     "PLAY AGAIN",
     "GO BACK"
 );

                if (result == DialogResult.Yes)
                {
                    RestartMatchCore();
                    return;
                }

                Close();
                return;
            }

                StartNewRound();
        }

        // ===================== BACK / RESTART BUTTONS =====================
        private void btnResetGame_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRestartMatch_Click(object sender, EventArgs e)
        {
            RestartMatchCore();
        }

        private void RestartMatchCore()
        {
            round = 1;
            playerHP = MaxHP;
            alienHP = MaxHP;

            rewindUsedThisMatch = false;
            playerEnergy = StartEnergy;

            AssignNextPersonalityForNewMatch();

            playerStartsNextMatch = true;
            ResetBoardMappingToDefaultIfPossible();

            ResetMatchStatsForNewMatch();
            combatLog.Clear();
            if (hudLogBody != null) hudLogBody.Text = "";

            StartNewRound(initial: true);
            LogEvent("SYSTEM: Match restarted.");
        }

        private void ResetMatchStatsForNewMatch()
        {
            totalPlayerDamageTaken = 0;
            totalAlienDamageTaken = 0;
            totalRoundsCompleted = 0;

            totalBaitUsed = 0;
            totalLockdownUsed = 0;
            totalRewindUsed = 0;

            abilityCounts = new Dictionary<AlienAbility, int>();
        }

        // ===================== GRID LINES =====================
        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            if (board == null || board.Length != 9 || board.Any(b => b == null)) return;

            Button b1 = board[0];
            Button b2 = board[1];
            Button b3 = board[2];
            Button b4 = board[3];
            Button b7 = board[6];
            using (Pen p = new Pen(groupBox1.BackColor, 6))
            {
                e.Graphics.DrawRectangle(p, 0, 0, groupBox1.Width + 1, groupBox1.Height + 1);
            }

            using (Pen pen = new Pen(Hud.Neon, 6))
            {
                int xV1 = b2.Left - (b2.Left - b1.Right) / 2;
                int xV2 = b3.Left - (b3.Left - b2.Right) / 2;

                int yH1 = b4.Top - (b4.Top - b1.Bottom) / 2;
                int yH2 = b7.Top - (b7.Top - b4.Bottom) / 2;

                int left = b1.Left;
                int right = b3.Right;
                int top = b1.Top;
                int bottom = b7.Bottom;

                e.Graphics.DrawLine(pen, left, yH1, right, yH1);
                e.Graphics.DrawLine(pen, left, yH2, right, yH2);
                e.Graphics.DrawLine(pen, xV1, top, xV1, bottom);
                e.Graphics.DrawLine(pen, xV2, top, xV2, bottom);
            }
        }

        // ===================== POWERUPS =====================
        private void PuBait_Click(object sender, EventArgs e)
        {
            if (matchEnded || transitionLock) return;
            if (powerupsJammedThisRound) { LogEvent("BAIT blocked (JAM)."); return; }
            if (powerupsLockedThisRound) { LogEvent("BAIT blocked (REWIND penalty)."); return; }
            if (baitUsedThisRound) { LogEvent("BAIT already used this round."); return; }
            if (playerEnergy < CostBait) { LogEvent("BAIT blocked (need " + CostBait + " ENERGY)."); UpdateCampaignHud(); return; }

            if (currentTurn != Turn.Player)
            {
                LogEvent("BAIT can only be used on your turn.");
                return;
            }

            if (powerupMode == PowerupMode.Bait_Select)
            {
                CancelPowerupSelectionMode();
                UpdateCampaignHud();
                LogEvent("BAIT selection cancelled.");
                return;
            }

            CancelPowerupSelectionMode();
            powerupMode = PowerupMode.Bait_Select;

            LogEvent("BAIT ACTIVATED: Select 1 empty tile.");
            UpdateCampaignHud();
        }

        private void PuLockdown_Click(object sender, EventArgs e)
        {
            if (matchEnded || transitionLock) return;
            if (powerupsJammedThisRound) { LogEvent("LOCKDOWN blocked (JAM)."); return; }
            if (powerupsLockedThisRound) { LogEvent("LOCKDOWN blocked (REWIND penalty)."); return; }
            if (lockdownUsedThisRound) { LogEvent("LOCKDOWN already used this round."); return; }
            if (playerEnergy < CostLockdown) { LogEvent("LOCKDOWN blocked (need " + CostLockdown + " ENERGY)."); UpdateCampaignHud(); return; }

            if (currentTurn != Turn.Player)
            {
                LogEvent("LOCKDOWN can only be used on your turn.");
                return;
            }

            if (powerupMode == PowerupMode.Lockdown_Select)
            {
                CancelPowerupSelectionMode();
                UpdateCampaignHud();
                LogEvent("LOCKDOWN selection cancelled.");
                return;
            }

            CancelPowerupSelectionMode();
            powerupMode = PowerupMode.Lockdown_Select;

            LogEvent("LOCKDOWN ACTIVATED: Select 1 empty tile.");
            UpdateCampaignHud();
        }

        private void PuRewind_Click(object sender, EventArgs e)
        {
            if (matchEnded || transitionLock) return;
            if (powerupsJammedThisRound) { LogEvent("REWIND blocked (JAM)."); return; }
            if (powerupsLockedThisRound) { LogEvent("REWIND blocked (REWIND penalty already active)."); return; }
            if (rewindUsedThisMatch) { LogEvent("REWIND already used this match."); return; }
            if (playerEnergy < CostRewind) { LogEvent("REWIND blocked (need " + CostRewind + " ENERGY)."); UpdateCampaignHud(); return; }

            if (currentTurn != Turn.Player)
            {
                LogEvent("REWIND can only be used on your turn.");
                return;
            }

            if (lastAlienMoveIndex == -1 || lastAlienMoveEndedRound)
            {
                LogEvent("REWIND failed: No valid alien move to undo.");
                UpdateCampaignHud();
                return;
            }

            Button last = board[lastAlienMoveIndex];
            if (last == null || last.Tag == null || last.Tag.ToString() != "O")
            {
                LogEvent("REWIND failed: Alien last move invalid.");
                UpdateCampaignHud();
                return;
            }

            playerEnergy = Math.Max(0, playerEnergy - CostRewind);

            last.Tag = "?";
            RefreshTileImage(last);

            PulseTile(
                last,
                pulses: 2,
                intervalMs: 70,
                flashBack: Color.FromArgb(155, 80, 255),
                flashBorder: Color.FromArgb(220, 170, 255)
            );

            if (lastAlienMoveIndex != lockdownIndex && !(empActive && empTile == last))
            {
                last.Enabled = true;
                last.BackColor = Hud.Cell;
                last.FlatAppearance.BorderColor = Hud.NeonDim;
            }

            if (empCreatedThisAlienTurn)
            {
                if (empActive && empTile != null)
                    ClearEMP();

                if (empWasActiveBeforeAlienTurn && empIndexBeforeAlienTurn >= 0 && empIndexBeforeAlienTurn <= 8)
                {
                    Button prevEmp = board[empIndexBeforeAlienTurn];
                    if (prevEmp != null && prevEmp.Tag != null && prevEmp.Tag.ToString() == "?" && IndexOfButton(prevEmp) != lockdownIndex)
                    {
                        empTile = prevEmp;
                        empTile.Enabled = false;
                        empTile.BackColor = Hud.Disabled;
                        empTile.FlatAppearance.BorderColor = Hud.Alert;
                        empActive = true;
                    }
                }
            }

            rewindUsedThisMatch = true;
            powerupsLockedThisRound = true;
            totalRewindUsed++;

            CancelPowerupSelectionMode();

            LogEvent("REWIND SUCCESS: Alien move undone. (-" + CostRewind + " ENERGY) Powerups locked for this round.");
            UpdateCampaignHud();
        }

        private void HandlePowerupTileSelection(Button btn)
        {
            if (btn == null) return;

            int idx = IndexOfButton(btn);
            if (idx < 0) return;

            if (powerupMode == PowerupMode.Bait_Select)
            {
                if (btn.Tag == null || btn.Tag.ToString() != "?")
                {
                    LogEvent("BAIT: Select an EMPTY tile only.");
                    return;
                }

                if (!btn.Enabled)
                {
                    LogEvent("BAIT: Tile disabled. Choose another.");
                    return;
                }

                if (empActive && empTile == btn)
                {
                    LogEvent("BAIT: Can't bait an EMP tile.");
                    return;
                }

                if (playerEnergy < CostBait)
                {
                    LogEvent("BAIT blocked (need " + CostBait + " ENERGY).");
                    CancelPowerupSelectionMode();
                    UpdateCampaignHud();
                    return;
                }

                playerEnergy = Math.Max(0, playerEnergy - CostBait);

                baitUsedThisRound = true;
                baitArmedThisRound = true;
                baitIndex = idx;
                totalBaitUsed++;

                btn.FlatAppearance.BorderColor = Hud.Neon;
                btn.BackColor = Hud.Panel;

                RefreshTileImage(btn);

                CancelPowerupSelectionMode();
                LogEvent("BAIT set on tile " + (idx + 1) + ". (-" + CostBait + " ENERGY)");
                UpdateCampaignHud();
                return;
            }

            if (powerupMode == PowerupMode.Lockdown_Select)
            {
                if (btn.Tag == null || btn.Tag.ToString() != "?")
                {
                    LogEvent("LOCKDOWN: Select an EMPTY tile only.");
                    return;
                }

                if (!btn.Enabled)
                {
                    LogEvent("LOCKDOWN: Tile disabled. Choose another.");
                    return;
                }

                if (empActive && empTile == btn)
                {
                    LogEvent("LOCKDOWN: Can't lock an EMP tile.");
                    return;
                }

                if (baitArmedThisRound && idx == baitIndex)
                    ClearBaitVisualAndState();

                if (playerEnergy < CostLockdown)
                {
                    LogEvent("LOCKDOWN blocked (need " + CostLockdown + " ENERGY).");
                    CancelPowerupSelectionMode();
                    UpdateCampaignHud();
                    return;
                }

                playerEnergy = Math.Max(0, playerEnergy - CostLockdown);

                lockdownUsedThisRound = true;
                lockdownIndex = idx;
                lockdownTurnsRemaining = LockdownDurationTurns;
                totalLockdownUsed++;

                btn.Enabled = false;
                btn.BackColor = Hud.Disabled;
                btn.FlatAppearance.BorderColor = Hud.Alert;

                RefreshTileImage(btn);

                PulseTile(
                    btn,
                    pulses: 2,
                    intervalMs: 60,
                    flashBack: Hud.Alert,
                    flashBorder: Hud.Alert
                );

                CancelPowerupSelectionMode();
                LogEvent("LOCKDOWN set on tile " + (idx + 1) + " (" + LockdownDurationTurns + " turns). (-" + CostLockdown + " ENERGY)");
                UpdateCampaignHud();
                return;
            }
        }

        private readonly Dictionary<string, Image> _puImgCache = new Dictionary<string, Image>();

        private Image ScaleToFitImage(Image src, Size target, int pad = 10)
        {
            if (src == null) return null;

            int w = Math.Max(1, target.Width - pad);
            int h = Math.Max(1, target.Height - pad);

            string key = src.GetHashCode() + "_" + w + "x" + h;
            if (_puImgCache.TryGetValue(key, out var cached)) return cached;

            float scale = Math.Min((float)w / src.Width, (float)h / src.Height);
            int rw = Math.Max(1, (int)(src.Width * scale));
            int rh = Math.Max(1, (int)(src.Height * scale));

            Bitmap bmp = new Bitmap(rw, rh);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(src, new Rectangle(0, 0, rw, rh));
            }

            _puImgCache[key] = bmp;
            return bmp;
        }

        private void SetPowerupIcon(Button b, Image src)
        {
            if (b == null || src == null) return;

            b.ImageAlign = ContentAlignment.MiddleCenter;
            b.TextAlign = ContentAlignment.BottomCenter;
            b.TextImageRelation = TextImageRelation.Overlay;

            b.Image = ScaleToFitImage(src, b.ClientSize, pad: 12);
        }

        private readonly Dictionary<string, Image> _imgCache = new Dictionary<string, Image>();

        private Image ScaleToFit(Image src, Size target, int pad = 10)
        {
            if (src == null) return null;

            int w = Math.Max(1, target.Width - pad);
            int h = Math.Max(1, target.Height - pad);

            string key = src.GetHashCode() + "_" + w + "x" + h;
            if (_imgCache.TryGetValue(key, out var cached)) return cached;

            float scale = Math.Min((float)w / src.Width, (float)h / src.Height);
            int rw = Math.Max(1, (int)(src.Width * scale));
            int rh = Math.Max(1, (int)(src.Height * scale));

            Bitmap bmp = new Bitmap(rw, rh);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(src, new Rectangle(0, 0, rw, rh));
            }

            _imgCache[key] = bmp;
            return bmp;
        }

        private void RefreshTileImage(Button b)
        {
            if (b == null) return;

            b.ImageAlign = ContentAlignment.MiddleCenter;
            b.TextImageRelation = TextImageRelation.Overlay;

            string tag = b.Tag?.ToString();
            int idx = IndexOfButton(b);

            Image src;

            if (tag == "X")
            {
                src = global::SpaceInvaders.Properties.Resources.AlienX;
            }
            else if (tag == "O")
            {
                src = global::SpaceInvaders.Properties.Resources.AlienO;
            }
            else
            {
                if (baitArmedThisRound && idx == baitIndex)
                    src = global::SpaceInvaders.Properties.Resources.IconBait;
                else if (lockdownTurnsRemaining > 0 && idx == lockdownIndex)
                    src = global::SpaceInvaders.Properties.Resources.IconLockdown;
                else
                    src = global::SpaceInvaders.Properties.Resources.Alien_logo;
            }

            b.Image = ScaleToFit(src, b.ClientSize, pad: 12);
        }

        private void CancelPowerupSelectionMode()
        {
            powerupMode = PowerupMode.None;
        }
        private void SetupTicTacToeLeaderboardGridView()
        {
            if (dgvTicTacToeLeaderboard == null) return;
            /// HARD lock: no header/column/row resizing
            dgvTicTacToeLeaderboard.AllowUserToResizeColumns = false;
            dgvTicTacToeLeaderboard.AllowUserToResizeRows = false;

            dgvTicTacToeLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTicTacToeLeaderboard.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Lock each column width resizing
            foreach (DataGridViewColumn c in dgvTicTacToeLeaderboard.Columns)
            {
                c.Resizable = DataGridViewTriState.False;
            }

            dgvTicTacToeLeaderboard.ScrollBars = ScrollBars.Vertical;


            // Header line breaks
            if (dgvTicTacToeLeaderboard.Columns["TotalWins"] != null)
                dgvTicTacToeLeaderboard.Columns["TotalWins"].HeaderText = "Total\r\nWins";



            if (dgvTicTacToeLeaderboard.Columns["TotalXp"] != null)
                dgvTicTacToeLeaderboard.Columns["TotalXp"].HeaderText = "Total\r\nXP";

            // Basic behavior
            dgvTicTacToeLeaderboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dgvTicTacToeLeaderboard.Columns)
                col.ReadOnly = true;

            dgvTicTacToeLeaderboard.AllowUserToAddRows = false;
            dgvTicTacToeLeaderboard.AllowUserToDeleteRows = false;
            dgvTicTacToeLeaderboard.AllowUserToOrderColumns = false;
            dgvTicTacToeLeaderboard.AllowUserToResizeColumns = false;
            dgvTicTacToeLeaderboard.AllowUserToResizeRows = false;
            dgvTicTacToeLeaderboard.RowHeadersVisible = false;
            dgvTicTacToeLeaderboard.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            foreach (DataGridViewColumn col in dgvTicTacToeLeaderboard.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            // HUD style (matches Snake vibe)
            dgvTicTacToeLeaderboard.EnableHeadersVisualStyles = false;
            dgvTicTacToeLeaderboard.BorderStyle = BorderStyle.FixedSingle;
            dgvTicTacToeLeaderboard.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvTicTacToeLeaderboard.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgvTicTacToeLeaderboard.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
            dgvTicTacToeLeaderboard.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;

            dgvTicTacToeLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            dgvTicTacToeLeaderboard.ColumnHeadersHeight = 52;

            dgvTicTacToeLeaderboard.RowTemplate.Height = 30;

            dgvTicTacToeLeaderboard.BackgroundColor = Color.FromArgb(10, 25, 38);
            dgvTicTacToeLeaderboard.GridColor = hudBorderColor;
            dgvTicTacToeLeaderboard.ReadOnly = true;
            dgvTicTacToeLeaderboard.MultiSelect = false;
            dgvTicTacToeLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvTicTacToeLeaderboard.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(10, 25, 38),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = hudBorderColor,
                WrapMode = DataGridViewTriState.False

            };
            dgvTicTacToeLeaderboard.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;



            dgvTicTacToeLeaderboard.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(8, 18, 30),
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(140, 220, 220),
                SelectionBackColor = Color.FromArgb(8, 18, 30),
                SelectionForeColor = Color.FromArgb(140, 220, 220),
                WrapMode = DataGridViewTriState.True,
                Padding = new Padding(6, 0, 6, 0)
            };

            dgvTicTacToeLeaderboard.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(10, 22, 34),
                ForeColor = Color.FromArgb(140, 220, 220),
                SelectionBackColor = Color.FromArgb(10, 22, 34),
                SelectionForeColor = Color.FromArgb(140, 220, 220),
                Padding = new Padding(6, 0, 6, 0)
            };

            // Column proportions + alignment (sizing only)
            if (dgvTicTacToeLeaderboard.Columns["Player"] != null)
            {
                dgvTicTacToeLeaderboard.Columns["Player"].FillWeight = 60;
                dgvTicTacToeLeaderboard.Columns["Player"].MinimumWidth = 140;
            }

            if (dgvTicTacToeLeaderboard.Columns["TotalWins"] != null)
            {
                dgvTicTacToeLeaderboard.Columns["TotalWins"].FillWeight = 20;
                dgvTicTacToeLeaderboard.Columns["TotalWins"].MinimumWidth = 90;
                dgvTicTacToeLeaderboard.Columns["TotalWins"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvTicTacToeLeaderboard.Columns["TotalXp"] != null)
            {
                dgvTicTacToeLeaderboard.Columns["TotalXp"].FillWeight = 20;
                dgvTicTacToeLeaderboard.Columns["TotalXp"].MinimumWidth = 90;
                dgvTicTacToeLeaderboard.Columns["TotalXp"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }


            // Prevent “selected highlight” look
            dgvTicTacToeLeaderboard.SelectionChanged += (s, e) => dgvTicTacToeLeaderboard.ClearSelection();

            // Neon border like Snake
            dgvTicTacToeLeaderboard.Paint += TicTacToeLeaderboard_PaintBorder;
        }
        private void LoadTicTacToeLeaderboard()
        {
            if (dgvTicTacToeLeaderboard == null) return;

            try
            {
                const string q = @"
            SELECT 
                us.UserName AS Player,
                IFNULL(us.tictactoe_score, 0) AS TotalWins,
                IFNULL(us.total_xp, 0) AS TotalXp
            FROM user_statistics us
            LEFT JOIN user_status st ON st.username = us.UserName
            WHERE (st.status IS NULL OR st.status = 'ACTIVE')
            ORDER BY TotalWins DESC, TotalXp DESC, Player ASC
            LIMIT 20;
        ";

                var dt = DbHelper.ExecuteQuery(q);
                dgvTicTacToeLeaderboard.AutoGenerateColumns = true;
                dgvTicTacToeLeaderboard.DataSource = dt;
                dgvTicTacToeLeaderboard.AutoGenerateColumns = false;

                if (dgvTicTacToeLeaderboard.Columns["Player"] != null)
                    dgvTicTacToeLeaderboard.Columns["Player"].DataPropertyName = "Player";

                if (dgvTicTacToeLeaderboard.Columns["TotalWins"] != null)
                    dgvTicTacToeLeaderboard.Columns["TotalWins"].DataPropertyName = "TotalWins";

                if (dgvTicTacToeLeaderboard.Columns["TotalXp"] != null)
                    dgvTicTacToeLeaderboard.Columns["TotalXp"].DataPropertyName = "TotalXp";

                dgvTicTacToeLeaderboard.ClearSelection();
            }
            catch
            {
            }
        }

        private string GetUsernameById(int id)
        {
            try
            {
                const string q = "SELECT UserName FROM user_info WHERE Id=@id LIMIT 1;";
                object res = DbHelper.ExecuteScalar(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", id);
                });
                return res?.ToString();
            }
            catch { }
            return null;
        }
        private void AwardRpsWinXp()
        {
            try
            {
                string uname = GetUsernameById(UserId);
                if (string.IsNullOrWhiteSpace(uname)) return;

                const string q = @"
        UPDATE user_statistics
        SET tictactoe_score = IFNULL(tictactoe_score,0) + 1,
            total_xp  = IFNULL(total_xp,0)  + 350
        WHERE UserName = @uname;";

                int rows = DbHelper.ExecuteNonQuery(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@uname", uname);
                });

                // OPTIONAL debug (remove later)
                // MessageBox.Show($"RPS updated rows = {rows} for {uname}");
            }
            catch
            {
                // silent
            }
        }
        private void TicTacToeLeaderboard_PaintBorder(object sender, PaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            using (Pen pen = new Pen(hudBorderColor, 2))
            {
                Rectangle rect = new Rectangle(0, 0, dgv.ClientSize.Width - 1, dgv.ClientSize.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }


        // ===================== MATCH SUMMARY =====================
        // ===================== MATCH SUMMARY =====================
        private void ShowMatchSummaryDialog(bool won)
        {
            // ✅ 1) Make sure this runs on the UI thread
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => ShowMatchSummaryDialog(won)));
                return;
            }

            try
            {
                // ✅ 2) Ensure the game form is the active/foreground owner
                this.Show();

                if (this.WindowState == FormWindowState.Minimized)
                    this.WindowState = FormWindowState.Normal;

                this.BringToFront();
                this.Activate();

                string nl = Environment.NewLine;

                // ✅ Build ability lines with real Windows newlines
                var abilityLinesSb = new StringBuilder();
                foreach (var kv in abilityCounts.OrderByDescending(k => k.Value))
                    abilityLinesSb.AppendLine(AbilityToText(kv.Key) + ": " + kv.Value);

                string abilityLines = abilityLinesSb.Length > 0 ? abilityLinesSb.ToString() : ("None" + nl);

                // ✅ Build body with proper line breaks
                var bodySb = new StringBuilder();

                bodySb.AppendLine("Alien personality (match): " + currentPersonality.ToString().ToUpper());
                bodySb.AppendLine();
                bodySb.AppendLine("Rounds completed: " + totalRoundsCompleted);
                bodySb.AppendLine("Total damage dealt to Alien: " + totalAlienDamageTaken);
                bodySb.AppendLine("Total damage taken by Player: " + totalPlayerDamageTaken);
                bodySb.AppendLine();
                bodySb.AppendLine("Powerups used:");
                bodySb.AppendLine("  BAIT: " + totalBaitUsed);
                bodySb.AppendLine("  LOCKDOWN: " + totalLockdownUsed);
                bodySb.AppendLine("  REWIND: " + totalRewindUsed);
                bodySb.AppendLine();
                bodySb.AppendLine("Alien mechanics rolled:");
                bodySb.Append(abilityLines);

                string title = won ? "MATCH SUMMARY (VICTORY)" : "MATCH SUMMARY (DEFEAT)";

                // ✅ 3) Pass THIS as the owner so it stays on this window
                HudSummaryBox.Show(bodySb.ToString(), title, won, this);

                if (won)
                    AwardRpsWinXp();
                LoadTicTacToeLeaderboard();
            }
            catch
            {
            }
        }
    }
}
