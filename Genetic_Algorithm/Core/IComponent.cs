using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Genetic_Algorithm.Core {
    public interface IComponent {

        /// <summary>
        /// Whether this sprite component is currently active.
        /// Updates the visibility when setting this property.
        /// </summary>
        bool IsActive { get; set; }

        /// <summary>
        /// The entity this component is attached to.
        /// </summary>
        IEntity Entity { get; set; }

        /// <summary>
        /// Update method to call in intervals
        /// </summary>
        /// <param name="deltaTime"></param>
        void Update(double deltaTime);
    }
}
