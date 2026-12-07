namespace ServidorCafeteria.Models
{
    public class ActualizarPedidoRequest
    {
        public int[] Ids { get; set; } = [];
        public string? Estado { get; set; }
        public int? Mesa { get; set; }
        public string? Producto { get; set; }
        public int? Cantidad { get; set; }
    }
}
