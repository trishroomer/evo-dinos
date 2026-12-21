using Genetic_Algorithm.Core;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Genetic_Algorithm.Main {

    /// <summary>
    /// The social behaviour a genetic individual will display.
    /// 
    /// If they are ALTRUISTIC:
    /// - they will share when meeting another altruistic individual at the same food source
    /// - but they can't fight when meeting a selfish individual
    /// 
    /// If they are SELFISH:
    /// - they will get all of the food for themselves when meeting an altruistic individual
    /// - but they will waste energy fighting another selfish individual
    /// </summary>
    public enum SocialBehaviour {
        ALTRUISTIC, SELFISH
    }

    public class GeneticIndividual : Entity {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new genetic individual with the given chromosome
        /// and determines whether they are altruistic or selfish.
        /// </summary>
        /// <param name="chromosome"></param>
        public GeneticIndividual(List<int> chromosome) {
            this.chromosome = chromosome;
            numberOfGenes = chromosome.Count;
            int positives = chromosome.Count(i => i >= 0);

            if (positives > numberOfGenes / 2) {
                behaviour = SocialBehaviour.ALTRUISTIC;
            } else {
                behaviour = SocialBehaviour.SELFISH;
            }
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// The chromosome determining this individual's social behaviour.
        /// </summary>
        public List<int> Chromosome { 
            get => chromosome;
            set => chromosome = value; 
        }

        /// <summary>
        /// The number of genes in this individual's chromosome.
        /// </summary>
        public int NumberOfGenes {
            get => numberOfGenes;
            set => numberOfGenes = value;
        }

        /// <summary>
        /// The social behaviour this indivual will display, either altruistic or selfish.
        /// </summary>
        public SocialBehaviour Behaviour {
            get => behaviour;
            set => behaviour = value;
        }

        /// <summary>
        /// The energy this indivual has at the end of the generation's walkthrough, 
        /// which is used to determine their fitness. 
        /// </summary>
        public int Energy {
            get => energy;
            set => energy = value;
        }

        /// <summary>
        /// The genetic individual this entity will reproduce with, if applicable.
        /// </summary>
        public GeneticIndividual Partner {
            get => partner;
            set => partner = value;
        }

        /// <summary>
        /// The food source this individual has found, if applicable.
        /// </summary>
        public FoodSource FoodSource {
            get => foodSource;
            set => foodSource = value;
        }

        /// <summary>
        /// The emote this indivual will display, depending on their situation.
        /// </summary>
        public Emote Emote {
            get {
                if (emote == null) {
                    DetermineEmote();
                }
                return emote;
            }
        }
        #endregion

        #region --- Emote handling ---
        /// <summary>
        /// The position of the speech bubble above the indivual's head.
        /// </summary>
        /// <returns></returns>
        public Point GetEmotePosition() {
            int xOffset = 5;
            int yOffset = 30;
            return new Point(Position.X + xOffset, Position.Y - yOffset);
        }
        
        /// <summary>
        /// Method which actually determines the individual's emote
        /// that fits to their situation.
        /// </summary>
        private void DetermineEmote() {

            // If this individual is wandering, so does not find any food source,
            // a question mark will appear above its head.
            if (foodSource == null) {
                emote = new Emote(Emotion.CONFUSED);
                return;
            }

            List<GeneticIndividual> attachedEntities = App.GeneticAlgorithm.Statistics.GetAttachedIndividuals(foodSource, App.CurrentGeneration + 1);

            // If this individual arrives at a food source alone, it will be
            // happy no matter if it is altruistic or selfish.
            if (attachedEntities.Count == 1) {
                emote = new Emote(Emotion.HAPPY);
                return;
            }

            // If two individuals arrive at a food source together...
            if (attachedEntities.Count == 2) {
                int index = DetermineOtherEntityIndex(attachedEntities);
                SocialBehaviour otherBehaviour = attachedEntities[index].behaviour;
                
                // ... and they are both altruistic OR this individual is selfish and the other one is not,
                // then this one is happy...
                if ((behaviour == otherBehaviour && behaviour == SocialBehaviour.ALTRUISTIC) || 
                    behaviour != otherBehaviour && behaviour == SocialBehaviour.SELFISH) {
                    emote = new Emote(Emotion.HAPPY);
                    return;
                // ... but if they are both selfish OR this individual is altruistic and the other one is not,
                // then this one is frustrated.
                } else {
                    emote = new Emote(Emotion.FRUSTRATED);
                    return;
                }
                
            }
            // Let us just say if something does not work the individual does not know what is going on either.
            emote = new Emote(Emotion.CONFUSED);
        }

        /// <summary>
        /// Method to differentiate between this genetic individual
        /// and the other one who has also found this food source, if applicable.
        /// </summary>
        /// <param name="attachedEntities"></param>
        /// <returns></returns>
        private int DetermineOtherEntityIndex(List<GeneticIndividual> attachedEntities) {
            if (attachedEntities[0].Equals(this)) {
                return 1;
            }
            return 0;
        }
        #endregion

        #region --- Private fields ---
        private List<int> chromosome;
        private int numberOfGenes;
        private int energy;
        private SocialBehaviour behaviour;
        private GeneticIndividual partner;
        private FoodSource foodSource;
        private Emote emote;
        #endregion
    }
}
