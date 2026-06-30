import { useState } from 'react';
import type { Player, PlayerRequest, Position } from '../types/player';

const POSITIONS: Position[] = ['Goalkeeper', 'Defender', 'Midfielder', 'Forward'];

interface PlayerFormProps {
  initialData?: Player;
  onSubmit: (data: PlayerRequest) => void;
  onCancel: () => void;
  isSubmitting: boolean;
}

export function PlayerForm({ initialData, onSubmit, onCancel, isSubmitting }: PlayerFormProps) {
  const [formData, setFormData] = useState<PlayerRequest>({
    firstName: initialData?.firstName ?? '',
    lastName: initialData?.lastName ?? '',
    club: initialData?.club ?? '',
    position: initialData?.position ?? 'Forward',
    price: initialData?.price ?? 0,
  });

  const [errors, setErrors] = useState<Partial<Record<keyof PlayerRequest, string>>>({});

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: name === 'price' ? parseFloat(value) || 0 : value,
    }));
    if (errors[name as keyof PlayerRequest]) {
      setErrors(prev => ({ ...prev, [name]: undefined }));
    }
  };

  const validate = (): boolean => {
    const newErrors: Partial<Record<keyof PlayerRequest, string>> = {};
    if (!formData.firstName.trim()) newErrors.firstName = 'First name is required.';
    if (!formData.lastName.trim()) newErrors.lastName = 'Last name is required.';
    if (!formData.club.trim()) newErrors.club = 'Club is required.';
    if (formData.price <= 0) newErrors.price = 'Price must be greater than 0.';
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (validate()) onSubmit(formData);
  };

  return (
    <form onSubmit={handleSubmit} style={styles.form}>
      <div style={styles.row}>
        <div style={styles.field}>
          <label style={styles.label}>First Name</label>
          <input style={styles.input} type="text" name="firstName" value={formData.firstName} onChange={handleChange} placeholder="e.g. Mohamed" />
          {errors.firstName && <span style={styles.error}>{errors.firstName}</span>}
        </div>
        <div style={styles.field}>
          <label style={styles.label}>Last Name</label>
          <input style={styles.input} type="text" name="lastName" value={formData.lastName} onChange={handleChange} placeholder="e.g. Salah" />
          {errors.lastName && <span style={styles.error}>{errors.lastName}</span>}
        </div>
      </div>

      <div style={styles.row}>
        <div style={styles.field}>
          <label style={styles.label}>Club</label>
          <input style={styles.input} type="text" name="club" value={formData.club} onChange={handleChange} placeholder="e.g. Liverpool" />
          {errors.club && <span style={styles.error}>{errors.club}</span>}
        </div>
        <div style={styles.field}>
          <label style={styles.label}>Position</label>
          <select style={styles.input} name="position" value={formData.position} onChange={handleChange}>
            {POSITIONS.map(pos => <option key={pos} value={pos}>{pos}</option>)}
          </select>
        </div>
      </div>

      <div style={styles.row}>
        <div style={styles.field}>
          <label style={styles.label}>Price (£m)</label>
          <input style={styles.input} type="number" name="price" value={formData.price} onChange={handleChange} step="0.1" min="0" placeholder="e.g. 13.5" />
          {errors.price && <span style={styles.error}>{errors.price}</span>}
        </div>
      </div>

      <div style={styles.buttons}>
        <button type="submit" style={styles.submitButton} disabled={isSubmitting}>
          {isSubmitting ? 'Saving...' : initialData ? 'Update Player' : 'Add Player'}
        </button>
        <button type="button" style={styles.cancelButton} onClick={onCancel} disabled={isSubmitting}>
          Cancel
        </button>
      </div>
    </form>
  );
}

const styles = {
  form: { display: 'flex' as const, flexDirection: 'column' as const, gap: '12px', background: '#f9f9f9', padding: '20px', borderRadius: '8px', border: '1px solid #ddd', marginBottom: '24px' },
  row: { display: 'flex' as const, gap: '12px' },
  field: { display: 'flex' as const, flexDirection: 'column' as const, flex: 1, gap: '4px' },
  label: { fontWeight: 600 as const, fontSize: '14px', color: '#333' },
  input: { padding: '8px 10px', border: '1px solid #ccc', borderRadius: '4px', fontSize: '14px', width: '100%', boxSizing: 'border-box' as const },
  error: { color: '#d32f2f', fontSize: '12px' },
  buttons: { display: 'flex' as const, gap: '8px', marginTop: '4px' },
  submitButton: { padding: '8px 20px', background: '#1565c0', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer' as const, fontSize: '14px' },
  cancelButton: { padding: '8px 20px', background: '#e0e0e0', color: '#333', border: 'none', borderRadius: '4px', cursor: 'pointer' as const, fontSize: '14px' },
};
