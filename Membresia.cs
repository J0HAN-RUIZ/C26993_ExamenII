namespace C26993_ExamenII.Model
{
    public class Membresia
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public decimal PrecioBaseMensual { get; set; }
        public int TipoDePlan { get; set; }
        public DateTime FechaDeInicio { get; set; }
        public DateTime FechaDeVencimiento { get; set; }
        public decimal MontoTotal { get; set; }
        public int Estado { get; set; }
    }
}