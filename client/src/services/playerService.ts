import { apiClient } from '../api/apiClient';
import type { Player, PlayerRequest } from '../types/player';

const BASE_URL = '/api/v1/players';

export const playerService = {
  getAll: (): Promise<Player[]> =>
    apiClient.get<Player[]>(BASE_URL).then(r => r.data),

  getById: (id: number): Promise<Player> =>
    apiClient.get<Player>(`${BASE_URL}/${id}`).then(r => r.data),

  create: (data: PlayerRequest): Promise<Player> =>
    apiClient.post<Player>(BASE_URL, data).then(r => r.data),

  update: (id: number, data: PlayerRequest): Promise<Player> =>
    apiClient.put<Player>(`${BASE_URL}/${id}`, data).then(r => r.data),

  delete: (id: number): Promise<void> =>
    apiClient.delete(`${BASE_URL}/${id}`).then(() => undefined),
};
