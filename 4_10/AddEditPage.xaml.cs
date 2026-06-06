using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace _4_10
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        Products currentProduct = new Products();
        string tempImage;
        public AddEditPage(Products SelectProduct)
        {
            InitializeComponent();
            

            if (SelectProduct != null)
            {
                currentProduct = SelectProduct;
            }
            tempImage = currentProduct.ProductImage;
            DataContext = currentProduct;
            ManufactureCB.ItemsSource = Entities.GetContext().Manufactures.ToList();
            SupplierCB.ItemsSource = Entities.GetContext().Suppliers.ToList();
            TypeCB.ItemsSource = Entities.GetContext().ProductTypes.ToList();
            LoadImage(currentProduct.ProductImage);
        }

        private void LoadImage(string imagePath)
        {
            string basePath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
            string fillName;
            if (imagePath != null)
            {
                fillName = System.IO.Path.Combine(basePath, imagePath);
            }
            else
            {
                fillName = System.IO.Path.Combine(basePath, "res\\picture.png");
            }
            
            ProductImage.Source = new BitmapImage(new Uri(fillName));


        }
        private void EditImage_Click(object sender, RoutedEventArgs e)
        {
            string basePath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName + "\\res";
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = basePath;
            openFileDialog.Filter = "Image|*.png;*.jpg";
            if (openFileDialog.ShowDialog() == true)
            {
                string currentFilePath = openFileDialog.FileName;
                if(currentFilePath.Contains(basePath))
                {
                    string fileName = System.IO.Path.GetFileName(currentFilePath);
                    tempImage = "res\\" + fileName;
                    LoadImage(tempImage);
                }
                else{
                    MessageBox.Show("Выбрать можно только из папки res!","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }


        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrEmpty(currentProduct.ProductName))
            {
                errors.AppendLine("Укажите название");
            }
            if (string.IsNullOrEmpty(currentProduct.ProductArticle))
            {
                errors.AppendLine("Укажите артикул");
            }
            if (currentProduct.ProductPrice<0)
            {
                errors.AppendLine("Укажите положительную стоимость");
            }
            if (currentProduct.ProductCount < 0)
            {
                errors.AppendLine("Укажите положительное количество");
            }
            if (currentProduct.ProductDiscount>100 || currentProduct.ProductDiscount < 0)
            {
                errors.AppendLine("Укажите правильную скидку");
            }
            if (ManufactureCB.SelectedValue == null)
            {
                errors.AppendLine("Укажите производителя");
            }
            if (SupplierCB.SelectedValue == null)
            {
                errors.AppendLine("Укажите поставщика");
            }
            if (TypeCB.SelectedValue == null)
            {
                errors.AppendLine("Укажите категорию");
            }
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            currentProduct.ProductImage = tempImage;
            currentProduct.ProductUnit = "шт.";
            currentProduct.ProductManufactureID = (int)ManufactureCB.SelectedValue;
            currentProduct.ProductSupplierID = (int)SupplierCB.SelectedValue;
            currentProduct.ProductTypeID = (int)TypeCB.SelectedValue;



            try
            {
                if (currentProduct.ProductID == 0)
                {
                    Entities.GetContext().Products.Add(currentProduct);
                }
                Entities.GetContext().SaveChanges();
                MessageBox.Show("Сохранено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }

        }
    }
}
