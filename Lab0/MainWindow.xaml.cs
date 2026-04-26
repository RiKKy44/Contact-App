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

namespace ContactManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private ObservableCollection<Contact> Contacts { get; set; }
    public MainWindow()
    {
        InitializeComponent();

        Contacts = new ObservableCollection<Contact>();

        DataContext = this;


    }

    private void MenuItem_Exit(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void MenuItem_AddContact(object sender, RoutedEventArgs e)
    {
        
    }

    private void MenuItem_ClearContacts(object sender, RoutedEventArgs e)
    {

    }

    private void MenuItem_About(object sender, RoutedEventArgs e)
    {

    }
}