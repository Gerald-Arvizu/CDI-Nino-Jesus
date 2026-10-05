# Diagrama de la Base de Datos
## Sistema de Gestión del CDI Niño Jesús

```mermaid
erDiagram

    %% =========================
    %% REGISTRO DE NIÑOS
    %% =========================

    NINO {
        INTEGER id_nino PK
        VARCHAR nombre_nino
        VARCHAR apellido_nino
        DATE fecha_nacimiento
        TEXT direccion
    }

    SALUD {
        INTEGER id_salud PK
        INTEGER id_nino FK
        VARCHAR nacimiento_termino
        VARCHAR tipo_parto
        BOOLEAN alergias
        BOOLEAN discapacidad
        TEXT enfermedades
    }

    HABITO {
        INTEGER id_habito PK
        INTEGER id_nino FK
        VARCHAR apetito
        VARCHAR sueno
        VARCHAR comportamiento
        VARCHAR tipo_juego
    }

    MATRICULA {
        INTEGER id_matricula PK
        INTEGER id_nino FK
        DATE fecha_matricula
        VARCHAR area_cdi
        VARCHAR nivel
    }

    RESPONSABLES {
        INTEGER id_responsable PK
        VARCHAR nombre
        VARCHAR apellido
        VARCHAR cedula
        VARCHAR celular
        VARCHAR ocupacion
    }

    MATRICULA_RESPONSABLES {
        INTEGER id_matricula PK, FK
        INTEGER id_responsable PK, FK
        VARCHAR parentesco
    }

    CASA {
        INTEGER id_casa PK
        INTEGER id_matricula FK
        VARCHAR tipo_casa
        VARCHAR titulo_propiedad
        VARCHAR estado_casa
    }

    CONTACTO_EMERGENCIA {
        INTEGER id_contacto PK
        INTEGER id_matricula FK
        VARCHAR nombre_contacto
        VARCHAR apellido_contacto
        VARCHAR parentesco
        VARCHAR celular
    }

    PERSONA_RETIRO {
        INTEGER id_persona_retiro PK
        INTEGER id_matricula FK
        VARCHAR nombre
        VARCHAR apellido
        VARCHAR parentesco
        VARCHAR telefono
    }

    TIPO_DOCUMENTO {
        INTEGER id_tipo_documento PK
        VARCHAR nombre_documento
        BOOLEAN obligatorio
    }

    DOCUMENTO {
        INTEGER id_documento PK
        INTEGER id_matricula FK
        INTEGER id_tipo_documento FK
        BOOLEAN entregado
        DATE fecha_entrega
    }

    VACUNA {
        INTEGER id_vacuna PK
        VARCHAR nombre_vacuna
    }

    NINO_VACUNA {
        INTEGER id_nino PK, FK
        INTEGER id_vacuna PK, FK
        BOOLEAN aplicada
        DATE fecha_aplicacion
    }

    FAMILIAR {
        INTEGER id_familiar PK
        VARCHAR nombre
        VARCHAR apellido
        INTEGER edad
        VARCHAR ocupacion
    }

    NINO_FAMILIAR {
        INTEGER id_nino PK, FK
        INTEGER id_familiar PK, FK
        VARCHAR parentesco
    }


    %% =========================
    %% INVENTARIO
    %% =========================

    CATEGORIA_PRODUCTO {
        INTEGER id_categoria PK
        VARCHAR nombre_categoria
        VARCHAR descripcion
    }

    PRODUCTO {
        INTEGER id_producto PK
        VARCHAR codigo
        VARCHAR nombre_producto
        VARCHAR unidad_medida
        INTEGER stock_minimo
        INTEGER id_categoria FK
    }

    COLOR {
        INTEGER id_color PK
        VARCHAR nombre_color
    }

    PRODUCTO_COLOR {
        INTEGER id_producto PK, FK
        INTEGER id_color PK, FK
    }

    MOVIMIENTO_INVENTARIO {
        INTEGER id_movimiento PK
        INTEGER id_producto FK
        INTEGER id_usuario FK
        VARCHAR tipo_movimiento
        INTEGER cantidad
        TIMESTAMP fecha_movimiento
    }


    %% =========================
    %% SEGURIDAD
    %% =========================

    ROL {
        INTEGER id_rol PK
        VARCHAR nombre_rol
        VARCHAR descripcion
    }

    USUARIO {
        INTEGER id_usuario PK
        INTEGER id_rol FK
        VARCHAR nombre
        VARCHAR apellido
        VARCHAR usuario
        BOOLEAN activo
    }

    PERMISO {
        INTEGER id_permiso PK
        VARCHAR nombre_permiso
        VARCHAR descripcion
    }

    ROL_PERMISO {
        INTEGER id_rol PK, FK
        INTEGER id_permiso PK, FK
    }


    %% =========================
    %% RELACIONES
    %% =========================

    NINO ||--|| SALUD : tiene
    NINO ||--|| HABITO : registra
    NINO ||--o{ MATRICULA : posee

    NINO ||--o{ NINO_VACUNA : registra
    VACUNA ||--o{ NINO_VACUNA : corresponde

    NINO ||--o{ NINO_FAMILIAR : relaciona
    FAMILIAR ||--o{ NINO_FAMILIAR : pertenece

    MATRICULA ||--o{ MATRICULA_RESPONSABLES : relaciona
    RESPONSABLES ||--o{ MATRICULA_RESPONSABLES : participa

    MATRICULA ||--|| CASA : registra
    MATRICULA ||--o{ CONTACTO_EMERGENCIA : tiene
    MATRICULA ||--o{ PERSONA_RETIRO : autoriza
    MATRICULA ||--o{ DOCUMENTO : contiene

    TIPO_DOCUMENTO ||--o{ DOCUMENTO : define

    CATEGORIA_PRODUCTO ||--o{ PRODUCTO : clasifica
    PRODUCTO ||--o{ PRODUCTO_COLOR : relaciona
    COLOR ||--o{ PRODUCTO_COLOR : asigna

    PRODUCTO ||--o{ MOVIMIENTO_INVENTARIO : registra
    USUARIO ||--o{ MOVIMIENTO_INVENTARIO : realiza

    ROL ||--o{ USUARIO : asigna
    ROL ||--o{ ROL_PERMISO : posee
    PERMISO ||--o{ ROL_PERMISO : contiene
```