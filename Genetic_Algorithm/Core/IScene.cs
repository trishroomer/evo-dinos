using System.Collections.Generic;

namespace Genetic_Algorithm.Core {
    public interface IScene {

        /// <summary>
        /// Update method to call in intervals and change the properties in this scene
        /// </summary>
        /// <param name="deltaTime"></param>
        void Update(double deltaTime);

        /// <summary>
        /// Method to add an entity to this scene
        /// </summary>
        /// <param name="entity"></param>
        void AddEntity(IEntity entity);

        /// <summary>
        /// Method to remove an entity from this scene
        /// </summary>
        /// <param name="entity"></param>
        void RemoveEntity(IEntity entity);

        /// <summary>
        /// Method to retrieve all entities in this scene
        /// </summary>
        IEnumerable<IEntity> Entities { get; }

        /// <summary>
        /// Method to access an entity in this scene by its name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        IEntity FindByName(string name);

    }
}
