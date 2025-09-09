using Domain.DTO;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WepApi91.Context;

namespace WepApi91.Services
{
    public class UsuarioServices : IUsuarioServices
    {
        private readonly ApplicationDbContext _context;

        public UsuarioServices(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener todos los usuarios
        public async Task<Response<List<Usuario>>> ObtenerUsuarios()
        {
            try
            {
                List<Usuario> response = await _context.Usuarios
                    .Include(x => x.Roles)
                    .ToListAsync();

                return new Response<List<Usuario>>(response);
            }
            catch (Exception ex)
            {
                throw new Exception("Sucedió un error al obtener los usuarios: " + ex.Message);
            }
        }

        // Obtener usuario por ID
        public async Task<Response<Usuario>> ObtenerUsuario(int id)
        {
            try
            {
                Usuario res = await _context.Usuarios
                    .Include(x => x.Roles)
                    .FirstOrDefaultAsync(x => x.PkUsuario == id);

                if (res == null)
                {
                    return new Response<Usuario>("Usuario no encontrado");
                }

                return new Response<Usuario>(res);
            }
            catch (Exception ex)
            {
                throw new Exception("Sucedió un error al obtener el usuario: " + ex.Message);
            }
        }

        // Crear nuevo usuario
        public async Task<Response<Usuario>> CrearUsuario(UsuarioResponse request)
        {
            try
            {
                // Validar si el usuario ya existe
                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(x => x.User == request.User);

                if (usuarioExistente != null)
                {
                    return new Response<Usuario>( "El nombre de usuario ya existe");
                }

                Usuario usuario = new Usuario()
                {
                    Nombre = request.Nombre,
                    User = request.User,
                    Password = request.Password, // Encriptar la contraseña en producción
                    FkRol = request.FkRol,
                };

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                return new Response<Usuario>(usuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Sucedió un error al crear el usuario: " + ex.Message);
            }
        }

        // Actualizar usuario existente
        public async Task<Response<Usuario>> ActualizarUsuario(int id, UsuarioResponse request)
        {
            try
            {
                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(x => x.PkUsuario == id);

                if (usuarioExistente == null)
                {
                    return new Response<Usuario>( "Usuario no encontrado");
                }

                // Validar si el nuevo username ya existe (excluyendo el usuario actual)
                var usuarioConMismoUsername = await _context.Usuarios
                    .FirstOrDefaultAsync(x => x.User == request.User && x.PkUsuario != id);

                if (usuarioConMismoUsername != null)
                {
                    return new Response<Usuario>("El nombre de usuario ya está en uso");
                }

                // Actualizar propiedades
                usuarioExistente.Nombre = request.Nombre;
                usuarioExistente.User = request.User;
                usuarioExistente.Password = request.Password; // Encriptar en producción
                usuarioExistente.FkRol = request.FkRol;

                _context.Usuarios.Update(usuarioExistente);
                await _context.SaveChangesAsync();

                return new Response<Usuario>(usuarioExistente);
            }
            catch (Exception ex)
            {
                throw new Exception("Sucedió un error al actualizar el usuario: " + ex.Message);
            }
        }

        // Eliminar usuario
        public async Task<Response<bool>> EliminarUsuario(int id)
        {
            try
            {
                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(x => x.PkUsuario == id);

                if (usuarioExistente == null)
                {
                    return new Response<bool>( "Usuario no encontrado");
                }

                _context.Usuarios.Remove(usuarioExistente);
                await _context.SaveChangesAsync();

                return new Response<bool>( "Usuario eliminado exitosamente");
            }
            catch (Exception ex)
            {
                throw new Exception("Sucedió un error al eliminar el usuario: " + ex.Message);
            }
        }

        
       
        
    }
}