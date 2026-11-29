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

namespace Поиск_в_списке
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static List<string> categories = new List<string>
        {
            "Учебник",
            "Книга",
            "Журнал"
        };


        private ObservableCollection<Product> products = new ObservableCollection<Product>
        {
        new Product
        {
            Name = "Алгебра. 9 класс",
            Category = categories[0],
            Author = "Ю. Н. Макарычев",
            Year = 2018,
            Rating = 4.5
        },
        new Product
        {
            Name = "Общая биология. 10 класс",
            Category = categories[0],
            Author = "А. А. Каменский",
            Year = 2020,
            Rating = 4.4
        },
        new Product
        {
            Name = "История России. 8 класс",
            Category = categories[0],
            Author = "А. А. Данилов",
            Year = 2019,
            Rating = 4.3
        },
        new Product
        {
            Name = "Три товарища",
            Category = categories[1],
            Author = "Эрих Мария Ремарк",
            Year = 1936,
            Rating = 4.5
        },
        new Product
        {
            Name = "Мастер и Маргарита",
            Category = categories[1],
            Author = "Михаил Булгаков",
            Year = 1967,
            Rating = 4.9
        },
        new Product
        {
            Name = "1984",
            Category = categories[1],
            Author = "Джордж Оруэлл",
            Year = 1949,
            Rating = 4.7
        },
        new Product
        {
            Name = "Наука и жизнь",
            Category = categories[2],
            Author = "Редакция «Наука и жизнь»",
            Year = 2023,
            Rating = 4.6
        },
        new Product
        {
            Name = "Вокруг света",
            Category = categories[2],
            Author = "Редакция «Вокруг света»",
            Year = 2024,
            Rating = 4.5
        },
        new Product
        {
            Name = "Юный техник",
            Category = categories[2],
            Author = "Редакция «Юный техник»",
            Year = 2022,
            Rating = 4.4
        }
        };

        private Product? updatingProduct;
        public MainWindow()
        {
            InitializeComponent();

            ComboBoxCategories.ItemsSource = categories;
            ComboBoxCategoriesAdd.ItemsSource = categories;
            ComboBoxUpdateCategories.ItemsSource= categories;

            ListOfProducts.ItemsSource = products;
        }
        private void ComboBoxCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                var searchString = StringSearch.Text;
                var category = (string)comboBox.SelectedItem ?? string.Empty;

                var result = FilteringProducts(searchString, category);

                ListOfProducts.ItemsSource = result;

            }
        }

        private List<Product> FilteringProducts(string searchString, string category)
        {
            var result = from product in products
                         where product.Name.Contains(searchString, StringComparison.CurrentCultureIgnoreCase) ||
                               product.Author.Contains(searchString, StringComparison.CurrentCultureIgnoreCase)
                         select product;

            if (!string.IsNullOrEmpty(category))
            {
                result = result.Where(products => products.Category == category);
            }

            return [.. result];
        }


        private void TextSearching_Changing(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBoxSearchString)
            {
                var searchString = StringSearch.Text;
                var category = (string)ComboBoxCategories.SelectedItem ?? string.Empty;

                var result = FilteringProducts(searchString, category);

                ListOfProducts.ItemsSource = result;
            }

        }

        private bool ValidateInputs(TextBox tbName, TextBox tbAuthor, TextBox tbYear, TextBox tbRating)
        {
            bool isValid = true;

            
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                tbName.Foreground = Brushes.Red;
                isValid = false;
            }
            else tbName.ClearValue(Control.ForegroundProperty);

            
            if (string.IsNullOrWhiteSpace(tbAuthor.Text))
            {
                tbAuthor.Foreground = Brushes.Red;
                isValid = false;
            }
            else tbAuthor.ClearValue(Control.ForegroundProperty);


            if (!int.TryParse(tbYear.Text, out var year) || year <= 0 || year > 2026)
            {
                tbYear.Foreground = Brushes.Red;
                isValid = false;
            }
            else tbYear.ClearValue(Control.ForegroundProperty);


            if (!double.TryParse(tbRating.Text, out var rating) || rating < 1 || rating > 5)
            {
                tbRating.Foreground = Brushes.Red;
                isValid = false;
            }
            else tbRating.ClearValue(Control.ForegroundProperty);

            return isValid;
        }
        private void ButtonAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var nameProduct = TextBoxNameProduct.Text;
            var autorProduct = TextBoxAutorProduct.Text;
            var raitingProduct = TextBoxRaitingProduct.Text;
            var yearProduct = TextBoxYearProduct.Text;
            var category = (string)ComboBoxCategoriesAdd.SelectedItem;

            if (!ValidateInputs(TextBoxNameProduct, TextBoxAutorProduct, TextBoxRaitingProduct, TextBoxYearProduct))
                return;
            if (string.IsNullOrEmpty(category))
                return;


            var product = new Product
            {
                Name = nameProduct,
                Author = autorProduct,
                Rating = double.Parse(raitingProduct),
                Year = int.Parse(yearProduct),
                Category = category,
            };

            products.Add(product);
            ListOfProducts.ItemsSource = FilteringProducts(StringSearch.Text, (string)ComboBoxCategories.SelectedItem);

            TextBoxNameProduct.Text = string.Empty;
            TextBoxAutorProduct.Text = string.Empty;
            TextBoxRaitingProduct.Text = string.Empty;
            TextBoxYearProduct.Text = string.Empty;
            ComboBoxCategoriesAdd.SelectedItem = null;
        }
        private void ListBoxProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is Product product)
            {
                updatingProduct = product;
                UpdatingForm.Visibility = Visibility.Visible;

                TextBoxUpdateNameProduct.Text = product.Name;
                TextBoxUpdateAutorProduct.Text = product.Author;
                TextBoxUpdateYearProduct.Text = product.Year.ToString();
                TextBoxUpdateRaitingProduct.Text = product.Rating.ToString();
                ComboBoxUpdateCategories.SelectedItem = product.Category;
            }
            else
            {
                UpdatingForm.Visibility = Visibility.Hidden;
                updatingProduct = null;
            }
        }

        private void ButtonUpdateProduct_Click(object sender, RoutedEventArgs e)
        {
            if (updatingProduct == null) return;

            var name = TextBoxUpdateNameProduct.Text;
            var author = TextBoxUpdateAutorProduct.Text;
            var yearText = TextBoxUpdateYearProduct.Text;
            var ratingText = TextBoxUpdateRaitingProduct.Text;
            var category = ComboBoxUpdateCategories.SelectedItem as string;

            if (!ValidateInputs(TextBoxUpdateNameProduct, TextBoxUpdateAutorProduct, TextBoxUpdateYearProduct, TextBoxUpdateRaitingProduct))
                return;

            updatingProduct.Name = name;
            updatingProduct.Author = author;
            updatingProduct.Year = int.Parse(yearText);
            updatingProduct.Rating = double.Parse(ratingText);
            updatingProduct.Category = category;

            ListOfProducts.ItemsSource = FilteringProducts(StringSearch.Text,
                                                          (string)ComboBoxCategories.SelectedItem);

            UpdatingForm.Visibility = Visibility.Hidden;
            updatingProduct = null;
            ListOfProducts.SelectedItem = null;
        }

        private void ButtonDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
           
            if (sender is Button button && button.DataContext is Product productToDelete)
            {
                products.Remove(productToDelete);

                if (updatingProduct == productToDelete)
                {
                    UpdatingForm.Visibility = Visibility.Hidden;
                    updatingProduct = null;
                }

                ListOfProducts.ItemsSource = FilteringProducts(StringSearch.Text,
                                                              (string)ComboBoxCategories.SelectedItem);
            }
        }

    }

}
    