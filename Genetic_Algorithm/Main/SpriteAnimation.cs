using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Genetic_Algorithm.Main {
    public class SpriteAnimation {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new sprite animation from a file directory, 
        /// the number of key frames that directory contains, 
        /// the number of app frames to pass before switching to the next key frame, and
        /// whether this sprite animation will loop or stop after one iteration.
        /// </summary>
        /// <param name="directory">param>
        /// <param name="keyFrames"></param>
        /// <param name="framesPerKeyFrame"></param>
        /// <param name="loopable"></param>
        public SpriteAnimation(string directory, int keyFrames, int framesPerKeyFrame, bool loopable) {
            this.directory = directory;
            this.keyFrames = keyFrames;
            this.framesPerKeyFrame = framesPerKeyFrame; // When this is smaller, the animation appears faster
            this.loopable = loopable;

            currentKeyFrame = 0;
            framesSinceChanged = 0;
            sprites = new BitmapSource[keyFrames];

            Prepare();
        }
        #endregion

        #region --- Preperation ---
        /// <summary>
        /// Method which is invoked by the constructor to prepare this sprite animation.
        /// It collect the files and stores them as bitmaps, so they can be displayed later.
        /// </summary>
        private void Prepare() {
            // The key frames are stored from the files to access later
            string[] files = Directory.GetFiles(directory);
            for (int frame = 0; frame < files.Length; frame++) {
                string file = files[frame];
                sprites[frame] = new BitmapImage(new Uri(file));
            }
        }
        #endregion

        #region --- Accessing current frame ---
        /// <summary>
        /// Method to be invoked every time the sprite animation should update.
        /// </summary>
        /// <returns></returns>
        public BitmapSource GetCurrentFrame() {
            BitmapSource frame;
            if (loopable) {
                // If we have reached the last key frame we jump back to the first one.
                frame = sprites[currentKeyFrame % keyFrames];
            } else {
                // If we have reached the last key frame it will just stay there.
                frame = sprites[Math.Min(currentKeyFrame, keyFrames - 1)];
            }
            // I actually do not want to to change the key frame in every app frame, because the animation would be too rapid,
            // so it is only changed every <framesPerKeyFrame> app frames.
            framesSinceChanged++;
            if (framesSinceChanged >= framesPerKeyFrame) {
                currentKeyFrame++;
                framesSinceChanged = 0;
            }
            return frame;
        }
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// The directory containing the sprite sheet for this animation, 
        /// in which every file represents one key frame.
        /// </summary>
        private readonly string directory;

        /// <summary>
        /// The sprites which are taken from the files in the directory 
        /// and converted to bitmaps.
        /// </summary>
        private readonly BitmapSource[] sprites;

        /// <summary>
        /// The number of key frames the sprite sheet contains.
        /// </summary>
        private readonly int keyFrames;

        /// <summary>
        /// The number of app frames to pass before going to the next key frame, 
        /// to control the animation's speed.
        /// </summary>
        private readonly int framesPerKeyFrame;

        /// <summary>
        /// The number of app frames that have passed since the last key frame update.
        /// </summary>
        private int framesSinceChanged;

        /// <summary>
        /// The current key frame that is displayed.
        /// </summary>
        private int currentKeyFrame;

        /// <summary>
        /// Whether this animation loops or stops after one iteration.
        /// </summary>
        private readonly bool loopable;
        #endregion
    }
}
