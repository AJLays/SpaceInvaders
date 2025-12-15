using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.GameLogic
{
    public static class RpsRules
    {
        // Match ends when either side reaches this score
        public const int MatchWinScore = 5;

        // Default points (without powerups)
        public const int PlayerWinPoints = 1;
        public const int AlienWinPoints = 1;

        /// <summary>
        /// Returns score deltas for this round based on outcome + gamble flag.
        /// </summary>
        public static (int playerDelta, int alienDelta, string roundText)
            GetScoreDelta(RoundOutcome outcome, bool gambleActiveThisRound)
        {
            int playerDelta = 0;
            int alienDelta = 0;
            string text;

            switch (outcome)
            {
                case RoundOutcome.NoMove:
                    alienDelta = AlienWinPoints;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    text = "Alien Wins (No Move)";
                    break;

                case RoundOutcome.AlienWin:
                    alienDelta = AlienWinPoints;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    text = "Alien Wins";
                    break;

                case RoundOutcome.PlayerWin:
                    playerDelta = gambleActiveThisRound ? 2 : PlayerWinPoints;
                    text = "Player Wins";
                    break;

                case RoundOutcome.Draw:
                default:
                    text = "Draw";
                    break;
            }

            return (playerDelta, alienDelta, text);
        }

        /// <summary>
        /// True if match should end based on current scores.
        /// </summary>
        public static bool IsMatchOver(int playerScore, int alienScore)
        {
            return playerScore >= MatchWinScore || alienScore >= MatchWinScore;
        }
    }
}
