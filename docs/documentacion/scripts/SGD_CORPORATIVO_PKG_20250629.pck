CREATE OR REPLACE NONEDITIONABLE PACKAGE SGD_CORPORATIVO_PKG AS

  /*
   * Package para gestionar operaciones relacionadas con la tabla SGD_EXPEDIENTE
   * Autor: ADG
   * Fecha: 2025-04-10
   */


    vg_version CONSTANT VARCHAR2(20) := '20250629 v1';

    -----------------------------------------------------------------------------


                               
    PROCEDURE PRC_LISTA_FACTURA_CORP_PAG (
                               p_page_number IN NUMBER,
                               p_page_size IN NUMBER,
                               p_estado_expediente in VARCHAR2,
                               p_usuario in VARCHAR2,
                               p_serie in VARCHAR2,
                               p_numero in NUMBER,
                               p_iafa in VARCHAR2,
                               p_estado in VARCHAR2,
                               p_fecha_devolucion_desde IN VARCHAR2,
                               p_fecha_devolucion_hasta IN VARCHAR2,
                               p_fecha_registro_desde IN VARCHAR2,
                               p_fecha_registro_hasta IN VARCHAR2,
                               p_cursor    OUT SYS_REFCURSOR);
                               
    /*PROCEDURE PRC_LISTA_FACTURA_CORP_PAG (
                               p_page_number IN NUMBER,
                               p_page_size IN NUMBER,
                               p_estado in VARCHAR2,
                               p_serie in VARCHAR2,
                               p_numero in NUMBER,
                               p_cursor    OUT SYS_REFCURSOR);*/
    
    PROCEDURE PRC_LISTA_FACTURA_SEDE_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede  IN NUMBER,
                                       p_estado_expediente in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_iafa in VARCHAR2,
                                       p_estado in VARCHAR2,
                                       p_fecha_devolucion_desde IN VARCHAR2,
                                       p_fecha_devolucion_hasta IN VARCHAR2,
                                       p_fecha_registro_desde IN VARCHAR2,
                                       p_fecha_registro_hasta IN VARCHAR2,
                                       p_cursor    OUT SYS_REFCURSOR);
                                       
     /*PROCEDURE PRC_LISTA_FACTURA_SEDE_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede  IN NUMBER,
                                       p_estado in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_cursor    OUT SYS_REFCURSOR);*/                                      
                                       
                                       
    PROCEDURE PRC_LISTA_FACTURA_AREA_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede IN NUMBER,
                                       p_id_area  IN NUMBER,
                                       p_id_usuario_area in NUMBER,
                                       p_estado in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_cursor    OUT SYS_REFCURSOR);
                                       

    PROCEDURE PRC_LISTA_FACTURA_PROF_PAG (
                                         p_page_number IN NUMBER,
                                         p_page_size IN NUMBER,
                                         p_id_usuario_profesional  IN NUMBER,
                                         p_estado in VARCHAR2,
                                         p_serie in VARCHAR2,
                                         p_numero in NUMBER,
                                         p_cursor    OUT SYS_REFCURSOR);


    PROCEDURE PRC_ASIGNAR_PROFESIONAL (
        p_id_expediente_area        IN NUMBER,
        p_id_expediente             IN NUMBER,
        p_id_sede                   IN NUMBER,
        p_id_area                   IN NUMBER,
        p_id_motivo                 IN NUMBER,
        p_id_usuario_profesional    IN NUMBER,
        p_usuario_profesional       IN VARCHAR2,
        p_comentario                IN VARCHAR2,
        p_fecha_envio               IN DATE,
        p_fecha_recepcion           IN DATE,
        p_estado_atencion           IN VARCHAR2,
        p_guid_registro             IN VARCHAR2,
        p_usuario_creacion          IN VARCHAR2,
        p_fecha_creacion            IN DATE,
        p_nuevo_id                  OUT NUMBER
    );

    PROCEDURE PRC_CIERRE_ASIGNA_AREA (
        p_id_expediente            IN  NUMBER,
        p_usuario_creacion         IN  VARCHAR2,
        p_fecha_creacion           IN  DATE
    );
    
    -- -------------

    PROCEDURE PRC_UPLOAD_EXCEL (
      p_id_upload            IN  VARCHAR2,
      p_usuario_creacion     IN  VARCHAR2,
      p_fecha_creacion       IN  DATE
    );

    -- -------------
    FUNCTION FNC_ESTADO_AVANCE
     (p_id_expediente NUMBER) return number;
       
    FUNCTION FNC_ESTADO_ATENCION
     (p_id_expediente NUMBER) return varchar2;
     
    FUNCTION FNC_TABLA_DESCRIPCION
     (p_cod_tabla SGD_TABLA.CODIGO%TYPE,
      p_cod_detalle SGD_TABLA_DETALLE.CODIGO%TYPE) return varchar2;   
      
    FUNCTION FNC_OBTENER_VERSION RETURN VARCHAR2;
    
    FUNCTION FNC_EXPEDIENTE_MOTIVOS
    (p_id_expediente NUMBER) return varchar2;

    FUNCTION FNC_EXPEDIENTE_AREAS
    (p_id_expediente NUMBER) return varchar2;

    FUNCTION FNC_EXPEDIENTE_PROFESIONALES
    (p_id_expediente NUMBER,
     p_id_area NUMBER) return varchar2;
                 
END SGD_CORPORATIVO_PKG;
/
CREATE OR REPLACE NONEDITIONABLE PACKAGE BODY SGD_CORPORATIVO_PKG AS

  /*
   * Package para gestionar operaciones relacionadas con la tabla SGD_EXPEDIENTE
   * Autor: ADG
   * Fecha: 2025-04-02
   */

  PROCEDURE PRC_LISTA_FACTURA_CORP_PAG (
                               p_page_number IN NUMBER,
                               p_page_size IN NUMBER,
                               p_estado_expediente in VARCHAR2,
                               p_usuario in VARCHAR2,
                               p_serie in VARCHAR2,
                               p_numero in NUMBER,
                               p_iafa in VARCHAR2,
                               p_estado in VARCHAR2,
                               p_fecha_devolucion_desde IN VARCHAR2,
                               p_fecha_devolucion_hasta IN VARCHAR2,
                               p_fecha_registro_desde IN VARCHAR2,
                               p_fecha_registro_hasta IN VARCHAR2,
                               p_cursor    OUT SYS_REFCURSOR)
  IS
    v_Total  integer;
  BEGIN

    -- Total Registros considerando los filtros
    SELECT count(*)
       into v_Total
     FROM SGD_EXPEDIENTE
    WHERE ACTIVO = 1
      -- Estado
      AND (
            p_estado_expediente = '0'
            OR (p_estado_expediente = 'EN_CURSO' AND ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
            OR (p_estado_expediente NOT IN ('0', 'EN_CURSO') AND ESTADO_EXPEDIENTE = p_estado_expediente)
          )
    -- USUARIO (filtro din�mico)
    AND (
          p_usuario IS NULL OR TRIM(p_usuario) = '' OR USUARIO_CREACION = p_usuario
        )
    -- Serie (filtro din�mico)
    AND (
        p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
      )
    -- N�mero (filtro din�mico)
    AND (
        p_numero = 0 OR NUMERO = p_numero
       )
    -- IAFA (filtro din�mico)
    AND (
          p_iafa IS NULL OR TRIM(p_iafa) = '' OR ID_IAFA = TO_NUMBER(p_iafa)
        )
    -- Todos los estados
    AND (
        p_estado = '0' -- Todos los estados
        OR (p_estado = '1' AND ESTADO_EXPEDIENTE != 'CERRADO') -- En Curso (diferente a CERRADO)
        OR (p_estado = '2' AND ESTADO_EXPEDIENTE = 'CERRADO') -- Cerrado (exactamente CERRADO)
        )
    -- Fecha de devolucion (filtro dinamico)
    AND (
          (p_fecha_devolucion_desde IS NULL OR TRIM(p_fecha_devolucion_desde) = '')
          OR FECHA_DEVOLUCION >= TO_DATE(p_fecha_devolucion_desde, 'dd/mm/yyyy')
        )
    AND (
          (p_fecha_devolucion_hasta IS NULL OR TRIM(p_fecha_devolucion_hasta) = '')
          OR FECHA_DEVOLUCION <= TO_DATE(p_fecha_devolucion_hasta, 'dd/mm/yyyy')
        )
    -- Fecha de registro (filtro din?mico)
    AND (
          (p_fecha_registro_desde IS NULL OR TRIM(p_fecha_registro_desde) = '')
          OR FECHA_CREACION >= TO_DATE(p_fecha_registro_desde, 'dd/mm/yyyy')
        )
    AND (
          (p_fecha_registro_hasta IS NULL OR TRIM(p_fecha_registro_hasta) = '')
          OR FECHA_CREACION <= TO_DATE(p_fecha_registro_hasta, 'dd/mm/yyyy') + 1
        )
    ;      
      
    OPEN p_cursor FOR
      WITH CTE
           AS (
              SELECT
                  ROW_NUMBER() OVER(ORDER BY  ID_EXPEDIENTE DESC) AS FILA,
                  ID_EXPEDIENTE AS ID
               FROM SGD_EXPEDIENTE 
               WHERE ACTIVO = 1
                -- Estado
                AND (
                      p_estado_expediente = '0'
                      OR (p_estado_expediente = 'EN_CURSO' AND ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
                      OR (p_estado_expediente NOT IN ('0', 'EN_CURSO') AND ESTADO_EXPEDIENTE = p_estado_expediente)
                    )
        -- USUARIO (filtro din�mico)
        AND (
          p_usuario IS NULL OR TRIM(p_usuario) = '' OR USUARIO_CREACION = p_usuario
        )
        -- Serie (filtro din�mico)
        AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
        -- N�mero (filtro din�mico)
        AND (
          p_numero = 0 OR NUMERO = p_numero
        )
        -- IAFA (filtro din�mico)
        AND (
          p_iafa IS NULL OR TRIM(p_iafa) = '' OR ID_IAFA = TO_NUMBER(p_iafa)
        )
        -- Todos los estados
        AND (
          p_estado = '0' -- Todos los estados
          OR (p_estado = '1' AND ESTADO_EXPEDIENTE != 'CERRADO') -- En Curso (diferente a CERRADO)
          OR (p_estado = '2' AND ESTADO_EXPEDIENTE = 'CERRADO') -- Cerrado (exactamente CERRADO)
        )
        -- Fecha de devoluci?n (filtro din?mico)
        AND (
              (p_fecha_devolucion_desde IS NULL OR TRIM(p_fecha_devolucion_desde) = '')
              OR FECHA_DEVOLUCION >= TO_DATE(p_fecha_devolucion_desde, 'dd/mm/yyyy')
        )
        AND (
              (p_fecha_devolucion_hasta IS NULL OR TRIM(p_fecha_devolucion_hasta) = '')
              OR FECHA_DEVOLUCION <= TO_DATE(p_fecha_devolucion_hasta, 'dd/mm/yyyy')
        )
        -- Fecha de registro (filtro din?mico)
        AND (
              (p_fecha_registro_desde IS NULL OR TRIM(p_fecha_registro_desde) = '')
              OR FECHA_CREACION >= TO_DATE(p_fecha_registro_desde, 'dd/mm/yyyy')
        )
        AND (
              (p_fecha_registro_hasta IS NULL OR TRIM(p_fecha_registro_hasta) = '')
              OR FECHA_CREACION <= TO_DATE(p_fecha_registro_hasta, 'dd/mm/yyyy') + 1
        )
             ),
             CTE_CORRELATIVO
             AS (SELECT C.ID,
                        C.FILA
                 FROM CTE C
                 WHERE FILA BETWEEN (p_page_number + 1) AND (p_page_number + p_page_size)
                 )
             -- Lista
            SELECT T1.ID_EXPEDIENTE As IdExpediente,
                   T1.ID_SEDE As IdSede,
                   T1.ID_IAFA As IdIafa,
                   T1.ORIGEN As Origen,
                   T1.TIPO_COMPROBANTE As TipoComprobante,
                   T1.ES_PRE_LIQUIDACION As EsPreLiquidacion,
                   T1.SERIE As Serie,
                   T1.NUMERO As Numero,
                   T1.ANIO_PRELIQUIDACION As AnioPreliquidacion,
                   T1.NUMERO_PRELIQUIDACION As NumeroPreliquidacion,
                   T1.FECHA_EMISION As FechaEmision,
                   T1.IMPORTE As Importe,
                   T1.MONEDA As Moneda,
                   T1.TIPO_NG As TipoNg,
                   T1.ESTADO_INICIAL_COMPROBANTE As EstadoInicialComprobante,
                   T1.CANAL_RECEPCION As CanalRecepcion,
                   T1.FECHA_DEVOLUCION As FechaDevolucion,
                   TO_CHAR(T1.FECHA_DEVOLUCION, 'dd/MM/yyyy') As FechaDevolucionTexto,
                   TO_CHAR(T2.FECHA_ENVIO, 'dd/MM/yyyy') As FechaEnvioSedeTexto,-- 2025.06
                   T1.OBSERVACIONES As Observaciones,
                   T1.ESTADO_EXPEDIENTE As EstadoExpediente,
                   T1.FECHA_CIERRE As FechaCierre,
                   TO_CHAR(T1.FECHA_CIERRE, 'dd/MM/yyyy') As FechaCierreTexto,-- 2025.06
                   CASE
                    WHEN T1.ESTADO_EXPEDIENTE = 'CERRADO' THEN 
                      TRUNC(T1.FECHA_CIERRE) - TRUNC(T2.FECHA_ENVIO)                      
                    WHEN T1.ESTADO_EXPEDIENTE = 'REGISTRADO' THEN                       
                      0
                    ELSE
                      TRUNC(SYSDATE) - TRUNC(T2.FECHA_ENVIO)
                   END AS DiasAtencionTotal,     -- 2025.06                                  
                   T1.SERIE_REFACTURA As SerieRefactura,
                   T1.NUMERO_REFACTURA As NumeroRefactura,
                   T1.GUID_REGISTRO As GuidRegistro,
                   T1.ACTIVO As Activo,
--                    T1.USUARIO_CREACION As UsuarioCreacion,
                   USUA.NOMBRE As UsuarioCreacion,
                   T1.FECHA_CREACION As FechaCreacion,
                   TO_CHAR(T1.FECHA_CREACION, 'dd/MM/yyyy') As FechaCreacionTexto,                                      
                   T1.USUARIO_MODIFICACION As UsuarioModificacion,
                   T1.FECHA_MODIFICACION As FechaModificacion,
                   SEDE.NOMBRE as NombreSede,
                   IAFA.RAZON_SOCIAL || '  ' as RazonSocial,
                   CASE
                     WHEN T1.TIPO_COMPROBANTE = '01' THEN
                         'F' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     WHEN T1.TIPO_COMPROBANTE = '03' THEN
                         'B' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     ELSE
                         T1.SERIE || '-' || T1.NUMERO
                   END as NumeroComprobante,
                   FNC_TABLA_DESCRIPCION('ORIGEN',T1.ORIGEN) AS OrigenDescripcion, -- 2025.06
                   FNC_TABLA_DESCRIPCION('ESTADO_EXPEDIENTE',T1.ESTADO_EXPEDIENTE) AS EstadoExpedienteDescripcion,-- 2025.06                   
                   FNC_EXPEDIENTE_MOTIVOS(T1.ID_EXPEDIENTE)  As MotivoDescripcion,
                   FNC_EXPEDIENTE_AREAS(T1.ID_EXPEDIENTE)  As Areas,
                   FNC_ESTADO_AVANCE(T1.ID_EXPEDIENTE) AS Avanze,
                   FNC_ESTADO_ATENCION (T1.ID_EXPEDIENTE) AS EstadoAtencionDescripcion,                                        
                   -- Paginacion
                   v_Total AS NroTotalRegistros
                 FROM SGD_EXPEDIENTE T1 INNER JOIN CTE_CORRELATIVO ON CTE_CORRELATIVO.ID = T1.ID_EXPEDIENTE
                    LEFT JOIN SGD_EXPEDIENTE_SEDE T2 ON T1.ID_EXPEDIENTE = T2.ID_EXPEDIENTE                  
                    LEFT JOIN SGD_SEDE SEDE ON T1.ID_SEDE = SEDE.ID_SEDE
                    LEFT JOIN SGD_IAFA IAFA ON T1.ID_IAFA = IAFA.ID_IAFA
                    LEFT JOIN SEG_USUARIO USUA ON T1.USUARIO_CREACION = USUA.LOGIN
                 ORDER BY T1.ID_EXPEDIENTE DESC;

  END;

  PROCEDURE PRC_LISTA_FACTURA_SEDE_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede  IN NUMBER,
                                       p_estado_expediente in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_iafa in VARCHAR2,
                                       p_estado in VARCHAR2,
                                       p_fecha_devolucion_desde IN VARCHAR2,
                                       p_fecha_devolucion_hasta IN VARCHAR2,
                                       p_fecha_registro_desde IN VARCHAR2,
                                       p_fecha_registro_hasta IN VARCHAR2,
                                       p_cursor    OUT SYS_REFCURSOR)
  IS
    v_Total  integer;
  BEGIN

    -- Total Registros considerando los filtros
    SELECT count(*)
       into v_Total
     FROM SGD_EXPEDIENTE T1
          INNER JOIN SGD_SEDE T2 ON (T1.ID_SEDE = T2.ID_SEDE)
          INNER JOIN SGD_EXPEDIENTE_SEDE T3 ON (T1.ID_EXPEDIENTE = T3.ID_EXPEDIENTE)
    WHERE T1.ACTIVO = 1
      AND T2.ACTIVO = 1
      AND T1.ID_SEDE = p_id_sede
      -- Estado
      AND (
            p_estado_expediente = '0'
            OR (p_estado_expediente = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
            OR (p_estado_expediente NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado_expediente)
          )
      -- Serie (filtro din�mico)
      AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
       -- N�mero (filtro din�mico)
      AND (
          p_numero = 0 OR NUMERO = p_numero
          )
      -- IAFA (filtro din�mico)
      AND (
          p_iafa IS NULL OR TRIM(p_iafa) = '' OR ID_IAFA = TO_NUMBER(p_iafa)
         )
      -- Todos los estados
      AND (
         p_estado = '0' -- Todos los estados
         OR (p_estado = '1' AND ESTADO_EXPEDIENTE != 'CERRADO') -- En Curso (diferente a CERRADO)
         OR (p_estado = '2' AND ESTADO_EXPEDIENTE = 'CERRADO') -- Cerrado (exactamente CERRADO)
        )
      -- Fecha de devoluci?n (filtro din?mico)
      AND (
            (p_fecha_devolucion_desde IS NULL OR TRIM(p_fecha_devolucion_desde) = '')
            OR T1.FECHA_DEVOLUCION >= TO_DATE(p_fecha_devolucion_desde, 'dd/mm/yyyy')
          )
      AND (
            (p_fecha_devolucion_hasta IS NULL OR TRIM(p_fecha_devolucion_hasta) = '')
            OR T1.FECHA_DEVOLUCION <= TO_DATE(p_fecha_devolucion_hasta, 'dd/mm/yyyy')
          )
      -- Fecha de registro (filtro din?mico)
      AND (
            (p_fecha_registro_desde IS NULL OR TRIM(p_fecha_registro_desde) = '')
            OR T1.FECHA_CREACION >= TO_DATE(p_fecha_registro_desde, 'dd/mm/yyyy')
          )
      AND (
           (p_fecha_registro_hasta IS NULL OR TRIM(p_fecha_registro_hasta) = '')
            OR T1.FECHA_CREACION <= TO_DATE(p_fecha_registro_hasta, 'dd/mm/yyyy') + 1 
          )   
          ;      

    OPEN p_cursor FOR
      WITH CTE
           AS (
              SELECT
                  ROW_NUMBER() OVER(ORDER BY  T1.ID_EXPEDIENTE DESC) AS FILA,
                  T1.ID_EXPEDIENTE AS ID
               FROM SGD_EXPEDIENTE T1
                    INNER JOIN SGD_SEDE T2 ON (T1.ID_SEDE = T2.ID_SEDE)
                    INNER JOIN SGD_EXPEDIENTE_SEDE T3 ON (T1.ID_EXPEDIENTE = T3.ID_EXPEDIENTE)
              WHERE T1.ACTIVO = 1
                AND T2.ACTIVO = 1
                AND T1.ID_SEDE = p_id_sede
                -- Estado
                AND (
                      p_estado_expediente = '0'
                      OR (p_estado_expediente = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
                      OR (p_estado_expediente NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado_expediente)
                    )
        -- Serie (filtro din�mico)
        AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
        -- N�mero (filtro din�mico)
        AND (
          p_numero = 0 OR NUMERO = p_numero
        )
        -- IAFA (filtro din�mico)
        AND (
          p_iafa IS NULL OR TRIM(p_iafa) = '' OR ID_IAFA = TO_NUMBER(p_iafa)
        )
        -- Todos los estados
        AND (
          p_estado = '0' -- Todos los estados
          OR (p_estado = '1' AND ESTADO_EXPEDIENTE != 'CERRADO') -- En Curso (diferente a CERRADO)
          OR (p_estado = '2' AND ESTADO_EXPEDIENTE = 'CERRADO') -- Cerrado (exactamente CERRADO)
        )
        -- Fecha de devoluci?n (filtro din?mico)
      AND (
            (p_fecha_devolucion_desde IS NULL OR TRIM(p_fecha_devolucion_desde) = '')
            OR T1.FECHA_DEVOLUCION >= TO_DATE(p_fecha_devolucion_desde, 'dd/mm/yyyy')
          )
      AND (
            (p_fecha_devolucion_hasta IS NULL OR TRIM(p_fecha_devolucion_hasta) = '')
            OR T1.FECHA_DEVOLUCION <= TO_DATE(p_fecha_devolucion_hasta, 'dd/mm/yyyy')
          )
      -- Fecha de registro (filtro din?mico)
      AND (
            (p_fecha_registro_desde IS NULL OR TRIM(p_fecha_registro_desde) = '')
            OR T1.FECHA_CREACION >= TO_DATE(p_fecha_registro_desde, 'dd/mm/yyyy')
          )
      AND (
           (p_fecha_registro_hasta IS NULL OR TRIM(p_fecha_registro_hasta) = '')
            OR T1.FECHA_CREACION <= TO_DATE(p_fecha_registro_hasta, 'dd/mm/yyyy') + 1
          ) 
               ),
             CTE_CORRELATIVO
             AS (SELECT C.ID,
                        C.FILA
                 FROM CTE C
                 WHERE FILA BETWEEN (p_page_number + 1) AND (p_page_number + p_page_size)
                 )
                 -- Lista
                 SELECT
                   T1.ID_EXPEDIENTE As IdExpediente,
                   T1.GUID_REGISTRO As GuidRegistro,
                   T1.ID_SEDE As IdSede,
                   SEDE.NOMBRE as NombreSede,
                   IAFA.RAZON_SOCIAL || '  ' as RazonSocial,
                   CASE
                     WHEN T1.TIPO_COMPROBANTE = '01' THEN
                         'F' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     WHEN T1.TIPO_COMPROBANTE = '03' THEN
                         'B' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     ELSE
                         T1.SERIE || '-' || T1.NUMERO
                   END as NumeroComprobante,
                   T1.FECHA_DEVOLUCION As FechaDevolucion,
                   TO_CHAR(T1.FECHA_DEVOLUCION, 'dd/MM/yyyy') As FechaDevolucionTexto,
                   TO_CHAR(T2.FECHA_ENVIO, 'dd/MM/yyyy') As FechaEnvioSedeTexto,-- 2025.06                   
                   T1.ESTADO_EXPEDIENTE As EstadoExpediente,
                   TO_CHAR(T1.FECHA_CREACION, 'dd/MM/yyyy') As FechaCreacionTexto,                                                         
                   T1.FECHA_CIERRE As FechaCierre,
                   TO_CHAR(T1.FECHA_CIERRE, 'dd/MM/yyyy') As FechaCierreTexto,-- 2025.06
                   CASE
                    WHEN T1.ESTADO_EXPEDIENTE = 'CERRADO' THEN 
                      TRUNC(T1.FECHA_CIERRE) - TRUNC(T2.FECHA_ENVIO)                      
                    WHEN T1.ESTADO_EXPEDIENTE = 'REGISTRADO' THEN                       
                      0
                    ELSE
                      TRUNC(SYSDATE) - TRUNC(T2.FECHA_ENVIO)
                   END AS DiasAtencionTotal,     -- 2025.06                                                     
                   FNC_TABLA_DESCRIPCION('ORIGEN',T1.ORIGEN) AS OrigenDescripcion, -- 2025.06
                   FNC_TABLA_DESCRIPCION('ESTADO_EXPEDIENTE',T1.ESTADO_EXPEDIENTE) AS EstadoExpedienteDescripcion,-- 2025.06                                      
                   FNC_EXPEDIENTE_MOTIVOS(T1.ID_EXPEDIENTE)  As MotivoDescripcion,
                   FNC_EXPEDIENTE_AREAS(T1.ID_EXPEDIENTE)  As Areas,
                   FNC_ESTADO_AVANCE(T1.ID_EXPEDIENTE) AS Avanze,                    
                   FNC_ESTADO_ATENCION (T1.ID_EXPEDIENTE) AS EstadoAtencionDescripcion,                                                                                               
                   -- Paginacion
                   v_Total AS NroTotalRegistros
                 FROM SGD_EXPEDIENTE T1 INNER JOIN CTE_CORRELATIVO ON CTE_CORRELATIVO.ID = T1.ID_EXPEDIENTE
                    LEFT JOIN SGD_EXPEDIENTE_SEDE T2 ON T1.ID_EXPEDIENTE = T2.ID_EXPEDIENTE                  
                    LEFT JOIN SGD_SEDE SEDE ON T1.ID_SEDE = SEDE.ID_SEDE
                    LEFT JOIN SGD_IAFA IAFA ON T1.ID_IAFA = IAFA.ID_IAFA
                 ORDER BY T1.ID_EXPEDIENTE DESC;                   


  END;

  /*PROCEDURE PRC_LISTA_FACTURA_SEDE_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede  IN NUMBER,
                                       p_estado in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_cursor    OUT SYS_REFCURSOR)
  IS
    v_Total  integer;
  BEGIN

    -- Total Registros considerando los filtros
    SELECT count(*)
       into v_Total
     FROM SGD_EXPEDIENTE T1
          INNER JOIN SGD_SEDE T2 ON (T1.ID_SEDE = T2.ID_SEDE)
          INNER JOIN SGD_EXPEDIENTE_SEDE T3 ON (T1.ID_EXPEDIENTE = T3.ID_EXPEDIENTE)
    WHERE T1.ACTIVO = 1
      AND T2.ACTIVO = 1
      AND T1.ID_SEDE = p_id_sede
      -- Estado
      AND (
            p_estado = '0'
            OR (p_estado = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
            OR (p_estado NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado)
          )
      -- Serie (filtro din�mico)
      AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
       -- N�mero (filtro din�mico)
      AND (
          p_numero = 0 OR NUMERO = p_numero
          );      

    OPEN p_cursor FOR
      WITH CTE
           AS (
              SELECT
                  ROW_NUMBER() OVER(ORDER BY  T1.ID_EXPEDIENTE DESC) AS FILA,
                  T1.ID_EXPEDIENTE AS ID
               FROM SGD_EXPEDIENTE T1
                    INNER JOIN SGD_SEDE T2 ON (T1.ID_SEDE = T2.ID_SEDE)
                    INNER JOIN SGD_EXPEDIENTE_SEDE T3 ON (T1.ID_EXPEDIENTE = T3.ID_EXPEDIENTE)
              WHERE T1.ACTIVO = 1
                AND T2.ACTIVO = 1
                AND T1.ID_SEDE = p_id_sede
                -- Estado
                AND (
                      p_estado = '0'
                      OR (p_estado = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
                      OR (p_estado NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado)
                    )
        -- Serie (filtro din�mico)
        AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
        -- N�mero (filtro din�mico)
        AND (
          p_numero = 0 OR NUMERO = p_numero
        )
               ),
             CTE_CORRELATIVO
             AS (SELECT C.ID,
                        C.FILA
                 FROM CTE C
                 WHERE FILA BETWEEN (p_page_number + 1) AND (p_page_number + p_page_size)
                 )
                 -- Lista
                 SELECT
                    T1.ID_EXPEDIENTE As IdExpediente,
                    T1.GUID_REGISTRO As GuidRegistro,
                    T1.ID_SEDE As IdSede,
                    T2.NOMBRE as NombreSede,
                   T3.RAZON_SOCIAL || '  ' as RazonSocial,
                   CASE
                     WHEN T1.TIPO_COMPROBANTE = '01' THEN
                         'F' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     WHEN T1.TIPO_COMPROBANTE = '03' THEN
                         'B' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     ELSE
                         T1.SERIE || '-' || T1.NUMERO
                   END as NumeroComprobante,
                   T1.FECHA_DEVOLUCION As FechaDevolucion,
                   TO_CHAR(T1.FECHA_DEVOLUCION, 'dd/MM/yyyy') As FechaDevolucionTexto,
                   T1.ESTADO_EXPEDIENTE As EstadoExpediente,
                   TD1.DESCRIPCION AS OrigenDescripcion,
                   TD2.DESCRIPCION AS EstadoExpedienteDescripcion,
                   (SELECT MAX(MD.DESCRIPCION)
                    FROM SGD_EXPEDIENTE_MOTIVO EM
                          INNER JOIN SGD_MOTIVO_DEVOLUCION MD ON EM.ID_MOTIVO = MD.ID_MOTIVO AND EM.ACTIVO = 1
                    WHERE EM.ID_EXPEDIENTE = T1.ID_EXPEDIENTE) as MotivoDescripcion,
                    FNC_ESTADO_AVANCE(T1.ID_EXPEDIENTE) AS Avanze,                    
                    FNC_ESTADO_ATENCION (T1.ID_EXPEDIENTE) AS EstadoAtencionDescripcion,                                                                                               
                   -- Paginacion
                   v_Total AS NroTotalRegistros
                 FROM SGD_EXPEDIENTE T1
                    LEFT JOIN SGD_TABLA_DETALLE_VW TD1 ON (T1.ORIGEN = TD1.CODIGO AND TD1.CODIGO_TABLA = 'ORIGEN')
                    LEFT JOIN SGD_TABLA_DETALLE_VW TD2 ON (T1.ESTADO_EXPEDIENTE = TD2.CODIGO AND TD2.CODIGO_TABLA = 'ESTADO_EXPEDIENTE')
                    LEFT JOIN SGD_SEDE T2 ON T2.ID_SEDE = T1.ID_SEDE
                    LEFT JOIN SGD_IAFA T3 ON T3.ID_IAFA = T1.ID_IAFA
                    INNER JOIN CTE_CORRELATIVO ON CTE_CORRELATIVO.ID = T1.ID_EXPEDIENTE
                 ORDER BY T1.ID_EXPEDIENTE DESC;

  END;*/

 
  PROCEDURE PRC_LISTA_FACTURA_AREA_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_sede IN NUMBER,
                                       p_id_area  IN NUMBER,
                                       p_id_usuario_area in NUMBER,
                                       p_estado in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_cursor    OUT SYS_REFCURSOR)
  IS
    v_Total  integer;
  BEGIN

    -- Total Registros considerando los filtros
    SELECT count(*)
       INTO v_Total
     FROM SGD_EXPEDIENTE T1
    WHERE 
      -- Estado
         (
            p_estado = '0'
            OR (p_estado = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
            OR (p_estado NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado)
          )
      -- Serie (filtro din�mico)
      AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
       -- N�mero (filtro din�mico)
      AND (
          p_numero = 0 OR NUMERO = p_numero
          )
      AND EXISTS (
                   SELECT 1
                      FROM SGD_EXPEDIENTE_AREA T2
                    WHERE T2.ID_EXPEDIENTE = T1.ID_EXPEDIENTE
                      AND T2.ACTIVO = 1
                      AND T2.ID_AREA = p_id_area
                      AND T2.ESTADO_ATENCION <> 'REGISTRADO'
                      AND EXISTS ( SELECT 1
                                   FROM SGD_USUARIO_AREA
                                   WHERE ID_USUARIO = p_id_usuario_area
                                   AND ID_SEDE = p_id_sede
                                   AND ID_AREA = p_id_area
                                   AND ES_COORDINADOR = 1
                                  )
      );

    OPEN p_cursor FOR
      WITH CTE
           AS (
              SELECT
                  ROW_NUMBER() OVER(ORDER BY  T1.ID_EXPEDIENTE DESC) AS FILA,
                  T1.ID_EXPEDIENTE AS ID
               FROM SGD_EXPEDIENTE T1
              WHERE 
                -- Estado
                   (
                      p_estado = '0'
                      OR (p_estado = 'EN_CURSO' AND T1.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
                      OR (p_estado NOT IN ('0', 'EN_CURSO') AND T1.ESTADO_EXPEDIENTE = p_estado)
                    )
                    -- Serie (filtro din�mico)
                AND (
                    p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
                  )
                  -- N�mero (filtro din�mico)
                AND (
                         p_numero = 0 OR NUMERO = p_numero
                   )
              
                AND EXISTS (
                             SELECT 1
                                FROM SGD_EXPEDIENTE_AREA T2
                              WHERE T2.ID_EXPEDIENTE = T1.ID_EXPEDIENTE
                                AND T2.ACTIVO = 1
                                AND T2.ID_AREA = p_id_area
                                AND T2.ESTADO_ATENCION <> 'REGISTRADO'
                                AND EXISTS ( SELECT 1
                                   FROM SGD_USUARIO_AREA
                                   WHERE ID_USUARIO = p_id_usuario_area
                                   AND ID_SEDE = p_id_sede
                                   AND ID_AREA = p_id_area
                                   AND ES_COORDINADOR = 1
                                  )
                            )
                ),
             CTE_CORRELATIVO
             AS (SELECT C.ID,
                        C.FILA
                 FROM CTE C
                 WHERE FILA BETWEEN (p_page_number + 1) AND (p_page_number + p_page_size)
                 )
             -- Lista
            SELECT T1.ID_EXPEDIENTE As IdExpediente,
                   T1.GUID_REGISTRO As GuidRegistro,
                   T1.ID_SEDE As IdSede,
                   T2.NOMBRE as NombreSede,
                   --T5.ID_AREA As IdArea,
                   --T5.NOMBRE as NombreArea,
                   --'' as ProfesionalAsignado,
                   T3.RAZON_SOCIAL || '  ' as RazonSocial,
                   CASE
                     WHEN T1.TIPO_COMPROBANTE = '01' THEN
                         'F' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     WHEN T1.TIPO_COMPROBANTE = '03' THEN
                         'B' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     ELSE
                         T1.SERIE || '-' || T1.NUMERO
                   END as NumeroComprobante,
                   T1.FECHA_DEVOLUCION As FechaDevolucion,
                   TO_CHAR(T1.FECHA_DEVOLUCION, 'dd/MM/yyyy') As FechaDevolucionTexto,
                   
                   FNC_EXPEDIENTE_PROFESIONALES(T1.ID_EXPEDIENTE,p_id_area)  As ProfesionalAsignado,
                   
                   FNC_TABLA_DESCRIPCION('ESTADO_EXPEDIENTE',T1.ESTADO_EXPEDIENTE) AS EstadoExpedienteDescripcion,
                   FNC_TABLA_DESCRIPCION('ORIGEN',T1.ORIGEN) AS OrigenDescripcion,                                                                                      
                   FNC_EXPEDIENTE_MOTIVOS(T1.ID_EXPEDIENTE)  As MotivoDescripcion,
                   /*(SELECT MAX(MD.DESCRIPCION)
                    FROM SGD_EXPEDIENTE_MOTIVO EM
                          INNER JOIN SGD_MOTIVO_DEVOLUCION MD ON EM.ID_MOTIVO = MD.ID_MOTIVO AND EM.ACTIVO = 1
                    WHERE EM.ID_EXPEDIENTE = T1.ID_EXPEDIENTE) as MotivoDescripcion,*/
                    FNC_ESTADO_ATENCION (T1.ID_EXPEDIENTE) AS EstadoAtencionDescripcion,                    
                   -- Paginacion
                   v_Total AS NroTotalRegistros
                 FROM SGD_EXPEDIENTE T1
                    INNER JOIN CTE_CORRELATIVO ON CTE_CORRELATIVO.ID = T1.ID_EXPEDIENTE
                    INNER JOIN SGD_SEDE T2 ON T2.ID_SEDE = T1.ID_SEDE
                    INNER JOIN SGD_IAFA T3 ON T3.ID_IAFA = T1.ID_IAFA
                 ORDER BY T1.ID_EXPEDIENTE DESC;

  END;


  PROCEDURE PRC_LISTA_FACTURA_PROF_PAG (
                                       p_page_number IN NUMBER,
                                       p_page_size IN NUMBER,
                                       p_id_usuario_profesional  IN NUMBER,
                                       p_estado in VARCHAR2,
                                       p_serie in VARCHAR2,
                                       p_numero in NUMBER,
                                       p_cursor    OUT SYS_REFCURSOR)
  IS
    v_Total  integer;
  BEGIN

    -- Total Registros considerando los filtros
    SELECT count(*)
       into v_Total
     FROM SGD_EXPEDIENTE_PROFESIONAL T1 INNER JOIN SGD_EXPEDIENTE_AREA T2 ON T1.ID_EXPEDIENTE_AREA = T2.ID_EXPEDIENTE_AREA
      INNER JOIN SGD_EXPEDIENTE T3 ON T3.ID_EXPEDIENTE =  T1.ID_EXPEDIENTE
    WHERE 
      -- Estado
         (
            p_estado = '0'
            OR (p_estado = 'EN_CURSO' AND T3.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
            OR (p_estado NOT IN ('0', 'EN_CURSO') AND T3.ESTADO_EXPEDIENTE = p_estado)
          )
      -- Serie (filtro din�mico)
      AND (
          p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
        )
       -- N�mero (filtro din�mico)
      AND (
          p_numero = 0 OR NUMERO = p_numero
          )
      AND T2.ESTADO_ATENCION IN ('ASIGNADO','ATENDIDO')
      AND T1.ACTIVO = 1
      AND T2.ACTIVO = 1
      AND T1.ID_USUARIO_PROFESIONAL = p_id_usuario_profesional;

    OPEN p_cursor FOR
      WITH CTE
           AS (
              SELECT ROW_NUMBER() OVER(ORDER BY  T1.ID_EXPEDIENTE_PROFESIONAL DESC) AS FILA,
                     T1.ID_EXPEDIENTE_PROFESIONAL AS ID
               FROM SGD_EXPEDIENTE_PROFESIONAL T1 INNER JOIN SGD_EXPEDIENTE_AREA T2 ON T1.ID_EXPEDIENTE_AREA = T2.ID_EXPEDIENTE_AREA
                     INNER JOIN SGD_EXPEDIENTE T3 ON T3.ID_EXPEDIENTE =  T1.ID_EXPEDIENTE
              WHERE 
            -- Estado
               (
                  p_estado = '0'
                  OR (p_estado = 'EN_CURSO' AND T3.ESTADO_EXPEDIENTE NOT IN ('CERRADO', 'ANULADO'))
                  OR (p_estado NOT IN ('0', 'EN_CURSO') AND T3.ESTADO_EXPEDIENTE = p_estado)
                )
                -- Serie (filtro din�mico)
                AND (
                    p_serie IS NULL OR TRIM(p_serie) = '' OR SERIE = p_serie
                )
                -- N�mero (filtro din�mico)
                AND ( 
                    p_numero = 0 OR NUMERO = p_numero 
                )                
                AND T2.ESTADO_ATENCION IN ('ASIGNADO','ATENDIDO')
                AND T1.ACTIVO = 1
                AND T2.ACTIVO = 1
                AND T1.ID_USUARIO_PROFESIONAL = p_id_usuario_profesional
                ),
             CTE_CORRELATIVO
             AS (SELECT C.ID,
                        C.FILA
                 FROM CTE C
                 WHERE FILA BETWEEN (p_page_number + 1) AND (p_page_number + p_page_size)
                 )
             -- Lista
            SELECT T2.ID_EXPEDIENTE_PROFESIONAL As IdExpedienteProfesional,
                   T1.ID_EXPEDIENTE As IdExpediente,
                   T2.GUID_REGISTRO As GuidRegistro,
                   T1.ID_SEDE As IdSede,
                   TS.NOMBRE as NombreSede,
                   --T5.ID_AREA As IdArea,
                   --T5.NOMBRE as NombreArea,
                   (SELECT NOMBRE from SEG_USUARIO WHERE ID_USUARIO = T2.ID_USUARIO_PROFESIONAL ) AS ProfesionalAsignado,

                   TIAFA.RAZON_SOCIAL || '  ' as RazonSocial,
                   CASE
                     WHEN T1.TIPO_COMPROBANTE = '01' THEN
                         'F' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     WHEN T1.TIPO_COMPROBANTE = '03' THEN
                         'B' || T1.SERIE || '-' || TO_CHAR(T1.NUMERO, 'FM0000000')
                     ELSE
                         T1.SERIE || '-' || T1.NUMERO
                   END as NumeroComprobante,

                   T1.FECHA_DEVOLUCION As FechaDevolucion,
                   TO_CHAR(T1.FECHA_DEVOLUCION, 'dd/MM/yyyy') As FechaDevolucionTexto,
                   (SELECT DESCRIPCION FROM SGD_TABLA_DETALLE_VW
                    WHERE CODIGO_TABLA = 'ESTADO_EXPEDIENTE'
                     AND CODIGO = T1.ESTADO_EXPEDIENTE) AS EstadoExpediente,
                   (SELECT DESCRIPCION FROM SGD_TABLA_DETALLE_VW
                    WHERE CODIGO_TABLA = 'ORIGEN'
                     AND CODIGO = T1.ORIGEN) AS OrigenDescripcion,
                   (SELECT DESCRIPCION
                    FROM SGD_MOTIVO_DEVOLUCION
                   WHERE ID_MOTIVO = T2.ID_MOTIVO) as MotivoDescripcion,
                    FNC_TABLA_DESCRIPCION('ESTADO_ATENSION',T3.ESTADO_ATENCION) AS EstadoAtencionDescripcion,               
                   -- Paginacion
                   v_Total AS NroTotalRegistros
                 FROM SGD_EXPEDIENTE T1 
                    INNER JOIN SGD_EXPEDIENTE_PROFESIONAL T2 ON T1.ID_EXPEDIENTE = T2.ID_EXPEDIENTE
                    INNER JOIN CTE_CORRELATIVO ON CTE_CORRELATIVO.ID = T2.ID_EXPEDIENTE_PROFESIONAL                    
                    INNER JOIN SGD_EXPEDIENTE_AREA T3 ON T3.ID_EXPEDIENTE_AREA = T2.ID_EXPEDIENTE_AREA                 
                    INNER JOIN SGD_SEDE TS ON TS.ID_SEDE = T1.ID_SEDE
                    INNER JOIN SGD_IAFA TIAFA ON TIAFA.ID_IAFA = T1.ID_IAFA
                 ORDER BY T1.ID_EXPEDIENTE DESC;

  END;
  

  PROCEDURE PRC_ASIGNAR_PROFESIONAL(
      p_id_expediente_area       IN  NUMBER,
      p_id_expediente            IN  NUMBER,
      p_id_sede                  IN  NUMBER,
      p_id_area                  IN  NUMBER,
      p_id_motivo                IN  NUMBER,
      p_id_usuario_profesional   IN  NUMBER,
      p_usuario_profesional      IN  VARCHAR2,
      p_comentario               IN  VARCHAR2,
      p_fecha_envio              IN  DATE,
      p_fecha_recepcion          IN  DATE,
      p_estado_atencion          IN  VARCHAR2,
      p_guid_registro            IN  VARCHAR2,
      p_usuario_creacion         IN  VARCHAR2,
      p_fecha_creacion           IN  DATE,
      p_nuevo_id                 OUT NUMBER
  )
  IS
      v_existente_id  NUMBER;
      v_count         NUMBER;
      v_id_usuario_profesional NUMBER;
  BEGIN
      -- Verificamos si ya existe un registro activo con ese ID_EXPEDIENTE_AREA
      SELECT COUNT(*) INTO v_count
      FROM SGD_EXPEDIENTE_PROFESIONAL
      WHERE ID_EXPEDIENTE_AREA = p_id_expediente_area
        AND ACTIVO = 1;
        
      IF v_count > 0 THEN
      
          -- Obtener el ID para actualizar
          SELECT ID_EXPEDIENTE_PROFESIONAL,ID_USUARIO_PROFESIONAL
          INTO v_existente_id,v_id_usuario_profesional
          FROM SGD_EXPEDIENTE_PROFESIONAL
          WHERE ID_EXPEDIENTE_AREA = p_id_expediente_area
            AND ACTIVO = 1
            AND ROWNUM = 1;

          UPDATE SGD_EXPEDIENTE_PROFESIONAL
          SET --ID_EXPEDIENTE            = p_id_expediente,
              --ID_SEDE                  = p_id_sede,
              --ID_AREA                  = p_id_area,
              --ID_MOTIVO                = p_id_motivo,
              ID_USUARIO_PROFESIONAL   = p_id_usuario_profesional,
              USUARIO_PROFESIONAL      = p_usuario_profesional,
              COMENTARIO               = p_comentario,
              --FECHA_ENVIO              = p_fecha_envio,
              --FECHA_RECEPCION          = p_fecha_recepcion,
              --GUID_REGISTRO            = p_guid_registro,
              USUARIO_MODIFICACION     = p_usuario_creacion,
              FECHA_MODIFICACION       = p_fecha_creacion
          WHERE ID_EXPEDIENTE_PROFESIONAL = v_existente_id;
          
          UPDATE SGD_EXPEDIENTE_ANOTACION
          SET 
              ID_USUARIO_PROFESIONAL   = p_id_usuario_profesional,
              USUARIO_MODIFICACION     = p_usuario_creacion,
              FECHA_MODIFICACION       = p_fecha_creacion
          WHERE ID_EXPEDIENTE_PROFESIONAL = v_existente_id;
          

          IF v_id_usuario_profesional <> p_id_usuario_profesional THEN
            -- El Estado de Atencion cambia a DERIVADO y se tiene que volver a enviar      
            UPDATE SGD_EXPEDIENTE_AREA
            SET 
                ESTADO_ATENCION = 'DERIVADO',
                USUARIO_MODIFICACION     = p_usuario_creacion,
                FECHA_MODIFICACION       = p_fecha_creacion
            WHERE ID_EXPEDIENTE_AREA = p_id_expediente_area;
          END IF;  

          p_nuevo_id := v_existente_id;

      ELSE
          SELECT NVL(MAX(ID_EXPEDIENTE_PROFESIONAL), 0) + 1
          INTO v_existente_id
          FROM SGD_EXPEDIENTE_PROFESIONAL;

          INSERT INTO SGD_EXPEDIENTE_PROFESIONAL (
              ID_EXPEDIENTE_PROFESIONAL,
              ID_EXPEDIENTE_AREA,
              ID_EXPEDIENTE,
              ID_SEDE,
              ID_AREA,
              ID_MOTIVO,
              ID_USUARIO_PROFESIONAL,
              USUARIO_PROFESIONAL,
              COMENTARIO,
              FECHA_ENVIO,
              FECHA_RECEPCION,
              ESTADO_ATENCION,
              GUID_REGISTRO,
              ACTIVO,
              USUARIO_CREACION,
              FECHA_CREACION
          ) VALUES (
              v_existente_id,
              p_id_expediente_area,
              p_id_expediente,
              p_id_sede,
              p_id_area,
              p_id_motivo,
              p_id_usuario_profesional,
              p_usuario_profesional,
              p_comentario,
              p_fecha_envio,
              p_fecha_recepcion,
              p_estado_atencion,
              p_guid_registro,
              1,
              p_usuario_creacion,
              p_fecha_creacion
          );

          p_nuevo_id := v_existente_id;
      END IF;

    COMMIT;

    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE_APPLICATION_ERROR(-20001, 'Error al registrar el profesional: ' || SQLERRM);
                       

  END;

  PROCEDURE PRC_CIERRE_ASIGNA_AREA (
      p_id_expediente            IN  NUMBER,
      p_usuario_creacion         IN  VARCHAR2,
      p_fecha_creacion           IN  DATE
  )
  IS
      v_existente_id  NUMBER;
      v_count         NUMBER;
      v_id_area_facturacion       NUMBER; 
  BEGIN
      -- Cuenta Derivaciones al Area
      SELECT COUNT(*) INTO v_count
      FROM SGD_EXPEDIENTE_AREA
      WHERE ID_EXPEDIENTE = p_id_expediente
        AND ACTIVO = 1;

      --  Asigna area de Facturacion , si en el cierre no se derivo a ninguna area
      IF v_count = 0 THEN

        SELECT T3.ID_AREA INTO v_id_area_facturacion
         FROM SGD_SEDE_AREA T1
              INNER JOIN SGD_SEDE T2 ON (T1.ID_SEDE = T2.ID_SEDE)
              INNER JOIN SGD_AREA T3 ON (T1.ID_AREA = T3.ID_AREA)
        WHERE T3.ES_FACTURACION = 1  
          AND T1.ACTIVO = 1
          AND T2.ACTIVO = 1
          AND T3.ACTIVO = 1
          AND T1.ID_SEDE = (SELECT ID_SEDE FROM SGD_EXPEDIENTE_SEDE WHERE ID_EXPEDIENTE = p_id_expediente )
          AND ROWNUM = 1;
      
        FOR C_MOTIVO IN (
                          SELECT T1.ID_EXPEDIENTE,
                                 T2.ID_SEDE,
                                 0 AS ID_AREA, --FACTURACION,
                                 T1.ID_MOTIVO,
                                 T2.FECHA_ENVIO,
                                 T2.FECHA_RECEPCION
                           FROM SGD_EXPEDIENTE_MOTIVO T1 INNER JOIN SGD_EXPEDIENTE_SEDE T2 ON T1.ID_EXPEDIENTE = T2.ID_EXPEDIENTE 
                          WHERE T1.ID_EXPEDIENTE = p_id_expediente AND T1.ACTIVO = 1 
                         ) LOOP 
    
         BEGIN        

          INSERT INTO SGD_EXPEDIENTE_AREA (
                 ID_EXPEDIENTE_AREA,
                 ID_EXPEDIENTE,
                 ID_SEDE,
                 ID_AREA,
                 ID_MOTIVO,
                 COMENTARIO,
                 FECHA_ENVIO,
                 FECHA_RECEPCION,
                 ESTADO_ATENCION,
                 GUID_REGISTRO,
                 ACTIVO,
                 USUARIO_CREACION,
                 FECHA_CREACION
            ) VALUES (
            SEQ_ID_EXPEDIENTE_AREA.NEXTVAL,
            C_MOTIVO.ID_EXPEDIENTE,
            C_MOTIVO.ID_SEDE, 
            v_id_area_facturacion,
            C_MOTIVO.ID_MOTIVO,
            ' ', -- COMENTARIO,
            C_MOTIVO.FECHA_ENVIO,
            C_MOTIVO.FECHA_RECEPCION,
            'ATENDIDO', -- ESTADO_ATENCION
            SYS_GUID(),
            1, --ACTIVO
            p_usuario_creacion,
            p_fecha_creacion
           );
                 
         END;      
    
        END LOOP;         
      
      
      END IF;
 
    -- COMMIT;

    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE_APPLICATION_ERROR(-20001, 'Error al registrar el Area de Facturacion: ' || SQLERRM);
                       

  END;


  -- 

  PROCEDURE PRC_UPLOAD_EXCEL (
      p_id_upload            IN  VARCHAR2,
      p_usuario_creacion     IN  VARCHAR2,
      p_fecha_creacion       IN  DATE
  )
  IS
      v_existente_id  NUMBER;
      v_count         NUMBER;
      v_id_area_facturacion       NUMBER; 
      v_count_registrados NUMBER;
  BEGIN
      -- Cuenta Derivaciones al Area
 
      SELECT COUNT(*)
      INTO v_count_registrados
      FROM SGD_EXPEDIENTE_UPLOAD
      WHERE ESTADO = 'VALIDADO'
      AND ID_UPLOAD = p_id_upload;
      
      INSERT INTO SGD_EXPEDIENTE (
        ID_EXPEDIENTE, 
        ID_SEDE, ID_IAFA, ORIGEN, TIPO_COMPROBANTE, SERIE, NUMERO, 
        FECHA_EMISION, IMPORTE, MONEDA, TIPO_NG, ESTADO_INICIAL_COMPROBANTE, 
        ESTADO_EXPEDIENTE, 
        FECHA_COLOCACION, DNI_PACIENTE, NOMBRE_PACIENTE, 
        ES_PRE_LIQUIDACION, ES_REMITIDO_COBRANZA,
        GUID_REGISTRO, 
        ACTIVO, 
        USUARIO_CREACION, 
        FECHA_CREACION
      )
      SELECT 
        SEQ_ID_EXPEDIENTE.NEXTVAL,
        ID_SEDE, ID_IAFA, ORIGEN, TIPO_COMPROBANTE, SERIE, NUMERO, 
        FECHA_EMISION, IMPORTE, MONEDA, TIPO_NG, ESTADO_INICIAL_COMPROBANTE,
        'REGISTRADO',
        FECHA_COLOCACION, DNI_PACIENTE, NOMBRE_PACIENTE, 
        0, 0,
        GUID_REGISTRO,
        1,
        p_usuario_creacion,
        SYSDATE
      FROM SGD_EXPEDIENTE_UPLOAD
      WHERE ESTADO = 'VALIDADO'
      AND ID_UPLOAD = p_id_upload;

      UPDATE SGD_EXPEDIENTE_UPLOAD
      SET ESTADO = 'PROCESADO'
      WHERE ESTADO = 'VALIDADO'
      AND ID_UPLOAD = p_id_upload;

      COMMIT;

    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE_APPLICATION_ERROR(-20001, 'Error al registrar el upload de excel: ' || SQLERRM);
                       

  END;  


  -- Funciones
  
  FUNCTION FNC_ESTADO_AVANCE
   (p_id_expediente NUMBER) return number
  IS
    v_estado_expediente SGD_EXPEDIENTE.ESTADO_EXPEDIENTE%TYPE;  
    v_estado_atencion varchar2(50);      

  BEGIN
        
         select ESTADO_EXPEDIENTE
           INTO v_estado_expediente
          from SGD_EXPEDIENTE
         where ID_EXPEDIENTE = p_id_expediente;
         
         select FNC_ESTADO_ATENCION (ID_EXPEDIENTE)
           INTO v_estado_atencion
          from SGD_EXPEDIENTE
         where ID_EXPEDIENTE = p_id_expediente;         
        
         IF v_estado_expediente = 'REGISTRADO' THEN
           return 10;
         END IF;           

         IF v_estado_expediente = 'DERIVADO_SEDE' THEN
           return 25;
         END IF;           
 
         IF v_estado_expediente = 'DERIVADO_AREA' THEN
             --- Evalua Estado de Atencion
             IF v_estado_atencion = 'Registrado' THEN
               return 30;
             END IF;          
             
             IF v_estado_atencion = 'Derivado' THEN
               return 50;
             END IF;     
             
             IF v_estado_atencion = 'Asignado' THEN
               return 70;
             END IF;          
             
             IF v_estado_atencion = 'Atendido' THEN
               return 100;
             END IF;                
         
         END IF;           

         IF v_estado_expediente = 'CERRADO' THEN
           return 100;
         END IF;           

       return 0;


  end;

  
  
  
  FUNCTION FNC_ESTADO_ATENCION
   (p_id_expediente NUMBER) return varchar2
  IS
    v_estado_expediente SGD_EXPEDIENTE.ESTADO_EXPEDIENTE%TYPE;  
    v_cuenta number;

  BEGIN

         select ESTADO_EXPEDIENTE
           INTO v_estado_expediente
          from SGD_EXPEDIENTE
         where ID_EXPEDIENTE = p_id_expediente;

         IF v_estado_expediente = 'DERIVADO_AREA' or v_estado_expediente = 'CERRADO' THEN
            -- Si existe un REGISTRADO, entonces 'Registrado' 
             select count(*) 
              INTO v_cuenta 
              from SGD_EXPEDIENTE_AREA
             where ID_EXPEDIENTE = p_id_expediente
               AND ACTIVO = 1
               AND ESTADO_ATENCION = 'REGISTRADO';
               
               IF v_cuenta > 0 THEN
                 return 'Registrado';
               END IF;
               
             -- Si existe un derivado, entonces 'derivado' 
             select count(*) 
              INTO v_cuenta 
              from SGD_EXPEDIENTE_AREA
             where ID_EXPEDIENTE = p_id_expediente
               AND ACTIVO = 1
               AND ESTADO_ATENCION = 'DERIVADO';
               
               IF v_cuenta > 0 THEN
                 return 'Derivado';
               END IF;           

             -- Si existe un asignado, entonces 'ASIGNADO' 
             select count(*) 
              INTO v_cuenta 
              from SGD_EXPEDIENTE_AREA
             where ID_EXPEDIENTE = p_id_expediente
               AND ACTIVO = 1
               AND ESTADO_ATENCION = 'ASIGNADO';
               
               IF v_cuenta > 0 THEN
                 return 'Asignado';
               END IF;
             
             -- Si todo esta 'ATENDIDO' 
             select count(*) 
              INTO v_cuenta 
              from SGD_EXPEDIENTE_AREA
             where ID_EXPEDIENTE = p_id_expediente
               AND ACTIVO = 1
               AND ESTADO_ATENCION = 'ATENDIDO';
               
               IF v_cuenta > 0 THEN
                 return 'Atendido';
               END IF;

         END IF;


       return ' ';


  end;

  FUNCTION FNC_TABLA_DESCRIPCION
   (p_cod_tabla SGD_TABLA.CODIGO%TYPE,
    p_cod_detalle SGD_TABLA_DETALLE.CODIGO%TYPE) return varchar2
  IS
    v_descripcion SGD_TABLA_DETALLE.DESCRIPCION%TYPE;  

  BEGIN
   
  
    BEGIN
      SELECT DESCRIPCION 
       INTO v_descripcion
        FROM SGD_TABLA_DETALLE_VW
       WHERE CODIGO_TABLA = p_cod_tabla
       AND CODIGO = p_cod_detalle;
      
       exception when no_data_found then
       v_descripcion := ' ';
    END;

    return v_descripcion;

  end;


    FUNCTION FNC_OBTENER_VERSION RETURN VARCHAR2 IS
    BEGIN
        RETURN vg_version;
    END;
    
    FUNCTION FNC_EXPEDIENTE_MOTIVOS
    (p_id_expediente NUMBER) return varchar2
    IS
      v_motivos varchar2(2000);
      v_cuenta integer;

    BEGIN
          v_cuenta :=0;

          FOR C_MOTIVO IN  (
                       SELECT MD.DESCRIPCION
                        FROM SGD_EXPEDIENTE_MOTIVO EM
                         INNER JOIN SGD_MOTIVO_DEVOLUCION MD ON (EM.ID_MOTIVO = MD.ID_MOTIVO)
                        WHERE EM.ID_EXPEDIENTE = p_id_expediente       
                          AND EM.ACTIVO = 1     
                        ORDER BY EM.ID_EXPEDIENTE_MOTIVO ASC 
                  ) LOOP
               BEGIN
                  v_cuenta := v_cuenta + 1;

                  IF v_cuenta = 1 THEN
                    v_motivos := trim(C_MOTIVO.DESCRIPCION);
                  ELSE
                    v_motivos := v_motivos || ';' || trim(C_MOTIVO.DESCRIPCION);
                  END IF;

                END;

              END LOOP;

          RETURN v_motivos;
    end;    



    FUNCTION FNC_EXPEDIENTE_AREAS
    (p_id_expediente NUMBER) return varchar2
    IS
      v_areas varchar2(2000);
      v_cuenta integer;

    BEGIN
          v_cuenta :=0;

          FOR C_AREA IN  (
                    SELECT DISTINCT T2.NOMBRE 
                     FROM SGD_EXPEDIENTE_AREA T1
                    LEFT JOIN SGD_AREA T2 ON T2.ID_AREA = T1.ID_AREA
                    LEFT JOIN SGD_MOTIVO_DEVOLUCION T3 ON T3.ID_MOTIVO = T1.ID_MOTIVO
                    WHERE T1.ID_EXPEDIENTE = p_id_expediente
                      AND T1.ACTIVO = 1
                  ) LOOP
               BEGIN
                  v_cuenta := v_cuenta + 1;

                  IF v_cuenta = 1 THEN
                    v_areas := trim(C_AREA.NOMBRE);
                  ELSE
                    v_areas := v_areas || ';' || trim(C_AREA.NOMBRE);
                  END IF;

                END;

              END LOOP;

          RETURN v_areas;

    end;    

    FUNCTION FNC_EXPEDIENTE_PROFESIONALES
    (p_id_expediente NUMBER,
     p_id_area NUMBER) return varchar2
    IS
      v_profesionales varchar2(2000);
      v_cuenta integer;

    BEGIN
          v_cuenta :=0;

          FOR C_PROFESIONAL IN  (
                                  SELECT DISTINCT T3.NOMBRE
                                  FROM SGD_EXPEDIENTE_AREA T1
                                  LEFT JOIN SGD_EXPEDIENTE_PROFESIONAL T2 ON T2.ID_EXPEDIENTE_AREA = T1.ID_EXPEDIENTE_AREA AND T2.ACTIVO = 1
                                  LEFT JOIN SEG_USUARIO T3 ON T3.ID_USUARIO = T2.ID_USUARIO_PROFESIONAL
                                  WHERE T1.ID_EXPEDIENTE = p_id_expediente
                                    AND T1.ACTIVO = 1
                                    AND T1.ID_AREA = p_id_area
                  ) LOOP
               BEGIN
                  v_cuenta := v_cuenta + 1;

                  IF v_cuenta = 1 THEN
                    v_profesionales := trim(C_PROFESIONAL.NOMBRE);
                  ELSE
                    v_profesionales := v_profesionales || ';' || trim(C_PROFESIONAL.NOMBRE);
                  END IF;

                END;

              END LOOP;

          RETURN v_profesionales;

    end;    


END SGD_CORPORATIVO_PKG;
/
