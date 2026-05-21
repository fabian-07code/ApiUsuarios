using Microsoft.AspNetCore.Mvc;
using ApiUsuarios.Models;

namespace ApiUsuarios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>()
        {
            new Usuario
            {
                Id = 1,
                Nombre = "Fabian",
                Correo = "fabian@gmail.com",
                Password = "1234",
                Puntos = 100
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var usuario = usuarios.FirstOrDefault(x => x.Id == id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [HttpPost]
        public IActionResult Post(Usuario usuario)
        {
            usuarios.Add(usuario);
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Usuario usuarioActualizado)
        {
            var usuario = usuarios.FirstOrDefault(x => x.Id == id);

            if (usuario == null)
                return NotFound();

            usuario.Nombre = usuarioActualizado.Nombre;
            usuario.Correo = usuarioActualizado.Correo;
            usuario.Password = usuarioActualizado.Password;
            usuario.Puntos = usuarioActualizado.Puntos;

            return Ok(usuario);
        }

        [HttpPatch("{id}/puntos")]
        public IActionResult PatchPuntos(int id, [FromBody] int puntos)
        {
            var usuario = usuarios.FirstOrDefault(x => x.Id == id);

            if (usuario == null)
                return NotFound();

            usuario.Puntos = puntos;

            return Ok(usuario);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuario = usuarios.FirstOrDefault(x => x.Id == id);

            if (usuario == null)
                return NotFound();

            usuarios.Remove(usuario);

            return Ok();
        }
    }
}