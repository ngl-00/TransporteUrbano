using TransporteUrbano;

internal class Proyecto
{
    static void Main(string[] args)
    {
        Bus bus = new Bus
        {
            Placa = "BUS123",
            Capacidad = 50,
            VelocidadMaxima = 80,
            Kilometraje = 120000
        };
        bus.MostrarInformacion();
        bus.CostoViaje(10);

        Taxi taxi = new Taxi
        {
            Placa = "TAXI456",
            Capacidad = 4,
            VelocidadMaxima = 120,
            Kilometraje = 80000
        };
        taxi.MostrarInformacion();
        taxi.CostoViaje(10);

        BiciElectrica bici = new BiciElectrica
        {
            Placa = "BICI789",
            Capacidad = 1,
            VelocidadMaxima = 25,
            Kilometraje = 5000
        };
        bici.MostrarInformacion();
        bici.CostoViaje(10);
    }
}