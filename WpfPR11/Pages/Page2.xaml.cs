using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity.Core.Objects;

namespace WpfPR11.Pages
{
    public partial class Page2 : Page
    {
        private List<basepart_> _partsToSave;
        private BuilderPCpr11Entities Context = new BuilderPCpr11Entities();

        public Page2(List<basepart_> parts)
        {
            InitializeComponent();
            _partsToSave = parts;

            TotalPriceText.Text = $"Итого: {_partsToSave.Sum(p => p.price):N0} ₽";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = AssemblyNameBox.Text.Trim();
            string author = AuthorNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            var newAssembly = new assembly_ { name = name, author = author };
            Context.assembly_.Add(newAssembly);
            Context.SaveChanges();

            foreach (var part in _partsToSave)
            {
                Context.partassembly_.Add(new partassembly_ { assemblyid = newAssembly.id, partid = part.id });
            }
            Context.SaveChanges();

            MessageBox.Show("Сборка сохранена!");
            NavigationService.Navigate(new Page1());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }
    }
}