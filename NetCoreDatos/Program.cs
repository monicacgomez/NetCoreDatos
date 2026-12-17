using NetCoreDatos;

Console.WriteLine("Acceso a datos");
Data03DeleteEnfermo data = new Data03DeleteEnfermo();
await data.ReadEnfermosAsync();
Console.WriteLine("Introduce la inscripcion del enfermo a borrar");
int inscripcion = int.Parse(Console.ReadLine());
await data.DeleteEnfermoAsync(inscripcion);
await data.ReadEnfermosAsync();

Console.WriteLine("Fin del programa");