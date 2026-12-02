import React, { useState, useEffect } from 'react';
import api from '../api/axios';
import { useAuth } from '../context/AuthContext';
import Pagination from '../components/Pagination';

const Products = () => {
  const { isAdmin } = useAuth();
  const [products, setProducts] = useState([]);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading] = useState(true);

  // Form states
  const [showForm, setShowForm] = useState(false);
  const [isEdit, setIsEdit] = useState(false);
  const [currentId, setCurrentId] = useState(null);
  const [form, setForm] = useState({ name: '', sku: '', description: '', price: '', minimumStockLevel: 0 });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [btnLoading, setBtnLoading] = useState(false);

  const fetchProducts = async () => {
    try {
      setLoading(true);
      setError('');
      const res = await api.get(`/products?search=${search}&pageNumber=${page}&pageSize=10`);
      setProducts(res.data.data || []);
      setTotalPages(res.data.totalPages || 1);
    } catch (err) {
      setError('Failed to fetch products.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchProducts();
  }, [page, search]);

  const handleSearchChange = (e) => {
    setSearch(e.target.value);
    setPage(1); // Reset to first page
  };

  const handleOpenAdd = () => {
    setIsEdit(false);
    setForm({ name: '', sku: '', description: '', price: '', minimumStockLevel: 0 });
    setShowForm(true);
    setError('');
    setSuccess('');
  };

  const handleOpenEdit = (product) => {
    setIsEdit(true);
    setCurrentId(product.id);
    setForm({
      name: product.name,
      sku: product.sku,
      description: product.description || '',
      price: product.price,
      minimumStockLevel: product.minimumStockLevel,
    });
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
        const res = await api.put(`/products/${currentId}`, form);
        if (res.data.success) {
          setSuccess('Product updated successfully!');
          fetchProducts();
          handleCloseForm();
        } else {
          setError(res.data.message);
        }
      } else {
        const res = await api.post('/products', form);
        if (res.data.success) {
          setSuccess('Product created successfully!');
          fetchProducts();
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
    if (!window.confirm('Are you sure you want to delete this product?')) return;
    setError('');
    setSuccess('');

    try {
      const res = await api.delete(`/products/${id}`);
      if (res.data.success) {
        setSuccess('Product deleted successfully!');
        fetchProducts();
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
        <h1>Products</h1>
        {isAdmin && (
          <button className="btn btn-primary" onClick={handleOpenAdd}>
            Add Product
          </button>
        )}
      </div>

      {success && <div className="alert alert-success">{success}</div>}
      {error && <div className="alert alert-danger">{error}</div>}

      {/* Add / Edit Form Card */}
      {showForm && isAdmin && (
        <div className="card form-card">
          <h2>{isEdit ? 'Edit Product' : 'Add New Product'}</h2>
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
              <label>SKU</label>
              <input
                type="text"
                value={form.sku}
                onChange={(e) => setForm({ ...form, sku: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Price ($)</label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                value={form.price}
                onChange={(e) => setForm({ ...form, price: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Minimum Stock Level</label>
              <input
                type="number"
                min="0"
                value={form.minimumStockLevel}
                onChange={(e) => setForm({ ...form, minimumStockLevel: parseInt(e.target.value) || 0 })}
                required
              />
            </div>
            <div className="form-group full-width">
              <label>Description</label>
              <textarea
                value={form.description}
                onChange={(e) => setForm({ ...form, description: e.target.value })}
                rows="2"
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

      {/* Search Filter */}
      <div className="filter-bar">
        <input
          type="text"
          placeholder="Search products by name or SKU..."
          value={search}
          onChange={handleSearchChange}
          className="search-input"
        />
      </div>

      {loading ? (
        <div className="loading">Loading products...</div>
      ) : products.length === 0 ? (
        <div className="no-data">No products found.</div>
      ) : (
        <>
          <table className="table">
            <thead>
              <tr>
                <th>Name</th>
                <th>SKU</th>
                <th>Price</th>
                <th>Min Stock Level</th>
                {isAdmin && <th style={{ width: '150px' }}>Actions</th>}
              </tr>
            </thead>
            <tbody>
              {products.map((p) => (
                <tr key={p.id}>
                  <td className="font-bold">{p.name}</td>
                  <td><code>{p.sku}</code></td>
                  <td>${p.price.toFixed(2)}</td>
                  <td>{p.minimumStockLevel}</td>
                  {isAdmin && (
                    <td>
                      <button className="btn btn-sm btn-secondary mr-2" onClick={() => handleOpenEdit(p)}>
                        Edit
                      </button>
                      <button className="btn btn-sm btn-danger" onClick={() => handleDelete(p.id)}>
                        Delete
                      </button>
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>

          <Pagination
            currentPage={page}
            totalPages={totalPages}
            onPageChange={(p) => setPage(p)}
          />
        </>
      )}
    </div>
  );
};

export default Products;
