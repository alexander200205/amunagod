namespace CapaEntidad
{
    public class Vehiculo
    {
        public int VehiculoID { get; set; }
        public string Placa { get; set; }
        public int MarcaID { get; set; } // FK
        public int ClaseID { get; set; } // FK
        public int ColorID { get; set; } // FK
        public string Serie { get; set; }
        public string Motor { get; set; }
        public DateTime? Año { get; set; }
        public decimal? Longitud { get; set; }
        public decimal? Altura { get; set; }
        public decimal? Ancho { get; set; }
        public int CargaUtil { get; set; }
        public bool Activo { get; set; }

        // Propiedades de Navegación
        public Marca oMarca { get; set; }
        public Clase oClase { get; set; }
        public Color oColor { get; set; }
    }
}
