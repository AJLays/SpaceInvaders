using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.GameLogic
{
    internal class AlienAI
    {
      
            private readonly Random _rnd;

            // portraits passed in from UI (so GameLogic doesn't depend on Resources)
            private readonly Image[] _portraits;

            public AlienAI(Random rnd, Image[] portraits)
            {
                _rnd = rnd ?? new Random();
                _portraits = portraits ?? new Image[0];
            }

            /// <summary>
            /// Random rock/paper/scissor (never None).
            /// </summary>
            public RpsMove PickMove()
            {
                // 0..2  -> Rock/Paper/Scissor
                int v = _rnd.Next(0, 3);

                if (v == 0) return RpsMove.Rock;
                if (v == 1) return RpsMove.Paper;
                return RpsMove.Scissor;
            }

            /// <summary>
            /// Random portrait from the provided list.
            /// Returns null if none.
            /// </summary>
            public Image PickPortrait()
            {
                if (_portraits.Length == 0) return null;
                int i = _rnd.Next(0, _portraits.Length);
                return _portraits[i];
            }
        }
    }
