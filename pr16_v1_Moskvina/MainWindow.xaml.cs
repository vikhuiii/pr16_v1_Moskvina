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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace pr16_v1_Moskvina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> student = new List<string>();
        public List<string> groups=new List<string>();
        
        public MainWindow()
        {
            InitializeComponent();
            UpdateDataGrid();
        }
        public class StudentView
        {
            public string LastName { get; set; }
            public string Group { get; set; }
        }
        private void UpdateDataGrid()
        {
            if (cmbSort.SelectedIndex == 1)
            {
                for (int i = 0; i < student.Count - 1; i++)
                {
                    for (int j = i + 1; j < student.Count; j++)
                    {
                        if (student[i].CompareTo(student[j]) > 0)
                        {
                            string tmpName = student[i];
                            string tmpGroup = groups[i];
                            student[i] = student[j];
                            groups[i] = groups[j];
                            student[j] = tmpName;
                            groups[j] = tmpGroup;
                        }
                    }
                }
            }
            List<StudentView> displayList = new List<StudentView>();

            for (int i = 0; i < student.Count; i++)
            {
                if (cmbFilter.SelectedIndex == 1 && groups[i] != "ПР-21") continue;
                if (cmbFilter.SelectedIndex == 2 && groups[i] != "ПР-22") continue;
                if (cmbFilter.SelectedIndex == 3 && groups[i] != "ПР-23") continue;

                displayList.Add(new StudentView { LastName = student[i], Group = groups[i] });
            }

            dgStudents.ItemsSource = displayList;
            txtStatus.Text = "Всего: " + displayList.Count;
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtinput.Text.Trim();

            if (!string.IsNullOrEmpty(input))
            {
                string group = "";
                if (cmbGroup.SelectedIndex == 0) group = "ПР-21";
                if (cmbGroup.SelectedIndex == 1) group = "ПР-22";
                if (cmbGroup.SelectedIndex == 2) group = "ПР-23";

                student.Add(input);
                groups.Add(group);

                UpdateDataGrid();
                txtinput.Text = "";

            }
            else { MessageBox.Show("Введите фамилию"); return; }
        }
        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            if (student.Count <= 0)
            {
                MessageBox.Show("В листе уже ничего нет");
                return;
            }
            else
            {
                student.Clear();
                UpdateDataGrid();
            }
        }
        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }
        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }
    }
}
