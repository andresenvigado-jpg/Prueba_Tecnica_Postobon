export interface Usuario {
  id?: number;
  usuarioLogin: string;
  pass?: string;
  documento: string;
  correo: string;
  eliminado?: boolean;
}