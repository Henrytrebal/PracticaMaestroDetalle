let DetallePacientes = [];

$("#btnAgregar").click(function () {
    AgregarDatos();
});

$("#btnGuardarTodo").click(function () {
    EnviarDatosAlServidor();
});

function AgregarDatos() {
    let Nombre = $("#txtnombre").val();
    let EstudioRealizados = $("#txtestudiosrealizados").val();
    let Fecha = $("#txtfecha").val();
    let IdResultado = parseInt($("#txtresultado").val());

    if (Nombre === "" || EstudioRealizados === "" || Fecha === "" || IdResultado === "") {
        alert("Completa todos los campos")
        return;
    }

    let item = {
        Nombre: Nombre,
        EstudioRealizados: EstudioRealizados,
        Fecha: Fecha,
        IdResultado: IdResultado

    }

    DetallePacientes.push(item);
    RenderizarTabla();
    LimpiarDatos();



}

var table = $("#tbtable").DataTable();

function RenderizarTabla() {

    table.destroy();

    table = $("#tbtable").DataTable({
        columns:[
            { data: 'Nombre' },
            { data: 'EstudioRealizados'},
            { data: 'Fecha' },
            { data: 'IdResultado'}
        ],

        data: DetallePacientes


    })
}

function LimpiarDatos() {
    $("#txtestudiosrealizados").val("");
    $("#txtfecha").val("");
    $("#txtresultado").val("");
}

function EnviarDatosAlServidor() {
    var Datafinal = {
        Nombre: $("#txtnombre").val(),
        CodConsulta: $("#txtcodigoconsulta").val(),
        FechaNacimiento: $("#fechanacimiento").val(),
        IdPais: parseInt($("#txtpais").val()),
        IdGenero: parseInt($("#txtgenero").val()),
        DetalleConsulta: $("#txtdetalleconsulta").val(),

        Estudios: DetallePacientes
    }

    $.ajax({
        url: "/api/Pacientes/Guardardatos",
        type: "POST",
        data: JSON.stringify(Datafinal),
        contentType: "application/json; charset=UTF-8",
        success: function (data) {
            if (data == true) {

                alert("Los datos se guardaron correctamente")
                return;
            }
            else {
                alert("Ha ocurrido un error al guardar los datos ")
            }

        }



    })




}