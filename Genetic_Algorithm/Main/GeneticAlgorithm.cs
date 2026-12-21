using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

namespace Genetic_Algorithm.Main {
    public class GeneticAlgorithm {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new genetic algorithm.
        /// </summary>
        /// <param name="a"></param>
        public GeneticAlgorithm(App a) {
            individuals = new List<GeneticIndividual>();
            foodSources = new List<FoodSource>();
            statistics = new GeneticStatistics();
            random = new Random();
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// All entities that are part of the current generation.
        /// </summary>
        public List<GeneticIndividual> Entities { get => individuals; }

        /// <summary>
        /// All food sources that can be assigned to genetic individuals.
        /// </summary>
        public List<FoodSource> FoodSources { get => foodSources; }

        /// <summary>
        /// The number of generations to execute this algorithm for.
        /// </summary>
        public int MaxGeneration { get => maxGeneration; }

        /// <summary>
        /// The statistics of this complete algorithm, updated after every generation.
        /// </summary>
        public GeneticStatistics Statistics { get => statistics; }
        #endregion

        #region --- Genetic algorithm ---
        /// <summary>
        /// Method which executes the entire genetic algorithm.
        /// </summary>
        public void Execute() {
            Populate();

            for (int generation = 1; generation <= maxGeneration; generation++) {
                // 1.
                // Let the indivuals search for food and determine
                // their energy level at the end of the day.
                ComputeFitness();
                // 2.
                // Store the information of the current generation
                // to use for the visual simulation later.
                statistics.AddGeneration(individuals);
                // 3.
                // The next generation will be determined based off
                // the best indivuals of the current generation.
                individuals = SelectNextGeneration();
                // 4.
                // Make all food sources available again before
                // starting the next generation.
                foreach (FoodSource foodPair in foodSources) {
                    foodPair.DetachIndividuals();
                }
            }
        }

        /// <summary>
        /// Method for world population, invoked once before the first generation.
        /// The initial generation of genetic indivuals is created here,
        /// as well as the food sources, which stay the same in every generation.
        /// </summary>
        private void Populate() {
            for (int i = 0; i < populationSize / 2; i++) {
                // An entity is altruistic if it has more positive values / zeroes in its chromosome.
                // An entity is selfish if it has more negative values in its chromosome.
                List<int> altruisticChromosome = new List<int>();
                List<int> selfishChromosome = new List<int>();
                for (int j = 0; j < genes; j++) {
                    altruisticChromosome.Add(random.Next(0, maxGene));
                    selfishChromosome.Add(random.Next(minGene, -1));
                }
                individuals.Add(new GeneticIndividual(altruisticChromosome));
                individuals.Add(new GeneticIndividual(selfishChromosome));
            }
            Debug.WriteLine("Population size: " + individuals.Count);

            // Place food sources in the world.
            for (int i = 0; i < populationSize * 0.6; i++) {
                foodSources.Add(new FoodSource());
            }
        }

        /// <summary>
        /// Method to determine each genetic indivual's energy 
        /// at the end of the current generation's walkthrough.
        /// </summary>
        private void ComputeFitness() {
            // Assign each individual one of the available food sources randomly.
            // Each food source can be claimed by a maximum of 2 individuals.
            foreach (GeneticIndividual entity in individuals) {

                // The individual does not find any food,
                // so has no energy at the end of the day.
                if (random.NextDouble() <= 0.25) {
                    entity.Energy = 0;
                    continue;
                }

                // The individual will keep trying to find food
                // multiple times, or will eventually give up.
                FoodSource foodPair = foodSources[random.Next(0, foodSources.Count)];
                int count = 0;
                while (!foodPair.IsAvailable() && count <= 10) {
                    foodPair = foodSources[random.Next(0, foodSources.Count)];
                    count++;
                }
                if (count > 10) {
                    entity.Energy = 0;
                    continue;
                }
                foodPair.AttachEntity(entity);
                entity.FoodSource = foodPair;
            }

            foreach (FoodSource foodPair in foodSources) {
                // No one has found this food source.
                if (foodPair.Individuals.Count == 0) {
                    continue;

                // One individual has found this food source, so they can simply
                // take everything for themselves and retrieve maximum energy.
                } else if (foodPair.Individuals.Count == 1) {
                    foodPair.Individuals[0].Energy = 2;

                // Two indivuals meet at the same food source...
                } else {
                    GeneticIndividual entityA = foodPair.Individuals[0];
                    GeneticIndividual entityB = foodPair.Individuals[1];

                    // Both individuals are altruistic, so they share with each other
                    // and both get a moderate amount of energy.
                    if (entityA.Behaviour == SocialBehaviour.ALTRUISTIC && entityB.Behaviour == SocialBehaviour.ALTRUISTIC) {
                        entityA.Energy = 1;
                        entityB.Energy = 1;
                    }

                    // Both entities are selfish, so they fight first. They end up each taking half of the food,
                    // but it does not make up for the energy they lost by fighting each other.
                    if (entityA.Behaviour == SocialBehaviour.SELFISH && entityB.Behaviour == SocialBehaviour.SELFISH) {
                        entityA.Energy = 0;
                        entityB.Energy = 0;
                    }

                    // An altruistic and a selfish entity meet at the same food source,
                    // resulting in the selfish one taking everything for itself.
                    if (entityA.Behaviour != entityB.Behaviour) {
                        if (entityA.Behaviour == SocialBehaviour.SELFISH) {
                            entityA.Energy = 2;
                            entityB.Energy = 0;
                        } else {
                            entityA.Energy = 0;
                            entityB.Energy = 2;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Method which selects the best indivuals from the current generation,
        /// who's genes will be used to create the next generation.
        /// </summary>
        /// <returns></returns>
        private List<GeneticIndividual> SelectNextGeneration() {

            // Select the top half of individuals from the last generation to create the next one.
            // Their fitness is measured by their energy.
            List<GeneticIndividual> topIndividuals = individuals.OrderBy(e => e.Energy).Reverse().Take(populationSize / 2).ToList();
            List<GeneticIndividual> nextGeneration = new List<GeneticIndividual>();

            // Select parents from the top individuals, creating 4 children each.
            // This way, the population size stays the same as before, suppose the top entities
            // consist of an even number of individuals.
            for (int i = 0; i < topIndividuals.Count - 1; i += 2) {
                GeneticIndividual parentA = topIndividuals[i];
                GeneticIndividual parentB = topIndividuals[i + 1];

                for (int j = 0; j < 4; j++) {
                    nextGeneration.Add(CreateChild(parentA, parentB));
                }
            }
            // However, the number of top individuals could be uneven.
            // In this case the rest-individual is paired with the highest ranked individual
            // to create 2 more children.
            bool even = topIndividuals.Count % 2 == 0;
            if (!even) {
                GeneticIndividual parentA = topIndividuals[0];
                GeneticIndividual parentB = topIndividuals[topIndividuals.Count - 1];

                for (int j = 0; j < 2; j++) {
                    nextGeneration.Add(CreateChild(parentA, parentB));
                }
            }

            return nextGeneration;
        }

        /// <summary>
        /// Method to create a child individual from two genetic individuals.
        /// </summary>
        /// <param name="mother"></param>
        /// <param name="father"></param>
        /// <returns></returns>
        private GeneticIndividual CreateChild(GeneticIndividual mother, GeneticIndividual father) {
            List<int> chromosome = new List<int>();

            // In most cases, the genes of the parents are combined (crossover).
            if (random.NextDouble() <= crossoverProbability) {
                for (int j = 0; j < genes / 2; j++) {
                    chromosome.Add(mother.Chromosome[j]);
                }

                for (int j = genes / 2; j < genes; j++) {
                    chromosome.Add(father.Chromosome[j]);
                }
            // In other cases, the genes of one parent are just copied.
            } else {
                if (random.NextDouble() < 0.5) {
                    chromosome.AddRange(mother.Chromosome);
                } else {
                    chromosome.AddRange(father.Chromosome);
                }
            }

            // In a small number of cases, mutation happens.
            for (int j = 0; j < chromosome.Count; j++) {
                if (random.NextDouble() <= mutationProbability) {
                    chromosome[j] = random.Next(minGene, maxGene);
                }
            }

            return new GeneticIndividual(chromosome);
        }
        #endregion

        #region --- Private parameters for genetic algorithm ---
        /// <summary>
        /// Backing field for the number of generations this algorithm is executed for.
        /// </summary>
        private static int maxGeneration = 50;

        /// <summary>
        /// The number of genetic individuals in each generation.
        /// </summary>
        private static int populationSize = 10;

        /// <summary>
        /// The number of genes of each genetic individual.
        /// </summary>
        private static int genes = 5;

        /// <summary>
        /// The minimum number representation of a gene.
        /// Between -10 and -1 (both inclusive) is a selfish gene. 
        /// </summary>
        private static int minGene = -10;

        /// <summary>
        /// The maximum number representation of a gene.
        /// Between 0 and 9 (both inclusive) is an altruistic gene.
        /// </summary>
        private static int maxGene = 9;

        /// <summary>
        /// The probability of the genes of two parents being combined when reproducing.
        /// In other cases the genes of one parent are simply copied.
        /// </summary>
        private static double crossoverProbability = 0.6;

        /// <summary>
        /// The probability of mutation in a child's genes when reproducing.
        /// </summary>
        private static double mutationProbability = 0.05;
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// Backing field for all genetic individuals in the current genration.
        /// </summary>
        private List<GeneticIndividual> individuals;

        /// <summary>
        /// Backing field for all food sources in the current generation.
        /// </summary>
        private readonly List<FoodSource> foodSources;

        /// <summary>
        /// Backing field for the statistics of this genetic algorithm.
        /// </summary>
        private static GeneticStatistics? statistics;

        /// <summary>
        /// Random number generator to determine genes, finding food, crossover, and mutation
        /// </summary>
        private static Random? random;
        #endregion
    }

}
