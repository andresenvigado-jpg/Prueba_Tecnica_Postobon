export interface LoginRequest {
  usuario: string;
  pass: string;
}

export interface TokenResult {
  token: string;
  expira: string;
}

export interface UserToken {
  userName: string;
  documento: string;
  correo: string;
}