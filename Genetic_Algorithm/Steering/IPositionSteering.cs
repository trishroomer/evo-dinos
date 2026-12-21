using Genetic_Algorithm.Components;

namespace Genetic_Algorithm.Steering {
    public interface IPositionSteering {

        /// <summary>
        /// Applies the steering behaviour to the component
        /// </summary>
        /// <param name="component"></param>
        public void Apply(MoveComponent component);

        /// <summary>
        /// Invoked when the component has been attached to this steering behaviour
        /// </summary>
        /// <param name="component"></param>
        public void Attached(MoveComponent component);

        /// <summary>
        /// Invoked when the component has been detached from this steering behaviour
        /// </summary>
        /// <param name="component"></param>
        public void Detached(MoveComponent component);
    }
}
