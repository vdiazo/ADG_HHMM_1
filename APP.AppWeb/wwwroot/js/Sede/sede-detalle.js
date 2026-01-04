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
        // Verificar si el click fue en un botón eliminar
        if (e.target.closest('.eliminarArea')) {
            e.preventDefault();
            const button = e.target.closest('.eliminarArea');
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
                confirmButtonText: "Si, Eliminar area!"
            }).then((result) => {
                if (result.isConfirmed) {

                    try {

                        f_eliminar_area(guid);

                        f_listar_areas();

                    } catch (error) {
                        // Error de red o parsing JSON
                        console.error('Error en la petición:', error);
                        toastr.error('Error al contactar al servidor');
                    }
                }
            });

        }
    });

    const btnActualizarObservacionArea = document.getElementById('btnActualizarObservacionArea');

    if (btnActualizarObservacionArea) {
        btnActualizarObservacionArea.addEventListener('click', function () {
            const lista = [];

            document.querySelectorAll('#tblListaAreas tr').forEach(fila => {
                const id = parseInt(fila.dataset.id);
                const inputObs = fila.querySelector('input.observacion');

                if (!isNaN(id) && inputObs) {
                    lista.push({
                        idExpedienteArea: id,
                        Comentario: inputObs.value.trim()
                    });
                }
            });

            const vurl = `${G_SEDE_CONTROLLER}/ActualizaAreaLista`;

            fetch(vurl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(lista)
            })
            .then(response => {
                // Detectar redirección por expiración de sesión
                if (response.redirected) {
                    window.location.href = response.url; // Redirigir manualmente al login
                    return;
                }

                if (!response.ok) {
                    throw new Error("Error en la respuesta del servidor");
                }

                return response.json();
            })
            .then(data => {
                if (!data) return; // Ya redirigió

                if (data.status === "S") {
                    f_listar_areas();
                    toastr.success("Se actualizó correctamente");
                } else {
                    f_alert(data.status, "", data.message);
                }
            })
            .catch(error => {
                console.error('Error al actualizar motivos:', error);
                f_alert("E", "Error", error);

            });
        });
    }

    const btnAgregarArea = document.getElementById('btnAgregarArea');

    if (btnAgregarArea) {

        document.getElementById("areaForm").addEventListener("submit", async function (e) {
            e.preventDefault();

            const form = e.target;
            const submitButton = form.querySelector("#btnAgregarArea"); // o document.getElementById("btnAgregarArea")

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
                    toastr.success("Se agregó correctamente");
                    $('#AgregarAreaModal').modal('hide');
                } else {
                    f_alert(result.status, "", result.message);
                }
            } catch (error) {
                console.error("Error al enviar el formulario:", error);
                f_alert("E", "Error", error);
            } finally {
                // Habilita el botón de nuevo si deseas permitir reintentos
                submitButton.disabled = false;
                submitButton.innerText = 'Agregar';
            }
        });
    }

    document.getElementById("btnAgregarArchivo").addEventListener("click", async function () {
        return;
    });


    $('#AgregarAreaModal').on('hidden.bs.modal', function () {
        $('#areaForm')[0].reset();
    });

    $('#AgregarArchivosModal').on('hidden.bs.modal', function () {
        $('#uploadForm')[0].reset();
    });


    f_listar_archivos();

    f_listar_motivos();

    f_listar_areas();

    f_listar_bitacora();

    f_listar_anotaciones();

});

function f_listar_motivos() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_SEDE_CONTROLLER}/ListarMotivos/${id}`;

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

    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    const vurl = `${G_ARCHIVO_CONTROLLER}/EliminarArchivo`;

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
    const origen = "SE";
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

function f_eliminar_area(guid) {

    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    const vurl = `${G_SEDE_CONTROLLER}/EliminarArea`;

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
                f_listar_areas();
                toastr.success("Area eliminada correctamente");
            } else {
                f_alert(data.status, "", data.message);
            }
        })
        .catch(error => {
            console.error('Error al cargar motivos:', error);
            f_alert("E", "Error", error);
        });
}

function f_listar_areas() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_SEDE_CONTROLLER}/ListarAreas/${id}`;

    console.log("vurl", vurl);

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud');
            }
            return response.text();
        })
        .then(data => {

            console.log(data);
            document.getElementById('lista-areas').innerHTML = data;
            const contenedor = document.getElementById("mensajeCantidadPendiente");
            const cantidadPorEnviarParcial = parseInt(document.getElementById("CantidadPorEnviarParcial").value, 10);

            if (cantidadPorEnviarParcial > 0) {
                document.getElementById("btnEnviarArea").disabled = false;
                contenedor.innerHTML = `<span class="text-danger">Tiene ${cantidadPorEnviarParcial} registro(s) pendiente de Enviar</span>`;

            } else {
                document.getElementById("btnEnviarArea").disabled = true;
                contenedor.innerHTML = ""; // limpia el mensaje si no hay pendientes
            }


        })
        .catch(error => {
            console.error('Error al cargar areas:', error);
            // Opcional: Mostrar mensaje de error al usuario
        });
}

function f_listar_anotaciones() {

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_COMUN_CONTROLLER}/ListarAnotaciones/${id}`;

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

