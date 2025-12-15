using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.GameLogic
{
    public enum RpsMove
    {
        None = 0,
        Rock = 1,
        Paper = 2,
        Scissor = 3
    }

    public static class RpsMoveExtensions
    {
        public static RpsMove FromString(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return RpsMove.None;

            switch (s.Trim().ToLower())
            {
                case "rock": return RpsMove.Rock;
                case "paper": return RpsMove.Paper;
                case "scissor":
                case "scissors": return RpsMove.Scissor;
                default: return RpsMove.None;
            }
        }

        public static string ToKeyString(this RpsMove move)
        {
            switch (move)
            {
                case RpsMove.Rock: return "rock";
                case RpsMove.Paper: return "paper";
                case RpsMove.Scissor: return "scissor";
                default: return "none";
            }
        }
    }
}
