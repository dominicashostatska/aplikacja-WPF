using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;

namespace Project_zad1_
{
    public partial class MainWindow : Window
    {
        // Основні списки для зберігання даних у пам'яті під час роботи
        public List<TravelItem> AllPlaces { get; set; } = new List<TravelItem>();
        public List<User> Users { get; set; } = new List<User>();

        // Об'єкт користувача, який зараз успішно увійшов у систему
        private User currentUser = null;

        // Шляхи до файлів бази даних (створюються в папці bin/Debug)
        private string placesPath = "places.json";
        private string usersPath = "users.json";

        // Прапорець: true — показуємо тільки ❤️, false — усі місця
        private bool showingFavorites = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadData(); // Завантажуємо базу даних при старті програми
        }

        // --- РОБОТА З ФАЙЛАМИ (JSON) ---

        private void LoadData()
        {
            // Зчитуємо користувачів із файлу, якщо він існує
            if (File.Exists(usersPath))
                Users = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(usersPath)) ?? new List<User>();

            // Зчитуємо місця подорожей
            if (File.Exists(placesPath))
                AllPlaces = JsonConvert.DeserializeObject<List<TravelItem>>(File.ReadAllText(placesPath)) ?? new List<TravelItem>();
            else
            {
                // Якщо файлу places.json немає (перший запуск), створюємо початкову базу
                AllPlaces = new List<TravelItem> {
                    new TravelItem { City="Reykjavík", Country="Islandia", Description="Kraina lodu i ognia, znana z zórz polarnych i gejzerów. Idealna baza do zwiedzania góry Kirkjufell.", ImageUrl="/foto/islandia.png" },
                    new TravelItem { City="Wiedeń", Country="Austria", Description="Stolica muzyki i pałaców. Spaceruj po Schönbrunn i spróbuj tortu Sachera w eleganckiej kawiarni.", ImageUrl="/foto/austria.png" },
                    new TravelItem { City="Santa Cruz", Country="Teneryfa", Description="Wulkaniczna wyspa wiecznego lata. Zachwyca klifami Los Gigantes i księżycowym krajobrazem Teide.", ImageUrl="/foto/tenerife.png" },
                    new TravelItem { City="Paryż", Country="Francja", Description="Miasto miłości z Wieżą Eiffla i Luwrem. Skosztuj świeżych croissantów nad brzegiem Sekwany.", ImageUrl="/foto/francja.png" },
                    new TravelItem { City="Rzym", Country="Włochy", Description="Wieczne Miasto pełne antycznych ruin, takich jak Koloseum. Najlepsza pizza i lody na świecie.", ImageUrl="/foto/rzym.png" },
                    new TravelItem { City="Tokio", Country="Japonia", Description="Neonowa metropolia łącząca tradycję samurajów z futurystyczną technologią i pysznym sushi.", ImageUrl="/foto/japonia.png" }
                };
                SaveAll(); // Одразу записуємо дані у файл
            }
        }

        private void SaveAll()
        {
            // Перетворюємо списки об'єктів у формат JSON і зберігаємо на диск
            File.WriteAllText(placesPath, JsonConvert.SerializeObject(AllPlaces, Formatting.Indented));
            File.WriteAllText(usersPath, JsonConvert.SerializeObject(Users, Formatting.Indented));
        }

        // --- ОНОВЛЕННЯ ІНТЕРФЕЙСУ ТА ПОШУК ---

        private void UpdateView()
        {
            if (currentUser == null) return;

            // Синхронізація: перевіряємо, чи є назва міста у списку обраних саме цього юзера
            foreach (var place in AllPlaces)
                place.IsFavorite = currentUser.FavoriteCities.Contains(place.City);

            var filtered = AllPlaces.AsEnumerable();

            // Фільтр "Тільки обране"
            if (showingFavorites) filtered = filtered.Where(p => p.IsFavorite);

            // Фільтр ПОШУКУ (шукає в назві міста, країні та ОПИСІ)
            string searchText = SearchBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p =>
                    p.City.ToLower().Contains(searchText) ||
                    p.Country.ToLower().Contains(searchText) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)));
            }

            // Відправляємо відфільтрований список на екран
            MainList.ItemsSource = filtered.ToList();
            // Якщо результатів 0 — показуємо напис "Nie znaleziono... 🔍"
            EmptyTxt.Visibility = filtered.Any() ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Шукаємо користувача в базі за логіном і паролем
            currentUser = Users.FirstOrDefault(u => u.Username == txtUser.Text && u.Password == txtPass.Password);

            // Вхід для адміністратора
            if (currentUser == null && txtUser.Text == "admin" && txtPass.Password == "123")
                currentUser = new User { Username = "admin", FavoriteCities = new List<string>() };

            if (currentUser != null)
            {
                LoginPanel.Visibility = Visibility.Collapsed; // Ховаємо панель входу
                AppPanel.Visibility = Visibility.Visible;     // Показуємо програму
                UpdateView();
            }
            else MessageBox.Show("Błędny login lub hasło!"); // Повідомлення про помилку
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Password)) return;

            if (!Users.Any(u => u.Username == txtUser.Text))
            {
                // Створюємо нового юзера з порожнім списком обраного
                Users.Add(new User { Username = txtUser.Text, Password = txtPass.Password, FavoriteCities = new List<string>() });
                SaveAll(); // Зберігаємо новий JSON на диск
                MessageBox.Show("Zarejestrowano pomyślnie!");
            }
            else MessageBox.Show("Użytkownik już istnieje!");
        }

        private void Favorite_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button).Tag as TravelItem;
            if (item != null && currentUser != null)
            {
                // Якщо місто вже є в списку юзера — видаляємо, інакше — додаємо
                if (currentUser.FavoriteCities.Contains(item.City))
                    currentUser.FavoriteCities.Remove(item.City);
                else
                    currentUser.FavoriteCities.Add(item.City);

                SaveAll();   // Обов'язково зберігаємо зміни у файл
                UpdateView(); // Оновлюємо колір серця на екрані
            }
        }

        // --- ВІКНО ДЕТАЛЕЙ (Szczegóły) ---

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button).Tag as TravelItem;
            if (item != null)
            {
                // Наповнюємо спливаюче вікно даними вибраного міста
                PopupImg.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(item.ImageUrl, UriKind.RelativeOrAbsolute));
                PopupTitle.Text = item.City;
                PopupCountry.Text = item.Country;
                PopupDesc.Text = item.Description;
                DetailsPopup.Visibility = Visibility.Visible; // Показуємо Popup
            }
        }

        // Закриття вікна деталей
        private void CloseDetails_Click(object sender, RoutedEventArgs e) => DetailsPopup.Visibility = Visibility.Collapsed;

        // Логіка кнопок меню та пошуку
        private void ShowAll_Click(object sender, RoutedEventArgs e) { showingFavorites = false; UpdateView(); }
        private void ShowFav_Click(object sender, RoutedEventArgs e) { showingFavorites = true; UpdateView(); }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { UpdateView(); }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            currentUser = null;
            AppPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}