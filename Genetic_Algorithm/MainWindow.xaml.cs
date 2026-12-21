using Genetic_Algorithm.Components;
using Genetic_Algorithm.Core;
using Genetic_Algorithm.Main;
using Genetic_Algorithm.Steering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Formats.Asn1.AsnWriter;

namespace Genetic_Algorithm {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        public MainWindow(App app) {
            this.app = app;
            InitializeComponent();
        }

        protected override void OnContentRendered(EventArgs e) {
            base.OnContentRendered(e);
            DisplayGenerationStats(1);
        }

        private void NextGenerationButton_Click(object sender, RoutedEventArgs e) {
            foreach (Entity entity in app.Scene.Entities.ToList()) {
                if (entity is GeneticIndividual) {
                    app.Scene.RemoveEntity(entity);
                }
            }
            int nextGeneration;
            if (App.CurrentGeneration == App.GeneticAlgorithm.MaxGeneration) {
                nextGeneration = 1;
            } else {
                nextGeneration = App.CurrentGeneration + 1;
            }

            GenerationTextBlock.SetCurrentValue(TextBlock.TextProperty, String.Format("Generation {0}/50", nextGeneration));
            DisplayGenerationStats(nextGeneration);
            app.SimulateGeneration(nextGeneration);
        }

        private void DisplayGenerationStats(int generation) {
            GeneticStatistics stats = App.GeneticAlgorithm.Statistics;
            int numberOfAltruistic = stats.GetNumberOfAltruistic(generation);
            int numberOfSelfish = stats.GetNumberOfSelfish(generation);
            NumberOfAltruistic.SetCurrentValue(TextBlock.TextProperty, String.Format("Altruistic Dinos: {0}", numberOfAltruistic));
            NumberOfSelfish.SetCurrentValue(TextBlock.TextProperty, String.Format("Selfish Dinos: {0}", numberOfSelfish));
        }

        private App app;

    }
}
