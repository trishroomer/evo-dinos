using System.Collections.Generic;
using System.Windows;

namespace Genetic_Algorithm.Core {
    public interface IEntity {

        #region --- Public properties ---
        /// <summary>
        /// The name of the entity in order to identify it
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// The current position of the entity
        /// </summary>
        Point Position { get; set; }

        /// <summary>
        /// The current rotation of the entity
        /// </summary>
        double Rotation { get; set; }

        /// <summary>
        /// The scene this entity is in
        /// </summary>
        IScene Scene { get; set; }

        /// <summary>
        /// The ui element representing the element
        /// </summary>
        UIElement Element { get; }

        /// <summary>
        /// Collection of all attached components to this entity
        /// </summary>
        IEnumerable<IComponent> Components { get; }

        #endregion

        #region --- Update method ---
        /// <summary>
        /// Update method to call in intervals and update this entity's properties
        /// </summary>
        /// <param name="deltaTime"></param>
        void Update(double deltaTime);
        #endregion

        #region --- Public methods --- 
        /// <summary>
        /// Method to attach a component to this entity
        /// </summary>
        /// <param name="component"></param>
        void AddComponent(IComponent component);

        /// <summary>
        /// Method to remove a component from this entity
        /// </summary>
        /// <param name="component"></param>
        void RemoveComponent(IComponent component);

        /// <summary>
        /// Retrieve a component of a certain type
        /// </summary>
        /// <typeparam name="T">component type</typeparam>
        /// <returns>component of the queried type, or null if no such component exists</returns>
        T GetComponent<T>() where T : class;

        /// <summary>
        /// Adds a visual element to the entity
        /// </summary>
        /// <param name="elem">child element to add</param>
        void AddChild(UIElement elem);

        /// <summary>
        /// Removes a visual element from the entity
        /// </summary>
        /// <param name="elem">child element to remove</param>
        void RemoveChild(UIElement elem);
        #endregion
    }
}
