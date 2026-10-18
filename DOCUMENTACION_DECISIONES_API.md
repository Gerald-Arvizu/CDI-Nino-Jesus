# DOCUMENTACIÓN DE DECISIONES DE LA API
## Sistema de Gestión CDI Niño Jesús

### 1. Propósito

Este documento registra las decisiones técnicas tomadas durante
el desarrollo de la API REST del sistema de gestión del CDI Niño Jesús.

La API tiene como finalidad servir como intermediaria entre el
sistema web y la base de datos PostgreSQL.

---

## 2. Tecnología utilizada

La API fue desarrollada utilizando:

- ASP.NET Core
- C#
- Entity Framework Core
- PostgreSQL
- Swagger / OpenAPI
- Git
- GitHub

---

## 3. Arquitectura

Se estableció una arquitectura basada en:

Sistema Web
     ↓
API REST
     ↓
Entity Framework Core
     ↓
PostgreSQL

La API REST se encarga de recibir las solicitudes del sistema web,
procesar la información y comunicarse con la base de datos.

---

## 4. Controladores

Se desarrollaron controladores REST para las diferentes entidades
de la base de datos.

Entre ellos:

- CasasController
- CategoriaProductosController
- ColoresController
- ContactosEmergenciaController
- DocumentosController
- FamiliarsController
- HabitosController
- MatriculaResponsablesController
- MatriculasController
- MovimientoInventariosController
- NinoFamiliarsController
- NinoVacunasController
- NinosController
- PermisosController
- PersonaRetirosController
- ProductosController
- ResponsablesController
- RolesController
- SaludsController
- TipoDocumentosController
- UsuariosController
- VacunasController

---

## 5. Uso de DTOs

Se implementaron DTOs en determinados procesos de la API.

Los DTOs permiten controlar los datos que recibe y devuelve
la API sin depender directamente de toda la estructura de las
entidades de Entity Framework.

DTOs implementados:

- HabitoCreateDto
- MatriculaResponsableDto
- MovimientoInventarioCreateDto
- NinoCreateDto
- ProductoCreateDto
- UsuarioCreateDto

---

## 6. Control de referencias entre entidades

Durante las pruebas se detectaron relaciones entre entidades
que podían provocar referencias circulares al serializar los
objetos en JSON.

Para evitar este comportamiento se utilizaron respuestas
controladas mediante DTOs en los endpoints correspondientes.

---

## 7. Códigos de respuesta HTTP

Se estableció el uso de códigos HTTP de acuerdo con el resultado
de cada operación.

| Código | Uso |
|---|---|
| 200 | Consulta exitosa |
| 201 | Registro creado correctamente |
| 204 | Actualización o eliminación exitosa |
| 400 | Solicitud incorrecta |
| 404 | Registro no encontrado |
| 500 | Error interno del servidor |

---

## 8. Validación de relaciones

Antes de crear determinados registros relacionados, la API verifica
que exista previamente el registro principal correspondiente.

Por ejemplo, para registrar información relacionada con un niño,
se verifica que el niño exista en la base de datos.

---

## 9. Pruebas mediante Swagger

Los endpoints fueron probados utilizando Swagger.

Se verificaron operaciones:

- GET
- GET por ID
- POST
- PUT
- DELETE

Se comprobaron los códigos de respuesta y la actualización
correcta de los registros.

---

## 10. Control de versiones

El proyecto utiliza Git y GitHub para el control de versiones.

Commit realizado:

7ca2166

Mensaje:

"Implementacion de controladores y DTOs de la API"

El commit fue enviado correctamente a la rama:

master
