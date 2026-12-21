using System.Collections.Generic;

namespace Genetic_Algorithm.Main {
    public class GeneticStatistics {

        #region --- Constructor ---
        /// <summary>
        /// Creates new, empty statistics for a genetic algorithm.
        /// </summary>
        public GeneticStatistics() { 
            geneticIndividuals = new List<List<GeneticIndividual>>();
            foodSources = new List<List<FoodSource>>();
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// The list of generations, each containing the genetic indivuals in them.
        /// </summary>
        public List<List<GeneticIndividual>> Generations {
            get => geneticIndividuals;
        }
        #endregion

        #region --- Generation statistics ---
        /// <summary>
        /// Method to add the next generation, along with assigned food sources, 
        /// to the statistics to access later.
        /// </summary>
        /// <param name="generation"></param>
        public void AddGeneration(List<GeneticIndividual> generation) {
            geneticIndividuals.Add(generation);
            foodSources.Add(new List<FoodSource>());
            foreach (GeneticIndividual entity in generation) {
                foodSources[foodSources.Count - 1].Add(entity.FoodSource);
            }
        }

        /// <summary>
        /// Method to retrieve the genetic individuals of a certain generation.
        /// </summary>
        /// <param name="generation"></param>
        /// <returns></returns>
        public List<GeneticIndividual>? GetGeneration(int generation) {
            if (generation > geneticIndividuals.Count || generation < 1) return null;
            return geneticIndividuals[generation-1];
        }

        /// <summary>
        /// Method to retrieve the food sources of a certain generation,
        /// in which the list index is equal to the list index of the genetic individuals in the given generation.
        /// </summary>
        /// <param name="generation"></param>
        /// <returns></returns>
        public List<FoodSource> GetFoodSources(int generation) {
            if (generation > foodSources.Count - 1 || generation < 1) return null;
            return foodSources[generation-1];
        }

        /// <summary>
        /// Method to retrieve all genetic individuals who were attached 
        /// to the given food source in the given generation.
        /// </summary>
        /// <param name="foodSource"></param>
        /// <param name="generation"></param>
        /// <returns></returns>
        public List<GeneticIndividual> GetAttachedIndividuals(FoodSource foodSource, int generation) {
            if (generation > geneticIndividuals.Count || generation < 1) return null;

            List<GeneticIndividual> attachedIndividuals = new List<GeneticIndividual>();
            
            for (int i = 0; i < foodSources[generation-1].Count; i++) {
                FoodSource source = foodSources[generation-1][i];
                if (source == null) continue;

                if (source.Equals(foodSource)) {
                    attachedIndividuals.Add(geneticIndividuals[generation-1][i]);
                }
            }
            return attachedIndividuals;
        }
        #endregion

        #region --- Specific statistics ---
        /// <summary>
        /// The number of altruistic individuals in a specific generation.
        /// Invoked by the main window to display statistics of the current generation.
        /// </summary>
        /// <param name="generation"></param>
        /// <returns></returns>
        public int GetNumberOfAltruistic(int generation) {
            if (generation > geneticIndividuals.Count || generation < 1) return -1;

            int altruistic = 0;
            foreach (GeneticIndividual individual in geneticIndividuals[generation-1]) {
                if (individual.Behaviour == SocialBehaviour.ALTRUISTIC) {
                    ++altruistic;
                }               
            }
            return altruistic;
        }

        /// <summary>
        /// The number of selfish individuals in a specific generation.
        /// Invoked by the main window to display statistics of the current generation.
        /// </summary>
        /// <param name="generation"></param>
        /// <returns></returns>
        public int GetNumberOfSelfish(int generation) {
            if (generation > geneticIndividuals.Count || generation < 1) return -1;

            int selfish = 0;
            foreach (GeneticIndividual individual in geneticIndividuals[generation - 1]) {
                if (individual.Behaviour == SocialBehaviour.SELFISH) {
                    ++selfish;
                }
            }
            return selfish;
        }
        #endregion

        #region --- Private fields ---
        // A list of lists for every generation, containing the genetic
        // individuals of that generation.
        private List<List<GeneticIndividual>> geneticIndividuals;

        // A list of lists for every generation, containing the food source
        // for each individual in that generation.
        private List<List<FoodSource>> foodSources;
        #endregion
    }
}
