export type Position = 'Goalkeeper' | 'Defender' | 'Midfielder' | 'Forward';

export interface Player {
  playerId: number;
  firstName: string;
  lastName: string;
  club: string;
  position: Position;
  price: number;
  createdAt: string;
  updatedAt: string;
}

// Used for both create (POST) and update (PUT)
export interface PlayerRequest {
  firstName: string;
  lastName: string;
  club: string;
  position: Position;
  price: number;
}
