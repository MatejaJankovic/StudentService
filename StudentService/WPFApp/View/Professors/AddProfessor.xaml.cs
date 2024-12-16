using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.ComponentModel;
using WPFApp.DTO;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using StudentService.Model.DAO;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddNewVehicle.xaml
    /// </summary>
    public partial class AddProfessor : Window
    {
        public ProfessorDTO ProfessorDto { get; set; }

        private ProfessorDAO _professorsDAO;

        public AddProfessor(ProfessorDAO professorDAO)
        {
            InitializeComponent();
            DataContext = this;
            ProfessorDto = new ProfessorDTO();
            _professorsDAO = professorDAO;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _professorsDAO.AddProfessor(ProfessorDto.ToProfessor());
            Close();
        }
    }
}