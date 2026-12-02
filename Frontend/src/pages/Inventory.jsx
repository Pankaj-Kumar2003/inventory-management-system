import React, { useState, useEffect } from 'react';
import api from '../api/axios';
import LowStockBadge from '../components/LowStockBadge';

const Inventory = () => {
  const [inventory, setInventory] = useState([]);
  const [products, setProducts] = useState([]);
  const [warehouses, setWarehouses] = useState([]);
  const [loading, setLoading] = useState(true);

  // Form overlay states
  const [showInForm, setShowInForm] = useState(false);
  const [showOutForm, setShowOutForm] = useState(false);
  const [form, setForm] = useState({ productId: '', warehouseId: '', quantity: 1 });
  
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [btnLoading, setBtnLoading] = useState(false);

  const fetchData = async () => {
    try {
      setLoading(true);
      setError('');
      const invRes = await api.get('/inventory');
      const prodRes = await api.get('/products?pageNumber=1&pageSize=1000'); // Fetch all products for dropdown
      const whRes = await api.get('/warehouses');

      setInventory(invRes.data.data || []);
      setProducts(prodRes.data.data || []);
      setWarehouses(whRes.data.data || []);
    } catch (err) {
      setError('Failed to fetch inventory data.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleOpenStockIn = () => {
    setForm({
      productId: products[0]?.id || '',
      warehouseId: warehouses[0]?.id || '',
      quantity: 1
    });
    setShowInForm(true);
    setShowOutForm(false);
    setError('');
    setSuccess('');
  };

  const handleOpenStockOut = () => {
    setForm({
      productId: products[0]?.id || '',
      warehouseId: warehouses[0]?.id || '',
      quantity: 1
    });
    setShowOutForm(true);
    setShowInForm(false);
    setError('');
    setSuccess('');
  };

  const handleCloseForm = () => {
    setShowInForm(false);
    setShowOutForm(false);
    setError('');
  };

  const handleStockInSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setBtnLoading(true);

    try {
      const payload = {
        productId: parseInt(form.productId),
        warehouseId: parseInt(form.warehouseId),
        quantity: parseInt(form.quantity)
      };

      const res = await api.post('/inventory/stock-in', payload);
      if (res.data.success) {
        setSuccess('Stock added successfully!');
        fetchData();
        handleCloseForm();
      } else {
        setError(res.data.message);
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to complete operation.');
    } finally {
      setBtnLoading(false);
    }
  };

  const handleStockOutSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setBtnLoading(true);

    try {
      const payload = {
        productId: parseInt(form.productId),
        warehouseId: parseInt(form.warehouseId),
        quantity: parseInt(form.quantity)
      };

      const res = await api.post('/inventory/stock-out', payload);
      if (res.data.success) {
        setSuccess('Stock removed successfully!');
        fetchData();
        handleCloseForm();
      } else {
        setError(res.data.message);
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to complete operation.');
    } finally {
      setBtnLoading(false);
    }
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Inventory</h1>
        <div className="button-group">
          <button className="btn btn-primary mr-2" onClick={handleOpenStockIn}>
            Stock In
          </button>
          <button className="btn btn-secondary" onClick={handleOpenStockOut}>
            Stock Out
          </button>
        </div>
      </div>

      {success && <div className="alert alert-success">{success}</div>}
      {error && <div className="alert alert-danger">{error}</div>}

      {/* Stock In Form */}
      {showInForm && (
        <div className="card form-card">
          <h2>Stock In Request</h2>
          <form onSubmit={handleStockInSubmit} className="grid-form">
            <div className="form-group">
              <label>Product</label>
              <select
                value={form.productId}
                onChange={(e) => setForm({ ...form, productId: e.target.value })}
                required
              >
                {products.map((p) => (
                  <option key={p.id} value={p.id}>{p.name} ({p.sku})</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Warehouse</label>
              <select
                value={form.warehouseId}
                onChange={(e) => setForm({ ...form, warehouseId: e.target.value })}
                required
              >
                {warehouses.map((w) => (
                  <option key={w.id} value={w.id}>{w.name}</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Quantity</label>
              <input
                type="number"
                min="1"
                value={form.quantity}
                onChange={(e) => setForm({ ...form, quantity: parseInt(e.target.value) || 1 })}
                required
              />
            </div>
            <div className="form-actions full-width">
              <button type="submit" className="btn btn-primary" disabled={btnLoading}>
                {btnLoading ? 'Processing...' : 'Submit'}
              </button>
              <button type="button" className="btn btn-secondary" onClick={handleCloseForm}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      {/* Stock Out Form */}
      {showOutForm && (
        <div className="card form-card">
          <h2>Stock Out Request</h2>
          <form onSubmit={handleStockOutSubmit} className="grid-form">
            <div className="form-group">
              <label>Product</label>
              <select
                value={form.productId}
                onChange={(e) => setForm({ ...form, productId: e.target.value })}
                required
              >
                {products.map((p) => (
                  <option key={p.id} value={p.id}>{p.name} ({p.sku})</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Warehouse</label>
              <select
                value={form.warehouseId}
                onChange={(e) => setForm({ ...form, warehouseId: e.target.value })}
                required
              >
                {warehouses.map((w) => (
                  <option key={w.id} value={w.id}>{w.name}</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Quantity</label>
              <input
                type="number"
                min="1"
                value={form.quantity}
                onChange={(e) => setForm({ ...form, quantity: parseInt(e.target.value) || 1 })}
                required
              />
            </div>
            <div className="form-actions full-width">
              <button type="submit" className="btn btn-primary" disabled={btnLoading}>
                {btnLoading ? 'Processing...' : 'Submit'}
              </button>
              <button type="button" className="btn btn-secondary" onClick={handleCloseForm}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      {loading ? (
        <div className="loading">Loading inventory...</div>
      ) : inventory.length === 0 ? (
        <div className="no-data">No inventory records found.</div>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Product</th>
              <th>SKU</th>
              <th>Warehouse</th>
              <th>Quantity</th>
              <th>Status</th>
              <th>Last Updated</th>
            </tr>
          </thead>
          <tbody>
            {inventory.map((i) => {
              // Find product to get its min level
              const prod = products.find((p) => p.id === i.productId);
              const isLow = prod && i.quantity <= prod.minimumStockLevel;
              return (
                <tr key={i.id} className={isLow ? 'row-danger' : ''}>
                  <td className="font-bold">{i.productName}</td>
                  <td><code>{i.productSKU}</code></td>
                  <td>{i.warehouseName}</td>
                  <td className={`font-bold ${isLow ? 'text-danger' : ''}`}>{i.quantity}</td>
                  <td>
                    {prod ? (
                      <LowStockBadge quantity={i.quantity} minStock={prod.minimumStockLevel} />
                    ) : (
                      '-'
                    )}
                  </td>
                  <td>{new Date(i.lastUpdated).toLocaleString()}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default Inventory;
