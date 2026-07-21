using System;
using System.IO;
using System.Text.RegularExpressions;

class Program {
    static void Main() {
        string path = @"c:\Users\USUARIO\source\repos\Zoologico.Modelos\Zoologico.Api\Program.cs";
        string content = File.ReadAllText(path);
        
        // Remove empty lines created by previous mistake
        content = Regex.Replace(content, @"^\s+$[\r\n]*", "", RegexOptions.Multiline);

        string[] entities = { "Usuario", "Rol", "TipoIdentificacion", "GeneroUsuario", "Dominio", "Reino", "Filo", "Clase", "Orden", "Familia", "Genero", "Especie", "Proyecto", "PlantaMadre", "LoteCultivo", "Muestra", "Equipo", "Reactivo", "MedioCultivo", "FaseCultivo", "TipoCultivo", "UbicacionFisica" };
        
        foreach (var entity in entities) {
            string prefix = entity.Substring(0, Math.Min(3, entity.Length)).ToUpper();
            if (entity == "PlantaMadre") prefix = "PM";
            if (entity == "LoteCultivo") prefix = "LTC";
            if (entity == "Muestra") prefix = "MST";
            if (entity == "Proyecto") prefix = "PRJ";
            
            content = Regex.Replace(content, 
                $@"new\s+{entity}\s*\{{\s*", 
                m => m.Value + $"\n                        Id = \"{prefix}-\" + Guid.NewGuid().ToString().Substring(0, 6),\n");
        }
        
        File.WriteAllText(path, content);
    }
}
