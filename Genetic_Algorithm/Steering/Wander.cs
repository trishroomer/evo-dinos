using Genetic_Algorithm.Components;
using System;
using System.Windows;

namespace Genetic_Algorithm.Steering {
    public class Wander : IPositionSteering {

        /// <summary>
        /// Creates a new wander behaviour
        /// </summary>
        public Wander() {
            wanderAngularVelo = 0.1 * (2.0f * random.NextDouble()) - 1.0f;
        }

        /// <summary>
        /// Offset distance of the center of the target circle from the entity's position
        /// </summary>
        private double CenterOffset { get; set; } = 150;

        /// <summary>
        /// Radius of the target circle
        /// </summary>
        private double WanderRadius { get; set; } = 60;

        /// <summary>
        /// Maximum angular velocity for the target point to move on the target circle
        /// </summary>
        private double MaximumAngularVelocity { get; set; } = 0.1;

        /// <summary>
        /// Maximum angular acceleration for the target point to move on the target circle
        /// </summary>
        private double MaximumAngularAcceleration { get; set; } = 0.3;

        /// <inheritdoc cref="IPositionSteering.Apply(MoveComponent)"/>
        public void Apply(MoveComponent self) {

            var currentPosition = self.Position;
            var desiredPosition = CalculateTargetPosition(self);

            var currentVelocity = self.Velocity;
            var desiredVelocity = desiredPosition - currentPosition;

            var accel = (desiredVelocity - currentVelocity);
            self.Acceleration = accel;

            double newAngularAccel = MaximumAngularAcceleration * (2.0 * random.NextDouble() - 1.0);
            wanderAngularAccel = newAngularAccel;// 0.5 * wanderAngularAccel + 0.5 * newAngularAccel;
            wanderAngularVelo += 0.5 * wanderAngularAccel;
            wanderAngularVelo = Math.Clamp(wanderAngularVelo, -MaximumAngularVelocity, MaximumAngularVelocity);
            wanderAngle += 0.5 * wanderAngularVelo;
        }

        /// <summary>
        /// Helper method to calculate the current position of the target circle
        /// </summary>
        /// <param name="self">movement component</param>
        /// <returns>center of the target circle</returns>
        private Point CalculateCircleCenter(MoveComponent self) {
            var currentPosition = self.Position;

            // Calculate the direction we're facing from the rotation
            double currentRotation = ToRadians(self.Rotation);
            var faceDirection = new Vector(Math.Cos(currentRotation), Math.Sin(currentRotation));

            // Calculate the center of a circle right in front of you
            return currentPosition + CenterOffset * faceDirection;
        }

        /// <summary>
        /// Helper method to calculate the current position of the seek target
        /// </summary>
        /// <param name="self">movement component</param>
        /// <returns>point to seek to</returns>
        private Point CalculateTargetPosition(MoveComponent self) {

            // Calculate the center of a circle right in front of you
            var center = CalculateCircleCenter(self);

            // Calculate the current point on the circle
            double currentRotation = ToRadians(self.Rotation);
            double circleAngle = wanderAngle + currentRotation;

            var circlePoint = WanderRadius * new Vector(Math.Cos(circleAngle), Math.Sin(circleAngle));

            // The point on the circle is our desired position
            return center + circlePoint;

        }

        /// <summary>
        /// <inheritdoc cref="IPositionSteering.Attached"/>
        /// </summary>
        public void Attached(MoveComponent movement) {

        }

        /// <summary>
        /// <inheritdoc cref="IPositionSteering.Removed"/>
        /// </summary>
        public void Detached(MoveComponent movement) {
        
        }

        /// <summary>
        /// Converts an angle to radians
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        private static double ToRadians(double angle) {
            return angle * Math.PI / 180.0;
        }

        #region --- private fields ---
        private readonly Random random = new Random();
        private double wanderAngle = 0.0;
        private double wanderAngularVelo;
        private double wanderAngularAccel;
        #endregion
    }
}
