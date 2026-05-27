namespace Abstracciones.Modelos
{
    public class DetallePedidoBase
    {
        public int id { get; set; }
        public int idPedido { get; set; }
        public int idProducto { get; set; }
        public int cantidad { get; set; }
        public decimal precioUnitario { get; set; }
    }

    public class DetallePedidoRequest
    {
        public int idPedido { get; set; }
        public int idProducto { get; set; }
        public int cantidad { get; set; }
    }

    public class DetallePedidoResponse : DetallePedidoBase
    {
        public decimal subtotal { get; set; }
        public string? descripcionProducto { get; set; }
    }

}
