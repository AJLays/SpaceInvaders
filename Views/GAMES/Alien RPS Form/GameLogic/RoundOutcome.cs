using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.GameLogic
{
    public enum RoundOutcome
    {
        AlienWin,
        PlayerWin,
        Draw,
        NoMove
    }

    public static class RoundOutcomeEvaluator
    {
        /// <summary>
        /// Determines the outcome for a round given player + alien moves.
        /// </summary>
        public static RoundOutcome GetOutcome(RpsMove player, RpsMove alien)
        {
            if (player == RpsMove.None)
                return RoundOutcome.NoMove;

            if (player == alien)
                return RoundOutcome.Draw;

            // Alien wins cases
            if (
                (player == RpsMove.Rock && alien == RpsMove.Paper) ||
                (player == RpsMove.Scissor && alien == RpsMove.Rock) ||
                (player == RpsMove.Paper && alien == RpsMove.Scissor)
            )
                return RoundOutcome.AlienWin;

            // Otherwise player wins
            return RoundOutcome.PlayerWin;
        }
    }
}
