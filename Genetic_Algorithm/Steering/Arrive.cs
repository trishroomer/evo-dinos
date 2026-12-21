using Genetic_Algorithm.Components;
using Genetic_Algorithm.Main;
using System.Collections.Generic;
using System.Windows;

namespace Genetic_Algorithm.Steering {
    public class Arrive : IPositionSteering {

        public FoodSource Target { 
            get => target; 
            set => target = value; 
        }

        public bool Arrived { get => arrived; }

        public void Apply(MoveComponent movement) {
            if (Target == null) return;
            Point targetPosition = GetPreciseTargetPosition(movement);

            var offset = targetPosition - movement.Position;
            var distance = offset.Length;
            
            if (distance < targetRadius) {
                movement.Velocity = new Vector(0, 0);
                arrived = true;    
            }

            double desiredSpeed;
            if (distance > slowRadius) {
                desiredSpeed = movement.MaximumAcceleration;
            } else {
                desiredSpeed = movement.MaximumAcceleration * (distance / slowRadius);
            }

            offset.Normalize();
            offset *= desiredSpeed;
            movement.Acceleration = offset - movement.Velocity;

            if (movement.Acceleration.Length > movement.MaximumAcceleration) {
                movement.Acceleration.Normalize();
                movement.Acceleration *= movement.MaximumAcceleration;
            }
        }

        public void Attached(MoveComponent self) {

        }

        public void Detached(MoveComponent self) {

        }

        private Point GetPreciseTargetPosition(MoveComponent movement) {
            double x = target.Position.X;
            double y = target.Position.Y;

            // Here I am checking whether this individual is meeting another one at the food source,
            // or if it is going to have the whole food source for itself. This determines whether
            // it will move towards an offset to the left or to the right of the food source.
            // I do not want them to stand on top of each other.
            List<GeneticIndividual> attachedEntities = App.GeneticAlgorithm.Statistics.GetAttachedIndividuals(target, App.CurrentGeneration);
            GeneticIndividual currentEntity = (GeneticIndividual) movement.Entity;

            if (attachedEntities.Contains(currentEntity)) {
                if (attachedEntities[0] != null && attachedEntities[0] == currentEntity) {
                    x = target.ArrivalPositionA.X;
                    y = target.ArrivalPositionA.Y;
                } else if (attachedEntities[1] != null && attachedEntities[1] == currentEntity) {
                    x = target.ArrivalPositionB.X;
                    y = target.ArrivalPositionB.Y;
                }
            }
            return new Point(x, y);
        }

        private FoodSource? target;
        private bool arrived;
        private readonly double slowRadius = 10.0;
        private readonly double targetRadius = 5.0;
    }
}
