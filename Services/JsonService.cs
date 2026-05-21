using System.Text.Json;

namespace PARCIAL2_LuisMayorga.Services
{
    public class JsonService
    {
        public void Guardar<T>(string ruta, List<T> lista)
        {
            string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ruta, json);
        }

        public List<T> Leer<T>(string ruta)
        {
            if (!File.Exists(ruta))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(ruta);

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}