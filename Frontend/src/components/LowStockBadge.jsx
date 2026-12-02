import React from 'react';

const LowStockBadge = ({ quantity, minStock }) => {
  const isLow = quantity <= minStock;
  
  if (!isLow) return null;

  return (
    <span className="badge-low-stock">
      Low Stock (≤{minStock})
    </span>
  );
};

export default LowStockBadge;
