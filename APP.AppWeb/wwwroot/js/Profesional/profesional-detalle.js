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
    document.getElementById('lista-anotaciones').addEventListener('click', function (e) {

        if (e.target.closest('.editarAnotacion')) {

            const button = e.target.closest('.editarAnotacion');

            const anotacion = button.dataset.anotacion;
            const idExpedienteAnotacion = button.dataset.idExpedienteAnotacion;
            const nombreArchivoOriginal = button.dataset.nombreArchivo;
            const idArchivo = button.dataset.idArchivo;
            const tamanio = button.dataset.tamanio;

            debugger;

            //Asigna Valores
            document.getElementById("Anotacion").value = anotacion;
            document.getElementById("IdExpedienteAnotacion").value = idExpedienteAnotacion;


            // Valores simulados del archivo existente (puedes traerlos por AJAX también)
            let nombreArchivo = nombreArchivoOriginal;
            let tamañoArchivo = tamanio;
            let urlArchivo = "";

            // Limpiar archivos actuales
            myDropzone.removeAllFiles(true);

            // Cargar archivo existente
            if (idArchivo > 0) {
                cargarArchivoExistenteEnDropzone(nombreArchivo, tamañoArchivo, urlArchivo);
            }

        }

        function cargarArchivoExistenteEnDropzone(nombre, tamaño, url) {
            let mockFile = {
                name: nombre,
                size: tamaño,
                type: "application/pdf", // ajusta si es otro tipo
                status: Dropzone.SUCCESS,
                accepted: true
            };

            // Agrega el archivo simulado
            myDropzone.emit("addedfile", mockFile);
            myDropzone.emit("complete", mockFile);
            myDropzone.files.push(mockFile);

            // No uses "thumbnail" para PDF, solo si es imagen
            if (/\.(jpeg|jpg|png|gif)$/i.test(nombre)) {
                myDropzone.emit("thumbnail", mockFile, url);
            }
        }


        // Verificar si el click fue en un botón eliminar
        if (e.target.closest('.eliminarArchivo')) {
            e.preventDefault();
            const button = e.target.closest('.eliminarArchivo');
            const guid = button.dataset.id;

            // Aquí tu lógica para eliminar
            Swal.fire({
                title: "<div style='font-size: 1rem'>¿Está seguro de que desea eliminar este registro?</div>",
                html: "El registro será eliminado de forma permanente",
                icon: "warning",
                showCancelButton: true,
                showCloseButton: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                confirmButtonColor: "#ec6c04",
                cancelButtonColor: "#6c757d",
                confirmButtonText: "Si, Eliminar anotación!"
            }).then((result) => {
                if (result.isConfirmed) {

                    try {

                        f_eliminar_anotacion(guid);

                    } catch (error) {
                        // Error de red o parsing JSON
                        console.error('Error en la petición:', error);
                        toastr.error('Error al contactar al servidor');
                    }
                }
            });

        }

    });

    document.getElementById("anotacionForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const anotacion = document.getElementById("Anotacion");
        let msgerror = [];

        if (anotacion.value.length == 0) {
            msgerror.push("Ingrese anotación");
            anotacion.classList.add("is-invalid");
            const errorMsg = anotacion.nextElementSibling;
            errorMsg.style.display = "block"; // Muestra el mensaje
        }

        if (msgerror.length > 0) {

            var shtml = "<div align='left'><ul>";
            msgerror.forEach(function (item, index) {
                shtml = shtml + "<li>" + item + "</li>";
            });
            var shtml = shtml + "</ul></div>";

            f_alert("warning", "Advertencia", shtml);

            return false;
        }

        //----
        const formData = new FormData();
        formData.append("Archivo", archivoSubido);
        formData.append("ArchivoRemovido", document.getElementById("ArchivoRemovido").value);
        formData.append("Anotacion", document.getElementById("Anotacion").value);
        formData.append("IdExpedienteAnotacion", document.getElementById("IdExpedienteAnotacion").value);
        formData.append("IdExpedienteProfesional", document.getElementById("IdExpedienteProfesional").value);
        formData.append("GuidExpedienteProfesional", document.getElementById("GuidExpedienteProfesional").value);
        formData.append("IdUsuarioProfesional", document.getElementById("IdUsuarioProfesional").value);

        const vurl = `${G_PROFESIONAL_CONTROLLER}/AgregarAnotacion`;

        fetch(vurl, {
            method: "POST",
            body: formData
        }).then(response => {
            // Detectar redirección al login por expiración de sesión
            if (response.redirected) {
                window.location.href = response.url; // Redirige manualmente
                return;
            }

            if (!response.ok) throw new Error("Error al guardar anotación");
            return response.json();
        }).then(data => {
            if (!data) return; // Si fue redirigido, salimos y no ejecutamos más

            if (data.status == "S") {
                toastr.success("Anotación guardada correctamente");
                //location.reload();
                $('#AgregarAnotacionModal').modal('hide');
                f_listar_anotaciones();
            }
            else {
                f_alert(data.status, "", data.message);
            }

        }).catch(error => {
            console.log(error);
            alert(error.message);
        });
    });


    $('#AgregarAnotacionModal').on('hidden.bs.modal', function () {
        $('#anotacionForm')[0].reset();
        $('#anotacionForm .is-invalid').removeClass('is-invalid');
        $('#anotacionForm .invalid-feedback').hide(); // Opcional
        $('#archivoInfo').hide();
        $('#archivoNombre').text('');
        limpiarDropzone();
        $('#ArchivoRemovido').val('true');
        $('#IdExpedienteAnotacion').val('0');
    });

    $('#btnAgregarAnotacion').on('click', function () {
        $('#IdExpedienteAnotacion').val('0');
    });

    $("#btnDevolver").click(async function () {

        const cantidadAnotaciones = parseInt(document.getElementById("hdnCantidadAnotaciones").value, 10);
        if (cantidadAnotaciones == 0) {
            f_alert("W", "", "Registre al menos una anotación");
            return;
        }

        const id = document.getElementById("IdExpedienteProfesional").value;
        const confirmacion = await f_alert_question("w", "¿Estás seguro?", "Esta acción devolvera la Factura a la Sede.");



        if (confirmacion) {
            //f_alert("s","¡Ok!","El documento se devolvio a la Sede.");
            try {
                f_devolver(id);

            } catch (error) {
                // Error de red o parsing JSON
                console.error('Error en la petición:', error);
                toastr.error('Error al contactar al servidor');
            }
        }
    });


    f_listar_archivos();

    f_listar_anotaciones();

    f_listar_bitacora();

});


function f_devolver(id) {
    const vurl = `${G_PROFESIONAL_CONTROLLER}/Devolver`;
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    fetch(vurl, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        },
        body: JSON.stringify(id)
    })
        .then(response => {
            // Detectar redirección al login por expiración de sesión
            if (response.redirected) {
                window.location.href = response.url; // Redirige manualmente
                return;
            }

            if (!response.ok) {
                throw new Error(`Error HTTP: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data) return; // Si fue redirigido, salimos y no ejecutamos más

            if (data.status === "S") {
                toastr.success("Se devolvió correctamente");
                // Pequeño delay para que el toastr se vea
                setTimeout(() => {
                    window.location.href = data.redirectUrl;
                }, 1500); // 1.5 segundos
            } else {
                f_alert(data.status, "", data.message);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            f_alert("E", "Error", error);
        });

}

function f_eliminar_anotacion(guid) {

    const vurl = `${G_PROFESIONAL_CONTROLLER}/EliminarAnotacion`;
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
                f_listar_anotaciones();
                toastr.success("Anotación eliminada");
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

    const id = document.getElementById("IdExpediente").value;
    const vurl = `${G_PROFESIONAL_CONTROLLER}/ListarArchivos/${id}`;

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

function f_listar_anotaciones() {

    const id = document.getElementById("IdExpedienteProfesional").value;
    const vurl = `${G_PROFESIONAL_CONTROLLER}/ListarAnotaciones/${id}`;

    fetch(vurl)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la solicitud');
            }
            return response.text();
        })
        .then(data => {
            document.getElementById('lista-anotaciones').innerHTML = data;
        })
        .catch(error => {
            console.error('Error al cargar anotaciones:', error);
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

