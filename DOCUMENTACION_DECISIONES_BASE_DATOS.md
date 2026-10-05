# Documentación de decisiones de la base de datos
## Sistema de gestión del CDI Niño Jesús

### 1. Propósito

La base de datos tiene como propósito almacenar y organizar la información necesaria para el funcionamiento del sistema web del Centro de Desarrollo Infantil (CDI) Niño Jesús.

El diseño contempla principalmente dos áreas de gestión:

- Registro y gestión de expedientes infantiles.
- Control y gestión del inventario.

La estructura busca centralizar la información, facilitar su consulta y actualización, mantener la integridad de los datos y permitir que el sistema pueda evolucionar posteriormente según las necesidades del CDI.

### 2. Sistema gestor de base de datos

Para el desarrollo de la base de datos del sistema se utilizará PostgreSQL como sistema gestor de bases de datos relacionales.

La elección de PostgreSQL responde a la necesidad de contar con un gestor que permita organizar la información mediante tablas relacionadas, establecer claves primarias y foráneas, aplicar restricciones de integridad y realizar consultas sobre la información almacenada.

La base de datos estará integrada con el sistema web mediante una API REST desarrollada con ASP.NET Core. De esta manera, la aplicación web no accederá directamente a las tablas de la base de datos, sino que la comunicación se realizará a través de la API.

La estructura de la base de datos se diseñará de manera que pueda utilizarse durante el desarrollo local y posteriormente desplegarse en un servidor VPS, manteniendo la misma estructura lógica de información.

### 3. Organización de la base de datos

La base de datos se organizó en tres áreas principales, de acuerdo con las funciones que contempla el sistema:

#### 3.1. Registro infantil

Esta área contiene las tablas relacionadas con la información de los niños y sus expedientes. Se incluyen datos generales del niño, información de salud, hábitos, familiares, responsables, matrícula, vivienda, contactos de emergencia, personas autorizadas para retirar al niño, vacunas y documentación requerida.

#### 3.2. Inventario

Esta área contiene las tablas destinadas a la gestión de los productos y movimientos del inventario. Se contempla el registro de categorías, productos, colores, movimientos de entrada y salida y la consulta del stock disponible.

#### 3.3. Seguridad

Esta área contiene las tablas relacionadas con el control de acceso al sistema. Se contemplan usuarios, roles y permisos, con el propósito de controlar las funciones que pueden realizar los usuarios autorizados.

La organización por áreas permite mantener una estructura ordenada y facilita el mantenimiento y evolución de la base de datos.

### 4. Manejo de registros activos e inactivos

Para conservar la información histórica y evitar problemas con los registros relacionados, se decidió no eliminar físicamente determinados registros principales de la base de datos.

En su lugar, se utilizará un campo de estado denominado `activo`, de tipo booleano, que permitirá identificar si un registro se encuentra disponible para su uso en el sistema.

Esta estrategia se aplicará principalmente a las entidades que pueden requerir conservación histórica, como:

- Niños.
- Productos.
- Categorías de productos.
- Usuarios.

Cuando un registro deje de utilizarse, podrá cambiarse su estado a inactivo sin eliminarlo de la base de datos.

Esta decisión permite conservar la información histórica, evitar la pérdida de datos y mantener la integridad de las relaciones existentes entre las diferentes tablas.

Los registros que representan relaciones, movimientos históricos o información que debe conservarse no requieren necesariamente un campo `activo`, ya que su existencia forma parte del historial de la información almacenada.

### 5. Diseño del módulo de inventario

El módulo de inventario se diseñó para permitir el control de los productos utilizados por el CDI, registrando sus entradas y salidas y facilitando la consulta de las existencias disponibles.

La estructura se organizó mediante las siguientes entidades principales:

- Categoría de producto.
- Producto.
- Color.
- Relación producto-color.
- Movimiento de inventario.

Se decidió utilizar una estructura generalizada para los productos, evitando crear tablas independientes para cada tipo de producto. De esta manera, diferentes artículos pueden ser registrados utilizando una misma estructura.

Cada producto contará con una unidad de medida y una presentación. Además, se registrará la cantidad de unidades que contiene cada presentación, lo que permitirá realizar conversiones automáticamente al registrar los movimientos del inventario.

### 6. Cálculo del stock

El stock actual de cada producto se calculará a partir de los movimientos de inventario registrados en el sistema.

Para realizar este cálculo se utilizará una unidad base definida para cada producto. Las cantidades registradas mediante paquetes y unidades adicionales serán convertidas automáticamente a dicha unidad base utilizando la cantidad establecida en la presentación del producto.

La existencia se determinará considerando:

- Las entradas de productos como cantidades que aumentan el stock.
- Las salidas de productos como cantidades que disminuyen el stock.
- La cantidad de unidades contenidas en cada presentación.
- Las unidades adicionales registradas en cada movimiento.

De esta manera, el sistema podrá obtener el stock actual sin necesidad de almacenar manualmente una cantidad de existencia independiente, reduciendo el riesgo de inconsistencias entre los movimientos registrados y las existencias mostradas.

La consulta de stock se realizará mediante una operación de cálculo sobre los movimientos registrados para cada producto.

### 7. Integridad y validación de los datos

En el diseño de la base de datos se establecieron mecanismos de validación para mantener la integridad y consistencia de la información almacenada.

Para ello se utilizan diferentes elementos de PostgreSQL, entre ellos:

- Claves primarias (`PRIMARY KEY`) para identificar de forma única cada registro.
- Claves foráneas (`FOREIGN KEY`) para establecer relaciones entre las tablas.
- Restricciones de obligatoriedad (`NOT NULL`) en los campos que requieren información.
- Restricciones de unicidad (`UNIQUE`) para evitar registros duplicados en determinados campos.
- Restricciones de validación (`CHECK`) para controlar valores permitidos.
- Valores predeterminados (`DEFAULT`) cuando corresponde.

Estas restricciones permiten que parte de las reglas de integridad sean controladas directamente por la base de datos y no dependan únicamente de la aplicación.

Además, durante el desarrollo se realizarán pruebas para verificar que las relaciones, restricciones y operaciones definidas funcionen correctamente.

### 8. Control de usuarios, roles y permisos

La base de datos contempla un esquema de seguridad para controlar el acceso de los usuarios al sistema.

Para ello se definieron las entidades:

- `usuario`
- `rol`
- `permiso`
- `rol_permiso`

La tabla `usuario` permite registrar las cuentas que tendrán acceso al sistema y asociarlas con un rol.

La tabla `rol` permite definir diferentes perfiles de acceso, mientras que la tabla `permiso` permite establecer las acciones que pueden realizarse dentro del sistema. La tabla `rol_permiso` establece la relación entre los roles y los permisos correspondientes.

Este diseño permitirá implementar diferentes niveles de acceso de acuerdo con las funciones asignadas a cada usuario autorizado.

Los roles y permisos específicos serán definidos y validados posteriormente de acuerdo con las necesidades y responsabilidades del personal del CDI.

### 9. Seguridad de las contraseñas

Las contraseñas de los usuarios deberán manejarse mediante mecanismos de almacenamiento seguro.

Aunque la tabla `usuario` dispone de un campo destinado a almacenar la información relacionada con la contraseña, el sistema no deberá guardar las contraseñas en texto plano dentro de la base de datos.

Durante la implementación se utilizará un mecanismo de hash seguro para proteger las contraseñas. De esta manera, ante una consulta directa a la base de datos, no será posible obtener las contraseñas originales de los usuarios.

La validación de las credenciales se realizará mediante el mecanismo de autenticación establecido para el acceso de los usuarios.

### 10. Conservación de la información histórica

La base de datos se diseñará considerando la necesidad de conservar información histórica generada durante el funcionamiento del sistema.

Los registros que posean información histórica o que mantengan relaciones con otras entidades no deberán eliminarse físicamente de manera innecesaria. En estos casos se utilizarán mecanismos que permitan conservar la información y evitar la pérdida de datos relacionados.

En las entidades que utilicen un estado activo/inactivo, el cambio de estado permitirá dejar de utilizar un registro sin eliminarlo físicamente de la base de datos.

En el caso de los movimientos de inventario, estos deberán conservarse debido a que forman parte del historial de entradas y salidas utilizado para determinar las existencias de los productos.

Esta decisión busca mantener la trazabilidad de la información, preservar el historial de operaciones y evitar inconsistencias en los registros relacionados.

### 11. Respaldo de la base de datos

Como medida de protección de la información, se contempla la realización de respaldos periódicos de la base de datos.

Los respaldos permitirán contar con una copia de la información almacenada y facilitar su recuperación ante situaciones como pérdida de datos, errores técnicos o fallos en la infraestructura donde se encuentre alojado el sistema.

La estrategia de respaldo deberá considerar la base de datos PostgreSQL y deberá realizarse de acuerdo con las condiciones de infraestructura disponibles durante la implementación y puesta en funcionamiento del sistema.

La frecuencia, ubicación y procedimiento específico de los respaldos serán definidos durante la etapa de implementación y podrán ajustarse de acuerdo con las necesidades del CDI y las características del servidor utilizado.

### 12. Mantenibilidad y posibilidad de ampliación

La estructura de la base de datos se diseñará de manera que facilite su mantenimiento y permita incorporar nuevas funcionalidades conforme evolucionen las necesidades del Centro de Desarrollo Infantil (CDI) Niño Jesús.

La separación de la información en diferentes entidades relacionadas permitirá realizar modificaciones y ampliaciones de manera organizada, reduciendo la necesidad de alterar estructuras que no estén directamente relacionadas con los nuevos requerimientos.

El diseño contempla la posibilidad de incorporar posteriormente nuevas tablas, campos, relaciones o funcionalidades, siempre que estas sean identificadas y validadas durante el proceso de desarrollo y de acuerdo con las necesidades del CDI.

Cualquier modificación futura deberá considerar la integridad de las relaciones existentes y la conservación de la información histórica.

### 13. Requisitos y decisiones pendientes de validación

El diseño actual de la base de datos corresponde a una versión inicial construida a partir de la información recopilada durante el diagnóstico y de los requerimientos identificados para el sistema.

Antes de considerar definitiva la estructura de la base de datos, será necesario validar con el personal responsable del CDI los aspectos que dependan directamente de sus procedimientos de trabajo.

Entre los aspectos pendientes de validación se consideran:

- Roles y niveles de acceso de los usuarios.
- Permisos específicos para cada rol.
- Información que deberá ser obligatoria en cada expediente.
- Procedimientos utilizados para el registro y actualización de los expedientes infantiles.
- Reglas específicas para el control del inventario.
- Categorías y productos que serán administrados por el sistema.
- Presentaciones y unidades de medida utilizadas para cada producto.
- Procedimiento para el registro de entradas y salidas del inventario.
- Frecuencia y procedimiento de los respaldos.
- Reportes y consultas que serán requeridos por el personal del CDI.

Las modificaciones que surjan durante esta etapa de validación serán incorporadas al diseño antes de establecer la estructura definitiva de la base de datos.

### 14. Evolución del diseño de la base de datos

El diseño de la base de datos ha evolucionado durante el desarrollo del proyecto de acuerdo con la información obtenida en el diagnóstico, la identificación de requerimientos y las decisiones técnicas adoptadas para la construcción del sistema.

Inicialmente, el proyecto contemplaba una solución de escritorio. Posteriormente, a partir de la revisión de los requerimientos y de las recomendaciones realizadas durante el proceso de desarrollo, se decidió orientar la solución hacia un sistema web integrado mediante una API REST y una base de datos PostgreSQL.

A partir de esta decisión, se estableció una estructura de base de datos orientada a organizar la información de los expedientes infantiles, el control del inventario y la seguridad de los usuarios.

Entre las principales decisiones incorporadas durante la evolución del diseño se encuentran:

- Organización de las tablas en las áreas de registro infantil, inventario y seguridad.
- Incorporación del manejo de registros activos e inactivos en determinadas entidades.
- Diseño del inventario mediante productos y movimientos de entrada y salida.
- Incorporación del manejo de paquetes y unidades adicionales en los movimientos de inventario.
- Cálculo del stock a partir del historial de movimientos.
- Incorporación de una estructura para roles y permisos.
- Aplicación de restricciones para mantener la integridad de los datos.

La estructura continuará siendo revisada durante las etapas de análisis, desarrollo y validación. Por lo tanto, podrán realizarse ajustes cuando se identifiquen nuevos requerimientos o sea necesario modificar aspectos del diseño.

### 15. Criterio general para modificaciones de la base de datos

Cualquier modificación realizada a la estructura de la base de datos deberá analizarse antes de ser incorporada, considerando su relación con los requerimientos del sistema, la integridad de los datos y las relaciones existentes entre las entidades.

Las nuevas tablas, campos, relaciones o restricciones deberán responder a una necesidad identificada durante el desarrollo o a un requerimiento validado con el CDI.

Cuando una modificación afecte información existente, se deberá considerar la conservación de los datos históricos y evitar cambios que puedan provocar pérdida de información o inconsistencias en los registros relacionados.

Las modificaciones realizadas durante el desarrollo deberán mantenerse documentadas para conservar la trazabilidad de las decisiones tomadas sobre la estructura de la base de datos.

