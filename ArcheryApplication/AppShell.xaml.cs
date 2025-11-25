using ArcheryApplication.Views;

namespace ArcheryApplication
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("BowDetailsPage", typeof(BowDetailsPage));
            Routing.RegisterRoute(nameof(EditBowPage), typeof(EditBowPage));
            Routing.RegisterRoute("TrainingsPage", typeof(TrainingsPage));
            Routing.RegisterRoute(nameof(TrainingDetailsPage), typeof(TrainingDetailsPage));
            Routing.RegisterRoute(nameof(CreateTrainingPage), typeof(CreateTrainingPage));
            Routing.RegisterRoute(nameof(RoundPage), typeof(RoundPage));
        }
    }
}
