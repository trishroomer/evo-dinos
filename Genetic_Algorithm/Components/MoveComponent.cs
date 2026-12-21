using Genetic_Algorithm.Core;
using Genetic_Algorithm.Steering;
using System.Windows;

namespace Genetic_Algorithm.Components {
    public class MoveComponent : IComponent {

        #region --- Public properties ---
        /// <summary>
        /// <inheritdoc cref="IComponent.IsActive"/>
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// <inheritdoc cref="IComponent.Entity"/>
        /// </summary>
        public IEntity Entity { get; set; }

        /// <summary>
        /// The current position of the entity this move component is attached to.
        /// </summary>
        public Point Position {
            get => Entity?.Position ?? new Point();
            set { if (Entity != null) Entity.Position = value; }
        }

        /// <summary>
        /// The current rotation of the entity this move component is attached to.
        /// </summary>
        public double Rotation {
            get => Entity?.Rotation ?? 0.0;
            set { if (Entity != null) Entity.Rotation = value; }
        }

        /// <summary>
        /// The positional steering behaviour of the entity this component is attached to.
        /// </summary>
        public IPositionSteering PositionSteering {
            get => positionSteering;
            set {
                positionSteering?.Detached(this);
                positionSteering = value;
                positionSteering?.Attached(this);
            }
        }
        #endregion

        #region --- Update method ---
        /// <summary>
        /// The update method which is called in intervals and 
        /// changes the entity's position and velocity over time.
        /// </summary>
        /// <param name="deltaTime"></param>
        public void Update(double deltaTime) {
            PositionSteering?.Apply(this);

            var velocity = Velocity + deltaTime * Acceleration;
            if (velocity.Length > MaximumVelocity) {
                velocity.Normalize();
                velocity *= MaximumVelocity;
            }
            Velocity = velocity;

            var position = Position + deltaTime * Velocity;
            Position = position;
        }
        #endregion

        #region --- Positional movement ---
        /// <summary>
        /// The current velocity of the entity.
        /// </summary>
        public Vector Velocity { get; set; }

        /// <summary>
        /// The current acceleration of the entity.
        /// </summary>
        public Vector Acceleration { get; set; }

        /// <summary>
        /// The maximum velocity the entity is allowed to reach.
        /// </summary>
        public double MaximumVelocity { get; set; } = 100.0;

        /// <summary>
        /// The maximum acceleration the entity is allowed to reach.
        /// </summary>
        public double MaximumAcceleration { get; set; } = 150.0;
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// Backing field for <see cref="PositionSteering"/>.
        /// </summary>
        private IPositionSteering? positionSteering;
        #endregion
    }
}
