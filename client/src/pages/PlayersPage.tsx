import { useEffect, useState } from 'react';
import type { Player, PlayerRequest } from '../types/player';
import { playerService } from '../services/playerService';
import { PlayerForm } from '../components/PlayerForm';

export function PlayersPage() {
  const [players, setPlayers] = useState<Player[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [editingPlayer, setEditingPlayer] = useState<Player | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const loadPlayers = async () => {
    try {
      setIsLoading(true);
      setError(null);
      setPlayers(await playerService.getAll());
    } catch {
      setError('Failed to load players. Is the API running?');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => { void loadPlayers(); }, []);

  const handleCreate = async (data: PlayerRequest) => {
    try {
      setIsSubmitting(true);
      await playerService.create(data);
      setShowForm(false);
      await loadPlayers();
    } catch {
      setError('Failed to create player.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleEditClick = (player: Player) => {
    setEditingPlayer(player);
    setShowForm(true);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleUpdate = async (data: PlayerRequest) => {
    if (!editingPlayer) return;
    try {
      setIsSubmitting(true);
      await playerService.update(editingPlayer.playerId, data);
      setShowForm(false);
      setEditingPlayer(null);
      await loadPlayers();
    } catch {
      setError('Failed to update player.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleDelete = async (player: Player) => {
    if (!window.confirm(`Delete ${player.firstName} ${player.lastName}?`)) return;
    try {
      await playerService.delete(player.playerId);
      setPlayers(prev => prev.filter(p => p.playerId !== player.playerId));
    } catch {
      setError('Failed to delete player.');
    }
  };

  const handleFormCancel = () => {
    setShowForm(false);
    setEditingPlayer(null);
  };

  return (
    <div style={styles.page}>
      <div style={styles.header}>
        <h1 style={styles.title}>⚽ Players</h1>
        {!showForm && (
          <button style={styles.addButton} onClick={() => { setEditingPlayer(null); setShowForm(true); }}>
            + Add Player
          </button>
        )}
      </div>

      {error && (
        <div style={styles.errorBanner}>
          {error}
          <button style={styles.dismissError} onClick={() => setError(null)}>×</button>
        </div>
      )}

      {showForm && (
        <PlayerForm
          initialData={editingPlayer ?? undefined}
          onSubmit={editingPlayer ? handleUpdate : handleCreate}
          onCancel={handleFormCancel}
          isSubmitting={isSubmitting}
        />
      )}

      {isLoading && <p style={styles.message}>Loading players...</p>}

      {!isLoading && players.length === 0 && !error && (
        <p style={styles.message}>No players yet. Click "Add Player" to get started.</p>
      )}

      {!isLoading && players.length > 0 && (
        <table style={styles.table}>
          <thead>
            <tr style={styles.tableHeaderRow}>
              <th style={styles.th}>ID</th>
              <th style={styles.th}>Name</th>
              <th style={styles.th}>Club</th>
              <th style={styles.th}>Position</th>
              <th style={styles.th}>Price (£m)</th>
              <th style={styles.th}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {players.map(player => (
              <tr key={player.playerId} style={styles.tr}>
                <td style={styles.td}>{player.playerId}</td>
                <td style={styles.td}>{player.firstName} {player.lastName}</td>
                <td style={styles.td}>{player.club}</td>
                <td style={styles.td}>
                  <span style={{ ...styles.badge, ...positionColors[player.position] }}>
                    {player.position}
                  </span>
                </td>
                <td style={styles.td}>£{player.price.toFixed(1)}m</td>
                <td style={styles.td}>
                  <button style={styles.editButton} onClick={() => handleEditClick(player)}>Edit</button>
                  <button style={styles.deleteButton} onClick={() => void handleDelete(player)}>Delete</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

const positionColors: Record<string, React.CSSProperties> = {
  Goalkeeper: { background: '#fff9c4', color: '#f57f17' },
  Defender:   { background: '#e8f5e9', color: '#2e7d32' },
  Midfielder: { background: '#e3f2fd', color: '#1565c0' },
  Forward:    { background: '#fce4ec', color: '#c62828' },
};

const styles = {
  page: { maxWidth: '960px', margin: '0 auto', padding: '24px', fontFamily: 'system-ui, sans-serif' },
  header: { display: 'flex' as const, justifyContent: 'space-between' as const, alignItems: 'center' as const, marginBottom: '20px' },
  title: { margin: 0, fontSize: '28px', fontWeight: 700 as const },
  addButton: { padding: '10px 20px', background: '#1565c0', color: 'white', border: 'none', borderRadius: '6px', cursor: 'pointer' as const, fontSize: '15px', fontWeight: 600 as const },
  errorBanner: { background: '#ffebee', border: '1px solid #ef9a9a', color: '#b71c1c', padding: '12px 16px', borderRadius: '6px', marginBottom: '16px', display: 'flex' as const, justifyContent: 'space-between' as const, alignItems: 'center' as const },
  dismissError: { background: 'none', border: 'none', cursor: 'pointer' as const, fontSize: '18px', color: '#b71c1c' },
  message: { color: '#666', textAlign: 'center' as const, padding: '40px 0' },
  table: { width: '100%', borderCollapse: 'collapse' as const, background: 'white', borderRadius: '8px', overflow: 'hidden' as const, boxShadow: '0 1px 4px rgba(0,0,0,0.1)' },
  tableHeaderRow: { background: '#1565c0' },
  th: { padding: '12px 16px', color: 'white', fontWeight: 600 as const, textAlign: 'left' as const, fontSize: '14px' },
  tr: { borderBottom: '1px solid #eee' },
  td: { padding: '12px 16px', fontSize: '14px', verticalAlign: 'middle' as const },
  badge: { padding: '3px 10px', borderRadius: '12px', fontSize: '12px', fontWeight: 600 as const },
  editButton: { marginRight: '8px', padding: '5px 12px', background: '#e3f2fd', color: '#1565c0', border: '1px solid #90caf9', borderRadius: '4px', cursor: 'pointer' as const, fontSize: '13px' },
  deleteButton: { padding: '5px 12px', background: '#ffebee', color: '#c62828', border: '1px solid #ef9a9a', borderRadius: '4px', cursor: 'pointer' as const, fontSize: '13px' },
};
