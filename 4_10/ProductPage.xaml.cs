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
using System.Data.Entity;

namespace _4_10
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        Users CurrentUser = new Users();
        public ProductPage(Users currentUser)
        {
            InitializeComponent();
            CurrentUser = currentUser;
            var currentProduct = Entities.GetContext().Products.Include(p => p.Suppliers).Include(p => p.Manufactures).Include(p => p.ProductTypes).ToList();
            ProductListView.ItemsSource = currentProduct;
            Update();
            if (CurrentUser == null)
            {
                UserName.Text = "Гость";
                UserRole.Text = "Гость";
                AdminPanel.Visibility = Visibility.Collapsed;
                AddBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                UserName.Text = CurrentUser.UserLastName + " " + CurrentUser.UserName + " " + CurrentUser.UserPatronymic;
                if (CurrentUser.UserRoleID == 1)
                {
                    UserRole.Text = "Авторизованный клиент";
                    AdminPanel.Visibility = Visibility.Collapsed;
                    AddBtn.Visibility = Visibility.Collapsed;
                    
                }
                else if (CurrentUser.UserRoleID == 2)
                {
                    UserRole.Text = "Админ";
                    AdminPanel.Visibility = Visibility.Visible;
                    AddBtn.Visibility = Visibility.Visible;
                }
                else if (CurrentUser.UserRoleID == 3)
                {
                    UserRole.Text = "Менеджер";
                    AdminPanel.Visibility = Visibility.Visible;
                    AddBtn.Visibility = Visibility.Collapsed;
                }
                

            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser == null)
            {

                MessageBox.Show("Для удаления нужно быть администратором", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if (CurrentUser.UserRoleID != 2)
                {
                    MessageBox.Show("Для редактирования нужно быть администратором", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Products));

        }

        private void Update()
        {
            var currentProduct = Entities.GetContext().Products.Include(p => p.Suppliers).Include(p => p.Manufactures).Include(p => p.ProductTypes).ToList();

            if(FilterCB.SelectedIndex == 1)
            {
                currentProduct = currentProduct.Where(p => p.ProductDiscount < 11).ToList();
            }
            if (FilterCB.SelectedIndex == 2)
            {
                currentProduct = currentProduct.Where(p => p.ProductDiscount >= 11 && p.ProductDiscount < 15).ToList();
            }
            if (FilterCB.SelectedIndex == 3)
            {
                currentProduct = currentProduct.Where(p => p.ProductDiscount >= 15).ToList();
            }

            if (SortCB.SelectedIndex == 1)
            {
                currentProduct = currentProduct.OrderBy(p=>p.ProductActualPrice).ToList();
            }
            if (SortCB.SelectedIndex == 2)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.ProductActualPrice).ToList();
            }
            if (SortCB.SelectedIndex == 3)
            {
                currentProduct = currentProduct.OrderBy(p => p.ProductCount).ToList();
            }
            if (SortCB.SelectedIndex == 4)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.ProductCount).ToList();
            }

            currentProduct = currentProduct.Where(p=>p.ProductName.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.ProductArticle.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.ProductDescription.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.ProductUnit.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.Manufactures.ManufactureName.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.Suppliers.SupplierName.ToLower().Contains(SearchTB.Text.ToLower()) ||
            p.ProductTypes.ProductTypeName.ToLower().Contains(SearchTB.Text.ToLower()) 
            ).ToList();

            ProductListView.ItemsSource = currentProduct;
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if ( CurrentUser == null)
            {
                
                MessageBox.Show("Для удаления нужно быть администратором", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if(CurrentUser.UserRoleID != 2)
                {
                    MessageBox.Show("Для удаления нужно быть администратором", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

                Products selectProduct = (sender as Button).DataContext as Products;

            var inOrder = Entities.GetContext().OrderProducts.Any(or => or.OrderProductProductID == selectProduct.ProductID);
            if (inOrder)
            {
                MessageBox.Show("Нельзя удалить продукт, который есть в заказах!", "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (MessageBox.Show($"Подтверждение удаления {selectProduct.ProductName}", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    Entities.GetContext().Products.Remove(selectProduct);
                    Entities.GetContext().SaveChanges();
                    MessageBox.Show("Успешное удаление!", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                    Update();
                }
            }


        }



        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));


        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void FilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Update();
        }
    }
}
