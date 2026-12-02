import React, { useState, useEffect } from 'react';
import api from '../api/axios';
import { useAuth } from '../context/AuthContext';

const Dashboard = () => {
  const { isAdmin } = useAuth();
  const [stats, setStats] = useState({
    products: 0,
    warehouses: 0,
    lowStock: 0,
  });
  const [lowStockList, setLowStockList] = useState([]);
  const [recentMovements, setRecentMovements] = useState([]);
  const [loading, setLoading] = useState(true);

  // Create user form state
  const [newUser, setNewUser] = useState({ username: '', email: '', password: '', role: 'Employee' });
  const [userMsg, setUserMsg] = useState({ type: '', text: '' });
  const [userLoading, setUserLoading] = useState(false);

  const fetchDashboardData = async () => {
    try {
      setLoading(true);
      // Fetch products (page 1 size 1 to get TotalCount)
      const prodRes = await api.get('/products?pageNumber=1&pageSize=1');
      // Fetch warehouses
      const whRes = await api.get('/warehouses');
      // Fetch low stock items
      const lowStockRes = await api.get('/inventory/low-stock');
      // Fetch stock movements
      const movementsRes = await api.get('/stock-movements');

      setStats({
        products: prodRes.data.totalCount || 0,
        warehouses: whRes.data.data?.length || 0,
        lowStock: lowStockRes.data.data?.length || 0,
      });

      setLowStockList(lowStockRes.data.data || []);
      setRecentMovements((movementsRes.data.data || []).slice(0, 5));
    } catch (err) {
      console.error("Error loading dashboard data", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchDashboardData();
  }, []);

  const handleCreateUser = async (e) => {
    e.preventDefault();
    setUserMsg({ type: '', text: '' });
    setUserLoading(true);

    try {
      const response = await api.post('/users', newUser);
      if (response.data.success) {
        setUserMsg({ type: 'success', text: `User '${response.data.data.username}' created successfully!` });
        setNewUser({ username: '', email: '', password: '', role: 'Employee' });
      } else {
        setUserMsg({ type: 'danger', text: response.data.message });
      }
    } catch (err) {
      setUserMsg({ type: 'danger', text: err.response?.data?.message || 'Error creating user.' });
    } finally {
      setUserLoading(false);
    }
  };

  if (loading) {
    return <div className="loading">Loading dashboard...</div>;
  }

  return (
    <div className="dashboard-container">
      <h1>Dashboard</h1>
      
      {/* Summary Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <h3>Total Products</h3>
          <p className="stat-number">{stats.products}</p>
        </div>
        <div className="stat-card">
          <h3>Total Warehouses</h3>
          <p className="stat-number">{stats.warehouses}</p>
        </div>
        <div className="stat-card border-danger">
          <h3>Low Stock Items</h3>
          <p className="stat-number text-danger">{stats.lowStock}</p>
        </div>
      </div>

      <div className="dashboard-sections">
        {/* Left column: Low stock & recent movements */}
        <div className="dashboard-main-col">
          <div className="card">
            <h2>Low Stock Items</h2>
            {lowStockList.length === 0 ? (
              <p className="text-success">All products are above minimum stock levels.</p>
            ) : (
              <table className="table">
                <thead>
                  <tr>
                    <th>Product</th>
                    <th>SKU</th>
                    <th>Warehouse</th>
                    <th>Quantity</th>
                    <th>Min Level</th>
                  </tr>
                </thead>
                <tbody>
                  {lowStockList.map((item, idx) => (
                    <tr key={idx} className="row-danger">
                      <td>{item.productName}</td>
                      <td><code>{item.sku}</code></td>
                      <td>{item.warehouseName}</td>
                      <td className="text-danger font-bold">{item.quantity}</td>
                      <td>{item.minimumStockLevel}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>

          <div className="card">
            <h2>Recent Stock Movements</h2>
            {recentMovements.length === 0 ? (
              <p>No stock movements recorded yet.</p>
            ) : (
              <table className="table">
                <thead>
                  <tr>
                    <th>Date</th>
                    <th>Product</th>
                    <th>Warehouse</th>
                    <th>Type</th>
                    <th>Qty</th>
                    <th>User</th>
                  </tr>
                </thead>
                <tbody>
                  {recentMovements.map((m) => (
                    <tr key={m.id}>
                      <td>{new Date(m.createdAt).toLocaleString()}</td>
                      <td>{m.productName}</td>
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
        </div>

        {/* Right column: Admin Tools */}
        {isAdmin && (
          <div className="dashboard-side-col">
            <div className="card">
              <h2>User Management</h2>
              <p className="card-subtitle">Create new users (Admin only)</p>

              {userMsg.text && (
                <div className={`alert alert-${userMsg.type}`}>{userMsg.text}</div>
              )}

              <form onSubmit={handleCreateUser}>
                <div className="form-group">
                  <label>Username</label>
                  <input
                    type="text"
                    value={newUser.username}
                    onChange={(e) => setNewUser({ ...newUser, username: e.target.value })}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>Email</label>
                  <input
                    type="email"
                    value={newUser.email}
                    onChange={(e) => setNewUser({ ...newUser, email: e.target.value })}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>Password</label>
                  <input
                    type="password"
                    value={newUser.password}
                    onChange={(e) => setNewUser({ ...newUser, password: e.target.value })}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>Role</label>
                  <select
                    value={newUser.role}
                    onChange={(e) => setNewUser({ ...newUser, role: e.target.value })}
                  >
                    <option value="Employee">Employee</option>
                    <option value="Admin">Admin</option>
                  </select>
                </div>
                <button type="submit" className="btn btn-primary" disabled={userLoading}>
                  {userLoading ? 'Creating...' : 'Create User'}
                </button>
              </form>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default Dashboard;
