export interface Rol {
  PkRol: number;
  Nombre: string;
}

export interface Usuario {
  PkUsuario: number;
  Nombre: string;
  User: string;
  Password: string;
  FkRol: number;
  Roles: Rol;
}

export interface ApiResponse<T> {
  Succeded: boolean;
  Message: string | null;
  Result: T;
}
