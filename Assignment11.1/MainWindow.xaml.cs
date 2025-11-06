using Assignment11._1.Models;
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

namespace Assignment11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private BookContext _context = new BookContext();
        public MainWindow()
        {
            InitializeComponent();
            _context.Database.EnsureCreated();
            _context.SeedData();
            LoadBooks();
        }

        private void LoadBooks()
        {
            var books = _context.Books.ToList();
            BooksGrid.ItemsSource = books;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var book = new Book
            {
                ISBN = txtISBN.Text,
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Description = txtDescription.Text,
                YearPublished = int.TryParse(txtYear.Text, out int y) ? y : 0,
                Price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0
            };

            _context.Books.Add(book);
            _context.SaveChanges();
            LoadBooks();
        }

        private void UpdateBook_Click(object sender, RoutedEventArgs e)
        {
            var book = _context.Books.Find(txtISBN.Text);
            if (book != null)
            {
                book.Title = txtTitle.Text;
                book.Author = txtAuthor.Text;
                book.Description = txtDescription.Text;
                book.YearPublished = int.TryParse(txtYear.Text, out int y) ? y : 0;
                book.Price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0;

                _context.SaveChanges();
                LoadBooks();
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            var book = _context.Books.Find(txtISBN.Text);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                LoadBooks();
            }
        }

        private void RefreshBooks_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
        }
    }
}