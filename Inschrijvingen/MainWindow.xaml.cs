using Inschrijvingen.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Inschrijvingen
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            LoadOlodsInListBox();
        }

        private void LoadOlodsInListBox()
        {
            List<Olod> db = CreateOlodList();

            olodListBox.Items.Clear();

            foreach (Olod olod in db)
            {
                olodListBox.Items.Add(olod);
            }
        }

        private List<Olod> CreateOlodList()
        {
            return new List<Olod>()
            {
                new Olod() {
                    Name = "C# Essentials",
                    Credits = 7
                },
                new Olod() {
                    Name = "C# Advanced",
                    Credits = 6
                },
                new Olod() {
                    Name = "C# Web1",
                    Credits = 7
                },
                new Olod() {
                    Name = "C# Mobile",
                    Credits = 6
                },
                new Olod() {
                    Name = "C# Web2",
                    Credits = 4
                },
            };
        }

        private void OnOlodSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int sum = 0;

            foreach(object item in olodListBox.SelectedItems)
            {
                //try
                //{
                //    //Olod olod = (Olod)item; //Gooit exception indien faalt
                //      ...
                //}
                //catch (Exception)
                //{
                //    throw;
                //}

                Olod olod = item as Olod; //Cast object naar type Olod
                //Test of cast geslaagd is
                if(olod is not null)
                {
                    sum += olod.Credits;
                }
            }

            creditsTextBlock.Text = sum.ToString();
        }

        private void OnSubscribeClicked(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(nameTextBox.Text)) 
            {
                MessageBox.Show("Geef eerst een naam in.");
                return;
            }

            if(birthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Selecteer eerst de geboortedatum.");
                return;
            }

            if(mRadioButton.IsChecked == false && vRadioButton.IsChecked == false && xRadioButton.IsChecked == false)
            {
                MessageBox.Show("Selecteer eerst een geslacht.");
                return;
            }

            if (secundaryCheckBox.IsChecked == false && higherCheckBox.IsChecked == false)
            {
                MessageBox.Show("Selecteer minstens één diploma.");
                return;
            }

            if (olodListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecteer minstens één olod.");
                return;
            }

            Student newStudent = new Student();
            newStudent.Name = nameTextBox.Text;
            newStudent.BirthDate = birthDatePicker.SelectedDate.Value;

            if (mRadioButton.IsChecked == true)
            {
                newStudent.Sex = 'M';
            }
            else if (vRadioButton.IsChecked == true)
            {
                newStudent.Sex = 'F';
            }
            else if (xRadioButton.IsChecked == true)
            {
                newStudent.Sex = 'X';
            }

            foreach (object item in olodListBox.SelectedItems)
            {
                //Cast object naar Olod:
                Olod olod = item as Olod;

                //Controleer of cast gelukt is:
                if(olod is not null)
                {
                    //Schrijf student in voor olod:
                    newStudent.SubscribeTo(olod);
                }
            }

            studentComboxBox.Items.Add(newStudent);

            InitScreen();
        }

        private void studentComboxBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Cast naar Student:
            Student student = studentComboxBox.SelectedItem as Student;

            //Controleer selectie: 
            if (student is not null)
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine($"Naam: {student.Name}");
                builder.AppendLine($"Gebroortedatum: {student.BirthDate.ToLongDateString()}");
                builder.AppendLine($"Sex: {student.Sex}");
                builder.AppendLine($"Olods: {student.GetOlodSummary()}");

                studentTextBlock.Text = builder.ToString();
            }
            else
            {
                studentTextBlock.Text = "";
            }
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if(studentComboxBox.SelectedItem is not null)
            {
                studentComboxBox.Items.Remove(studentComboxBox.SelectedItem);
            }
            //OF:
            //if (studentComboxBox.SelectedIndex != -1)
            //{
            //    studentComboxBox.Items.RemoveAt(studentComboxBox.SelectedIndex);
            //}
        }

        private void InitScreen()
        {
            nameTextBox.Clear(); //of: nameTextBox.Text = "";
            birthDatePicker.SelectedDate = null;
            mRadioButton.IsChecked = false;
            vRadioButton.IsChecked = false;
            xRadioButton.IsChecked = false;
            secundaryCheckBox.IsChecked = false;
            higherCheckBox.IsChecked = false;

            olodListBox.SelectedItems.Clear();
            //OF:
            //olodListBox.SelectedIndex = -1;
        }

        private void nameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (nameTextBox.Text.Length == 0)
            {
                nameTextBox.Background = Brushes.Transparent;
            }
            else if(nameTextBox.Text.Length >= 6)
            {
                nameTextBox.Background = Brushes.LightGreen;
            }
            else if (nameTextBox.Text.Length < 6)
            {
                nameTextBox.Background = Brushes.LightCoral;
            }
        }
    }
}