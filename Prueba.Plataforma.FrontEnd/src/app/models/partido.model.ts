export type EstadoPartido = 'programado' | 'jugado' | 'suspendido' | 'cancelado';

export const ESTADOS_PARTIDO: EstadoPartido[] = ['programado', 'jugado', 'suspendido', 'cancelado'];

export interface Partido {
  id?: number;
  fecha: string;
  localTeamId: number;
  visitanteTeamId: number;
  localScore?: number | null;
  visitanteScore?: number | null;
  estado: EstadoPartido;
  eliminado?: boolean;
  localTeamNombre?: string;
  visitanteTeamNombre?: string;
}
