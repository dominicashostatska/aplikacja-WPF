using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Project_zad1_
{
    // Клас, що описує користувача системи
    public class User
    {
        public string Username { get; set; } // Логін користувача (String)
        public string Password { get; set; } // Пароль користувача (String)

        // Список назв міст, які цей конкретний користувач додав до обраного.
        // Це дозволяє кожному юзеру мати власні вподобання ❤️.
        public List<string> FavoriteCities { get; set; } = new List<string>();
    }

    // Клас для місця подорожі з підтримкою "живого" оновлення інтерфейсу
    public partial class TravelItem : INotifyPropertyChanged
    {
        public string City { get; set; }        // Назва міста (Paryż, Reykjavík тощо)
        public string Country { get; set; }     // Країна (Francja, Islandia тощо)
        public string Description { get; set; } // Довгий опис місця польською мовою
        public string ImageUrl { get; set; }    // Шлях до картинки в папці /foto/

        private bool _isFavorite;
        // Властивість, яка вказує, чи місто в обраному для ПОТОЧНОГО юзера
        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                _isFavorite = value;
                // Цей метод каже WPF: "Дані змінилися, негайно перемалюй серце на екрані!"
                OnPropertyChanged();
                OnPropertyChanged(nameof(HeartColor)); // Оновлюємо колір серця миттєво
            }
        }

        // Логіка кольору: якщо IsFavorite = true, повертаємо червоний колір, інакше — сірий
        public string HeartColor => IsFavorite ? "#D32F2F" : "#B0BEC5";

        // Стандартний механізм для зв'язку коду C# з графічним інтерфейсом XAML
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}