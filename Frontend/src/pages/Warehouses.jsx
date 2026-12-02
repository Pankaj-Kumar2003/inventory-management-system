import React, { useState, useEffect } from 'react';
import api from '../api/axios';
import { useAuth } from '../context/AuthContext';

const Warehouses = () => {
  const { isAdmin } = useAuth();
  const [warehouses, setWarehouses] = useState([]);
  const [loading, setLoading] = useState(true);

  // Form states
  const [showForm, setShowForm] = useState(false);
  const [isEdit, setIsEdit] = useState(false);
  const [currentId, setCurrentId] = useState(null);
  const [form, setForm] = useState({ name: '', location: '' });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [btnLoading, setBtnLoading] = useState(false);

  const fetchWarehouses = async () => {
    try {
      setLoading(true);
      setError('');
      const res = await api.get('/warehouses');
      setWarehouses(res.data.data || []);
    } catch (err) {
      setError('Failed to fetch warehouses.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchWarehouses();
  }, []);

  const handleOpenAdd = () => {
    setIsEdit(false);
    setForm({ name: '', location: '' });
    setShowForm(true);
    setError('');
    setSuccess('');
  };

  const handleOpenEdit = (w) => {
    setIsEdit(true);
    setCurrentId(w.id);
    setForm({ name: w.name, location: w.location });
    setShowForm(true);
    setError('');
    setSuccess('');
  };

  const handleCloseForm = () => {
    setShowForm(false);
    setIsEdit(false);
    setCurrentId(null);
    setError('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setBtnLoading(true);

    try {
      if (isEdit) {
        const res = await api.put(`/warehouses/${currentId}`, form);
        if (res.data.success) {
          setSuccess('Warehouse updated successfully!');
          fetchWarehouses();
          handleCloseForm();
        } else {
          setError(res.data.message);
        }
      } else {
        const res = await api.post('/warehouses', form);
        if (res.data.success) {
          setSuccess('Warehouse created successfully!');
          fetchWarehouses();
          handleCloseForm();
        } else {
          setError(res.data.message);
        }
      }
    } catch (err) {
      setError(err.response?.data?.message || 'An error occurred.');
    } finally {
      setBtnLoading(false);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this warehouse?')) return;
    setError('');
    setSuccess('');

    try {
      const res = await api.delete(`/warehouses/${id}`);
      if (res.data.success) {
        setSuccess('Warehouse deleted successfully!');
        fetchWarehouses();
      } else {
        setError(res.data.message);
      }
    } catch (err) {
      setError(err.response?.data?.message || 'An error occurred.');
    }
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Warehouses</h1>
        {isAdmin && (
          <button className="btn btn-primary" onClick={handleOpenAdd}>
            Add Warehouse
          </button>
        )}
      </div>

      {success && <div className="alert alert-success">{success}</div>}
      {error && <div className="alert alert-danger">{error}</div>}

      {/* Add / Edit Form Card */}
      {showForm && isAdmin && (
        <div className="card form-card">
          <h2>{isEdit ? 'Edit Warehouse' : 'Add New Warehouse'}</h2>
          <form onSubmit={handleSubmit} className="grid-form">
            <div className="form-group">
              <label>Name</label>
              <input
                type="text"
                value={form.name}
                onChange={(e) => setForm({ ...form, name: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Location</label>
              <input
                type="text"
                value={form.location}
                onChange={(e) => setForm({ ...form, location: e.target.value })}
                required
              />
            </div>
            <div className="form-actions full-width">
              <button type="submit" className="btn btn-primary" disabled={btnLoading}>
                {btnLoading ? 'Saving...' : 'Save'}
              </button>
              <button type="button" className="btn btn-secondary" onClick={handleCloseForm}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      {loading ? (
        <div className="loading">Loading warehouses...</div>
      ) : warehouses.length === 0 ? (
        <div className="no-data">No warehouses found.</div>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Location</th>
              <th>Created At</th>
              {isAdmin && <th style={{ width: '150px' }}>Actions</th>}
            </tr>
          </thead>
          <tbody>
            {warehouses.map((w) => (
              <tr key={w.id}>
                <td className="font-bold">{w.name}</td>
                <td>{w.location}</td>
                <td>{new Date(w.createdAt).toLocaleDateString()}</td>
                {isAdmin && (
                  <td>
                    <button className="btn btn-sm btn-secondary mr-2" onClick={() => handleOpenEdit(w)}>
                      Edit
                    </button>
                    <button className="btn btn-sm btn-danger" onClick={() => handleDelete(w.id)}>
                      Delete
                    </button>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default Warehouses;
