//Angel Fabricio Castillo Medrano 20251900173

using System;

namespace TransporteUrbano
{

    internal abstract class Vehiculo
    {
        public required string Placa { get; set; }
        public int Capacidad { get; set; }
        public int VelocidadMaxima { get; set; }
        public int Kilometraje { get; set; }

        abstract public void CostoViaje(int kilometros);
        abstract public void MostrarInformacion();

    }

    internal class Bus : Vehiculo
    {
        private int TarifaPorKM { get; set; }

        public override void CostoViaje(int kilometros)
        {
            int costo = kilometros * TarifaPorKM;
            Console.WriteLine($"El costo del viaje es de ${costo}");
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("Información del bus:");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {Capacidad} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilometraje: {Kilometraje} km");
        }
    }

    internal class Taxi : Vehiculo
    {
        private int TarifaPorKM { get; set; }
        private int TarifaBase { get; set; }

        public override void CostoViaje(int kilometros)
        {
            int costo = TarifaBase + (kilometros * TarifaPorKM);
            Console.WriteLine($"El costo del viaje es de ${costo}");
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("Información del taxi:");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {Capacidad} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilometraje: {Kilometraje} km");
        }
    }

    internal class BiciElectrica : Vehiculo
    {
        private int CostoEnergiaKM { get; set; }
        private int TarifaBase { get; set; }

        public override void CostoViaje(int kilometros)
        {
            int costo = TarifaBase + (kilometros * CostoEnergiaKM);
            Console.WriteLine($"El costo del viaje es de ${costo}");
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("Información de la bicicleta eléctrica:");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {Capacidad} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilometraje: {Kilometraje} km");
        }
    }


}