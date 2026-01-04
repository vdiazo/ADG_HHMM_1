document.addEventListener('DOMContentLoaded', function () {

    var app_response = document.getElementById('app-response').value;
    var app_message = document.getElementById('app-message').value;

    if (app_response == "S") {
        toastr.success(app_message);
    }
    else if (app_response == "E" || app_response == "W") {
        f_alert(app_response, "", app_message);
    }


    // Escuchar clicks en un elemento padre existente (como document o el contenedor)
    document.getElementById('lista-archivos').addEventListener('click', function (e) {
        // Verificar si el click fue en un botón eliminar
        if (e.target.closest('.eliminarArchivo')) {
            e.preventDefault();
            const button = e.target.closest('.eliminarArchivo');
            const guid = button.dataset.id;

            // Aquí tu lógica para eliminar
            Swal.fire({
                title: "<div style='font-size: 1rem'>¿Está seguro de que desea eliminar este registro?</div>",
                html: "Esta acción no se puede deshacer. El registro será eliminado de forma permanente",
                icon: "warning",
                showCancelButton: true,
                showCloseButton: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                confirmButtonColor: "#ec6c04",
                cancelButtonColor: "#6c757d",
                confirmButtonText: "Si, Eliminar archivo!"
            }).then((result) => {
                if (result.isConfirmed) {

                    try {

                        f_eliminar_archivo(guid);

                    } catch (error) {
                        // Error de red o parsing JSON
                        console.error('Error en la petición:', error);
                        toastr.error('Error al contactar al servidor');
                    }
                }
            });

        }

    });


    // Escuchar clicks en un elemento padre existente (como document o el contenedor)
    document.getElementById('lista-motivos').addEventListener('click', function (e) {
        // Verificar si el click fue en un botón eliminar
        if (e.target.closest('.eliminarMotivo')) {
            e.preventDefault();
            const button = e.target.closest('.eliminarMotivo');
            const guid = button.dataset.id;

            // Aquí tu lógica para eliminar
            Swal.fire({
                title: "<div style='font-size: 1rem'>¿Está seguro de que desea eliminar este registro?</div>",
                html: "Esta acción no se puede deshacer. El registro será eliminado de forma permanente",
                icon: "warning",
                showCancelButton: true,
                showCloseButton: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                confirmButtonColor: "#ec6c04",
                cancelButtonColor: "#6c757d",
                confirmButtonText: "Si, Eliminar motivo!"
            }).then((result) => {
                if (result.isConfirmed) {

                    try {

                        f_eliminar_motivo(guid);
                        f_listar_motivos();

                    } catch (error) {
                        // Error de red o parsing JSON
                        console.error('Error en la petición:', error);
                        toastr.error('Error al contactar al servidor');
                    }
                }
            });

        }
    });


    // Escuchar clicks en un elemento padre existente (como document o el contenedor)
    document.getElementById('lista-areas').addEventListener('click', function (e) {
        if (e.target.closest('.asignarProfesional')) {

            const button = e.target.closest('.asignarProfesional');

            const idExpedienteArea = button.dataset.idExpedienteArea;
            const idExpedienteProfesional = button.dataset.idExpedienteProfesional;
            const idUsuarioProfesional = button.dataset.idUsuarioProfesional;
            const comentario = button.dataset.comentario;
            const estadoAtencion = button.dataset.estadoAtencion;

            //Asigna Valores
            document.getElementById("IdExpedienteArea").value = idExpedienteArea;
            document.getElementById("IdExpedienteProfesional").value = idExpedienteProfesional;
            document.getElementById("IdUsuarioProfesional").value = idUsuarioProfesional;
            document.getElementById("IdUsuarioProfesionalOriginal").value = idUsuarioProfesional;
            document.getElementById("Comentario").value = comentario;
            document.getElementById("EstadoAtencion").value = estadoAtencion;

            ////
            //document.getElementById("IdExpedienteArea2").value = idExpedienteArea;
            //document.getElementById("IdUsuarioProfesional2").value = idUsuarioProfesional;
            //document.getElementById("Comentario2").value = comentario;


        }
    });


    document.getElementById("profesionalForm").addEventListener("submit", async function (e) {
        e.preventDefault();

        const form = e.target;
        const submitButton = form.querySelector("#btnAsignarProfesional"); // o document.getElementById("btnAsignarProfesional")

        submitButton.disabled = true;
        submitButton.innerText = 'Procesando...';

        const formData = new FormData(form);

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: formData
            });

            // Detectar si el servidor redirigió (sesión expirada)
            if (response.redirected) {
                window.location.href = response.url;
                return;
            }

            if (!response.ok) {
                throw new Error("Error en la respuesta del servidor");
            }

            const result = await response.json();

            if (result.status === "S") {
                f_listar_areas();
                f_listar_bitacora();
                toastr.success("Se actualizó correctamente");
                $('#AsignarProfesionalModal').modal('hide');
            } else {
                f_alert(result.status, "", result.message);
            }
        } catch (error) {
            console.error("Error al enviar el formulario:", error);
            f_alert("E", "Error", error);
        } finally {
            // Habilita el botón de nuevo si deseas permitir reintentos
            submitButton.disabled = false;
            submitButton.innerText = 'Grabar';
        }
    });


    $('#AgregarArchivosModal').on('hidden.bs.modal', function () {
        $('#uploadForm')[0].reset();
    });


    document.getElementById("IdUsuarioProfesional").addEventListener("change", async function () {

        const idUsuarioProfesionalSeleccionado = this.value;
        const idUsuarioProfesionalOriginal = document.getElementById("IdUsuarioProfesionalOriginal").value;
        const estadoAtencion = document.getElementById("EstadoAtencion").value;


        console.log("idUsuarioProfesionalOriginal", idUsuarioProfesionalOriginal);
        console.log("idUsuarioProfesionalSeleccionado", idUsuarioProfesionalSeleccionado);

        if (estadoAtencion == 'ASIGNADO' && idUsuarioProfesionalOriginal != idUsuarioProfesionalSeleccionado) {
            console.log("Nuevo valor:", idUsuarioProfesionalSeleccionado);

            const confirmacion = await f_alert_question("w", "¿Estás seguro de cambiar de Profesional asignado?", "Si cambia de Profesional asignado recuerde volver a enviar.");

            if (!confirmacion) {
                this.value = idUsuarioProfesionalOriginal; // Revertir el cambio
            }
        }
        // Aquí puedes hacer lo que necesites con el valor
    });



    f_listar_archivos();

    f_listar_motivos();

    f_listar_areas();

    f_listar_bitacora();

    f_listar_anotaciones();


});

function f_listar_motivos() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_AREA_CONTROLLER}/ListarMotivos/${id}`;

    console.log("vurl:", vurl);

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-motivos').innerHTML = data;
        })
        .catch(error => {
            console.error('Error al cargar motivos:', error);
            // Opcional: Mostrar mensaje de error al usuario
        });

}

function f_eliminar_archivo(guid) {

    const vurl = `${G_ARCHIVO_CONTROLLER}/EliminarArchivo`;
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    fetch(vurl, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        },
        body: JSON.stringify(guid)
    })
        .then(response => {

            if (!response.ok) {
                throw new Error(`Error HTTP: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {

            if (data.status === "S") {
                f_listar_archivos();
                toastr.success("Archivo eliminado correctamente");
            } else {
                f_alert(data.status, "", data.message);
            }
        })
        .catch(error => {
            console.error('Error al cargar archivos:', error);
            f_alert("E", "Error", error);
        });
}

function f_listar_archivos() {
    const origen = "AR";
    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_ARCHIVO_CONTROLLER}/ListarArchivos/${id}?origen=${origen}`;

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-archivos').innerHTML = data;
        })
        .catch(error => {
            console.error('Error al cargar archivos:', error);
            // Opcional: Mostrar mensaje de error al usuario
        });
}

function f_listar_areas() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_AREA_CONTROLLER}/ListarAreas/${id}`;

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-areas').innerHTML = data;

            const cantidadPorEnviarParcial = parseInt(document.getElementById("CantidadPorEnviarParcial").value, 10);
            const contenedor = document.getElementById("mensajeCantidadPendiente");

            document.getElementById("CantidadPorEnviar").value = cantidadPorEnviarParcial;
            if (cantidadPorEnviarParcial > 0) {
                document.getElementById("btnEnviarProfesionalPrincipal").disabled = false;
                contenedor.innerHTML = `<span class="text-danger">Tiene ${cantidadPorEnviarParcial} registro(s) pendiente de Enviar</span>`;

            } else {
                document.getElementById("btnEnviarProfesionalPrincipal").disabled = true;
                contenedor.innerHTML = ""; // limpia el mensaje si no hay pendientes
            }




        })
        .catch(error => {
            console.error('Error al cargar areas:', error);
            // Opcional: Mostrar mensaje de error al usuario
        });
}

function f_listar_bitacora() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_COMUN_CONTROLLER}/ListarBitacora/${id}`;

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud ListarBitacora');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-bitacora').innerHTML = data;
        })
        .catch(error => {
            console.error('Error al listar bitacora:', error);
            // Opcional: Mostrar mensaje de error al usuario
        });
}

function f_listar_anotaciones() {

    const id = document.getElementById("IdExpediente").value;
    const idArea = document.getElementById("IdArea").value;
    const vurl = `${G_COMUN_CONTROLLER}/ListarAnotaciones/${id}?idArea=${idArea}`;

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud ListarBitacora');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-anotaciones').innerHTML = data;
        })
        .catch(error => {
            console.error('Error al listar bitacora:', error);
        });
}
