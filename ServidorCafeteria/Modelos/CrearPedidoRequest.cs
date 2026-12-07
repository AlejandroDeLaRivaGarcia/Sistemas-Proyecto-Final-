
namespace ServidorCafeteria.Models
{
    public class CrearPedidoRequest
    {
        public int Mesa { get; set; }
        public string Producto { get; set; } = "";
        public int Cantidad { get; set; }
    }
}