namespace AcademiaChallenge.Model
{
    public class RenglonFactura
    {
        public int Numero { get; set; }
        public required string CodigoArticuto { get; set; }
        public required string DescripcionArticuto { get; set; }
        public double Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double PrecioTotal { get; set; }
    }
}
