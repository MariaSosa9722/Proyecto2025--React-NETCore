import { useEffect, useState } from "react";
import axios from "axios";

interface Rol {
  PkRol: number;
  Nombre: string;
}

interface Usuario {
  PkUsuario: number;
  Nombre: string;
  User: string;
  Password: string;
  FkRol: number;
  Roles: Rol;
}

interface ApiResponse<T> {
  Succeded: boolean;
  Message: string | null;
  Result: T;
}

function App() {
  const [usuarios, setUsuarios] = useState<Usuario[]>([]);
  const [form, setForm] = useState<Partial<Usuario>>({});
  const [editId, setEditId] = useState<number | null>(null);

  const API_URL = "https://localhost:7192/Usuarios";

  const cargarUsuarios = async () => {
    try {
      const response = await axios.get<ApiResponse<Usuario[]>>(API_URL);
      setUsuarios(response.data.Result);
    } catch (error) {
      console.error("Error al cargar usuarios:", error);
    }
  };

  useEffect(() => {
    cargarUsuarios();
  }, []);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editId) {
        await axios.put(`${API_URL}/${editId}`, form);
        setEditId(null);
      } else {
        await axios.post(API_URL, {
          Nombre: form.Nombre || "",
          User: form.User || "",
          Password: form.Password || "",
          FkRol: Number(form.FkRol) || 1,
        });
      }
      setForm({});
      cargarUsuarios();
    } catch (error) {
      console.error("Error al guardar usuario:", error);
    }
  };

  const handleEdit = (usuario: Usuario) => {
    setForm(usuario);
    setEditId(usuario.PkUsuario);
  };

  const handleDelete = async (id: number) => {
    if (confirm("¿Seguro que quieres eliminar este usuario?")) {
      try {
        await axios.delete(`${API_URL}/${id}`);
        cargarUsuarios();
      } catch (error) {
        console.error("Error al eliminar usuario:", error);
      }
    }
  };

  return (
    <div className="container mt-5">
      <h1 className="text-center mb-4">CRUD de Usuarios</h1>

      {/* Formulario */}
      <div className="card shadow mb-4">
        <div className="card-header bg-primary text-white">
          {editId ? "Editar Usuario" : "Nuevo Usuario"}
        </div>
        <div className="card-body">
          <form onSubmit={handleSubmit} className="row g-3">
            <div className="col-md-3">
              <label className="form-label">Nombre</label>
              <input
                name="Nombre"
                className="form-control"
                value={form.Nombre || ""}
                onChange={handleChange}
                required
              />
            </div>
            <div className="col-md-3">
              <label className="form-label">Usuario</label>
              <input
                name="User"
                className="form-control"
                value={form.User || ""}
                onChange={handleChange}
                required
              />
            </div>
            <div className="col-md-3">
              <label className="form-label">Contraseña</label>
              <input
                name="Password"
                type="password"
                className="form-control"
                value={form.Password || ""}
                onChange={handleChange}
                required
              />
            </div>
            <div className="col-md-2">
              <label className="form-label">Rol</label>
              <input
                name="FkRol"
                type="number"
                className="form-control"
                value={form.FkRol || ""}
                onChange={handleChange}
                required
              />
            </div>
            <div className="col-md-1 d-flex align-items-end">
              <button type="submit" className="btn btn-success w-100">
                {editId ? "Actualizar" : "Crear"}
              </button>
            </div>
          </form>
        </div>
      </div>

      {/* Tabla */}
      <div className="card shadow">
        <div className="card-header bg-dark text-white">Lista de Usuarios</div>
        <div className="card-body">
          <table className="table table-striped table-hover">
            <thead className="table-dark">
              <tr>
                <th>ID</th>
                <th>Nombre</th>
                <th>User</th>
                <th>Password</th>
                <th>Rol</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              {usuarios.map((u) => (
                <tr key={u.PkUsuario}>
                  <td>{u.PkUsuario}</td>
                  <td>{u.Nombre}</td>
                  <td>{u.User}</td>
                  <td>{u.Password}</td>
                  <td>{u.Roles?.Nombre}</td>
                  <td>
                    <button
                      className="btn btn-warning btn-sm me-2"
                      onClick={() => handleEdit(u)}
                    >
                      Editar
                    </button>
                    <button
                      className="btn btn-danger btn-sm"
                      onClick={() => handleDelete(u.PkUsuario)}
                    >
                      Eliminar
                    </button>
                  </td>
                </tr>
              ))}
              {usuarios.length === 0 && (
                <tr>
                  <td colSpan={6} className="text-center">
                    No hay usuarios registrados
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

export default App;
