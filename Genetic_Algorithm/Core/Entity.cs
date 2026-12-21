using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Genetic_Algorithm.Core {
    public class Entity : IEntity {

        #region --- Public properties ---
        /// <inheritdoc cref="IEntity.Name"/>
        public string Name { get; set; }
        
        /// <inheritdoc cref="IEntity.Position"/>
        public Point Position { 
            get => position; 
            set {
                position = value;
                Canvas.SetLeft(canvas, position.X);
                Canvas.SetTop(canvas, position.Y);
            }
        }

        /// <inheritdoc cref="IEntity.Rotation"/>
        public double Rotation {
            get => rotation;
            set {
                rotation = value;
                canvas.RenderTransform = new RotateTransform(rotation);
            }
        }

        /// <inheritdoc cref="IEntity.Scene"/>
        public IScene Scene { 
            get => scene;
            set { 
                if (scene != null) {
                    scene.RemoveEntity(this);
                }
                scene = value;
                if (scene != null) {
                    scene.AddEntity(this);
                }
            }
        }

        /// <inheritdoc cref="IEntity.Element"/>
        public UIElement Element => canvas;

        /// <inheritdoc cref="IEntity.Components"/>
        public IEnumerable<IComponent> Components => components;
        #endregion

        #region --- Update method ---
        public void Update(double deltaTime) {
            foreach (var component in components.Where(x => x.IsActive)) {
                component.Update(deltaTime);
            }
        }
        #endregion

        #region --- Public methods ---
        /// <inheritdoc cref="IEntity.AddComponent(IComponent)"/>
        public void AddComponent(IComponent component) {
            component.Entity = this;
            components.Add(component);
        }

        /// <inheritdoc cref="IEntity.RemoveComponent(IComponent)"/>
        public void RemoveComponent(IComponent component) {
            component.Entity = null;
            components.Remove(component);
        }
        
        /// <inheritdoc cref="=IEntity.GetComponent{T}"/>
        public T GetComponent<T>() where T : class {
            return components.Where(x => x.GetType() == typeof(T)).FirstOrDefault() as T;
        }

        /// <summary>
        /// Method to add a child element to this entity
        /// </summary>
        /// <param name="elem"></param>
        public void AddChild(UIElement elem) {
            canvas.Children.Add(elem);
        }

        /// <summary>
        /// Method to remove a child element to this entity
        /// </summary>
        /// <param name="elem"></param>
        public void RemoveChild(UIElement elem) {
            canvas.Children.Remove(elem);
        }
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// Backing field for <see cref="Position"/> property
        /// </summary>
        private Point position;

        /// <summary>
        /// Backing field for <see cref="Rotation"/> property
        /// </summary>
        private double rotation;

        /// <summary>
        /// Backing field for <see cref="Scene"/> property
        /// </summary>
        private IScene scene;

        /// <summary>
        /// The visual representation of the entity
        /// backing field for <see cref="Element"/> property
        /// </summary>
        private readonly Canvas canvas = new Canvas();

        /// <summary>
        /// All attached components to this entity 
        /// </summary>
        private readonly List<IComponent> components = new List<IComponent>();
        #endregion
    }
}
