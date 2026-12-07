# Cafetería - Sistema de gestión de pedidos

El proyecto consiste en una aplicación cliente-servidor que permite gestionar los pedidos de una cafetería, desde su registro hasta su entrega. El servidor centraliza la información y el cliente proporciona una interfaz gráfica para interactuar con el sistema.

## 1. Cómo ejecutarlo

### Requisitos previos

- Windows, necesario para ejecutar el cliente Windows Forms.
- Visual Studio compatible con .NET 10 y el formato `.slnx`.
- SDK de .NET 10.
- Cargas de trabajo de desarrollo de escritorio con .NET y desarrollo de ASP.NET y web.



Las direcciones configuradas para el servidor son:

- HTTP: `http://localhost:5162`
- HTTPS: `https://localhost:7047`
- Swagger: `https://localhost:7047/swagger`

## 2. Cómo funciona

### Arquitectura cliente-servidor

El sistema se divide en dos aplicaciones independientes:

- **ClienteCafeteria:** aplicación Windows Forms desde la que se interactúa con los pedidos.
- **ServidorCafeteria:** aplicación ASP.NET Core que recibe peticiones HTTP, valida los datos, aplica las reglas de negocio y conserva la información.

El intercambio de datos se realiza mediante una API REST utilizando JSON.

### Gestión de pedidos

Cada pedido contiene un identificador, número de mesa, producto, cantidad, estado y fecha de creación. El servidor permite consultar los pedidos existentes, crear pedidos, modificar pedidos por lotes, eliminar pedidos por lotes y avanzar su estado.


### Persistencia de datos

Los pedidos se almacenan en `Datos/pedidos.json`, dentro del servidor. La carpeta se crea automáticamente cuando se necesita. El archivo `Datos/ultimo-id.txt` conserva el identificador máximo cuando es necesario evitar su reutilización tras un borrado.

El guardado utiliza un archivo temporal que posteriormente sustituye al definitivo, reduciendo el riesgo de dejar un archivo parcialmente escrito.

### Concurrencia y programación asíncrona

El servidor utiliza `async` y `await` para las operaciones de entrada y salida. Un `SemaphoreSlim(1, 1)` compartido por las instancias del controlador impide que varias peticiones accedan simultáneamente a la sección crítica que manipula los archivos. El semáforo se libera mediante bloques `finally`.

De esta forma se pueden atender peticiones concurrentes sin permitir escrituras simultáneas sobre los datos compartidos dentro de una misma instancia del servidor. Esto no implica que las operaciones protegidas se ejecuten en paralelo: se realizan de forma ordenada para mantener la consistencia.

## 3. API REST

La API tiene como ruta base `https://localhost:7047/api/pedidos`.

| Método | Ruta | Descripción | Respuesta correcta |
| --- | --- | --- | --- |
| GET | `/api/pedidos` | Obtener todos los pedidos. | 200 OK |
| POST | `/api/pedidos` | Crear un pedido. | 200 OK |
| PUT | `/api/pedidos/{id}/estado` | Avanzar el estado de un pedido. | 200 OK |
| PATCH | `/api/pedidos/lote` | Actualizar varios pedidos. | 204 No Content |
| DELETE | `/api/pedidos/lote` | Eliminar varios pedidos. | 204 No Content |

### Códigos de respuesta HTTP

| Código | Significado |
| --- | --- |
| 200 OK | Consulta, creación o cambio individual de estado realizado correctamente. |
| 204 No Content | Actualización o eliminación por lotes realizada correctamente. |
| 400 Bad Request | Datos incorrectos o incompletos. |
| 404 Not Found | Alguno de los pedidos solicitados no existe. |
| 409 Conflict | El cambio de estado solicitado no está permitido. |

### Swagger

Swagger está habilitado en el entorno de desarrollo y permite consultar la documentación y probar las operaciones de la API sin utilizar el cliente gráfico. Se accede desde `https://localhost:7047/swagger`.

## 4. Requisitos de la asignatura

| Contenido | Aplicación en el proyecto |
| --- | --- |
| Arquitectura cliente-servidor | Separación entre la aplicación gráfica y el servidor. |
| Comunicación distribuida | Intercambio de peticiones y respuestas HTTP. |
| Servicios REST | Controlador que expone operaciones sobre los pedidos. |
| Serialización | Intercambio y almacenamiento de información en JSON. |
| Programación asíncrona | Uso de `Task`, `async` y `await`. |
| Concurrencia y sincronización | Protección del recurso compartido mediante `SemaphoreSlim`. |
| Persistencia | Almacenamiento de pedidos en archivos. |
| Validación y gestión de errores | Comprobación de datos y códigos de respuesta HTTP. |
| Interfaz gráfica | Cliente desarrollado con Windows Forms. |
| Documentación de servicios | Swagger para consultar y probar la API. |


## 5. Estructura

```text
Sistemas-Proyecto-Final-/
├── ClienteCafeteria/
│   ├── ClienteCafeteria.csproj
│   └── Program.cs
├── ServidorCafeteria/
│   ├── Controllers/
│   │   └── PedidosController.cs
│   ├── Models/
│   ├── Datos/                       # Generada durante el funcionamiento
│   │   ├── pedidos.json             # Generado al guardar pedidos
│   │   └── ultimo-id.txt            # Generado cuando es necesario
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Program.cs
│   └── ServidorCafeteria.csproj
├── Cafeteria.pdf
├── README.md
├── ServidorCafeteria.slnLaunch
└── ServidorCafeteria.slnx
```

El árbol muestra los componentes principales, no todos los archivos del repositorio.

| Componente | Responsabilidad |
| --- | --- |
| `ClienteCafeteria/` | Interfaz gráfica y comunicación con el servidor. |
| `ServidorCafeteria/` | API REST, reglas de negocio y gestión de datos. |
| `Controllers/` | Recepción y procesamiento de peticiones HTTP. |
| `Models/` | Representación de pedidos y datos de las solicitudes. |
| `Datos/` | Persistencia de la información. |
| `Properties/launchSettings.json` | Perfiles de ejecución y puertos del servidor. |
| `Program.cs` | Punto de entrada de cada aplicación. |
| `ServidorCafeteria.slnLaunch` | Configuración de inicio de ambos proyectos. |
| `ServidorCafeteria.slnx` | Solución que agrupa los dos proyectos. |
| `Cafeteria.pdf` | Documento PDF incluido en el repositorio. |
