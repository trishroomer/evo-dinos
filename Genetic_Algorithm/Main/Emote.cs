using Genetic_Algorithm.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Genetic_Algorithm.Main {

    /// <summary>
    /// The emotion this emote portrays, depending on the genetic entity's situation.
    /// </summary>
    public enum Emotion {
        CONFUSED, FRUSTRATED, HAPPY
    }

    public class Emote : Entity {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new emote by choosing one of the emotions.
        /// </summary>
        /// <param name="emotion"></param>
        public Emote(Emotion emotion) {
            this.emotion = emotion; 
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// The emotion this emote portrays, depending on the genetic entity's situation.
        /// </summary>
        public Emotion Emotion { 
            get => emotion; 
            set => emotion = value; 
        }

        /// <summary>
        /// The sprite animation that fits to the emotion.
        /// </summary>
        public SpriteAnimation Animation {
            get {
                if (animation == null) {
                    DetermineEmoteAnimation();
                }
                return animation;
            }
        }
        #endregion

        #region --- Private methods ---
        /// <summary>
        /// Method to actually determine the sprite animation that fits to the emotion
        /// and set its respective private field.
        /// </summary>
        private void DetermineEmoteAnimation() {
            string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string emoteSheet = "";

            switch (emotion) {
                case Emotion.CONFUSED:
                    emoteSheet = Path.Combine(currentDirectory, "Resources\\Sheets\\ConfusedSheet\\");
                    break;
                case Emotion.FRUSTRATED:
                    emoteSheet = Path.Combine(currentDirectory, "Resources\\Sheets\\FrustratedSheet\\");
                    break;
                case Emotion.HAPPY:
                    emoteSheet = Path.Combine(currentDirectory, "Resources\\Sheets\\HappySheet\\");
                    break;
            }

            int frames = 6;
            int framesPerKeyFrame = 10;
            bool loopable = false;
            animation = new SpriteAnimation(emoteSheet, frames, framesPerKeyFrame, loopable);
        }
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// Backing field for the emotion this emote portrays.
        /// </summary>
        private Emotion emotion;

        /// <summary>
        /// Backing field for the sprite animation that fits to the emotion.
        /// </summary>
        private SpriteAnimation? animation;
        #endregion
    }
}
