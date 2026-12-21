using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace Genetic_Algorithm.Core {

    public class Scene : IScene {

        #region --- Constructor ---
        public Scene(Canvas c) {
            canvas = c;
        }
        #endregion

        #region --- Public properties ---
        /// <summary>
        /// Collection of all entities in this scene
        /// </summary>
        public IEnumerable<IEntity> Entities {
            get => entities;
        }
        #endregion

        #region --- Update method ---
        /// <inheritdoc cref="IScene.Update(double)"/>
        public void Update(double deltaTime) {
            var allEntities = entities.ToList();
            allEntities.ForEach(x => Panel.SetZIndex(x.Element, (int)x.Position.Y));
            allEntities.ForEach(x => x.Update(deltaTime));
        }
        #endregion

        #region --- Public methods ---
        /// <inheritdoc cref="IScene.AddEntity(IEntity)"/>
        /// <exception cref="InvalidOperationException"></exception>
        public void AddEntity(IEntity entity) {
            if (entity.Scene != this) {
                throw new InvalidOperationException("The entity needs to be attached to this scene first.");
            }

            entities.Add(entity);
            canvas.Children.Add(entity.Element);
        }

        /// <inheritdoc cref="IScene.RemoveEntity(IEntity)"/>
        public void RemoveEntity(IEntity entity) {
            if (!entities.Contains(entity)) return;

            entities.Remove(entity);
            canvas.Children.Remove(entity.Element);
        }

        /// <inheritdoc cref="IScene.FindByName(string)"/>
        public IEntity FindByName(string name) {
            return entities.Where(x => x.Name == name).FirstOrDefault();
        }
        #endregion

        #region --- Private fields ---
        /// <summary>
        /// The main canvas of the scene
        /// </summary>
        private readonly Canvas canvas;

        /// <summary>
        /// Collection of all entities in this scene
        /// </summary>
        private readonly List<IEntity> entities = new List<IEntity>();
        #endregion
    }
}
