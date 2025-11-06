using System.Collections.ObjectModel;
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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> ProduktList { get; set; }
        public List<string> kategorieProduktow {  get; set; }
        public MainWindow()
        {
            InitializeComponent();
            ProduktList = new ObservableCollection<Produkt>();
            ProduktList.Add(new Produkt("mleko", "nabiał"));
            ProduktList.Add(new Produkt("chleb", "pieczywo"));
            ProduktList.Add(new Produkt("jabłka", "owoce"));
            ProduktList.Add(new Produkt("gruszki",false, "owoce"));

            kategorieProduktow = new List<string>();
            kategorieProduktow.Add("nabiał");
            kategorieProduktow.Add("owoce");
            kategorieProduktow.Add("warzywa");
            kategorieProduktow.Add("pieczywo");
            kategoriaComboBoxItem.ItemsSource = kategorieProduktow;
           kategoriaComboBox2.ItemsSource = kategorieProduktow;
            DataContext = this; //bardzo ważne
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = nazwaTextBox.Text;
            bool dost = dostepnoscCheckBox.IsChecked == true;
            string kat = kategoriaComboBox2.Text;
            Produkt produkt = new Produkt(nazwa,dost,kat);
            ProduktList.Add(produkt);
        }
    }
}