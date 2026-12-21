using Genetic_Algorithm.Components;
using Genetic_Algorithm.Core;
using Genetic_Algorithm.Main;
using Genetic_Algorithm.Steering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Genetic_Algorithm {
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application {

        #region --- Main ---
        [STAThread]
        public static void Main() {
            var app = new App();
            app.InitializeComponent();
            app.Execute();
        }

        public App() {
            mainWindow = new MainWindow(this);
            scene = new Scene(mainWindow.MainCanvas);
            mainWindow.DataContext = scene;
            geneticAlgorithm = new GeneticAlgorithm(this);
            emotes = new List<Emote>();
        }

        private void Execute() {
            // Run the genetic algorithm until its maximum generation.
            // Information for every generation will be stored.
            geneticAlgorithm.Execute();

            // Afterward, simulate the genetic algorithm visually.
            PrepareAnimation();
            mainWindow.Show();
            InitFoodSources();
            SimulateGeneration(1);

            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(10), DispatcherPriority.Normal, OnTimeout, this.Dispatcher);
            timer.Start();
            Run();
        }
        #endregion

        #region --- Public properties ---
        public static int CurrentGeneration { 
            get => currentGeneration;
            set => currentGeneration = value;
        }

        public IScene Scene { get => scene; }
        public static GeneticAlgorithm GeneticAlgorithm { get => geneticAlgorithm; }
        #endregion

        #region --- World population ---
        private void InitFoodSources() {
            // Add food to the scene. They are set from the beginning and will never move.
            int foodX = 150;
            int foodY = 350;
            foreach (FoodSource foodSource in geneticAlgorithm.FoodSources) {
                foodSource.AddComponent(new SpriteComponent(FindResource("Food") as Image));
                foodSource.Position = new Point(foodX, foodY);

                // I do not want the individuals to stand on top of each other when they have arrived
                int offsetA = 45;
                int offsetB = 5;
                foodSource.ArrivalPositionA = new Vector(foodX - offsetA, foodY);
                foodSource.ArrivalPositionB = new Vector(foodX + offsetB, foodY);
                
                foodX += 100; 
                foodSource.Scene = scene;
            }
        }

        public void SimulateGeneration(int generation) {
            // Retrieve the last generation of individuals.
            List<GeneticIndividual> individuals = geneticAlgorithm.Statistics.GetGeneration(generation);
            if (individuals == null) return;

            // Clear emotes from previous generation
            foreach (Emote emote in emotes) {
                scene.RemoveEntity(emote);
            }
            emotes.Clear();

            int individualX = 100;
            int individualY = 300;
            foreach (GeneticIndividual individual in individuals) {
                SetMoveBehaviour(individual);
                individual.Position = new Point(individualX, individualY);
                individualX += 20;
                individual.Scene = scene;

                Emote emote = individual.Emote;
                emote.Position = individual.GetEmotePosition();
                emote.Scene = scene;
                emotes.Add(emote);
            }
            currentGeneration = generation;
        }

        private static void SetMoveBehaviour(GeneticIndividual individual) {
            // The individual will move towards the food source that they have found.
            if (individual.FoodSource != null) {
                individual.AddComponent(new MoveComponent() {
                    Velocity = new Vector(100, 100),
                    MaximumVelocity = 100,
                    Acceleration = new Vector(100, 100),
                    MaximumAcceleration = 100,
                    PositionSteering = new Arrive() { Target = individual.FoodSource }
                });
                // If they have not found any food, they will just wander around.
            } else {
                individual.AddComponent(new MoveComponent() {
                    Velocity = new Vector(10, 10),
                    PositionSteering = new Wander()
                });
            }
        }
        #endregion

        #region --- Update function ---
        private void OnTimeout(object sender, EventArgs e) {
            List<GeneticIndividual> individuals = geneticAlgorithm.Statistics.GetGeneration(currentGeneration);
            foreach (GeneticIndividual individual in individuals) {
                HandleAnimation(individual);
                individual.Emote.Position = individual.GetEmotePosition();
            }
            double interval = 10 / 1000.0;
            scene.Update(interval);
        }
        #endregion

        #region --- Animation ---
        private void PrepareAnimation() {
            // The sprite sheets are actually directories with files, each containing a single key frame
            string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string altruisticSheet = Path.Combine(currentDirectory, "Resources\\Sheets\\AltruisticSheet\\");
            string selfishSheet = Path.Combine(currentDirectory, "Resources\\Sheets\\SelfishSheet\\");

            int frames = 6;
            int framesPerKeyFrame = 30;
            bool loopable = true;
            altruisticAnimation = new SpriteAnimation(altruisticSheet, frames, framesPerKeyFrame, loopable);
            selfishAnimation = new SpriteAnimation(selfishSheet, frames, framesPerKeyFrame, loopable);
        }

        private void HandleAnimation(GeneticIndividual individual) {

            // --- Handle animation of emotes ---
            MoveComponent moveComponent = individual.GetComponent<MoveComponent>();
            IPositionSteering steering = moveComponent.PositionSteering;
            if (moveComponent != null) {

                // If the individual is actually walking towards a food source...
                if (individual.FoodSource != null) {

                    Arrive arriveSteering = (Arrive)steering;
                    if (arriveSteering.Arrived) {
                        // ... it only emotes after arriving.
                        HandleAnimation(individual.Emote, individual.Emote.Animation);
                        // And we are returning here so the individual's move animation is not updated any more.
                        return; 
                    }
                } else { // If the individual is just wandering around it emotes the entire time
                    HandleAnimation(individual.Emote, individual.Emote.Animation);
                }
            }

            // --- Handle animation of individuals ---
            if (individual.Behaviour == SocialBehaviour.ALTRUISTIC) {
                HandleAnimation(individual, altruisticAnimation);
            } else {
                HandleAnimation(individual, selfishAnimation);
            }
        }

        private void HandleAnimation(Entity entity, SpriteAnimation animation) {
            Image image = new Image {
                Source = animation.GetCurrentFrame()
            };

            SpriteComponent currentSprite = entity.GetComponent<SpriteComponent>();
            if (currentSprite != null) {
                entity.RemoveComponent(currentSprite);
            }
            SpriteComponent nextSprite = new SpriteComponent(image);
            entity.AddComponent(nextSprite);
        }
        #endregion

        #region --- Private fields ---
        private readonly MainWindow mainWindow;
        private static GeneticAlgorithm geneticAlgorithm;
        private Scene scene;
        private SpriteAnimation altruisticAnimation, selfishAnimation;
        private static int currentGeneration;
        private List<Emote> emotes;
        #endregion
    }
}
