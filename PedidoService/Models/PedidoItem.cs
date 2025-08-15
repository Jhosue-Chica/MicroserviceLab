namespace PedidoService.Models
{
    public class PedidoItem
    {
        public int PedidoId { get; set; }  // Clave foránea
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public PedidoItem() { }

        public PedidoItem(int productoId, int cantidad, decimal precioUnitario)
        {
            ProductoId = productoId;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
