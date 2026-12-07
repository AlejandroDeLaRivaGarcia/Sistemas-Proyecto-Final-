using Microsoft.AspNetCore.Mvc;
using ServidorCafeteria.Models;
using System.Globalization;
using System.Text.Json;

namespace ServidorCafeteria.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        // Archivo compartido
        private readonly string rutaArchivo;
        private readonly string rutaUltimoId;

        // Permite un solo acceso a la vez
        private static readonly SemaphoreSlim semaforo =
            new SemaphoreSlim(1, 1);

        // Constructor del controlador
        public PedidosController(IWebHostEnvironment entorno)
        {
            string carpeta = Path.Combine(
                entorno.ContentRootPath, "Datos");

            Directory.CreateDirectory(carpeta);

            rutaArchivo = Path.Combine(carpeta, "pedidos.json");
            rutaUltimoId = Path.Combine(carpeta, "ultimo-id.txt");
        }

        // Leer pedidos desde el archivo JSON
        private async Task<List<Pedido>> LeerPedidosAsync()
        {
            if (!System.IO.File.Exists(rutaArchivo))
            {
                return new List<Pedido>();
            }

            string json = await System.IO.File.ReadAllTextAsync(
                rutaArchivo);

            return JsonSerializer.Deserialize<List<Pedido>>(json)
                ?? new List<Pedido>();
        }

        // Guardar pedidos en el archivo JSON
        private async Task GuardarPedidosAsync(List<Pedido> pedidos)
        {
            string json = JsonSerializer.Serialize(pedidos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await GuardarArchivoAsync(rutaArchivo, json);
        }

        private static async Task GuardarArchivoAsync(string ruta, string contenido)
        {
            string temporal = ruta + ".tmp";
            await System.IO.File.WriteAllTextAsync(temporal, contenido);
            System.IO.File.Move(temporal, ruta, overwrite: true);
        }

        private async Task<int> LeerUltimoIdAsync()
        {
            if (!System.IO.File.Exists(rutaUltimoId))
            {
                return 0;
            }

            string contenido = await System.IO.File.ReadAllTextAsync(rutaUltimoId);
            return int.Parse(contenido, CultureInfo.InvariantCulture);
        }

        // GET: api/pedidos
        [HttpGet]
        public async Task<ActionResult<List<Pedido>>> ObtenerPedidos()
        {
            await semaforo.WaitAsync();

            try
            {
                List<Pedido> pedidos = await LeerPedidosAsync();

                return Ok(pedidos);
            }
            finally
            {
                semaforo.Release();
            }
        }

        // POST: api/pedidos
        [HttpPost]
        public async Task<ActionResult<Pedido>> CrearPedido(
            [FromBody] CrearPedidoRequest solicitud)
        {
            if (solicitud.Mesa <= 0 ||
                string.IsNullOrWhiteSpace(solicitud.Producto) ||
                solicitud.Cantidad <= 0)
            {
                return BadRequest("Datos del pedido incorrectos.");
            }

            await semaforo.WaitAsync();

            try
            {
                List<Pedido> pedidos = await LeerPedidosAsync();

                int ultimoId = pedidos.Select(p => p.Id).DefaultIfEmpty().Max();
                int nuevoId = checked(Math.Max(ultimoId, await LeerUltimoIdAsync()) + 1);

                Pedido nuevoPedido = new Pedido
                {
                    Id = nuevoId,
                    Mesa = solicitud.Mesa,
                    Producto = solicitud.Producto.Trim(),
                    Cantidad = solicitud.Cantidad,
                    Estado = "Pendiente",
                    Fecha = DateTime.Now
                };

                pedidos.Add(nuevoPedido);

                await GuardarPedidosAsync(pedidos);

                return Ok(nuevoPedido);
            }
            finally
            {
                semaforo.Release();
            }
        }

        [HttpPatch("lote")]
        public async Task<IActionResult> ActualizarPedidos([FromBody] ActualizarPedidoRequest solicitud)
        {
            if (solicitud.Ids is not { Length: > 0 } ||
                solicitud.Ids.Any(id => id <= 0) ||
                solicitud.Mesa is <= 0 || solicitud.Cantidad is <= 0 ||
                (solicitud.Producto != null && string.IsNullOrWhiteSpace(solicitud.Producto)) ||
                (solicitud.Mesa == null && solicitud.Producto == null &&
                    solicitud.Cantidad == null && solicitud.Estado == null))
            {
                return BadRequest("Datos del pedido incorrectos.");
            }

            await semaforo.WaitAsync();

            try
            {
                List<Pedido> pedidos = await LeerPedidosAsync();
                HashSet<int> ids = solicitud.Ids.ToHashSet();
                List<Pedido> seleccionados = pedidos.Where(p => ids.Contains(p.Id)).ToList();
                if (seleccionados.Count != ids.Count)
                {
                    return NotFound("Alguno de los pedidos seleccionados ya no existe.");
                }

                if (solicitud.Estado != null &&
                    seleccionados.Any(p => SiguienteEstado(p.Estado) != solicitud.Estado))
                {
                    return Conflict("Alguno de los pedidos seleccionados no admite ese cambio de estado.");
                }

                foreach (Pedido pedido in seleccionados)
                {
                    pedido.Mesa = solicitud.Mesa ?? pedido.Mesa;
                    pedido.Producto = solicitud.Producto?.Trim() ?? pedido.Producto;
                    pedido.Cantidad = solicitud.Cantidad ?? pedido.Cantidad;
                    pedido.Estado = solicitud.Estado ?? pedido.Estado;
                }

                await GuardarPedidosAsync(pedidos);
                return NoContent();
            }
            finally
            {
                semaforo.Release();
            }
        }

        [HttpDelete("lote")]
        public async Task<IActionResult> BorrarPedidos([FromBody] int[] ids)
        {
            if (ids.Length == 0 || ids.Any(id => id <= 0))
            {
                return BadRequest("Selecciona al menos un pedido válido.");
            }

            await semaforo.WaitAsync();

            try
            {
                List<Pedido> pedidos = await LeerPedidosAsync();
                HashSet<int> seleccionados = ids.ToHashSet();
                int ultimoId = pedidos.Select(p => p.Id).DefaultIfEmpty().Max();
                if (pedidos.RemoveAll(p => seleccionados.Contains(p.Id)) != seleccionados.Count)
                {
                    return NotFound("Alguno de los pedidos seleccionados ya no existe.");
                }

                // Conservar el último ID antes de borrar para evitar reutilizar referencias.
                if (seleccionados.Contains(ultimoId) && ultimoId > await LeerUltimoIdAsync())
                {
                    await GuardarArchivoAsync(rutaUltimoId, ultimoId.ToString(CultureInfo.InvariantCulture));
                }

                await GuardarPedidosAsync(pedidos);
                return NoContent();
            }
            finally
            {
                semaforo.Release();
            }
        }

        private static string? SiguienteEstado(string estado) => estado switch
        {
            "Pendiente" => "En preparación",
            "En preparación" => "Listo",
            "Listo" => "Entregado",
            _ => null
        };

        // PUT: api/pedidos/1/estado
        [HttpPut("{id}/estado")]
        public async Task<ActionResult<Pedido>> CambiarEstado(
            int id,
            [FromBody] CambiarEstadoRequest solicitud)
        {
            if (string.IsNullOrWhiteSpace(solicitud.Estado))
            {
                return BadRequest("El estado es obligatorio.");
            }

            string nuevoEstado = solicitud.Estado.Trim();

            string[] estadosValidos =
            {
                "Pendiente",
                "En preparación",
                "Listo",
                "Entregado"
            };

            if (!estadosValidos.Contains(nuevoEstado))
            {
                return BadRequest("Estado no válido.");
            }

            await semaforo.WaitAsync();

            try
            {
                List<Pedido> pedidos = await LeerPedidosAsync();

                Pedido? pedido = pedidos.Find(p => p.Id == id);

                if (pedido == null)
                {
                    return NotFound("El pedido no existe.");
                }

                string? siguienteEstado = SiguienteEstado(pedido.Estado);

                if (nuevoEstado != siguienteEstado)
                {
                    return Conflict(
                        "No se permite realizar ese cambio de estado.");
                }

                pedido.Estado = nuevoEstado;

                await GuardarPedidosAsync(pedidos);

                return Ok(pedido);
            }
            finally
            {
                semaforo.Release();
            }
        }
    }
}
