using System.Linq;

namespace PedidoService.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public List<PedidoItem> Items { get; set; } = new();
        public decimal Total { get; set; }

        public Pedido() { }

        public void CalcularTotal()
        {
            Total = Items.Sum(i => i.Subtotal);
        }
    }
}
