using Genetic_Algorithm.Core;
using System.Windows.Controls;

namespace Genetic_Algorithm.Components {
    public class SpriteComponent : IComponent {

        #region --- Constructor ---
        /// <summary>
        /// Creates a new sprite component with a given image and positions it in the panel.
        /// </summary>
        /// <param name="img"></param>
        public SpriteComponent(Image img) {
            image = img;
            Panel.SetZIndex(image, 10);
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// <inheritdoc cref="IComponent.IsActive"/>
        /// </summary>
        public bool IsActive {
            get => isActive;
            set {
                isActive = value;
                UpdateVisibility();
            }
        }

        /// <summary>
        /// <inheritdoc cref="IComponent.Entity"/>
        /// </summary>
        public IEntity Entity {
            get => entity;
            set {
                entity?.RemoveChild(image);
                entity = value;
                UpdateVisibility();
            }
        }

        /// <summary>
        /// The name for this sprite component in order to identify it.
        /// </summary>
        public string Name { 
            get => name; 
            set => name = value; 
        }
        #endregion

        #region --- Update method ---
        /// <summary>
        /// Update method which is called in intervals and
        /// positions this sprite component inside of the canvas.
        /// </summary>
        /// <param name="deltaTime"> elapsed time within the last frame </param>
        public void Update(double deltaTime) {
            if (entity != null && IsActive) {
                Canvas.SetLeft(image, -image.Width / 2.0);
                Canvas.SetTop(image, -image.Height / 2.0);
            }
        }
        #endregion

        #region --- Private methods ---
        private void UpdateVisibility() {
            if (entity != null && IsActive) {
                Canvas.SetLeft(image, entity.Position.X - image.Width / 2.0);
                Canvas.SetTop(image, entity.Position.Y - image.Width / 2.0);
                Panel.SetZIndex(image, 10);
                entity.AddChild(image);
            } else {
                entity?.RemoveChild(image);
            }
        }

        void IComponent.Update(double deltaTime) {
            if (entity != null && IsActive) {
                Canvas.SetLeft(image, -image.Width / 2.0);
                Canvas.SetTop(image, -image.Height / 2.0);
            }
        }
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// Backing field for <see cref="IsActive"/>
        /// </summary>
        private bool isActive = true;

        /// <summary>
        /// Backing field for <see cref="Entity"/>
        /// </summary>
        private IEntity entity;

        /// <summary>
        /// Backing field for <see cref="Name"/>
        /// </summary>
        private string name;

        /// <summary>
        /// The image representing this component
        /// </summary>
        private readonly Image image;
        #endregion
    }



}
