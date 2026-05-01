# Trabajo Práctico N°1 - Tópicos Avanzados de Programación

## Image Campus

Para este trabajo práctico se pidió como consigna implementar 4 ó más patrones de diseños vistos en clase para emular un sistema de gestión de pedidos para una cafetería.

La consigna completa se encuentra en el siguiente [documento](./Docs/Consigna.md)

## Desarrollo del proyecto

### Cómo correr el proyecto?

Puedes abrir el archivo `tp_1.sln` desde tu editor preferido (VSCode, Visual Studio, Rider ...)

O desde cualquier consola con el SDK de .Net instalado.

```bash
    cd ./project_folder
    dotnet run
```
  
### Estructura del proyecto

```tree
├───Discounts
├───Docs
├───Factories
├───Notifications
├───Orders
├───Pricing

```

#### Discounts

Archivos para el sistema de descuentos Patrón Strategy

- IDiscountStrategy : Interfaz de estrategia de descuentos.
- Estrategias concretas : HappyHour, Volume y Membership.

#### Docs

Carpeta de documentación del proyecto

- Consigna del trabajo práctico.
- DiagramaDeClases.md, source file del mermaid usado para generar la imagen.
- mermaid-diagram.png Imagen del diagrama de clases generada con mermaid.

#### Factories

Archivos para el sistema de Items del menú de la cafetería (Café, Té, Combos, etc..). Para este caso se implementó una variación del patrón de diseño factory llamado "Simple Factory"

#### Notifications

Archivos para el sistema de notificaciones sobre el pedido.

- Args , parámetros enviados en la notificación.
- Employee y Consumer vendrían a emular los suscriptores que están escuchando el evento de que el pedido se preparó.

#### Orders

Archivos relacionados a la entidad Orden (Pedido) qué hace el usuario(customer) a la cafetería (employee).

En esta capa se encuentran los distintos estados que puede tener una orden , asi como su interfaz, clase abstracta y tipos(concretos) de ordenes posibles, simple y combo.

#### Pricing

Orquestador de la lógica de aplicación de descuentos según strategy.

#### UI

Clase del programa que maneja la lógica de mostrado de UI , inputs y outputs.

### Diagrama de clases (imagen embebida)

![Image](./Docs/mermaid-diagram.png)

[Source Code](./Docs/DiagramaDeClases.md) del diagrama del clases.

### Racionales

Primero comencé entendiendo cuál es el funcionamiento más básico que podría tener una cafetería.

Ingresa un cliente -> Se toma el pedido -> Se calcula el monto -> Se prepara el pedido -> Se entrega al cliente.

Bien, teniendo eso en cuenta, me propuse identificar qué responsabilidades puedo distinguir y sobre cada una elegir un patrón.

- Cargar el pedido, en esta primer parte apliqué tres patrones de diseño.
  - Composite : Cada Item del menú se puede tratar de manera uniforme no importa si es un combo, items individuales o ambos..
  - Simple Factory : Para crear cada uno de los items del IOrden , (Té, Café ó Sandwich).
  - Strategy: Para poder determinar qué descuentos se aplican y cuales no. Este patrón se aplica en el PricingService.cs que no es un Strategy como tal pero si hace de orquestador.
  
- Ciclo de vida del pedido.
  - State ("ligero") : Si bien no es la implementación de manual del patrón state la idea es la misma que el objeto (IOrden) pueda manejar su comportamiento según cambia su estado. En este caso particularmente para notificar el evento OnOrderReady cuando el pedido pasa al estado Ready.
  - Observer : Antes de comenzar la preparación del pedido suscribo tanto al employee como al customer para que ambos escuchen el evento de que el pedido se preparó (desde la cocina), ya sea para simular que el cliente se acerque al mostrador ó  que el cajero le entregue el pedido al mismo.

### Autor

Daniel Mariano Fimiani.
