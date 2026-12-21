using Genetic_Algorithm.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Genetic_Algorithm.Main {
    public class FoodSource : Entity {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new food source
        /// </summary>
        public FoodSource() {
            individuals = new List<GeneticIndividual>();
        }
        #endregion

        #region --- Public properties ---

        /// <summary>
        /// The arrival position of a genetic individual on the left side of this food source 
        /// </summary>
        public Vector ArrivalPositionA {
            get => arrivalPositionA;
            set => arrivalPositionA = value;
        }

        /// <summary>
        /// The arrival position of a genetic individual on the right side of this food source
        /// </summary>
        public Vector ArrivalPositionB {
            get => arrivalPositionB;
            set => arrivalPositionB = value;
        }

        /// <summary>
        /// The list of genetic individuals who have found this food source
        /// </summary>
        public List<GeneticIndividual> Individuals {
            get => individuals;
        }
        #endregion

        #region --- Manage individuals ---
        /// <summary>
        /// Method to attach a genetic individual to this food source when it is found by them
        /// </summary>
        /// <param name="individual"></param>
        public void AttachEntity(GeneticIndividual individual) {
            individuals.Add(individual);
        }

        /// <summary>
        /// Method to detach all attached genetic individuals from this food source.
        /// Invoked when moving on to a new generation.
        /// </summary>
        public void DetachIndividuals() {
            individuals.Clear();
        }

        /// <summary>
        /// Whether this food source can still be found by a genetic individual,
        /// which is the case if there are less than two of them attached already.
        /// </summary>
        /// <returns></returns>
        public bool IsAvailable() {
            return individuals.Count < 2;
        }
        #endregion

        #region --- Private members ---
        /// <summary>
        /// Backing field for the arrival position on the left side.
        /// </summary>
        private Vector arrivalPositionA;

        /// <summary>
        /// Backing field for the arrival position on the right side.
        /// </summary>
        private Vector arrivalPositionB;

        /// <summary>
        /// List of all individuals currently attached to this food source.
        /// </summary>
        private List<GeneticIndividual> individuals;
        #endregion
    }
}
