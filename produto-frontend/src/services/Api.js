import axios from 'axios';

const API_BASE_URL = 'https://localhost:7000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const productService = {
  // GET all products
  getAll: async () => {
    const response = await api.get('/Produto');
    return response.data;
  },

  // GET product by ID
  getById: async (id) => {
    const response = await api.get(`/Produto/${id}`);
    return response.data;
  },

  // CREATE new product
  create: async (product) => {
    const response = await api.post('/Produto', product);
    return response.data;
  },

  // UPDATE product
  update: async (id, product) => {
    const response = await api.put(`/Produto/${id}`, product);
    return response.data;
  },

  // DELETE product
  delete: async (id) => {
    await api.delete(`/products/${id}`);
  },
};

export default api;