using APP.AppDomain.Interfaces.Services;
using APP.AppWeb.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace APP.AppWeb.Controllers
{
    public class UsuarioController : Controller
    {
   
        private readonly IUsuarioService _usuarioService;
        private readonly ISedeService _sedeService;

        public UsuarioController( IUsuarioService usuarioService, ISedeService sedeService)
        {

            _usuarioService = usuarioService;
            _sedeService = sedeService;
        }


        public async Task<IActionResult> Index()
        {
            UsuarioView usuarioView = new();

            usuarioView.Usuarios = await this._usuarioService.ListarConsultaUsuario(0);
            usuarioView.ListaSede = await this._sedeService.Listar();

            return View(usuarioView);
        }

        [HttpPost]
        public async Task<IActionResult> Index(int IdSede)
        {
            UsuarioView usuarioView = new();
            usuarioView.ListaSede = await this._sedeService.Listar();
            usuarioView.Usuarios = await this._usuarioService.ListarConsultaUsuario(IdSede);
            usuarioView.IdSede = IdSede;

            return View(usuarioView);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarReporteUsuario(int IdSede)
        {
            try
            {
                var lista = await this._usuarioService.ListarConsultaUsuario(IdSede);

                // Crear un nuevo libro de Excel
                using var workbook = new XLWorkbook();

                // Agregar una hoja de cálculo
                var worksheet = workbook.Worksheets.Add("Usuarios");

                // Agregar la imagen del logo
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "logo_login.jpg");
                if (System.IO.File.Exists(imagePath))
                {
                    var imageStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                    var picture = worksheet.AddPicture(imageStream).MoveTo(worksheet.Cell("A1"));
                    // Ajustar el tamaño de la imagen
                    picture.WithSize(217, 57); // Ancho: 150px, Alto: 75px
                }

                // Título del reporte
                int rowTitulo = 2;
                worksheet.Range(1, 1, 1, 15).Merge();
                worksheet.Range(rowTitulo, 1, rowTitulo, 15).Merge();
                worksheet.Cell(rowTitulo, 1).Value = "Reporte de Usuarios";
                worksheet.Cell(rowTitulo, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(rowTitulo, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Cell(rowTitulo, 1).Style.Font.Bold = true;
                worksheet.Cell(rowTitulo, 1).Style.Font.FontSize = 16;
                worksheet.Row(1).Height = 23.25;
                worksheet.Row(rowTitulo).Height = 21;

                // Fecha de generación
                worksheet.Cell(4, 3).Value = $"Fecha de Generación: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss tt")}";
                worksheet.Cell(4, 3).Style.Font.Bold = true;
                worksheet.Range(4, 3, 4, 6).Merge();

                // Encabezados de columna
                int rowHeader = 6;
                var headers = new[] { "#", "Sede", "Id Usuario","Nombre","Login","Email","Telefono","Perfil","Area","Es Coordinador?"
                };
                worksheet.Row(rowHeader).Height = 30;
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(rowHeader, i + 1).Value = headers[i];
                    // Estilo
                    var cell = worksheet.Cell(rowHeader, i + 1);
                    cell.Style.Font.Bold = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    cell.Style.Fill.BackgroundColor = XLColor.Purple; // Morado oscuro
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Border.TopBorder = XLBorderStyleValues.Thin; // Borde superior
                    cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin; // Borde inferior
                    cell.Style.Border.LeftBorder = XLBorderStyleValues.Thin; // Borde izquierdo
                    cell.Style.Border.RightBorder = XLBorderStyleValues.Thin; // Borde derecho
                }

                // Agregar los datos
                int rowIndex = 7, count = 1, numColumn = 10;
                foreach (var obj in lista)
                {
                    worksheet.Cell(rowIndex, 1).Value = count;
                    worksheet.Cell(rowIndex, 2).Value = obj.Sede;
                    worksheet.Cell(rowIndex, 3).Value = obj.IdUsuario;
                    worksheet.Cell(rowIndex, 4).Value = obj.Nombre;
                    worksheet.Cell(rowIndex, 5).Value = obj.Login;
                    worksheet.Cell(rowIndex, 6).Value = obj.Email;
                    worksheet.Cell(rowIndex, 7).Value = obj.Telefono;
                    worksheet.Cell(rowIndex, 8).Value = obj.Perfil;
                    worksheet.Cell(rowIndex, 9).Value = obj.Area;
                    worksheet.Cell(rowIndex, 10).Value = obj.EsCoordinador;

                    for (int i = 0; i < numColumn; i++)
                    {
                        // Estilo
                        worksheet.Row(rowIndex).Height = 16.50;
                        var cell = worksheet.Cell(rowIndex, i + 1);
                        var styleData = workbook.Style;
                        cell.Style.Font.FontColor = XLColor.Black;
                        cell.Style.Border.TopBorder = XLBorderStyleValues.Thin; // Borde superior
                        cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin; // Borde inferior
                        cell.Style.Border.LeftBorder = XLBorderStyleValues.Thin; // Borde izquierdo
                        cell.Style.Border.RightBorder = XLBorderStyleValues.Thin; // Borde derecho
                    }
                    count++;
                    rowIndex++;
                }

                // Ajustar el ancho de las columnas
                worksheet.Columns().AdjustToContents();

                // Crear una memoria temporal para almacenar el archivo Excel
                using var memoryStream = new MemoryStream();
                workbook.SaveAs(memoryStream);

                // Configurar la respuesta HTTP para descargar el archivo
                memoryStream.Position = 0;
                return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Reporte de Devoluciones{DateTime.Now.ToString("yyyyMMdd HHmm")}.xlsx");

            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = $"Error al generar el reporte." });
            }

        }


    }
}
