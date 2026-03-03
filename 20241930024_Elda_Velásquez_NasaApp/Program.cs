//Nombre: Elda Gabriela Velásquez
//Cuenta: 20241930024

using _20241930024_Elda_Velásquez_NasaApp.AppServices;
using _20241930024_Elda_Velásquez_NasaApp.Modelos;

ApodService apodService = new ApodService();

// Obtener listado de las fotos astronómicas
List<Apod> fotos = await apodService.ObtenerFotos();

Console.WriteLine("Mostrando listado de fotos astronómicas");
foreach (var foto in fotos)
{
    Console.WriteLine(
        $"\nFecha: {foto.Date}\nTítulo: {foto.Title}\nTipo: {foto.MediaType}\nURL: {foto.Url}\nDescripción: {foto.Explanation}\n");
    Console.WriteLine("----------------------------------------------------");
}

// Filtrar las que son de tipo "image"
List<Apod> soloImagenes = fotos.Where(x => x.MediaType != null && x.MediaType.ToUpper() == "IMAGE").ToList();

Console.WriteLine("Mostrando solo imágenes");
foreach (var foto in soloImagenes)
{
    Console.WriteLine(
        $"\nFecha: {foto.Date}\nTítulo: {foto.Title}\nTipo: {foto.MediaType}\nURL: {foto.Url}\n");
    Console.WriteLine("----------------------------------------------------");
}