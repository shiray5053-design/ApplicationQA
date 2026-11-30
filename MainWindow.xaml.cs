using DAL.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BL;

namespace UI_WPF_QA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dgAllUnits.ItemsSource = new BL.ProjectBL().GetAllProjects();
        }
        private void LoadProjects()
        {
            dgAllUnits.ItemsSource = new ProjectBL().GetAllProjects();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Projects newProject = new Projects
            {
                Name = txtName.Text,
                Description = txtDescription.Text,
                CreatedAt = DateTime.Now
            };

            new ProjectBL().AddNewProject(newProject);

            txtName.Clear();
            txtDescription.Clear();
            LoadProjects();
        }
    }
}