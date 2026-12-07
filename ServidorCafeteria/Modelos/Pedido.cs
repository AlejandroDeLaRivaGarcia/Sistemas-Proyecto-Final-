namespace ServidorCafeteria.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int Mesa { get; set; }
        public string Producto { get; set; } = "";
        public int Cantidad { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public DateTime Fecha { get; set; }
    }
}
