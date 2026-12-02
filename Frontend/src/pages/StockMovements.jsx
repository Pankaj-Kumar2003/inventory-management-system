import React, { useState, useEffect } from 'react';
import api from '../api/axios';

const StockMovements = () => {
  const [movements, setMovements] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchMovements = async () => {
    try {
      setLoading(true);
      setError('');
      const res = await api.get('/stock-movements');
      setMovements(res.data.data || []);
    } catch (err) {
      setError('Failed to fetch stock movements history.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMovements();
  }, []);

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Stock Movement History</h1>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      {loading ? (
        <div className="loading">Loading history...</div>
      ) : movements.length === 0 ? (
        <div className="no-data">No stock movements recorded.</div>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Date</th>
              <th>Product</th>
              <th>Warehouse</th>
              <th>Type</th>
              <th>Quantity</th>
              <th>User</th>
            </tr>
          </thead>
          <tbody>
            {movements.map((m) => (
              <tr key={m.id}>
                <td>{new Date(m.createdAt).toLocaleString()}</td>
                <td className="font-bold">{m.productName}</td>
                <td>{m.warehouseName}</td>
                <td>
                  <span className={`badge ${m.movementType === 'StockIn' ? 'badge-success' : 'badge-danger'}`}>
                    {m.movementType === 'StockIn' ? 'Stock In' : 'Stock Out'}
                  </span>
                </td>
                <td className="font-bold">{m.quantity}</td>
                <td>{m.username}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default StockMovements;
