using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Raktar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

		private int osszesen = 0;
		public MainWindow()
        {
            InitializeComponent();
        }

		private void HozzaadasButton_Click(object sender, RoutedEventArgs e)
		{
			string nev = TermekBox.Text.Trim();
			string egysegar = EgysegarBox.Text;
			string darabszam = DarabBox.Text;
			List<string> termekek = new List<string>();


			if (!Regex.IsMatch(nev,@"^[A-Za-zÁÉÍÓÖŐÚÜŰáéíóöőúüű\s]{3,}$"))
			{
				MessageBox.Show("A Termék neve legalább 3 betű legyen és csak betűböl álljon!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			if(!Regex.IsMatch(egysegar, @"^\d{1,}$"))
			{
				MessageBox.Show("Az Egységár csak szám lehet és legalább 1 szám legyen!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			if (!Regex.IsMatch(darabszam, @"^\d{1,}$"))
			{
				MessageBox.Show("A Darabszám csak szám lehet és legalább 1 szám legyen!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			MessageBox.Show("Sikeres hozzáadás!");
			TermekBox.Clear();
			EgysegarBox.Clear();
			DarabBox.Clear();

			int egysegarint = Convert.ToInt32(egysegar);
			int darabint = Convert.ToInt32(darabszam);

			TermekListBox.Items.Add($"{nev} - {egysegar} Ft - {darabszam} db");
			osszesen += Convert.ToInt32(darabszam);
			termekek.Add($"{nev}-{egysegar} Ft-{darabszam} db");
			Osszesenfrisset();
			
		}

		private void TorlesButton_Click(object sender, RoutedEventArgs e)
		{
			for (int i = TermekListBox.SelectedItems.Count - 1; i >= 0; i--)
			{
				var sor = TermekListBox.SelectedItems[i]?.ToString();
				if (sor != null)
				{
					var parts = sor.Split(' ');
					if (double.TryParse(parts[^2], out double ertek))
					{
						int ertekint = Convert.ToInt32(ertek);
						osszesen -= ertekint;
					}
					TermekListBox.Items.Remove(sor);
					Osszesenfrisset();

				}
			}
		}

		private void BetoltesButton_Click(object sender, RoutedEventArgs e)
		{
			TermekListBox.Items.Clear();
			if (File.Exists("raktar.txt"))
			{
				foreach (var sor in File.ReadAllLines("raktar.txt", Encoding.UTF8))
				{
					TermekListBox.Items.Add(sor);
				}
				Osszesenfrisset();
			}
			else
			{
				MessageBox.Show("Nincs mentett adat!");
			}
		}

		private void MentesButton_Click(object sender, RoutedEventArgs e)
		{

			File.WriteAllLines("raktar.txt", TermekListBox.Items.Cast<string>());
			TermekListBox.Items.Clear();
			MessageBox.Show("Sikeres hozzáadás!");
		}

		private void Osszesenfrisset()
		{
			int osszeg = osszesen;
			OsszesenTextBlock.Text = $"Összesen termék darabszáma: {osszeg} db";

		}
	}
}