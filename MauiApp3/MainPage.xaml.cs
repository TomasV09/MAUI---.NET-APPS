namespace MauiApp3
{
    public partial class MainPage : ContentPage
    {
        private WeatherData weatherData;

        public MainPage()
        {
            InitializeComponent();

            // Crear datos iniciales de ejemplo
            weatherData = new WeatherData
            {
                Temperature = 24.5,
                Humidity = 65,
                Condition = WeatherCondition.PartlyCloudy
            };

            // Asignar BindingContext para que la UI use estos datos
            this.BindingContext = weatherData;
        }

        // Método para actualizar datos aleatorios
        private void OnActualizarClicked(object sender, EventArgs e)
        {
            var random = new Random();

            // Generar temperatura aleatoria entre 15 y 35 grados con decimales
            weatherData.Temperature = random.Next(15, 35) + random.NextDouble();

            // Generar humedad aleatoria entre 40% y 90%
            weatherData.Humidity = random.Next(40, 90);

            // Seleccionar condición aleatoria del Enum
            WeatherCondition[] conditions =
            {
            WeatherCondition.Sunny,
            WeatherCondition.PartlyCloudy,
            WeatherCondition.Cloudy,
            WeatherCondition.Rainy
        };

            weatherData.Condition = conditions[random.Next(conditions.Length)];
        }
    }

}